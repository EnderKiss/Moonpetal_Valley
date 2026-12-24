# The village well, the focal point of the Square (well_dry / well_fresh): a round rubble-stone shaft, a thick
# capstone rim, two braced posts with a windlass and crank, a clay-tile gable roof with its gable end facing us
# (like the village houses). It sits into the ground with a soft contact shadow and earth heaped at its foot.
# 3/4 view, light from the top-left. The stone is a darker warm grey than the road dirt so the well stands out.
# Used by vlprops (all valley props are exported there); pivot is the bottom centre.
import math, random, zlib
import numpy as np
from kit import *
from vprops import ROOFR
from terrain import GRASS, DIRT

RUBBLE=ramp(32,0.14,0.60,step=9)        # warm grey stone, darker than the dirt road
VOID=((44,32,46),(26,20,30))
SHADE=(40,26,44)

def w(R, state, amt=1.0): return wither(R,amt) if state=='dry' else R
def _h(*k): return zlib.crc32(repr(k).encode())

def _cells(W, H, cw, ch, seed):
    """Jittered-grid Voronoi over a (W x H) surface: nearest seed id, distance to the joint, seed points."""
    rnd=random.Random(seed); pts=[]
    for gy in range(-1,H//ch+2):
        for gx in range(-1,W//cw+2):
            pts.append((gx*cw+rnd.uniform(0.2,0.8)*cw+(gy%2)*cw*0.5, gy*ch+rnd.uniform(0.25,0.75)*ch))
    P=np.array(pts); yy,xx=np.mgrid[0:H,0:W]+0.5
    d=np.hypot((xx[...,None]-P[:,0])*0.8,(yy[...,None]-P[:,1])*1.4)
    o=np.argsort(d,axis=2)
    d1=np.take_along_axis(d,o[...,:1],2)[...,0]; d2=np.take_along_axis(d,o[...,1:2],2)[...,0]
    return o[...,0], d2-d1, P

def well(state):
    Wd,Hd=58,78
    c=C(Wd,Hd); S=w(RUBBLE,state,0.2); R=w(ROOFR,state,0.3); Wo=w(DWOOD,state,0.45)
    cx=29.0
    RXo,RYo,RYc=23.0,10.0,46.0          # rim: outer half width, half height, centre row
    RXi,RYi=15.5,6.2                    # the opening
    FACE=4                              # the capstones' side face seen at the front
    base=66                             # foot of the shaft at its sides; the front bulges 6 px lower
    def front(x):
        t=(x+0.5-cx)/RXo; return math.sqrt(max(0.0,1-t*t))

    # ---- contact shadow on the ground: an oval round the foot, pushed a little south-east (light from the top-left)
    for y in range(base-4,Hd):
        for x in range(Wd):
            r=math.hypot((x+0.5-cx-3)/28,(y+0.5-base-4)/7.5)
            if r<1: c.px(x,y,SHADE+(int(165*min(1,(1-r)*1.8)),))

    # ---- posts (behind the rim) with braces, the tie beam and the windlass
    for px_ in (6,48):
        c.rect(px_,22,px_+4,46,Wo[2]); c.vl(px_,22,46,Wo[3]); c.vl(px_+3,22,46,Wo[1])
    for k in range(4):                                                  # short braces up to the tie beam
        c.rect(10+k,26+k,12+k,27+k,Wo[1]); c.rect(46-k,26+k,48-k,27+k,Wo[0])
    c.rect(11,30,48,34,Wo[2]); c.hl(11,48,30,Wo[4]); c.hl(11,48,33,Wo[0])       # windlass log
    for x in range(22,36,2): c.vl(x,30,34,CARD[2] if x%4 else CARD[1])          # rope wound on it
    c.rect(52,31,54,33,METAL[1]); c.vl(54,31,39,METAL[1]); c.rect(54,38,58,40,Wo[3])   # crank
    c.hl(54,58,38,Wo[4])

    # ---- the shaft: rubble stones laid round it, each lit top-left, the whole shaft lit from the left
    arc=int(math.pi*RXo)+2; hgt=40
    sid,edge,P=_cells(arc,hgt,9,5,_h('well'))
    for x in range(int(cx-RXo),int(cx+RXo)+1):
        f=front(x); top=int(RYc+RYo*f)+FACE; bot=int(base+6*f)
        t=max(-1,min(1,(x+0.5-cx)/RXo)); s=int((math.asin(t)+math.pi/2)*RXo)
        light=1.0-0.17*t-0.05*(t>0.6)
        for y in range(top,bot+1):
            v=min(hgt-1,max(0,y-int(round(6*f))-30))
            i=sid[v,min(arc-1,s)]; e=edge[v,min(arc-1,s)]
            tone=2+(_h(int(i))%3==0)-(_h(int(i),1)%7==0)
            col=S[tone]
            if e<1.1: col=S[0] if v>hgt-12 or t>0.5 else S[1]
            elif e<2.4 and (s<P[i][0] or v<P[i][1]): col=S[tone+1]       # lit top-left of each stone
            if y==bot: col=S[0]
            c.px(x,y,tuple(max(0,min(255,int(k*light))) for k in col))

    # ---- rim: capstones, their side face, lit edge north-west, shade at the inner front lip
    for y in range(int(RYc-RYo),int(RYc+RYo)+FACE+1):
        for x in range(int(cx-RXo),int(cx+RXo)+1):
            dx,dy=(x+0.5-cx)/RXo,(y+0.5-RYc)/RYo
            u=(math.atan2(dy,dx)/(2*math.pi)+0.5)*18; k=int(u)
            if math.hypot(dx,dy)<=1:
                if math.hypot((x+0.5-cx)/RXi,(y+0.5-RYc)/RYi)<1: continue
                tone=2+(k%3==0)
                col=S[tone+1] if dy<0.1 or dx<-0.55 else S[tone]
                if u-k<0.16: col=S[1]
                if math.hypot(dx,dy)>0.86 and dx+dy*1.3<-0.35: col=S[4]
                if math.hypot((x+0.5-cx)/(RXi+1.4),(y+0.5-RYc)/(RYi+1.4))<1 and dy>0: col=S[1]
                c.px(x,y,col)
            elif dy>0 and math.hypot(dx,(y+0.5-RYc-FACE)/RYo)<=1:
                yb=RYc+RYo*front(x)+FACE
                col=S[2] if y<yb-1 else S[1]
                if (u-k)<0.12: col=S[1]
                c.px(x,y,col)

    # ---- the opening: the far inner wall (rubble in the light), then the dark or the water
    for y in range(int(RYc-RYi),int(RYc+RYi)+1):
        for x in range(int(cx-RXi),int(cx+RXi)+1):
            if math.hypot((x+0.5-cx)/RXi,(y+0.5-RYc)/RYi)>=1: continue
            d=y-(RYc-RYi)
            if state=='dry':
                if d<4:
                    col=S[2] if d<1.5 else S[1]
                    if (x+int(d)*3)%7==0 or int(d)==2: col=S[0]
                else: col=VOID[0] if d<6 else VOID[1]
            else:
                col=S[2] if d<1.5 else S[1] if d<3 else WATER[2] if d<5 else WATER[3]
            c.px(x,y,col)

    # ---- roof: gable end facing us, two slopes running back, ridge cap, barge boards
    roof=C(Wd,Hd)
    rx_,ry_,eave,dep=cx,13,25,11                              # front ridge point, eave row, depth back
    def slope_pt(t,side): return (rx_+side*t*27, ry_+t*(eave-ry_))
    for side,col0 in ((-1,R[3]),(1,R[2])):
        poly=[slope_pt(0,side),slope_pt(1,side),(slope_pt(1,side)[0],slope_pt(1,side)[1]-dep),(rx_,ry_-dep)]
        roof.poly([(int(round(a)),int(round(b))) for a,b in poly],col0)
    for y in range(Hd):                                       # tile courses run back along the slope
        for x in range(Wd):
            p=roof.get(x,y)
            if not p[3]: continue
            side=-1 if x<rx_ else 1
            t=abs(x+0.5-rx_)/27
            yfront=ry_+t*(eave-ry_)                           # the slope's front edge at this column
            back=yfront-y                                     # how far back along the slope
            light=R[4] if side<0 else R[3]
            dark=R[2] if side<0 else R[1]
            col=light if int(t*27)%4==0 else p[:3]
            if int(back)%4==3: col=dark                       # the lower edge of each tile row
            roof.px(x,y,col)
    for k in range(-1,dep+1): roof.px(int(rx_),ry_-k,R[5]); roof.px(int(rx_)-1,ry_-k,R[4]); roof.px(int(rx_)+1,ry_-k,R[3])   # ridge cap
    # gable triangle under the front edge: planks in the roof's shadow
    for y in range(ry_+2,eave+1):
        hw=(y-ry_)*27/(eave-ry_)-3
        for x in range(int(rx_-hw),int(rx_+hw)+1):
            col=Wo[2] if (x-int(rx_))%4 else Wo[1]
            if y<ry_+5: col=Wo[1]
            roof.px(x,y,col)
    for t10 in range(0,101):                                  # barge boards along the front edge
        t=t10/100
        for side in (-1,1):
            x,y=slope_pt(t,side)
            roof.px(int(round(x)),int(round(y)),Wo[4] if side<0 else Wo[3])
            roof.px(int(round(x)),int(round(y))+1,Wo[2] if side<0 else Wo[1])
    roof.rect(int(rx_)-1,ry_-1,int(rx_)+2,ry_+2,Wo[4])        # the ridge's end post
    roof.hl(2,Wd-2,eave+2,SHADE+(70,))
    if state=='dry':                                          # missing tiles show the battens
        for (x0,y0) in ((14,15),(40,10),(43,12)):
            roof.rect(x0,y0,x0+3,y0+2,Wo[0]); roof.hl(x0,x0+3,y0+1,Wo[2])
    roof.outline(R,R[1]); c.paste(roof)

    # ---- rope, wear, plants at the foot
    if state=='dry':
        c.vl(29,34,42,CARD[1]); c.px(30,42,CARD[2]); c.px(28,43,CARD[1])           # snapped rope
        for k in range(8): c.px(38+k//3,58+k,S[0])                                 # crack
        vine=[(10,70),(10,68),(11,66),(11,64),(12,62),(12,60),(13,58),(14,57)]     # a dead creeper up the shaft
        for i,(x,y) in enumerate(vine):
            c.px(x,y,DWOOD[1])
            if i%2: c.px(x+1,y,STRAW[1]); c.px(x+1,y-1,STRAW[2])
        for x in (8,15,41,47,50):                                                  # dry weeds at the foot
            y=int(base+6*front(x))-1; c.px(x,y,STRAW[3]); c.px(x,y-1,STRAW[4]); c.px(x+1,y-2,STRAW[2])
    else:
        c.vl(29,34,48,CARD[2])
        c.hl(20,24,45,WATER[5]); c.px(25,45,WATER[4])                               # glint
        vine=[(10,70),(10,68),(11,66),(11,64),(12,62),(12,60),(13,58),(14,57)]
        for i,(x,y) in enumerate(vine):
            c.px(x,y,GREEN[1])
            if i%2: c.px(x+1,y,LEAF[3]); c.px(x+1,y-1,LEAF[4])
        for x in (8,12,15,41,45,50):                                               # moss at the foot
            y=int(base+6*front(x))-1; c.px(x,y,GRASS[3]); c.px(x,y-1,GRASS[4]); c.px(x+1,y,GRASS[2])
    c.outline(S,S[1])

    # ---- the foot sits into the ground: earth heaped against it, a few fallen stones and pebbles round it
    D=wither(DIRT,0.6) if state=='dry' else DIRT
    rnd=random.Random(_h('foot',state))
    for x in range(int(cx-RXo),int(cx+RXo)+1):               # a low, even band of earth against the stones
        bot=int(base+6*front(x)); hgt=2 if abs(x-cx)<RXo-3 else 1
        for k in range(hgt): c.px(x,bot-k,D[2] if k==0 else D[3])
    for (x,y) in ((3,70),(50,73)):                           # two stones fallen from the rim
        c.rect(x,y,x+4,y+3,S[3]); c.hl(x,x+4,y,S[4]); c.hl(x,x+4,y+2,S[1]); c.vl(x+3,y,y+3,S[1])
        c.hl(x+1,x+5,y+3,SHADE+(110,))
    return c
