# Valley trees and bushes (tree_oak_<state>_<i>, tree_pine_<state>_<i>, bush_<state>_<i>), drawn per pixel.
#   Broadleaf crowns are built from big leaf clumps, each lit as a ball from the top-left, covered in small
#   leaf tufts with their own light, darker in the creases between clumps, with a selective outline
#   (dark only on the shadow side). Pines are stacked tiers of drooping boughs with needle strokes.
#   dry   - olive brown leaves with rusty clumps, gaps where bare branches show, fallen leaves at the foot
#   fresh - full green crowns, a few lit leaf tips, small flowers on some bushes
# Light from the top-left. Pivot is the bottom centre (foot of the trunk). Sizes match the old vprops
# sprites (oak 48x64, pine 32x56, bush 20x16) so placements and colliders stay the same. Used by vlprops.
import random, math
import numpy as np
from PIL import Image
from kit import *

LEAF_F = ramp(104,0.50,0.60,step=10)
LEAF_D = ramp(48,0.42,0.52,step=10)            # withered: olive brown
RUSTL  = ramp(32,0.34,0.52,step=9)            # a few rusty clumps on the dry trees
PINE_F = ramp(150,0.40,0.48,step=10)          # conifers: cooler, bluer green than the oaks
PINE_D = ramp(70,0.30,0.44,step=9)
BARK_F = ramp(22,0.38,0.44,step=8)
BARK_D = wither(BARK_F,0.5)
SHADE  = (34,24,40)
LIGHT  = np.array([-0.55,-0.70,0.46]); LIGHT=LIGHT/np.linalg.norm(LIGHT)
BAYER  = np.array([[0,2],[3,1]])/4-0.375

def _to_canvas(arr):
    c=C(arr.shape[1],arr.shape[0]); c.im=Image.fromarray(arr.astype(np.uint8),'RGBA'); c.p=c.im.load(); return c

def _hash(x, y, s):
    v=(x*374761393+y*668265263+s*1442695041)&0xffffffff
    v=((v^(v>>13))*1274126177)&0xffffffff
    return (v&0xffff)/0xffff

def _shadow(arr, cx, cy, rx, ry, a=110):
    """Soft ground shadow, pushed to the south-east (light from the top-left)."""
    h,w=arr.shape[:2]
    for y in range(h):
        for x in range(w):
            d=((x+0.5-cx)/rx)**2+((y+0.5-cy)/ry)**2
            if d<1:
                al=int(a*min(1,(1-d)*2.2))
                if al>arr[y,x,3]: arr[y,x]=SHADE+(al,)

def _crown(w, h, clumps, R, seed, holes=0.0, alt=None, alt_p=0.0):
    """Leafy crown from (cx, cy, r) clumps. Returns RGBA array and the mask of holes punched through it."""
    rnd=random.Random(seed)
    ys,xs=np.mgrid[0:h,0:w]; xs=xs+0.5; ys=ys+0.5
    H=np.full((h,w),-1e9); N=np.zeros((h,w,3)); K=np.full((h,w),-1)
    for i,(cx,cy,r) in enumerate(clumps):
        dx=(xs-cx)/r; dy=(ys-cy)/(r*0.92)
        ang=np.arctan2(dy,dx)
        rr=1+0.09*np.sin(ang*6+i*2.1)+0.05*np.sin(ang*11+i*0.7)        # leafy, uneven rim
        d2=dx*dx+dy*dy; inside=d2<rr*rr
        z=np.sqrt(np.clip(rr*rr-d2,0,None))*r+cy*0.45                    # lower clumps sit in front
        m=inside&(z>H)
        H[m]=z[m]; K[m]=i
        nz=np.sqrt(np.clip(1-d2/(rr*rr),0,None))
        N[m]=np.stack([dx/rr,dy/rr,nz],-1)[m]
    mask=K>=0
    big=N@LIGHT
    # small leaf tufts over the surface, each a tiny ball with its own light
    small=np.zeros((h,w)); cover=np.zeros((h,w),bool)
    pts=[(x,y) for y in range(h) for x in range(w) if mask[y,x]]
    rnd.shuffle(pts)
    for (px,py) in pts[:max(6,len(pts)//7)]:
        r=rnd.choice((2.6,3.0,3.6))
        dx=(xs-px-0.5)/r; dy=(ys-py-0.5)/r; d2=dx*dx+dy*dy
        m=(d2<1)&mask&~cover
        nz=np.sqrt(np.clip(1-d2,0,None))
        small[m]=(np.stack([dx,dy,nz],-1)@LIGHT)[m]; cover|=m
    # creases: a pixel is shaded when a clump just above or left of it stands higher
    occ=np.zeros((h,w))
    for ox,oy in ((0,-1),(0,-2),(-1,-1),(-1,0),(0,-3)):
        sh=np.full((h,w),-1e9)
        sh[-oy:,-ox:]=H[:h+oy,:w+ox]                                     # sh[y,x] = H[y+oy, x+ox]
        occ=np.maximum(occ,np.clip((sh-H-1.5)/4,0,1))
    occ[~mask]=0
    v=0.68*big+0.32*small-0.85*occ-0.25*(ys/h)                           # crowns darken toward the bottom
    v=v+BAYER[(ys.astype(int))%2,(xs.astype(int))%2]*0.22
    tone=np.clip(np.round(2.4+2.6*v),1,5).astype(int)
    # gaps (dry trees): a few small hollows, set in the creases between clumps where the leaves have thinned
    hole=np.zeros((h,w),bool)
    if holes>0:
        cand=[(x,y) for (x,y) in pts if occ[y,x]>0.25 and h*0.25<y<h-3 and 2<x<w-3 and not (~mask[max(0,y-3):y+4,max(0,x-4):x+5]).any()]
        made=0
        for (px,py) in cand:
            if made>=holes: break
            if hole[max(0,py-5):py+6,max(0,px-6):px+7].any(): continue        # keep gaps apart
            for k in range(rnd.randrange(2,4)):                               # a short ragged streak
                hole[py+(k==2),px+k-1]=True
                if rnd.random()<0.5: hole[py+1,px+k-1]=True
            made+=1
        hole&=mask
    arr=np.zeros((h,w,4))
    pal=np.array([list(c)+[255] for c in R])
    out=pal[tone]
    if alt is not None:                                                  # some clumps in another colour
        altpal=np.array([list(c)+[255] for c in alt])
        which=[rnd.random()<alt_p for _ in clumps]
        for i,a in enumerate(which):
            if a: out[K==i]=altpal[tone[K==i]]
    arr[mask]=out[mask]
    # gaps: dark hollows into the crown with a twig across, lit lip on the lower edge
    arr[hole,:3]=pal[0,:3]
    for y,x in zip(*np.nonzero(hole)):
        if _hash(x,y,seed)<0.22: arr[y,x,:3]=BARK_D[2]
    lip=np.zeros((h,w),bool); lip[1:,:]=hole[:-1,:]; lip&=mask&~hole
    arr[lip,:3]=pal[np.minimum(5,tone[lip]+1),:3]
    # selective outline: dark on the shadow side, own mid tone on the lit side
    m=arr[...,3]>0
    for y in range(h):
        for x in range(w):
            if m[y,x]: continue
            nb=[(x+dx,y+dy) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+dx<w and 0<=y+dy<h and m[y+dy,x+dx]]
            if not nb or hole[y,x]: continue
            lit=any((nx>x or ny>y) for nx,ny in nb) and not any((nx<x or ny<y) for nx,ny in nb)
            arr[y,x]=list(R[2 if lit else 0])+[255]
    return arr, hole

def _trunk(arr, cx, top, base, w0, w1, B, seed, roots=True):
    """Tapered trunk with a root flare and bark grooves; lit on the left."""
    rnd=random.Random(seed)
    for y in range(top,base+1):
        t=(y-top)/max(1,base-top); hw=w1+(w0-w1)*t**2
        if roots and y>base-4: hw+=(y-base+4)*0.9
        x0=int(round(cx-hw)); x1=int(round(cx+hw))
        for x in range(x0,x1):
            u=(x+0.5-(cx-hw))/(2*hw)
            k=4 if u<0.22 else 3 if u<0.45 else 2 if u<0.75 else 1
            if _hash(x,y//3,seed)<0.18 and 0.2<u<0.85: k=max(0,k-2)              # bark grooves
            arr[y,x]=list(B[k])+[255]
        arr[y,x0]=list(B[1])+[255]; arr[y,x1-1]=list(B[0])+[255]
    if roots:
        for side in (-1,1):                                                    # two roots creeping out
            x=cx+side*(w0+2); y=base
            for k in range(rnd.randrange(2,4)):
                xx=int(x+side*k)
                if 0<=xx<arr.shape[1]: arr[y,xx]=list(B[3 if side<0 else 1])+[255]; arr[y-1+(k>0),xx]=list(B[2])+[255]
    kx,ky=int(cx)+rnd.choice((-1,0)),rnd.randrange(top+3,base-6)                # a knot
    arr[ky,kx]=list(B[0])+[255]; arr[ky-1,kx]=list(B[3])+[255]

def _branch(arr, x0, y0, x1, y1, B, wdt=2):
    n=max(abs(x1-x0),abs(y1-y0),1)
    for k in range(n+1):
        x=round(x0+(x1-x0)*k/n); y=round(y0+(y1-y0)*k/n)
        for d in range(wdt):
            if 0<=x+d<arr.shape[1] and 0<=y<arr.shape[0]: arr[y,x+d]=list(B[3 if d==0 else 1])+[255]

def _over(dst, src):
    a=src[...,3:4]/255.0
    out=dst.copy(); out[...,:3]=src[...,:3]*a+dst[...,:3]*(1-a); out[...,3]=np.maximum(dst[...,3],src[...,3])
    return out

def _fallen(arr, rnd, n, box, L):
    x0,y0,x1,y1=box
    for _ in range(n):
        x,y=rnd.randrange(x0,x1),rnd.randrange(y0,y1)
        if arr[y,x,3]>200: continue
        arr[y,x]=list(L[rnd.choice((2,3))])+[255]
        if rnd.random()<0.5 and x+1<arr.shape[1]: arr[y,x+1]=list(L[1])+[255]

# ---------------------------------------------------------------- oak
OAKS=[
    [(24,24,15),(11,30,10),(37,30,10),(17,14,10),(31,13,9),(24,37,11),(14,40,7),(35,40,7)],
    [(23,22,14),(12,28,10),(36,26,11),(20,12,9),(32,15,8),(26,36,12),(13,39,8),(38,38,7)],
    [(25,23,15),(12,33,9),(36,32,9),(18,13,9),(30,11,10),(22,38,10),(33,41,8),(13,22,7)],
]
def tree_oak(state='dry', i=0):
    W,H=48,64; dry=state=='dry'; rnd=random.Random(40+i)
    B=BARK_D if dry else BARK_F
    arr=np.zeros((H,W,4))
    _shadow(arr,27,59,17,4.5)
    _trunk(arr,24,36,58,4.2,3.0,B,i)
    for (x0,y0,x1,y1) in ((24,40,14,28),(25,40,35,26),(24,38,22,18),(26,36,31,14)):   # main boughs
        _branch(arr,x0,y0,x1,y1,B)
    crown,hole=_crown(W,48,OAKS[i],LEAF_D if dry else LEAF_F,i*7+3,holes=6 if dry else 0.0,
                      alt=RUSTL if dry else None,alt_p=0.3)
    full=np.zeros((H,W,4)); full[:48]=crown
    arr=_over(arr,full)
    if dry:                                                                    # bare twigs out of the crown
        for (x,y,dx) in ((6,22,-1),(41,24,1),(19,4,-1),(33,3,1)):
            for k in range(3): arr[y-k,x+dx*k]=list(B[2])+[255]
        _fallen(arr,rnd,9,(10,57,42,63),RUSTL)
    else:
        for _ in range(10):                                                    # lit leaf tips on the top-left
            x,y=rnd.randrange(8,30),rnd.randrange(5,24)
            if crown[y,x,3] and crown[y-1,x,3]: arr[y,x]=list(LEAF_F[5])+[255]
    return _to_canvas(arr)

# ---------------------------------------------------------------- pine
def tree_pine(state='dry', i=0):
    W,H=32,56; dry=state=='dry'; rnd=random.Random(70+i)
    P=PINE_D if dry else PINE_F; B=BARK_D if dry else BARK_F
    arr=np.zeros((H,W,4))
    _shadow(arr,18,51,11,3.5)
    _trunk(arr,16,38,50,2.6,1.6,B,i+5,roots=True)
    cx=15.5+(0.5 if i else 0)
    tiers=[(2,18,7),(9,29,10.5),(17,40,14)] if i==0 else [(1,16,6),(7,25,9),(14,33,11.5),(21,42,14)]
    pal=np.array([list(c)+[255] for c in P])
    for ti in range(len(tiers)-1,-1,-1):                                  # bottom tier first, upper tiers in front
        y0,y1,hw=tiers[ti]
        layer=np.zeros((H,W,4)); m=np.zeros((H,W),bool)
        for y in range(y0,y1+3):
            for x in range(W):
                t=(y-y0)/(y1-y0); dx=x+0.5-cx
                spike=1.6*(0.5+0.5*math.sin(dx*1.9+ti*1.3))                # drooping bough tips
                lim=hw*min(1,t)+0.6
                if y<=y1:
                    if abs(dx)<lim: m[y,x]=True
                elif abs(dx)>lim*0.35 and (y-y1)<spike and abs(dx)<lim: m[y,x]=True
        for y in range(H):
            for x in range(W):
                if not m[y,x]: continue
                dx=x+0.5-cx; t=(y-y0)/(y1-y0)
                v=-0.75*dx/(hw+1)+0.35-0.55*t                                # lit on the left and toward the top
                if (y-int(abs(dx)*0.55))%3==0: v-=0.35                      # needle strokes sweeping down and out
                if _hash(x,y,ti+i*9)<0.12: v+=0.3
                v+=BAYER[y%2,x%2]*0.25
                k=int(np.clip(round(2.5+2.2*v),1,5))
                if dry and _hash(x,y,77+i)<0.10: k=max(1,k-1)
                layer[y,x]=pal[k]
        # selective outline: shadow side and the drooping fringe
        for y in range(H):
            for x in range(W):
                if m[y,x]: continue
                nb=[(dx,dy) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1)) if 0<=x+dx<W and 0<=y+dy<H and m[y+dy,x+dx]]
                if not nb: continue
                lit=all(dx>0 or dy>0 for dx,dy in nb)
                layer[y,x]=pal[2 if lit and x<cx else 0]
        # this tier throws a shadow onto the one below
        if ti<len(tiers)-1:
            for y in range(y1+1,min(H,y1+4)):
                for x in range(W):
                    if arr[y,x,3]==255 and not layer[y,x,3]: arr[y,x,:3]=arr[y,x,:3]*0.72
        arr=_over(arr,layer)
    if dry:
        for (x,y,dx) in ((3,37,-1),(27,30,1),(8,26,-1)):                      # bare grey branch ends
            for k in range(3):
                xx=x+dx*k
                if 0<=xx<W: arr[y-(k==2),xx]=list(B[2])+[255]
        _fallen(arr,rnd,6,(8,49,26,55),PINE_D)
    return _to_canvas(arr)

# ---------------------------------------------------------------- bush
BUSHES=[[(10,10,7),(5,11,4.5),(15,11,4.5),(9,6,4.5)],
         [(10,10,7.5),(4,12,4),(16,10,4.5),(12,5,4)],
         [(9,10,6.5),(15,9,5),(5,11,4),(12,12,5)]]
def bush(state='dry', i=0):
    W,H=20,16; dry=state=='dry'; rnd=random.Random(90+i)
    arr=np.zeros((H,W,4))
    _shadow(arr,11.5,14.5,9,2.2,100)
    crown,hole=_crown(W,H-1,BUSHES[i],LEAF_D if dry else LEAF_F,i*5+11,holes=1 if dry else 0.0,
                      alt=RUSTL if dry else None,alt_p=0.35)
    full=np.zeros((H,W,4)); full[:H-1]=crown
    arr=_over(arr,full)
    B=BARK_D
    if dry:
        for (x,y,dx) in ((2,7,-1),(17,6,1),(10,1,0)):                         # twigs poking out
            for k in range(2): arr[max(0,y-k),min(W-1,max(0,x+dx*k))]=list(B[2])+[255]
    elif i!=1:                                                                 # small flowers on two of the bushes
        F=(ROSE,CREAM,ROSE)[i]
        for _ in range(4):
            x,y=rnd.randrange(3,17),rnd.randrange(4,11)
            if crown[y,x,3]: arr[y,x]=list(F[5])+[255]; arr[y+1,x]=list(F[3])+[255]
    return _to_canvas(arr)

if __name__=='__main__':                                                       # quick look sheet
    S=4; items=[]
    for st in ('dry','fresh'):
        items+=[tree_oak(st,i) for i in range(3)]+[tree_pine(st,i) for i in range(2)]+[bush(st,i) for i in range(3)]
    wd=sum(c.w for c in items[:8])*S+8*6; sheet=Image.new('RGBA',(wd,(64*S+8)*2),(196,178,122,255))
    x=0
    for k,c in enumerate(items):
        if k==8: x=0
        row=k//8; im=c.im.resize((c.w*S,c.h*S),Image.NEAREST)
        sheet.alpha_composite(im,(x,row*(64*S+8)+64*S-c.h*S)); x+=c.w*S+6
    sheet.save('out/pv_flora.png'); print('out/pv_flora.png')
