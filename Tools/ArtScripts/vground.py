# Paints a valley frame's ground per pixel: grass with broad light/dark patches and blade marks, bare earth,
# dirt roads with soft fraying edges, worn wheel ruts along the main roads and pebble clusters, and cobbled
# plazas whose stones thin out into the dirt at the edge. Nothing here follows the 16 px grid, so the ground
# does not read as tiles. Light comes from the top-left.
# Preview only for now (like vcliff): bringing it into the game needs a baked-ground step in LevelBuilder.
# Used by vframe.Frame.preview; it returns the frame-sized RGBA image the tile layers are drawn over.
import math, zlib
import numpy as np
from PIL import Image
from pal import ramp, wither, STRAW, STONE_DUST, WATER
from terrain import GRASS, DIRT

T=16
RUTS=False                                    # wheel ruts on the main roads (turned off 09/11: the user prefers plain roads)
NIGHT_GRASS=ramp(138,0.40,0.46,step=8)        # forest floor at night: dark blue-green
NIGHT_DIRT=ramp(26,0.30,0.46,step=7)          # trodden forest path
NIGHT_GLOW=ramp(266,0.30,0.95,step=8)         # tiny glowing spores in the moss
COBBLE=ramp(34,0.26,0.70,step=7)              # sandy, warm cobbles: a different hue from the well's grey stone

def _h(*k): return zlib.crc32(repr(k).encode())

def noise(W, H, cell, seed):
    """Smooth value noise 0..1 with features about `cell` px across."""
    rnd=np.random.default_rng(seed)
    gw,gh=W//cell+3,H//cell+3
    small=Image.fromarray(rnd.random((gh,gw)).astype(np.float32),'F')
    big=np.asarray(small.resize((gw*cell,gh*cell),Image.BICUBIC))
    return np.clip(big[cell:cell+H,cell:cell+W],0,1)

def fbm(W, H, cells, seed):
    out=np.zeros((H,W)); tot=0
    for i,(c,w) in enumerate(cells): out+=w*noise(W,H,c,seed+i*97); tot+=w
    out/=tot
    lo,hi=np.percentile(out,2),np.percentile(out,98)
    return np.clip((out-lo)/(hi-lo),0,1)

def half(R):
    """A ramp on a half-step scale: index 2i is R[i], 2i+1 the mix of R[i] and R[i+1]."""
    out=[]
    for i in range(len(R)):
        out.append(R[i])
        if i+1<len(R): out.append(tuple((a+b)/2 for a,b in zip(R[i],R[i+1])))
    return np.array(out,float)

def blur(a, r):
    """Separable box blur, applied twice (close to a gaussian)."""
    for _ in range(2):
        for ax in (0,1):
            p=np.pad(a,[(r,r) if i==ax else (0,0) for i in range(2)],mode='edge')
            c=np.cumsum(p,axis=ax); c=np.insert(c,0,0,axis=ax)
            n=a.shape[ax]
            a=(np.take(c,range(2*r+1,2*r+1+n),axis=ax)-np.take(c,range(0,n),axis=ax))/(2*r+1)
    return a

def grow(m, n):
    """Distance in pixels (capped at n) from the mask's edge, inside the mask: 1 = the edge ring."""
    d=np.zeros(m.shape,int); cur=m.copy()
    for k in range(1,n+1):
        sh=cur.copy()
        sh[1:,:]&=cur[:-1,:]; sh[:-1,:]&=cur[1:,:]; sh[:,1:]&=cur[:,:-1]; sh[:,:-1]&=cur[:,1:]
        d[cur & ~sh]=k; cur=sh
    d[cur]=n+1
    return d

def paint(s, state='dry'):
    W,H=s.W*T,s.H*T; seed=_h(s.id)
    night=state=='night'                               # the moonlit forest: dark floor, no withered patches
    G=STRAW if state=='dry' else NIGHT_GRASS if night else GRASS
    D=wither(DIRT,0.6) if state=='dry' else NIGHT_DIRT if night else DIRT
    S=wither(COBBLE,0.3) if state=='dry' else COBBLE
    rng=np.random.default_rng(seed)
    img=np.zeros((H,W,3),float)
    yy,xx=np.mgrid[0:H,0:W]
    chk=(xx+yy)%2==0

    # ---- grass: broad tone patches (three tones, dithered at the borders), then blade marks
    n=fbm(W,H,((64,0.55),(28,0.3),(12,0.15)),seed)
    # tones on a half-step scale: 0..10 -> ramp index tone/2, odd values are the mix of two neighbours
    tone=np.full((H,W),6)
    tone[n<0.34]=5; tone[(n>=0.34)&(n<0.38)&chk]=5
    tone[n>0.70]=7; tone[(n<=0.70)&(n>0.66)&chk]=7
    dens=0.010+0.035*fbm(W,H,((40,1),),seed+5)*(1.3-n)
    blade=rng.random((H,W))<dens
    tip=np.roll(blade,-1,axis=0)                       # the pixel above a blade root is its lit tip
    lean=np.roll(tip,rng.choice((-1,1)),axis=1)
    tone2=tone.copy()
    tone2[blade]=tone[blade]-2
    tone2[(tip|lean)&~blade]=tone[(tip|lean)&~blade]+2
    Garr=half(G)
    img[:]=Garr[tone2]

    if night:                                          # darker mossy hollows and a few glowing spores
        m=fbm(W,H,((34,0.7),(11,0.3)),seed+3)
        moss=(m>0.80)|((m>0.77)&chk)
        img[moss]=Garr[np.maximum(2,tone2[moss]-2)]
        sp=rng.random((H,W))<0.0009
        img[sp]=NIGHT_GLOW[4]; img[np.roll(sp,1,axis=1)&~sp]=NIGHT_GLOW[2]

    # bare earth showing through in a few places (dry only), ragged edge
    if state=='dry':
        b=fbm(W,H,((22,0.7),(8,0.3)),seed+9)
        bare=(b>0.88)|((b>0.86)&chk)
        img[bare]=D[3]
        edge=bare&~np.roll(bare,1,axis=0)              # top lip of a bare patch sits in the grass's shade
        img[edge]=D[2]
        straw=bare&(rng.random((H,W))<0.08)
        img[straw]=Garr[5]

    # ---- roads: the corner grid, smoothed and roughened into a soft outline
    g=np.array(s.road,float)                           # (H+1) x (W+1) corners
    f=np.asarray(Image.fromarray(g.astype(np.float32),'F').resize((W+T,H+T),Image.BILINEAR))[T//2:T//2+H,T//2:T//2+W]
    f=blur(f,4)+(fbm(W,H,((10,0.6),(4,0.4)),seed+11)-0.5)*0.22
    road=f>0.5
    din=grow(road,4); dout=grow(~road,3)
    wear=fbm(W,H,((30,0.6),(9,0.4)),seed+13)
    dt=np.full((H,W),6)
    dt[wear>0.72]=7; dt[(wear<=0.72)&(wear>0.68)&chk]=7
    dt[(wear<0.28)&(rng.random((H,W))<0.30)]=5
    Darr=half(D)
    rimg=Darr[dt]
    north=road&~np.roll(road,1,axis=0)                 # grass above: its lip shades the road
    south=road&~np.roll(road,-1,axis=0)
    rimg[north|((din==1)&~south)]=Darr[5]
    rimg[north&(np.roll(north,0)&(din==1))&chk]=D[2]
    rimg[south&(din==1)]=Darr[7]
    img[road]=rimg[road]

    # grass creeping in over the edge, and dirt specks kicked out onto the grass
    creep=road&(((din==1)&(rng.random((H,W))<0.45))|((din==2)&(rng.random((H,W))<0.16))|((din==3)&(rng.random((H,W))<0.05)))
    img[creep]=Garr[np.clip(tone[creep]-1,4,8)]
    ctip=np.roll(creep,-1,axis=0)&road&~creep
    img[ctip]=Garr[np.minimum(10,tone[ctip]+1)]
    kick=~road&(((dout==1)&(rng.random((H,W))<0.30))|((dout==2)&(rng.random((H,W))<0.12))|((dout==3)&(rng.random((H,W))<0.04)))
    img[kick]=Darr[6]

    # ---- wheel ruts along the main roads (curves with r >= 1.5): two worn grooves, lit on their south lip
    jit=fbm(W,H,((18,1),),seed+17)
    gaps=fbm(W,H,((26,1),),seed+19)
    for pts,r in (s.paths if RUTS else ()):
        if r<1.5: continue
        P=[(x*T,y*T) for x,y in pts]
        off=r*T*0.40
        for (ax,ay),(bx,by) in zip(P,P[1:]):
            L=math.hypot(bx-ax,by-ay)
            if L==0: continue
            nx,ny=-(by-ay)/L,(bx-ax)/L
            for i in range(int(L)+1):
                t=i/L; cx,cy=ax+(bx-ax)*t,ay+(by-ay)*t
                for side in (-1,1):
                    px=cx+nx*side*off; py=cy+ny*side*off
                    ix,iy=int(px),int(py)
                    if not (0<=ix<W and 0<=iy<H) or din[iy,ix]<3 or gaps[iy,ix]<0.18: continue
                    w=jit[iy,ix]
                    ix+=int(round((w-0.5)*3))
                    for dx in (0,1):
                        x_=ix+dx
                        if 0<=x_<W and 0<iy<H-1 and road[iy,x_]:
                            img[iy,x_]=Darr[4]
                            if road[iy+1,x_] and not (abs(nx)>0.7): img[iy+1,x_]=Darr[7]
        # a little straw on the crown between the grooves (dry)
    if state=='dry':
        crown=road&(din>=4)&(rng.random((H,W))<0.012)&(wear>0.45)
        img[crown]=Garr[5]; up=np.roll(crown,-1,axis=0)&road; img[up]=Garr[7]

    # pebble clusters on the roads
    pc=fbm(W,H,((20,1),),seed+23)
    peb=road&(din>=2)&(rng.random((H,W))<0.002+0.04*np.clip(pc-0.62,0,1))
    P_=np.array(STONE_DUST,float)
    for y,x in zip(*np.nonzero(peb)):
        w=2 if (x+y)%3 else 1
        for k in range(w):
            if x+k<W: img[y,x+k]=P_[4 if k==0 else 3]
        if y+1<H:
            for k in range(w):
                if x+k<W: img[y+1,x+k]=P_[2]
            if x+w<W: img[y+1,x+w]=D[1]

    # ---- cobbled plazas: jittered-grid stones, fraying out into the dirt at the edge
    for (pcx,pcy,prx,pry) in s.plazas:
        cw,ch=6,5
        gw,gh=W//cw+3,H//ch+3
        prng=np.random.default_rng(seed+29)
        sx=(np.arange(gw)[None,:]-1+prng.uniform(0.2,0.8,(gh,gw)))*cw+((np.arange(gh)[:,None]%2)*cw*0.5)
        sy=(np.arange(gh)[:,None]-1+prng.uniform(0.25,0.75,(gh,gw)))*ch
        gi,gj=yy//ch+1,xx//cw+1
        best=np.full((H,W),1e9); second=np.full((H,W),1e9); bid=np.zeros((H,W),int)
        for dj in (-1,0,1):
            for di in (-1,0,1):
                ci=np.clip(gi+di,0,gh-1); cj=np.clip(gj+dj,0,gw-1)
                d=np.hypot((xx+0.5-sx[ci,cj])*0.9,(yy+0.5-sy[ci,cj])*1.2)
                idx=ci*gw+cj
                nb=d<best
                second=np.where(nb,best,np.minimum(second,d)); best=np.where(nb,d,best); bid=np.where(nb,idx,bid)
        edge=second-best
        flat_sx,flat_sy=sx.ravel(),sy.ravel()
        # which stones are laid: inside an uneven oval, fewer and fewer towards its rim
        cx_,cy_=pcx*T,pcy*T
        ex=(flat_sx-cx_)/(prx*T); ey=(flat_sy-cy_)/(pry*T)
        ang=np.arctan2(ey,ex)
        rr=np.hypot(ex,ey)/(1+0.08*np.sin(3*ang+1.3)+0.05*np.sin(5*ang+0.4))
        keep=np.random.default_rng(seed+31).random(rr.shape)
        laid=(rr<0.62)|((rr<0.95)&(keep<(0.95-rr)/0.33))
        if state=='dry': laid&=np.random.default_rng(seed+37).random(rr.shape)>0.06    # a few stones lost
        tonev=5+(np.random.default_rng(seed+41).integers(0,5,rr.shape)>=3)-(np.random.default_rng(seed+43).integers(0,6,rr.shape)==0)
        Sarr=half(S)
        on=laid[bid]&road
        st=tonev[bid]
        # lit top-left inside each stone, shaded bottom-right
        rel_x=xx+0.5-flat_sx[bid]; rel_y=yy+0.5-flat_sy[bid]
        lit=(edge<2.6)&((rel_x<-1)|(rel_y<-1))
        dark=(edge<2.2)&(rel_y>1)
        col=Sarr[st]
        col[lit]=Sarr[st[lit]+1]                    # soft relief, so the square stays calmer than the well
        col[dark]=Sarr[st[dark]-2]
        joint=edge<1.1
        col[joint]=np.where((rel_y[joint]>0)[:,None],Darr[3],Darr[4])
        img[on]=col[on]
        # a stone standing alone in the dirt casts a sliver of shadow below it
        lone=road&~on&np.roll(on,1,axis=0)
        img[lone]=Darr[4]
        if state=='dry':
            weed=on&joint&(fbm(W,H,((14,1),),seed+47)>0.7)&(rng.random((H,W))<0.35)
            img[weed]=Garr[5]; up=np.roll(weed,-1,axis=0)&on; img[up&(rng.random((H,W))<0.5)]=Garr[8]

    # ---- raised vegetable beds: plank frame, ridged soil, plants on the ridges
    for k_,b in enumerate(getattr(s,'beds',())):
        _bed(img, b, state, seed+201+k_)

    # ---- rivers: shallow water with a dark north bank (the ground drops a little to the water), wet sand
    # and pebbles on the south bank, stones in the stream, glints along the current and reeds on the banks
    for k_,(pts,r) in enumerate(getattr(s,'rivers',())):
        _river(img, s, pts, r, state, seed+101+k_, D, G, chk, xx, yy)

    # ---- soft contact shadows under big props (e.g. the well on the cobbles), set with Frame.ground_shadow
    for (cx,cy,rx,ry) in getattr(s,'shadows',()):
        d=np.hypot((xx-cx)/rx,(yy-cy)/ry)
        k=np.clip((1.15-d)/0.35,0,1)
        k=np.where(chk&(k>0)&(k<0.5),np.minimum(1,k+0.15),k)       # dithered rim
        img*=(1-0.28*k)[...,None]

    out=np.dstack([np.clip(img,0,255).astype(np.uint8),np.full((H,W),255,np.uint8)])
    return Image.fromarray(out,'RGBA')


def _river(img, s, pts, r, state, seed, D, G, chk, xx, yy):
    H,W=img.shape[:2]
    rng=np.random.default_rng(seed)
    Wt=ramp(176,0.30,0.60,step=6) if state=='dry' else ramp(192,0.44,0.68,step=8)   # low, murky-green water when withered
    Wt=np.array(Wt,float); D=np.array(D,float); G=np.array(G,float); Sd=np.array(STONE_DUST,float)
    # distance to the course, and the nearest point on it (to tell the north bank from the south bank)
    P=[(x*T,y*T) for x,y in pts]
    # "north" is the bank that shows its earth face: the north bank of a river running east-west,
    # the west bank (the one in its own shade, light comes from the top-left) of one running north-south
    dist=np.full((H,W),1e9); north=np.zeros((H,W),bool)
    for (ax,ay),(bx,by) in zip(P,P[1:]):
        vx,vy=bx-ax,by-ay; L2=vx*vx+vy*vy
        t=np.clip(((xx-ax)*vx+(yy-ay)*vy)/L2,0,1)
        px,py=ax+t*vx,ay+t*vy
        d=np.hypot(xx-px,yy-py)
        m=d<dist; dist[m]=d[m]; north[m]=(xx<px)[m] if abs(vy)>abs(vx) else (yy<py)[m]
    wob=fbm(W,H,((40,0.7),(14,0.3)),seed)
    hw=r*T*0.78*(0.88+0.24*wob)                      # water half-width, a little uneven
    water=dist<hw
    inford=np.zeros((H,W),bool)                        # shallow crossings: walkable, sandy on both banks
    for x0,y0,x1,y1 in getattr(s,'fords',()):          # an uneven band, not a ruler-straight box
        fn=fbm(W,H,((26,0.7),(9,0.3)),seed+9)
        inford|=(xx>=x0)&(xx<x1)&(np.abs(yy-(y0+y1)/2)<(y1-y0)/2*(0.72+0.5*fn))
    if getattr(s,'block',None) is not None: s.block|=water&~inford   # people cannot walk in the river
    bw=4+3*fbm(W,H,((24,1),),seed+3)                   # bank width varies along the river
    bank=(~water)&(dist<hw+bw)
    nb=bank&north&~inford; sb=bank&~nb
    # wet sand and pebbles on the south bank, darker right at the water
    sbt=np.where(dist<hw+2,2,3)
    img[sb]=D[sbt[sb]]
    pb=sb&(rng.random((H,W))<0.10)
    img[pb]=Sd[3]; img[np.roll(pb,1,axis=1)&sb]=Sd[2]
    # the north bank: a low earth face falling to the water, a grass lip above it
    face=nb&(dist<hw+4)
    img[nb&~face]=img[nb&~face]*0.86              # the grass at the top of the bank, in its own shade
    img[face]=D[1]; img[face&(dist<hw+1.2)]=D[0]
    img[face&chk&(dist>=hw+3)]=D[2]
    lip=nb&(dist>=hw+4)&(dist<hw+5); img[lip]=img[lip]*0.75   # grass lip overhanging the face
    # water: depth bands, dithered where they meet
    depth=1-dist/np.maximum(hw,1)+(fbm(W,H,((18,0.6),(7,0.4)),seed+5)-0.5)*0.30   # uneven bed
    wt=np.full((H,W),3)
    wt[depth>0.36]=2; wt[(depth>0.30)&(depth<=0.36)&chk]=2
    wt[depth>0.78]=1; wt[(depth>0.72)&(depth<=0.78)&chk]=1
    wt[depth<0.12]=4
    img[water]=Wt[wt[water]]
    fw=water&inford                                 # the ford: pale shallows, the bed showing through
    fn2=fbm(W,H,((14,0.6),(5,0.4)),seed+11)
    img[fw]=Wt[4]; img[fw&(fn2>0.56)]=Wt[3]; img[fw&(fn2>0.50)&(fn2<=0.56)&chk]=Wt[3]
    img[fw&(fn2<0.30)]=Wt[5]*0.6+Wt[4]*0.4
    fp=fw&(np.random.default_rng(seed+7).random((H,W))<0.022)    # its own generator: frames without a ford paint as before
    img[fp]=Sd[4]; img[np.roll(fp,1,axis=1)&fw]=Sd[3]; img[np.roll(fp,1,axis=0)&fw]=Wt[2]
    north=north&~inford
    shade=water&north&(dist>hw-5)                   # the north bank shades the water under it
    img[shade]=Wt[np.maximum(0,np.minimum(wt[shade],2)-1)]
    wl=water&north&(dist>hw-1.2); img[wl]=Wt[0]          # dark waterline under the bank
    # the stream bed showing through the shallows: a few pebbles
    bed=water&(depth<0.4)&(~north)&(rng.random((H,W))<0.05)
    img[bed]=Wt[2]*0.9+Sd[2]*0.1
    # foam along the south waterline
    edge=water&~north&(dist>hw-1.2)&(rng.random((H,W))<0.6)
    img[edge]=Wt[5]
    # glints: short dashes along the current
    g=water&(depth>0.25)&(depth<0.85)&(rng.random((H,W))<0.006)
    for y,x in zip(*np.nonzero(g)):
        n=int(rng.integers(2,5))
        for k in range(n):
            if x+k<W and water[y,x+k]: img[y,x+k]=Wt[5] if k<n-1 else Wt[4]
        if y+1<H and x+1<W and water[y+1,x+1] and n>3: img[y+1,x+1]=Wt[4]
    # stones in the stream: rounded, lit top-left, a ripple and a pale wake on their downstream side
    L=sum(math.hypot(bx-ax,by-ay) for (ax,ay),(bx,by) in zip(P,P[1:]))
    pos=rng.uniform(30,46); seg=0
    while pos<L-20:
        acc=0
        for (ax,ay),(bx,by) in zip(P,P[1:]):
            l=math.hypot(bx-ax,by-ay)
            if acc+l>=pos:
                t=(pos-acc)/l; cx,cy=ax+(bx-ax)*t,ay+(by-ay)*t; vert=abs(by-ay)>abs(bx-ax); break
            acc+=l
        if vert: cx+=rng.uniform(-0.45,0.45)*r*T*0.6
        else: cy+=rng.uniform(-0.45,0.45)*r*T*0.6
        cx,cy=int(cx),int(cy)
        rx,ry=int(rng.integers(2,5)),int(rng.integers(2,4))
        for y in range(cy-ry-1,cy+ry+1):
            for x in range(cx-rx-1,cx+rx+2):
                if not (0<=x<W and 0<=y<H): continue
                dx=(x-cx)/(rx+0.5); dy=(y-cy)/(ry+0.5); q=dx*dx+dy*dy
                if q>1: continue
                l=-(dx+dy)*0.7+(1-q)*0.6
                img[y,x]=Sd[5] if l>0.85 else Sd[4] if l>0.35 else Sd[3] if l>-0.15 else Sd[2]
                if q>0.7 and dx+dy>0.3: img[y,x]=Sd[1]
        for x in range(cx-rx,cx+rx+2):               # the waterline around its foot
            if 0<=x<W and cy+ry+1<H and water[cy+ry+1,x]: img[cy+ry+1,x]=Wt[5] if (x+cy)%2 else Wt[4]
        for k in range(2,2+int(rng.integers(3,6))):   # wake trailing downstream (east, or south on a north-south river)
            x,y=(cx+1,cy+ry+k) if vert else (cx+rx+k,cy+1)
            if 0<=x<W and 0<=y<H and water[y,x]: img[y,x]=Wt[4] if k%3 else Wt[3]
        pos+=rng.uniform(38,70)
    # reeds: clumps on both banks, some leaning over the water
    reedc=(G[1],G[2],G[3]) if state=='dry' else (G[2],G[3],G[4])
    pos=rng.uniform(10,30)
    while pos<L:
        acc=0
        for (ax,ay),(bx,by) in zip(P,P[1:]):
            l=math.hypot(bx-ax,by-ay)
            if acc+l>=pos:
                t=(pos-acc)/l; cx,cy=ax+(bx-ax)*t,ay+(by-ay)*t; vert=abs(by-ay)>abs(bx-ax); break
            acc+=l
        side=rng.choice((-1,1))
        if vert: cx=int(cx+side*(r*T*0.80)); cy=int(cy)+2
        else: cx=int(cx); cy=int(cy+side*(r*T*0.80))+(3 if side>0 else 1)
        if 0<=cx<W and 0<=cy<H and inford[cy,cx]: pos+=rng.uniform(22,46); continue
        for k in range(int(rng.integers(5,10))):
            x=cx+int(rng.integers(-4,5)); y0=cy+int(rng.integers(-1,3)); h=int(rng.integers(4,9))
            lean=int(rng.choice((-1,0,0,1)))
            for j in range(h):
                X=x+(lean if j>h*0.6 else 0); Y=y0-j
                if 0<=X<W and 0<=Y<H: img[Y,X]=reedc[0] if j<2 else reedc[1] if j<h-2 else reedc[2]
            if rng.random()<0.35:                    # a cattail head
                X=x+lean; Y=y0-h
                for Y_ in (Y,Y-1):
                    if 0<=X<W and 0<=Y_<H: img[Y_,X]=D[1] if Y_==Y else D[2]
            if 0<=x+1<W and 0<=y0+1<H: img[y0+1,x+1]=img[y0+1,x+1]*0.75   # a little shade at the root
        pos+=rng.uniform(22,46)


def _bed(img, b, state, seed):
    """One raised bed, tiles (x0,y0,x1,y1). Seen 3/4 from above: the plank rim shows its top all round and its
    front face along the south side; inside, soil ridges run east-west, lit on top, a dark furrow below each.
    Dry: grey cracked soil, wilted stalks and dead cabbages, gaps. Fresh: dark rich soil, leafy rows."""
    H,W=img.shape[:2]; rng=np.random.default_rng(seed)
    x0,y0,x1,y1=b[:4]; framed=b[4] if len(b)>4 else True      # framed=False: an open field, no plank rim
    X0,Y0,X1,Y1=(x0*T+1,y0*T+2,(x1+1)*T-1,(y1+1)*T-2) if framed else (x0*T,y0*T,(x1+1)*T,(y1+1)*T)
    Wd=np.array(wither(ramp(26,0.42,0.56,step=8),0.35) if state=='dry' else ramp(26,0.45,0.60,step=8),float)
    So=np.array(ramp(26,0.22,0.50,step=6) if state=='dry' else ramp(20,0.42,0.40,step=8),float)
    Gr=np.array(STRAW if state=='dry' else GRASS,float)
    Lf=np.array(ramp(60,0.30,0.55,step=8) if state=='dry' else ramp(105,0.50,0.62,step=10),float)
    SH=(20,16,12)
    def put(x,y,c,a=1.0):
        if 0<=x<W and 0<=y<H: img[y,x]=img[y,x]*(1-a)+np.asarray(c,float)*a
    # shadow on the grass: south and east
    for x in (range(X0+2,X1+3) if framed else ()):
        put(x,Y1,SH,0.35); put(x,Y1+1,SH,0.15)
    for y in (range(Y0+2,Y1) if framed else ()): put(X1,y,SH,0.30); put(X1+1,y,SH,0.12)
    RIM,FACE=(3,3) if framed else (0,0)
    iX0,iY0,iX1,iY1=X0+RIM,Y0+RIM,X1-RIM,Y1-FACE-RIM
    # soil with ridges
    n=fbm(W,H,((9,0.6),(4,0.4)),seed)
    pitch=7; rows=max(1,(iY1-iY0)//pitch)
    off=(iY1-iY0-rows*pitch)//2
    for y in range(iY0,iY1):
        for x in range(iX0,iX1):
            wob=int(round((n[y,x]-0.5)*2.2))
            ry=(y-iY0-off+wob)%pitch
            t=4 if ry==0 else 3 if ry in (1,2) else 2 if ry in (3,4) else 1 if ry==5 else 2
            if (x+y)%2 and ry==5: t=2
            if n[y,x]>0.72 and t==3: t=4
            put(x,y,So[t])
    if state=='dry':                                  # cracks on the ridge tops
        for _ in range((iX1-iX0)*(iY1-iY0)//60):
            x=int(rng.integers(iX0+1,iX1-3)); y=iY0+off+int(rng.integers(0,rows))*pitch+1
            for k in range(int(rng.integers(2,5))): put(x+k,y+(k%2),So[0],0.8)
    # plants along each ridge
    for r_ in range(rows):
        y=iY0+off+r_*pitch+2
        x=iX0+2+int(rng.integers(0,3))
        while x<iX1-2:
            roll=rng.random()
            if state=='dry':
                if roll<0.22: pass                    # a gap: the plant is gone
                elif roll<0.55:                       # a dead cabbage: flat brown rosette
                    for dx,dy,c in ((-3,0,1),(-2,0,2),(-2,-1,3),(-1,-1,3),(0,-1,4),(1,-1,3),(2,-1,2),(3,0,1),(2,0,2),(-1,0,2),(0,0,1),(1,0,2),(0,-2,4),(-1,-2,3),(1,1,0),(-1,1,0),(0,1,0)):
                        put(x+dx,y+dy,Lf[c])
                    put(x-1,y-2,Lf[4])
                else:                                 # a wilted stalk, leaves hanging
                    h=int(rng.integers(3,6)); lean=1 if rng.random()<0.5 else -1
                    for j in range(h): put(x+(lean if j>=h-1 else 0),y-j,Gr[2] if j<h-1 else Gr[3])
                    put(x+lean,y-h+2,Gr[1]); put(x-lean,y-h+3,Gr[2]); put(x-lean,y-h+4,Gr[1])
                    put(x+1,y+1,So[1],0.6)
            else:
                if roll<0.5:                          # a cabbage / lettuce head
                    for dx,dy,c in ((-2,0,2),(-1,-1,4),(0,-2,4),(1,-1,3),(2,0,1),(-1,0,3),(0,-1,5),(1,0,2),(0,0,3),(0,1,1)):
                        put(x+dx,y+dy,Lf[c])
                else:                                 # carrot tops: a feathery tuft
                    for dx,dy,c in ((0,0,2),(0,-1,3),(-1,-2,4),(1,-2,4),(0,-3,5),(-2,-3,3),(2,-3,3)):
                        put(x+dx,y+dy,Lf[c])
            x+=int(rng.integers(8,12))
    if not framed:                                    # an open field: the grass frays in over the edges
        for x in range(X0,X1):
            for y in (Y0,Y0+1,Y1-1,Y1-2):
                if rng.random()<(0.55 if y in (Y0,Y1-1) else 0.25): put(x,y,Gr[2+int(rng.integers(0,2))])
        for y in range(Y0,Y1):
            for x in (X0,X0+1,X1-1,X1-2):
                if rng.random()<(0.55 if x in (X0,X1-1) else 0.25): put(x,y,Gr[2+int(rng.integers(0,2))])
        return
    # plank rim: top surface all round, front face at the south
    def plank_top(xa,xb,ya,yb):
        for y in range(ya,yb):
            for x in range(xa,xb):
                put(x,y,Wd[4] if y==ya else Wd[3] if y<yb-1 else Wd[2])
    plank_top(X0,X1,Y0,Y0+RIM)                                    # north
    plank_top(X0,X0+RIM,Y0,Y1-FACE)                               # west
    plank_top(X1-RIM,X1,Y0,Y1-FACE)                               # east
    plank_top(X0,X1,Y1-FACE-RIM,Y1-FACE)                          # south rim top
    for y in range(Y0+1,Y1-FACE): put(X0,y,Wd[4]); put(X1-1,y,Wd[1])   # lit west edge, dark east edge
    for y in range(Y1-FACE,Y1):                                   # front face of the south plank
        for x in range(X0,X1): put(x,y,Wd[2] if y<Y1-1 else Wd[1])
    for x in range(X0+int(rng.integers(14,22)),X1-6,int(rng.integers(20,26))):   # plank joints
        put(x,Y0,Wd[1]); put(x,Y0+1,Wd[1]); put(x,Y1-FACE-RIM,Wd[1]); put(x,Y1-FACE-RIM+1,Wd[1])
        for y in range(Y1-FACE,Y1): put(x,y,Wd[0])
    for x in (X0+1,X1-2):                                         # corner nails
        put(x,Y1-FACE+1,Wd[4] if x<X1-2 else Wd[3]); put(x,Y0+1,Wd[1])
    if state=='dry':                                              # weathered: a split in the front plank
        x=X0+int(rng.integers(8,(X1-X0)//2)); put(x,Y1-2,Wd[0]); put(x+1,Y1-2,Wd[0]); put(x+2,Y1-1,Wd[0])
    # grass creeping round the frame
    for _ in range((X1-X0)//4):
        x=int(rng.integers(X0-1,X1+1)); y=Y1+int(rng.integers(0,2))
        put(x,y,Gr[3]); put(x,y-1,Gr[4],0.8)
