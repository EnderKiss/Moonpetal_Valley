# Moonlit forest (Quest 3 + ending): forest floor, cliffs, boulder, mirrors, moonstone, ruins, murals, the Moonlight Tree.
import random, math
from kit import *
from terrain import T
from vprops import STONE, MOON, drop_shadow, LEAF
from PIL import Image

FGRASS = ramp(130,0.40,0.42,step=9)
MOSS   = ramp(110,0.45,0.50)
DLEAF  = ramp(150,0.45,0.42)
ROCK   = ramp(225,0.14,0.55,step=6)
MIST   = ramp(250,0.12,0.90,step=6)
GLOW   = ramp(266,0.30,0.95,step=8)
BARK   = ramp(20,0.30,0.40)
SILVER = ramp(220,0.10,0.88,step=4)

def forest_grass(v):
    c=C(T,T); rnd=random.Random(v*17+3)
    c.rect(0,0,T,T,FGRASS[3])
    for _ in range({0:2,1:3,2:4,3:3}[v]):
        x,y=rnd.randrange(1,T-2),rnd.randrange(2,T-1)
        c.px(x,y,FGRASS[2]); c.px(x+1,y,FGRASS[2]); c.px(x,y-1,FGRASS[4]); c.px(x+2,y-1,FGRASS[4])
    for _ in range(5):
        x,y=rnd.randrange(T),rnd.randrange(T); c.px(x,y,FGRASS[2] if rnd.random()<0.6 else FGRASS[4])
    if v==3:
        x,y=rnd.randrange(3,12),rnd.randrange(4,12); c.px(x,y,GLOW[4]); c.px(x+4,y+2,GLOW[3])
    return c

def cliff(top=False):
    """Rock ridge tile (solid). top=True is the mossy upper edge."""
    c=C(T,T); R=ROCK; rnd=random.Random(5 if top else 6)
    c.rect(0,0,T,T,R[2])
    for y in range(2,T,5):
        off=(y//5)%2*4
        for x in range(off-8,T,8): c.rect(max(0,x+1),y,min(T,x+7),y+3,R[3]); c.hl(max(0,x+1),min(T,x+7),y,R[4])
    if top:
        c.rect(0,0,T,4,MOSS[3]); c.hl(0,T,4,MOSS[1]);
        for x in range(0,T,3): c.px(x+rnd.randrange(2),5,MOSS[2])
    return c

def boulder():
    c=C(18,18); R=ROCK
    c.ellipse(0,2,18,18,R[2]); c.ellipse(2,2,15,14,R[3]); c.ellipse(4,3,10,8,R[4])
    c.px(12,10,R[1]); c.px(6,13,MOSS[3]); c.px(7,13,MOSS[3]); c.px(13,5,MOSS[4])
    c.outline(R,R[1]); return c

def fallen_log():
    c=C(48,18); B=BARK
    c.rect(4,5,44,15,B[3]); c.hl(4,44,5,B[4]); c.hl(4,44,14,B[1])
    for x in range(8,42,7): c.vl(x,7,13,B[2])
    c.ellipse(0,4,10,16,B[2]); c.ellipse(2,6,8,14,CARD[3]); c.ellipse(4,8,6,12,CARD[2])
    c.px(30,4,MOSS[3]); c.px(31,4,MOSS[4]); c.px(18,4,MOSS[3])
    c.outline(B,B[1]); drop_shadow(c,4,44,16,2); return c

def dark_tree(seed=0, pine=False):
    from vprops import tree_oak, tree_pine
    base=(tree_pine if pine else tree_oak)(seed)
    src=base.im.load(); c=C(base.w,base.h)
    for y in range(base.h):
        for x in range(base.w):
            r,g,b,a=src[x,y]
            if a==0: continue
            # shift toward night blue-green
            c.px(x,y,(int(r*0.62),int(g*0.72),int(b*0.85+18),a))
    return c

def mushroom(seed=0):
    rnd=random.Random(seed); c=C(12,10)
    for k in range(2):
        x=1+k*5+rnd.randrange(2); h=3+rnd.randrange(3)
        c.vl(x+2,9-h,9,CREAM[3]); c.ellipse(x,9-h-3,x+5,9-h+1,GLOW[3] if k else ROSE[3]); c.px(x+1,9-h-2,CREAM[5])
    c.outline(CREAM,CARD[1]); return c

def mirror(direction):
    """Stone pedestal with a round silver mirror; a bright glint shows where it sends light (N,E,S,W)."""
    c=C(20,30); R=ROCK; S=SILVER
    c.rect(6,20,14,29,R[2]); c.hl(6,14,20,R[4]); c.rect(4,27,16,30,R[1])
    c.ellipse(2,2,18,20,R[1]); c.ellipse(4,4,16,18,S[3]); c.ellipse(6,6,12,12,S[5])
    gx,gy={'N':(10,3),'E':(17,11),'S':(10,19),'W':(3,11)}[direction]
    c.ellipse(gx-2,gy-2,gx+3,gy+3,GLOW[5]); c.px(gx,gy,(255,255,255))
    c.outline(R,R[1]); return c

def moonstone(lit=False):
    c=C(20,26); R=ROCK; G=GLOW
    c.rect(3,18,17,26,R[2]); c.hl(3,17,18,R[4])
    c.poly([(10,1),(17,10),(10,19),(3,10)],G[4] if lit else R[3]); c.poly([(10,4),(13,10),(10,15)],G[5] if lit else R[4])
    c.outline(R,R[1]); return c

def moon_pool():
    c=C(40,24)
    for r,a in ((20,40),(15,60),(10,90)):
        for y in range(24):
            for x in range(40):
                if ((x-20)/r)**2+((y-12)/(r*0.55))**2<=1: c.px(x,y,(210,214,255,a))
    return c

def mist_wall(w=64):
    c=C(w,40); rnd=random.Random(4)
    for _ in range(26):
        x,y,r=rnd.randrange(4,w-4),rnd.randrange(10,34),rnd.randrange(6,12)
        for yy in range(y-r,y+r):
            for xx in range(x-r,x+r):
                if 0<=xx<w and 0<=yy<40 and (xx-x)**2+(yy-y)**2<=r*r:
                    old=c.get(xx,yy); a=min(200,old[3]+40)
                    c.px(xx,yy,MIST[3]+(a,))
    # thorny vines inside the mist
    for x in range(4,w-4,9):
        for k in range(14): c.px(x+(k%3)-1,36-k*2,DLEAF[1]);
    return c

def ruin_pillar(broken=False):
    c=C(16,40 if not broken else 26); R=ROCK; h=c.h
    c.rect(2,4,14,h-2,R[3]); c.vl(2,4,h-2,R[4]); c.vl(13,4,h-2,R[2]); c.rect(0,h-4,16,h,R[2]); c.rect(1,0,15,5,R[4])
    if broken: c.poly([(1,0),(6,4),(10,1),(15,5),(15,0)],(0,0,0,0))
    for y in range(8,h-6,7): c.px(4,y,MOSS[3]); c.px(5,y+1,MOSS[2])
    c.outline(R,R[1]); return c

def mural(scene):
    """Stone slab with a carved picture. scene: 0 ancestors planting around a sapling, 1 the sapling grows into the tree,
    2 people in a ring around the tree under the moon, 3 a stranger with seeds walking into the valley."""
    c=C(40,40); R=ROCK; I=R[1]; G=GLOW
    c.rect(1,2,39,38,R[3]); c.hl(1,39,2,R[4]); c.rect(1,34,39,40,R[2]); c.rect(4,5,36,32,R[2])
    def person(x,y): c.px(x,y,I); c.vl(x,y+1,y+4,I); c.px(x-1,y+2,I); c.px(x+1,y+2,I)
    if scene==0:
        c.vl(20,18,29,G[4]); c.px(19,19,G[4]); c.px(21,20,G[4])
        for x in (10,15,25,30): person(x,22)
    elif scene==1:
        c.vl(20,10,29,I); c.ellipse(11,7,29,19,G[3]); c.ellipse(14,9,26,16,G[4])
        for x in (8,32): person(x,23)
    elif scene==2:
        c.ellipse(16,6,24,12,SILVER[5]); c.vl(20,14,29,I); c.ellipse(14,12,26,20,G[3])
        for k in range(8):
            a=k/8*math.tau; person(int(20+math.cos(a)*13),int(23+math.sin(a)*4))
    else:
        c.hl(6,34,29,I); person(9,23); c.px(11,24,G[5]); c.px(12,23,G[5])
        for x in (24,28,32): c.poly([(x,28),(x+3,22),(x+6,28)],R[1])
    c.outline(R,R[1]); return c

def ancient_flower(bloom=False):
    w,h=40,44; c=C(w,h); cx=w//2
    c.ellipse(4,h-10,w-4,h,MOSS[2]); c.ellipse(8,h-9,w-8,h-2,MOSS[3])
    stem=GLOW[2] if bloom else CARD[1]
    c.vl(cx,16,h-6,LEAF[2] if bloom else CARD[2]); c.vl(cx+1,16,h-6,LEAF[3] if bloom else CARD[1])
    for (dx,dy) in ((-6,28),(5,24),(-4,34)): c.ellipse(cx+dx-4,dy-2,cx+dx+4,dy+2,LEAF[3] if bloom else CARD[2])
    if bloom:
        for k in range(6):
            a=-math.pi/2+k*math.tau/6; px,py=cx+math.cos(a)*9,14+math.sin(a)*9
            c.ellipse(int(px)-6,int(py)-6,int(px)+6,int(py)+6,GLOW[4])
        c.ellipse(cx-5,9,cx+5,19,MOON[5]); c.ellipse(cx-2,12,cx+2,16,(255,250,220))
    else:
        for k in range(4):
            a=math.pi/2.6+k*0.35; px,py=cx+math.cos(a)*5,16+math.sin(a)*7
            c.ellipse(int(px)-3,int(py)-2,int(px)+3,int(py)+3,CARD[2])
        c.ellipse(cx-3,12,cx+3,18,CARD[1])
    c.outline(MOSS,MOSS[1]); return c

def moon_tree(alive=False):
    w,h=128,144; c=C(w,h); B=BARK if alive else ramp(20,0.08,0.45)
    # roots and trunk
    c.poly([(48,h-6),(56,80),(72,80),(80,h-6)],B[3]); c.vl(58,82,h-8,B[4]); c.vl(70,82,h-8,B[2])
    for dx in (-30,-16,16,30): c.poly([(64,h-14),(64+dx,h-2),(64+dx//2,h-2)],B[2])
    for (x0,y0,x1,y1) in ((60,86,30,52),(68,86,100,48),(64,80,64,40),(62,96,22,78),(66,96,108,76)):
        for t in range(0,21):
            x=int(x0+(x1-x0)*t/20); y=int(y0+(y1-y0)*t/20); c.rect(x-2,y-2,x+3,y+3,B[3])
    if alive:
        for (cx,cy,r) in ((64,40,34),(32,56,24),(96,54,24),(46,26,20),(84,24,20),(20,78,14),(108,76,14)):
            c.ellipse(cx-r,cy-r,cx+r,cy+r,GLOW[2])
        for (cx,cy,r) in ((60,34,24),(30,50,14),(94,46,14),(46,20,12),(82,18,12)):
            c.ellipse(cx-r,cy-r,cx+r,cy+r-3,GLOW[3])
        rnd=random.Random(3)
        for _ in range(70):
            x,y=rnd.randrange(8,120),rnd.randrange(4,90)
            if c.get(x,y)[3] and c.get(x,y)[:3] in (GLOW[2],GLOW[3]): c.px(x,y,GLOW[5] if rnd.random()<0.5 else MOON[5])
        for (x,y) in ((40,70),(56,64),(86,66),(72,58)):   # seed clusters
            c.ellipse(x-3,y-3,x+4,y+4,SILVER[5]); c.px(x,y,(255,255,255))
    else:
        rnd=random.Random(4)
        for _ in range(16):
            x,y=rnd.randrange(20,108),rnd.randrange(30,80)
            if c.get(x,y)[3]: c.ellipse(x-2,y-1,x+3,y+2,CARD[1])
    c.outline(B,B[1]); drop_shadow(c,30,98,h-2,4); return c

def bloom_petals(seed=0):
    rnd=random.Random(seed); c=C(16,12)
    for k in range(3):
        x,y=rnd.randrange(2,12),rnd.randrange(3,9)
        for dx,dy in ((0,-1),(1,0),(-1,0),(0,1)): c.px(x+dx,y+dy,GLOW[4])
        c.px(x,y,MOON[5])
    return c

def icon_petal_kindness():
    c=C(16,16); G=ramp(150,0.45,0.85,step=8)
    c.poly([(8,1),(13,7),(8,15),(3,7)],G[3]); c.poly([(8,3),(10,7),(8,12)],G[4]); c.vl(8,3,13,G[5])
    c.outline(G,G[1]); c.px(14,2,(255,255,255)); c.px(2,12,(255,255,255)); return c

if __name__=='__main__':
    items=[boulder(),fallen_log(),dark_tree(0),dark_tree(1,True),mushroom()]+[mirror(d) for d in 'NESW']+[moonstone(),moonstone(True),moon_pool(),mist_wall(),ruin_pillar(),ruin_pillar(True)]+[mural(i) for i in range(4)]+[ancient_flower(),ancient_flower(True),moon_tree(),moon_tree(True),bloom_petals(),icon_petal_kindness()]
    S=2; W=sum(i.w*S+6 for i in items); H=max(i.h for i in items)*S
    sheet=Image.new('RGBA',(W,H),(40,62,58,255)); x=0
    for i in items: sheet.alpha_composite(i.im.resize((i.w*S,i.h*S),Image.NEAREST),(x,H-i.h*S)); x+=i.w*S+6
    sheet.save('out/pv_forest_props.png')
    t=Image.new('RGBA',(16*6,16))
    for v in range(4): t.alpha_composite(forest_grass(v).im,(v*16,0))
    t.alpha_composite(cliff(True).im,(64,0)); t.alpha_composite(cliff().im,(80,0))
    t.resize((96*5,80),Image.NEAREST).save('out/pv_forest_tiles.png')
