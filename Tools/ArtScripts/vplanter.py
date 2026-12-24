# Raised stone flower planters for the Square and the greenhouse yard (flowerbed_dry / flowerbed_glow).
# 3/4 view: a box of the same rubble stone as the well, capstones round the top, dark soil inside.
#   dry  - cracked soil, dead stalks with drooping seed heads, a few fallen leaves on the rim
#   glow - leafy clumps and moonpetal flowers (five pale lavender petals) with a soft glow round them
# Light from the top-left. Pivot is the bottom centre. Exported by vframe.export_legacy().
import random
from kit import *
from vwell import RUBBLE, SHADE
from vprops import PLANK

W,H=36,28
X0,X1=1,34              # outer box
TOP,FRONT,BASE=11,18,25 # top face from TOP to FRONT, front face from FRONT to BASE
SOIL=ramp(22,0.48,0.40,step=8)
MATERIAL='wood'          # 'wood' stands out on the cobbles; 'stone' matches the well

def _box(c, S, soil):
    sh=C(W,H)
    # contact shadow
    for x in range(X0-1,X1+3):
        for y in range(BASE-1,H):
            t=abs((x+0.5)-(X0+X1)/2-1.5)/((X1-X0)/2+2)
            a=int(150*(1-t*t)*(1-(y-BASE+1)/4))
            if a>0: sh.px(x,y,SHADE+(a,))
    # front face: two courses of stones, lit on the left, darker to the right
    c.rect(X0,FRONT,X1+1,BASE,S[2])
    rnd=random.Random(7)
    for row,(y0,y1) in enumerate(((FRONT,FRONT+3),(FRONT+4,BASE-1))):
        x=X0-(3 if row else 0)
        while x<=X1:
            w=rnd.randrange(5,9); a,b=max(X0,x),min(X1,x+w-1)
            tone=2+(rnd.random()<0.3)-(rnd.random()<0.15)
            for xx in range(a,b+1):
                k=tone-(1 if xx>X1-7 else 0)
                c.vl(xx,y0,y1+1,S[k])
            c.hl(a,b+1,y0,S[min(5,tone+1)])                     # lit top edge of each stone
            if b<X1: c.vl(b+1,y0,y1+1,S[0])                     # joint
            x+=w+1
        c.hl(X0,X1+1,y1+1 if row==0 else BASE-1,S[0] if row else S[1])
    c.vl(X0,FRONT,BASE,S[4]); c.vl(X1,FRONT,BASE,S[1])
    # top: capstone rim round the soil
    c.rect(X0,TOP,X1+1,FRONT,S[3])
    c.hl(X0,X1+1,TOP,S[4]); c.vl(X0,TOP,FRONT,S[4])
    c.hl(X0,X1+1,FRONT-1,S[2])
    for x in (9,18,27): c.vl(x,TOP,TOP+2,S[1]); c.vl(x,FRONT-2,FRONT,S[1])   # cap joints
    # soil, sunk a pixel below the rim (its top edge in the rim's shadow)
    c.rect(X0+3,TOP+2,X1-2,FRONT-2,soil[2])
    c.hl(X0+3,X1-2,TOP+2,soil[0]); c.vl(X0+3,TOP+2,FRONT-2,soil[1])
    for x in range(X0+5,X1-3,3):
        c.px(x+(x%2),TOP+4,soil[3])                             # clods
    c.outline(S,S[1]); sh.paste(c); c.im=sh.im; c.p=sh.p

def _box_wood(c, Wd, soil, M):
    """Timber planter: two wide boards on the front, corner posts with iron bands, a plank rim round the soil."""
    sh=C(W,H)
    for x in range(X0-1,X1+3):
        for y in range(BASE-1,H):
            t=abs((x+0.5)-(X0+X1)/2-1.5)/((X1-X0)/2+2)
            a=int(150*(1-t*t)*(1-(y-BASE+1)/4))
            if a>0: sh.px(x,y,SHADE+(a,))
    rnd=random.Random(5)
    for b,(y0,y1) in enumerate(((FRONT,FRONT+3),(FRONT+4,BASE-1))):    # front boards
        c.rect(X0,y0,X1+1,y1+1,Wd[2+(b==0)])
        c.hl(X0,X1+1,y0,Wd[4 if b==0 else 3]); c.hl(X0,X1+1,y1,Wd[1])
        for _ in range(3):                                                 # grain
            x=rnd.randrange(X0+4,X1-8); y=rnd.randrange(y0+1,y1)
            c.hl(x,x+rnd.randrange(3,7),y,Wd[1+(b==0)])
    c.px(X0+12,FRONT+5,Wd[0]); c.px(X1-9,FRONT+1,Wd[1])                  # knots
    for x0 in (X0,X1-2):                                                   # corner posts with an iron band
        c.rect(x0,TOP-1,x0+3,BASE,Wd[1 if x0>X0 else 3])
        c.vl(x0,TOP-1,BASE,Wd[4] if x0==X0 else Wd[2])
        c.hl(x0,x0+3,TOP-1,Wd[4])
        c.rect(x0,FRONT+1,x0+3,FRONT+3,M[2]); c.hl(x0,x0+3,FRONT+1,M[4])
    # rim: planks round the top
    c.rect(X0+3,TOP,X1-2,FRONT,Wd[3])
    c.hl(X0+3,X1-2,TOP,Wd[4]); c.hl(X0+3,X1-2,FRONT-1,Wd[2])
    c.rect(X0+5,TOP+2,X1-4,FRONT-2,soil[2])
    c.hl(X0+5,X1-4,TOP+2,soil[0]); c.vl(X0+5,TOP+2,FRONT-2,soil[1])
    for x in range(X0+7,X1-5,3): c.px(x+(x%2),TOP+4,soil[3])
    c.outline(Wd,Wd[0]); sh.paste(c); c.im=sh.im; c.p=sh.p

def _stalk(c, x, y, h, lean, col, top=None):
    for k in range(h):
        c.px(x+(lean if k>h*0.6 else 0),y-k,top if (top and k>h*0.6) else col)

def _bush(c, x, y, r, R):
    """A rounded leafy clump centred at (x, y): lit top-left, dark underside, a few leaf notches."""
    for dy in range(-r,r//2+1):
        for dx in range(-r-1,r+2):
            if (dx/(r+1.2))**2+(dy/(r+0.4))**2>1: continue
            k=2
            if dx+dy<-r*0.6: k=3
            if dy>=r//2 or dx+dy>r*0.9: k=1
            if (dx*3+dy*5)%7==0 and k==2: k=3
            c.px(x+dx,y+dy,R[k])
    c.px(x-r,y-1,R[3]); c.px(x+r,y+r//2,R[0]); c.px(x-1,y-r,R[4])

def _moonpetal(c, x, y, big):
    P=((0,-1),(-1,0),(1,0),(-1,1),(1,1)) if not big else ((0,-1),(0,-2),(-1,-1),(1,-1),(-2,0),(-1,0),(1,0),(2,0),(-1,1),(1,1),(-1,2),(1,2))
    for dx,dy in P: c.px(x+dx,y+dy,LAV[4])
    for dx,dy in ((0,-1),(-1,0),(-1,-1),(0,-2)):                    # lit upper-left petals
        if (dx,dy) in P: c.px(x+dx,y+dy,LAV[5])
    for dx,dy in ((1,1),(1,2),(2,0)):
        if (dx,dy) in P: c.px(x+dx,y+dy,LAV[3])
    c.px(x,y,BRASS[5])

def flowerbed(state='dry'):
    c=C(W,H); glow=state=='glow'
    soil=SOIL if glow else wither(SOIL,0.7)
    if MATERIAL=='stone': _box(c,RUBBLE if glow else wither(RUBBLE,0.2),soil)
    else: _box_wood(c,PLANK if glow else wither(ramp(26,0.36,0.58,step=8),0.35),soil,METAL if glow else wither(METAL,0.4))
    rnd=random.Random(11)
    if not glow:
        DS=wither(STRAW,0.4); DT=wither(TERRA,0.6)
        for x in range(X0+6,X1-4,6):                            # cracks in the dry soil
            c.px(x,TOP+3,soil[0]); c.px(x+1,TOP+4,soil[0])
        for x in (5,12,20,27):                                  # low tufts of dead grass
            for k,dx in enumerate((-1,0,1,2)):
                c.px(x+dx,FRONT-3-(k%2),DS[3]); c.px(x+dx+(dx>0),FRONT-4-(k%2)-(k==1),DS[4])
        for i,x in enumerate((7,11,15,19,23,28)):               # dead stalks, a few snapped
            base=FRONT-3; h=rnd.randrange(9,14) if i!=2 else 5; lean=rnd.choice((-1,1))
            _stalk(c,x,base,h,lean,DS[3],DS[4])
            c.px(x+1,base-3,DS[4]); c.px(x-1,base-6,DS[3]); c.px(x+1,base-1,DS[2])                    # curled leaves
            if i!=2:
                hx,hy=x+lean*2,base-h+1                                        # drooping seed head
                c.px(hx,hy,DT[1]); c.px(hx,hy+1,DT[0]); c.px(hx+lean,hy+1,DT[0]); c.px(hx-lean,hy,DT[2])
        for (x,y) in ((4,TOP+1),(30,FRONT-1),(9,BASE)):          # fallen leaves on the rim and below
            c.px(x,y,DT[2]); c.px(x+1,y,DT[3])
    else:
        for x,r in ((6,3),(14,2),(21,3),(29,3)):        # leafy clumps hiding the soil
            _bush(c,x,FRONT-4,r,GREEN)
        heads=[(6,4,True),(11,7,False),(16,3,True),(21,6,False),(25,2,True),(30,5,False)]
        for x,y,big in heads:
            for k in range(y+1,FRONT-5): c.px(x,k,GREEN[1])
            c.px(x+1,(y+FRONT-5)//2,GREEN[3]); c.px(x-1,(y+FRONT-5)//2+1,GREEN[2])
        for x,y,big in heads: _moonpetal(c,x,y,big)
        for x,y,big in heads:                                   # soft glow, drawn last
            for dx in range(-4,5):
                for dy in range(-4,5):
                    d=abs(dx)+abs(dy)
                    if 3<=d<=4 and c.get(x+dx,y+dy)[3]==0: c.px(x+dx,y+dy,LAV[5]+(80 if d==3 else 35,))
    return c
