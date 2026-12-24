# The village street lamp (street_lamp_dry / street_lamp_fresh): a wrought-iron post on a small stone plinth,
# a shepherd's-crook arm with a scroll, and a four-pane lantern hanging from it.
#   dry   - the lantern is out: dark cracked glass, a missing pane, rust, a cobweb, it hangs a little crooked
#   fresh - warm light behind the panes with a soft halo, a brass trim
# Light from the top-left. Pivot is the bottom centre (the foot of the post). Used by vlprops.
import random
from kit import *
from vprops import GLASS, WARM
from vwell import SHADE

W,H=32,60
PX=15                    # post: columns PX, PX+1
IRON=ramp(240,0.20,0.46,step=8)
RUST=ramp(18,0.55,0.58,step=8)
BASE=ramp(30,0.14,0.62,step=9)

def street_lamp(state):
    fresh=state=='fresh'
    M=IRON if fresh else wither(IRON,0.5)
    S=BASE if fresh else wither(BASE,0.3)
    c=C(W,H); sh=C(W,H)
    for x in range(PX-8,PX+12):                                          # contact shadow, pushed south-east
        for y in range(H-4,H):
            t=abs(x+0.5-PX-2)/10; a=int(140*(1-t*t)*(1-(y-H+4)/4))
            if a>0: sh.px(x,y,SHADE+(a,))
    # stone plinth
    c.rect(PX-4,H-6,PX+6,H-1,S[2]); c.hl(PX-4,PX+6,H-6,S[4]); c.vl(PX-4,H-6,H-1,S[3]); c.vl(PX+5,H-5,H-1,S[1])
    c.hl(PX-4,PX+6,H-2,S[1]); c.px(PX-1,H-4,S[1]); c.px(PX+3,H-3,S[3])
    # iron foot flaring onto the plinth, the post, a collar
    c.rect(PX-2,H-9,PX+4,H-6,M[2]); c.hl(PX-2,PX+4,H-9,M[3]); c.px(PX-2,H-7,M[3])
    c.rect(PX-1,H-11,PX+3,H-9,M[2])
    c.rect(PX,12,PX+3,H-11,M[2]); c.vl(PX,12,H-11,M[4]); c.vl(PX+2,12,H-11,M[1])
    c.rect(PX-1,32,PX+3,34,M[3]); c.hl(PX-1,PX+3,33,M[1])
    # finial on top
    c.rect(PX,8,PX+2,12,M[2]); c.px(PX,8,M[4]); c.px(PX,7,M[3]); c.px(PX+1,6,M[3]); c.px(PX,9,M[4])
    # crook arm: out to the right, rolling down into a scroll; a little scroll under it as a brace
    for x in range(PX+2,PX+12): c.px(x,12,M[3]); c.px(x,13,M[1])
    c.px(PX+12,13,M[3]); c.px(PX+13,14,M[2]); c.px(PX+13,15,M[2]); c.px(PX+12,16,M[1]); c.px(PX+11,15,M[2])
    for (x,y) in ((PX+2,15),(PX+3,16),(PX+4,16),(PX+5,15),(PX+5,14),(PX+4,14)): c.px(x,y,M[2])
    c.px(PX+2,14,M[3])
    # lantern hanging from the arm on a short hook
    lx=PX+9 if fresh else PX+10                                         # the dead lantern hangs a pixel off
    c.vl(lx+3,14,18,M[1])
    lan=C(W,H); top=18
    for k,(a,b) in enumerate(((2,5),(1,6),(0,7))):                      # pyramid cap, lit on the left
        lan.hl(lx+a,lx+b,top+k,M[2]); lan.px(lx+a,top+k,M[4]); lan.px(lx+b-1,top+k,M[1])
    lan.px(lx+3,top-1,M[3])
    lan.hl(lx-1,lx+8,top+3,M[2])                                        # cap rim
    gl,gt,gr,gb=lx,top+4,lx+7,top+11
    if fresh:
        lan.rect(gl,gt,gr,gb,WARM)
        lan.rect(gl+1,gt+1,gr-1,gb-1,(255,240,200)); lan.px(gl+1,gt+2,(255,250,232)); lan.px(gl+2,gt+3,(255,250,232))
    else:
        lan.rect(gl,gt,gr,gb,GLASS[1]); lan.vl(gl+1,gt+1,gt+4,GLASS[3])
        lan.rect(gl+4,gt+3,gr,gb,(30,24,36))                            # a lost pane: dark inside
        lan.px(gl+4,gt+3,GLASS[3]); lan.px(gl+6,gt+3,GLASS[3]); lan.px(gl+4,gt+5,GLASS[3])   # shard edges
    for x in (lx,lx+3,lx+6): lan.vl(x,gt,gb,M[3] if x==lx else M[2])   # frame bars
    lan.hl(lx-1,lx+8,gb,M[2]); lan.hl(lx+2,lx+5,gb+1,M[1])             # base and drip
    if fresh:
        lan.hl(lx-1,lx+8,top+3,BRASS[3]); lan.hl(lx,lx+7,gb,BRASS[2])
    lan.outline(M,M[1]); c.paste(lan)
    c.outline(M,M[1])
    if not fresh:
        rnd=random.Random(8)
        for _ in range(7):                                               # rust streaks on the post
            x=PX+rnd.randrange(0,2); y=rnd.randrange(16,H-12)
            c.px(x,y,RUST[2]); c.px(x,y+1,RUST[1])
        for (x,y) in ((PX+3,13),(PX+4,14),(PX+5,13),(PX+4,12)):             # cobweb in the crook
            c.px(x,y,(214,210,220,150))
        for k in range(3): c.px(PX-2+k,H-7-k,STRAW[3]); c.px(PX+5,H-7,STRAW[2])   # dry weeds at the foot
    sh.paste(c)
    if fresh:                                                            # soft halo round the lantern
        cx,cy=lx+3,top+7
        for y in range(cy-11,cy+12):
            for x in range(cx-11,cx+12):
                d=((x-cx)**2+(y-cy)**2)**0.5
                if 5<d<11 and sh.get(x,y)[3]==0:
                    sh.px(x,y,WARM+(int(80*(1-(d-5)/6)**1.5),))
    return sh
