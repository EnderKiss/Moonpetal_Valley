# Paints height tiers for a valley frame: fieldstone retaining walls under every south-facing edge,
# a soft grass overhang on top, an uneven foot with tufts and fallen stones, a cast shadow on the ground below,
# side edges between tiers, stone steps with cheek walls, and dirt ramps.
# Walls are drawn per pixel column, so where the tier edge jogs by a tile the wall turns with a diagonal
# corner instead of a hard step. Light comes from the top-left: west ends and step noses are lit,
# east ends and risers are dark. Walls stay at mid contrast so characters remain the sharpest thing on screen.
# Used by vframe.Frame.preview_tiers - it paints straight onto the frame image at 1x.
import random, zlib, math
import numpy as np
from PIL import Image
from pal import ramp, wither, STRAW

STONE=wither(ramp(30,0.26,0.66,step=9),0.25)   # warm, slightly dusty fieldstone
EARTH=wither(ramp(24,0.40,0.50,step=8),0.25)    # earth bank (f.cliff='earth'): layered soil
ROOT=wither(ramp(30,0.24,0.58,step=6),0.15)     # dry roots, a little paler than the soil
VINE=ramp(74,0.40,0.56,step=8)                  # withered vines: dull olive green
SHADOW=np.array((40,26,44),float)
T=16
COURSE=(6,5,5)                                  # course heights, repeating every 16 px

def _h(*k): return zlib.crc32(repr(k).encode())

def _courses(W, seed):
    """Stone ids per pixel column for the three courses of a 16 px band (random widths 6-12)."""
    rnd=random.Random(seed); ids=[]
    for _ in COURSE:
        row=np.zeros(W,int); x=-rnd.randrange(0,9); sid=0
        while x<W:
            w=rnd.randrange(6,13)
            row[max(0,x):max(0,min(W,x+w))]=sid; x+=w; sid+=1
        ids.append(row)
    return ids

def _components(F):
    """8-connected groups of wall-face tiles; each as {column: (top row, bottom row)}."""
    left={t for t,k in F.items() if k=='face'}; comps=[]
    while left:
        stack=[left.pop()]; cells=set(stack)
        while stack:
            x,y=stack.pop()
            for n in ((x+dx,y+dy) for dx in (-1,0,1) for dy in (-1,0,1)):
                if n in left: left.remove(n); cells.add(n); stack.append(n)
        cols={}
        for x,y in cells:
            t,b=cols.get(x,(y,y)); cols[x]=(min(t,y),max(b,y))
        comps.append(cols)
    return comps

def paint(f, pv):
    W,H=f.W*T,f.H*T
    a=np.array(pv).astype(float)
    orig=a.copy()                                   # ground before any wall is painted (for sampling)
    rnd=random.Random(_h(f.id))
    F=f.faces()
    S=np.array(getattr(f,'stone',STONE),float); G=np.array(getattr(f,'tuft',STRAW),float)   # a frame may bring its own rock and grass colours
    earth=getattr(f,'cliff','stone')=='earth'      # earth banks with roots and vines instead of fieldstone
    SE=np.array(EARTH,float) if earth else S        # colour of the wall faces and side edges
    if earth:
        from vground import fbm
        nS=fbm(W,H,((22,0.55),(7,0.45)),_h(f.id,'strata')%100000)
        Rt=np.array(ROOT,float); Vn=np.array(VINE,float); DL=np.array(wither(ramp(42,0.36,0.52,step=8),0.2),float)
        def earth_px(X,Y,top):
            v=Y-top+(nS[Y,X]-0.5)*9                     # soil layers, wavy and uneven
            band=int(v//6); tone=2+((band*7)%5==1)
            col=SE[tone]*(0.97+0.06*nS[Y,X])
            if v%6<1 and (X//5+band)%3: col=SE[min(4,tone+1)]*0.94   # a broken lighter line at some layer lips
            hh=_h(X,Y)%29
            if hh==0: col=SE[min(4,tone+1)]
            elif hh==1: col=SE[max(0,tone-1)]
            if _h(X//2,Y//2,'peb')%97==0: col=S[3] if (X+Y)%2 else S[2]   # a small pebble in the soil
            return col
    blk=getattr(f,'block',None)                     # walk-blocking mask (H x W), filled as the walls are painted
    def block(x0,y0,x1,y1):
        if blk is not None: blk[max(0,y0):max(0,y1),max(0,x0):max(0,x1)]=True

    def put(x,y,col,alpha=1.0):
        if 0<=x<W and 0<=y<H: a[y,x,:3]=a[y,x,:3]*(1-alpha)+np.asarray(col,float)*alpha; a[y,x,3]=255
    def ground_at(x,y): return orig[min(H-1,max(0,y)),min(W-1,max(0,x)),:3].copy()

    # ---- fieldstone walls, per pixel column with diagonal corners where the edge jogs
    bands={}
    for comp,cols in enumerate(_components(F)):
        def edge(X, which, R=13):
            """Top (0) or bottom (1) of the wall at pixel column X; where the edge jogs a tile it eases
            over about 2*R px with a smoothstep, so the turn starts and ends softly."""
            c=X//T; fx=X%T
            val=lambda k: cols[k][which]*T+(0 if which==0 else T)
            own=val(c); v=own
            for nb,d in ((c-1,fx+0.5),(c+1,T-fx-0.5)):
                if nb in cols and d<R:
                    t=d/R; w=0.5*(1-t*t*(3-2*t)); v+=(val(nb)-own)*w
            return int(round(v))
        xs=range(min(cols)*T,(max(cols)+1)*T)
        for X in xs:
            c=X//T; top,bot=edge(X,0),edge(X,1)
            base=cols[min(cols)][0]*T                       # courses follow the top edge, so they bend with the wall
            slope=edge(min(X+1,(max(cols)+1)*T-1),0)-edge(max(X-1,min(cols)*T),0)
            turn=1.1 if slope>0 else 0.86 if slope<0 else 1.0   # turning toward the light (south-west) or away
            first=X==min(cols)*T; last=X==(max(cols)+1)*T-1
            free_l=first and (c-1<0 or f.level[cols[c][0]][c-1]==f.level[cols[c][0]][c])
            free_r=last and (c+1>=f.W or f.level[cols[c][0]][c+1]==f.level[cols[c][0]][c])
            block(X,top+2,X+1,bot-1)                        # the stones: feet stop at the lip above and the foot below
            for Y in range(top,bot):
                v=Y-top+(base%T)
                band=(comp,v//T); py=v%T
                if band not in bands: bands[band]=_courses(W,_h(f.id,*band))
                ids=bands[band]
                ci=0 if py<6 else 1 if py<11 else 2; b0=(0,6,11)[ci]; b1=b0+COURSE[ci]
                sid=ids[ci][X]
                tone=2+(_h(band,ci,sid)%3==0)
                if _h(band,ci,sid,7)%9==0: tone=1
                fst=X==0 or ids[ci][X-1]!=sid; lst=X==W-1 or ids[ci][X+1]!=sid
                snd=not fst and (X<2 or ids[ci][X-2]!=sid)
                if py==b1-1 or fst: col=S[1]
                elif py==b0 and (snd or lst): col=S[1]
                elif py==b1-2 and (snd or lst): col=S[tone-1]*0.9
                elif py==b0: col=S[tone+1]
                elif snd: col=S[tone]*1.04
                elif lst or py==b1-2: col=S[tone-1]
                else: col=S[tone]
                if earth: col=earth_px(X,Y,top)
                d_top,d_bot=Y-top,bot-1-Y
                if d_top<4: col=col*(0.74+0.065*d_top)                   # shade under the overhang
                if d_bot<6: col=col*(1-0.035*(6-d_bot))                   # darker toward the ground
                col=col*turn
                a[Y,X,:3]=col; a[Y,X,3]=255
            if first: [put(X,Y,SE[4],0.8) for Y in range(top,bot)]
            if X==min(cols)*T+1: [put(X,Y,SE[3],0.4) for Y in range(top,bot)]
            if last: [put(X,Y,SE[0],0.9) for Y in range(top,bot)]
            if X==(max(cols)+1)*T-2: [put(X,Y,SE[0],0.35) for Y in range(top,bot)]
            # grass overhang along the top
            g=ground_at(X,top-4); d=int(1+math.sin(X*0.31)*0.8+math.sin(X*0.13+c)*0.7)
            if (free_l and X-min(cols)*T<3) or (free_r and (max(cols)+1)*T-1-X<3):
                d+=3-min(X-min(cols)*T,(max(cols)+1)*T-1-X)            # rounded free ends
            for k in range(d+1): put(X,top+k,g)
            put(X,top-1,np.minimum(255,g*1.12))
            put(X,top+d,g*0.72); put(X,top+d+1,SHADOW,0.45); put(X,top+d+2,SHADOW,0.18)
            if rnd.random()<0.16:
                n=rnd.randrange(1,4)
                for k in range(n): put(X,top+d+1+k,G[2] if k<n-1 else G[1])
            # uneven foot, tufts and the cast shadow
            gb=ground_at(X,bot+6)
            up=max(0,int(1.2+math.sin(X*0.45)*1.0+math.sin(X*0.17+c)*0.8))
            for k in range(up): put(X,bot-1-k,gb)
            put(X,bot-1-up,gb*0.8)
            for k,al in enumerate((0.5,0.38,0.24,0.12)):
                if k<2 or (X+k)%2==0: put(X,bot+k,SHADOW,al)
            if rnd.random()<0.22:
                t=bot-1-up; put(X,t,G[3]); put(X,t-1,G[4]); put(X-1,t,G[2])
        if earth:
            # roots poking out under the grass and hanging down the bank, withered vines trailing from the lip
            rr=random.Random(_h(f.id,comp,'roots'))
            X=min(cols)*T+rr.randrange(2,8)
            while X<(max(cols)+1)*T-3:
                top,bot=edge(X,0),edge(X,1); hgt=bot-top
                kind=rr.random()
                if kind<0.34 and hgt>8:                       # a root: thick under the grass, thinning, wandering
                    x=X; L=rr.randrange(4,max(5,hgt-4)); drift=rr.choice((-1,1))
                    for k in range(L):
                        y=top+3+k
                        if y>=bot-2: break
                        thick=k<2
                        put(x,y,Rt[3] if thick else Rt[2] if k<L-2 else Rt[1])
                        put(x+1,y,Rt[1] if thick else SHADOW,1.0 if thick else 0.25)
                        if thick: put(x-1,y,Rt[4],0.7)
                        if rr.random()<0.35: x+=drift if rr.random()<0.7 else -drift
                        if k>2 and rr.random()<0.15:          # a side rootlet
                            for j in range(1,rr.randrange(2,4)): put(x-drift*j,y+j,Rt[1],0.8)
                elif kind<0.78:                               # a vine hanging from the lip
                    x=X; L=rr.randrange(4,max(5,hgt))
                    for k in range(L):
                        y=top+2+k
                        if y>=bot: break
                        put(x,y,Vn[1])
                        if k%3==0:
                            sd=1 if (k//3)%2 else -1
                            leaf=rr.random()
                            if leaf<0.8:
                                R=Vn if leaf<0.55 else DL               # most leaves olive, some gone brown
                                put(x+sd,y,R[3]); put(x+sd,y-1,R[4]); put(x+sd*2,y,R[2]); put(x+sd*2,y-1,R[3]); put(x+sd,y+1,R[1])
                        if rr.random()<0.15: x+=rr.choice((-1,1))
                else:                                         # a knot of exposed roots just under the grass
                    for k in range(rr.randrange(3,6)):
                        put(X+k,top+4+(k%2),Rt[3]); put(X+k,top+5+(k%2),Rt[1])
                    put(X,top+3,Rt[4])
                X+=rr.randrange(4,10)
        # wear: now and then a crack or a missing stone; at the foot a fallen stone
        for c,(t,b) in ([] if earth else cols.items()):
            h=_h(f.id,c,t,'wear')%6; X0=c*T
            mid=(t*T+(b+1)*T)//2
            if h==0:
                x,y=X0+3+_h(c,t)%8,mid-5
                for k in range(6): put(x+(k//2),y+k,S[0],0.85)
            elif h==1 and (b-t)>=1:
                x,y=X0+4+_h(c,t,1)%6,mid-2
                for yy in range(4):
                    for xx in range(5): put(x+xx,y+yy,S[0]*0.8)
                for xx in range(5): put(x+xx,y+4,S[3])
            if _h(f.id,c,b,'rock')%4==0:
                rx,ry=X0+3+_h(c,b,2)%9,(b+1)*T+1
                for yy,(x0,x1) in enumerate(((1,4),(0,5),(0,5),(1,4))):
                    for xx in range(x0,x1+1):
                        col=S[4] if yy==0 or xx==x0 else S[1] if yy==3 or xx==x1 else S[3]
                        put(rx+xx,ry-3+yy,col)
                for xx in range(1,6): put(rx+xx,ry+1,SHADOW,0.4)

    # ---- side edges between tiers (only where the higher side is open ground)
    for ty in range(f.H):
        for tx in range(f.W-1):
            l,r=f.level[ty][tx],f.level[ty][tx+1]
            if l==r or (l>r and (tx,ty) in F) or (l<r and (tx+1,ty) in F): continue
            if (l>r and (tx+1,ty) in F) or (l<r and (tx,ty) in F): continue   # the diagonal corner covers it
            Y0=ty*T
            block(tx*T+T-2,ty*T,tx*T+T+2,ty*T+T)             # a side edge: a thin wall between the tiers
            if l>r:                                         # east-facing: thin dark stone side + shadow
                X=tx*T+T
                for py in range(T):
                    put(X,Y0+py,SE[1]); put(X+1,Y0+py,SE[0],0.8)
                    put(X+2,Y0+py,SHADOW,0.35); put(X+3,Y0+py,SHADOW,0.15)
                    put(X-1,Y0+py,np.minimum(255,a[Y0+py,X-3,:3]*1.1))
            else:                                           # west-facing: thin lit stone side
                X=tx*T+T-1
                for py in range(T):
                    put(X,Y0+py,SE[3]); put(X-1,Y0+py,SE[4],0.8); put(X-2,Y0+py,SE[1],0.5)
                    put(X+1,Y0+py,np.minimum(255,a[Y0+py,X+3,:3]*1.1))

    # ---- steps: one flight per group of stair tiles. Earth steps edged with fieldstones, like the walls:
    # the road's packed dirt runs on over each tread, a row of rounded stones (lit on top, shaded front) holds
    # each step. Rough stone cheeks both sides (west lit, east dark), the west cheek shades the steps,
    # grass creeping in at the ends, dirt spilled over the bottom step.
    groups=[]; left={t for t,k in F.items() if k=='stair'}
    while left:
        st=[left.pop()]; g={st[0]}
        while st:
            x,y=st.pop()
            for n in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
                if n in left: left.remove(n); g.add(n); st.append(n)
        groups.append(g)
    for g in groups:
        X0=min(x for x,_ in g)*T; X1=(max(x for x,_ in g)+1)*T
        Y0=min(y for _,y in g)*T; Y1=(max(y for _,y in g)+1)*T
        srnd=random.Random(_h(f.id,'stairs',X0,Y0))
        n=max(2,round((Y1-Y0)/7)); pitch=(Y1-Y0)/n
        CH=5                                                            # cheek wall width
        dirt=np.mean([ground_at(x,Y0-3) for x in range(X0+CH,X1-CH)],axis=0)
        mid=(X0+X1)/2; half=(X1-X0)/2-CH
        for i in range(n):
            y0=Y0+round(i*pitch); y1=Y0+round((i+1)*pitch)
            for Y in range(y0,y1-3):                                    # tread: the road's own packed earth runs on down
                for X in range(X0+CH,X1-CH):
                    nz=1+((_h(X,Y,'t')%9)-4)*0.012                         # the road's dirt, a little grainy
                    if _h(X,Y,'p')%37==0: nz=1.12
                    put(X,Y,dirt*nz*(0.80 if Y==y0 and i>0 else 0.9 if Y==y0+1 and i>0 else 1.0))
            x=X0+CH-srnd.randrange(0,4)                                 # edging: a row of fieldstones at the front
            while x<X1-CH:
                w=srnd.randrange(4,8); a0,a1=max(X0+CH,x),min(X1-CH,x+w)
                tone=2+(srnd.random()<0.4)-(srnd.random()<0.15)
                up=srnd.random()<0.3                                    # some stones sit a pixel proud
                lost=srnd.random()<0.06                                 # the odd stone is gone
                for X in range(a0,a1):
                    corner=X==a0 or X==a1-1
                    for k,Y in enumerate(range(y1-3-up,y1)):
                        if lost: col=dirt*0.75 if Y<y1-1 else S[1]
                        else:
                            top=k==0
                            col=S[min(4,tone+1)] if top else S[tone] if Y<y1-1 else S[1]
                            if top and X<=a0+1: col=S[4]
                            if X==a1-1 and not top: col=S[max(0,tone-1)]
                            if top and corner: col=dirt*0.85                # rounded top corners
                            if X==a0 and Y==y1-1: col=S[0]
                        put(X,Y,col)
                if srnd.random()<0.12:                                  # a weed between two stones
                    put(a0,y1-3,G[3]); put(a0,y1-4,G[4])
                x+=w+(srnd.random()<0.25)                               # small gaps show earth
            for k,al in enumerate((0.40,0.20)):                         # the west cheek shades the steps
                for Y in range(y0,y1): put(X0+CH+k,Y,SHADOW,al)
            for e,dirn in ((X0+CH,1),(X1-CH-1,-1)):                     # grass creeping in at both ends
                for k in range(srnd.randrange(1,4)):
                    yy=y0+srnd.randrange(0,max(1,y1-y0-3)); xx=e+dirn*k
                    put(xx,yy,G[3] if k%2 else G[2]); put(xx,yy-1,G[4] if srnd.random()<0.5 else G[3])
        block(X0,Y0-3,X0+CH,Y1); block(X1-CH,Y0-3,X1,Y1)               # people walk between the cheeks
        for side in (0,1):                                              # cheek walls: rough stones stacked up each side
            Y=Y0-3
            while Y<Y1:
                h=srnd.randrange(4,7); w=CH+srnd.randrange(-1,2)
                for yy in range(Y,min(Y1,Y+h)):
                    for k in range(w):
                        X=X0+k if side==0 else X1-1-k
                        lit=(k==0) if side==0 else False
                        col=S[2] if side==0 else S[1]
                        if yy==Y: col=S[3] if side==0 else S[2]         # top of each stone catches the light
                        elif yy==Y+h-1: col=S[1] if side==0 else S[0]
                        elif lit: col=S[4]
                        elif side==1 and k==0: col=S[0]
                        put(X,yy,col)
                Y+=h
        for Y in range(Y0-3,Y1+1): put(X1,Y,SHADOW,0.35); put(X1+1,Y,SHADOW,0.15)
        for X in range(X0+CH,X1-CH):                                    # the top edge and the dirt over it
            put(X,Y0,S[1],0.6)
            if srnd.random()<0.35: put(X,Y0,dirt)
        for X in range(X0,X1):                                          # dirt spilled at the foot, then shadow
            if srnd.random()<0.5: put(X,Y1-1,dirt*0.92)
            put(X,Y1,SHADOW,0.30); put(X,Y1+1,SHADOW,0.12)

    # ---- ramp cuts: where the road goes down through the cliff, the stone bank is cut back on both sides.
    # The cliff top drops along a curve to the road edge, the bank above the cut is grassy earth sloping
    # down, and loose boulders sit along the cut so the cliff ends in rocks, not in a clean slice.
    rgroups=[]; rleft={t for t,k in F.items() if k=='ramp'}
    while rleft:
        st=[rleft.pop()]; cells=set(st)
        while st:
            x,y=st.pop()
            for n in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
                if n in rleft: rleft.remove(n); cells.add(n); st.append(n)
        rgroups.append(cells)
    def boulder(cx, by, rx, ry):
        """A rounded fieldstone sitting on y=by, lit from the top-left, own-colour dark rim at the bottom-right."""
        for Y in range(by-2*ry, by+1):
            for X in range(cx-rx-1, cx+rx+2):
                dx=(X-cx)/(rx+0.5); dy=(Y-(by-ry))/(ry+0.5)
                r=dx*dx+dy*dy
                if r>1: continue
                l=-(dx+dy)*0.7+(1-r)*0.6
                col=S[4] if l>0.75 else S[3] if l>0.3 else S[2] if l>-0.2 else S[1]
                if r>0.72 and (dx+dy)>0.2: col=S[0]
                put(X,Y,col)
        for X in range(cx-rx+1, cx+rx+3): put(X,by+1,SHADOW,0.35)
    D=2*T
    for cells in rgroups:
        c0=min(x for x,y in cells); c1=max(x for x,y in cells)
        r0=min(y for x,y in cells); r1=max(y for x,y in cells)
        top,bot=r0*T,(r1+1)*T; CH_=bot-top
        brnd=random.Random(_h(f.id,'cut',c0,r0))
        for side in (-1,1):
            edge=c0*T if side<0 else (c1+1)*T-1                 # first road pixel next to the cut
            cuts=[]
            for d in range(1,D+1):
                X=edge-d if side<0 else edge+d
                if not (0<=X<W) or F.get((X//T,r0))!='face': continue
                t=min(1,d/D); hv=int(round(CH_*(1-(1-t)**2)))     # convex: the bank rounds off into the road
                cut=bot-hv; cuts.append((d,X,cut))
                shade=0.96 if side<0 else 1.0                  # a soft shade only: a dark box showed the tile grid
                for Y in range(top-3,cut):
                    g=ground_at(X,Y)*(shade-0.05*(Y-top)/CH_)
                    if _h(X,Y,'bank')%6==0: g=g*0.9
                    put(X,Y,g)
                if hv>0:
                    put(X,cut-1,ground_at(X,cut-6)*0.74)           # a dark grass lip over the stones
            # boulders along the cut: bigger where the cliff is still tall, small ones spilling onto the road
            d=3
            while d<D-4:
                X=edge-d if side<0 else edge+d
                cut=next((c for dd,xx,c in cuts if dd==d),None)
                if cut is None: break
                hv=bot-cut
                rx=max(2,min(5,2+hv//5))+brnd.randrange(0,2); ry=max(2,min(5,1+hv//4))
                boulder(X,bot-1-brnd.randrange(0,2),rx,ry)
                if hv>6 and brnd.random()<0.7: boulder(X+brnd.randrange(-2,3),cut+ry+1,rx-1,ry-1)   # one stacked on it
                d+=rx*2-1
            for k in range(2):                                  # pebbles rolled out onto the road edge
                X=edge+(3+k*5)*(-side)
                put(X,bot-1,S[3]); put(X+1,bot-1,S[2]); put(X+1,bot,SHADOW,0.3)

    # ---- dirt ramps: the road keeps going, darker as it slopes down, with earth sides
    for (tx,ty),kind in F.items():
        if kind!='ramp': continue
        X0,Y0=tx*T,ty*T
        t0=ty                                               # the ramp may span several rows: shade it as one slope
        while F.get((tx,t0-1))=='ramp': t0-=1
        t1=ty
        while F.get((tx,t1+1))=='ramp': t1+=1
        tot=(t1-t0+1)*T; off=(ty-t0)*T
        lend=F.get((tx-1,ty))!='ramp'; rend=F.get((tx+1,ty))!='ramp'
        for py in range(T):                                 # the ground just dips a little toward the foot
            k=1.0                                           # no tint: a tinted box showed the tile grid; the cut shows the slope
            for px in range(T): a[Y0+py,X0+px,:3]=np.minimum(255,a[Y0+py,X0+px,:3]*k)
        for py in range(T):                                 # sloping earth shoulders where the wall ends
            w=0                                             # the wing walls now give the sides
            for k in range(w):
                if lend: put(X0+k,Y0+py,S[3] if k==0 else S[2])
                if rend: put(X0+T-1-k,Y0+py,S[0] if k==0 else S[1])
        rr=random.Random(tx*31+ty*7)
        for _ in range(1):                                  # a washed-out runnel down the slope
            x=X0+rr.randrange(4,T-4); y=Y0+rr.randrange(0,T-6)
            for k in range(rr.randrange(3,6)):
                a[y+k,x,:3]*=0.86
                a[y+k,x-1,:3]=np.minimum(255,a[y+k,x-1,:3]*1.06)
        if (tx,ty+1) not in F:
            for px in range(T): put(X0+px,Y0+T,SHADOW,0.12)

    pv.paste(Image.fromarray(np.clip(a,0,255).astype(np.uint8),'RGBA'))
