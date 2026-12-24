# Valley props and buildings (pixel art, moderate detail, warm palette).
import random, math
from kit import *
from terrain import GRASS, DIRT
from PIL import Image
STONE = ramp(220,0.10,0.70,step=6)
SLATE = ramp(230,0.28,0.55,step=8)
ROOFR = ramp(8,0.50,0.66,step=8)
ROOFG = ramp(150,0.32,0.50,step=8)
PLANK = ramp(30,0.40,0.74,step=8)
GLASS = ramp(190,0.25,0.80,step=8)
WARM = (255,214,140)

def drop_shadow(c,x0,x1,y,h=3):
    for k in range(h):
        for x in range(x0+k,x1-k):
            if c.get(x,y+k)[3]==0: c.px(x,y+k,(28,22,34,90-k*25))

def tree_oak(seed=0):
    rnd=random.Random(seed); c=C(48,64); L=LEAF
    # trunk
    c.rect(20,40,28,58,DWOOD[2]); c.vl(20,40,58,DWOOD[3]); c.vl(27,40,58,DWOOD[1])
    c.px(19,57,DWOOD[2]); c.px(28,57,DWOOD[2]); c.hl(18,30,58,DWOOD[1])
    can=C(48,64)
    for (cx,cy,r) in ((24,22,17),(12,30,11),(36,30,11),(18,14,10),(31,14,10),(24,36,12)):
        can.ellipse(cx-r,cy-r,cx+r,cy+r,L[2])
    for (cx,cy,r) in ((22,18,12),(12,27,7),(34,26,8),(19,12,6),(30,11,6)):
        can.ellipse(cx-r,cy-r,cx+r,cy+r-2,L[3])
    for (cx,cy,r) in ((19,13,6),(30,10,4),(11,24,4),(33,21,4)):
        can.ellipse(cx-r,cy-r,cx+r,cy+r-2,L[4])
    for _ in range(18):
        x,y=rnd.randrange(6,42),rnd.randrange(4,44)
        if can.get(x,y)[3]: can.px(x,y,L[5] if y<24 else L[1])
    can.outline(L,L[1]); c.paste(can)
    drop_shadow(c,14,34,59,4)
    return c

def tree_pine(seed=0):
    c=C(32,56); L=LEAF
    c.rect(14,44,18,52,DWOOD[2]); c.vl(17,44,52,DWOOD[1])
    p=C(32,56)
    for i,(y0,y1,w) in enumerate(((2,20,8),(12,32,12),(22,44,15))):
        p.poly([(16,y0),(16-w,y1),(16+w,y1)],L[2])
        p.poly([(16,y0+2),(16-w+4,y1-3),(16,y1-3)],L[3])
        p.hl(16-w+2,16+w-1,y1-1,L[1])
    p.outline(L,L[1]); c.paste(p)
    drop_shadow(c,9,23,53,3)
    return c

def bush(seed=0):
    rnd=random.Random(seed); c=C(20,16); L=LEAF
    c.ellipse(1,3,19,16,L[2]); c.ellipse(3,2,15,12,L[3]); c.ellipse(5,2,11,8,L[4])
    for _ in range(5):
        x,y=rnd.randrange(3,17),rnd.randrange(3,13)
        if c.get(x,y)[3]: c.px(x,y,L[5] if y<8 else L[1])
    c.outline(L,L[1]); return c

def rock():
    c=C(16,12); S=STONE
    c.ellipse(1,2,15,12,S[2]); c.ellipse(2,1,12,9,S[3]); c.ellipse(4,2,9,6,S[4])
    c.outline(S,S[1]); return c

def fence_h():
    c=C(16,16); W=PLANK
    for x in (1,13):
        c.rect(x,3,x+3,15,W[2]); c.vl(x,3,15,W[3])
    c.rect(0,6,16,8,W[3]); c.hl(0,16,6,W[4]); c.rect(0,10,16,12,W[3]); c.hl(0,16,10,W[4])
    c.outline(W,W[1]); return c

def fence_post():
    c=C(16,16); W=PLANK
    c.rect(6,2,10,15,W[2]); c.vl(6,2,15,W[3]); c.hl(6,10,2,W[4]); c.outline(W,W[1]); return c

def fence_h_broken():
    c=fence_h(); 
    for y in range(5,9):
        for x in range(5,12): c.px(x,y,(0,0,0,0))
    c.px(5,7,PLANK[1]); c.px(11,6,PLANK[1]); return c

def flowerbed(glow=False, w=32):
    c=C(w,16); S=STONE; D=DIRT
    c.rect(0,2,w,16,S[2]); c.hl(0,w,2,S[4]); c.rect(2,4,w-2,14,DWOOD[2]); c.rect(2,4,w-2,6,DWOOD[1])
    rnd=random.Random(3)
    for x in range(4,w-3,5):
        if glow:
            c.vl(x,7,12,LEAF[3]); c.px(x-1,8,LEAF[4]); 
            for dx,dy in ((0,-1),(1,0),(-1,0),(0,1)): c.px(x+dx,6+dy,LAV[4])
            c.px(x,6,MOON[5] if 'MOON' in globals() else (240,218,250))
        else:
            h=rnd.randrange(3,6); c.vl(x,12-h,12,CARD[2]); c.px(x+1,12-h,CARD[3]); c.px(x-1,12-h+1,CARD[1])
    c.outline(S,S[1]); return c

def sign_post(w=34):
    c=C(w,32); W=PLANK
    c.rect(w//2-2,14,w//2+2,31,W[2]); c.vl(w//2-2,14,31,W[3])
    c.rect(1,2,w-1,17,W[3]); c.hl(1,w-1,2,W[4]); c.hl(1,w-1,16,W[1]); c.rect(3,5,w-3,14,W[4])
    for x in range(5,w-5,3): c.px(x,9,DWOOD[2])
    c.outline(W,W[1]); drop_shadow(c,w//2-5,w//2+5,31,1); return c

def poster_wall():
    c=C(48,34); S=STONE
    c.rect(0,6,48,34,S[2])
    for y in range(6,34,5):
        off=(y//5)%2*6
        for x in range(-6+off,48,12):
            c.rect(max(0,x+1),y+1,min(48,x+11),y+4,S[3]); c.hl(max(0,x+1),min(48,x+11),y+1,S[4])
    c.rect(0,4,48,7,S[1]); c.hl(0,48,4,S[3])
    # faded poster, slightly crooked
    p=C(48,34); p.poly([(14,9),(33,8),(34,30),(15,31)],CREAM[3]); p.hl(17,31,12,ROSE[2]); p.hl(17,30,14,ROSE[2])
    p.ellipse(20,17,28,25,LAV[3]); p.px(24,21,CREAM[5]); p.hl(18,30,27,CARD[2]); p.outline(CREAM,CARD[2])
    c.paste(p); c.outline(S,S[1]); return c

def bus_stop():
    c=C(24,44); M=METAL
    c.rect(11,8,13,42,M[2]); c.vl(11,8,42,M[3])
    c.ellipse(4,0,20,16,ROSE[3]); c.ellipse(6,2,18,14,CREAM[4]); c.rect(9,6,15,10,ROSE[3])
    c.rect(8,40,16,43,M[1]); c.outline(M,M[1]); return c

def lamp_post(lit=True):
    c=C(12,44); M=NIGHT if False else ramp(240,0.25,0.35)
    c.rect(5,10,7,42,M[2]); c.vl(5,10,42,M[3]); c.rect(3,41,9,44,M[1])
    c.rect(2,2,10,11,M[2]); c.rect(3,4,9,10,WARM if lit else GLASS[2]); c.hl(1,11,2,M[3]); c.px(6,1,M[3])
    c.outline(M,M[1]); return c

def bench_double(dusty=True):
    c=C(36,26); W=PLANK
    for x in (3,30):
        c.rect(x,14,x+3,25,W[1])
    c.rect(1,4,35,9,W[3]); c.hl(1,35,4,W[4]); c.vl(17,4,9,W[2])           # backrest (two seats)
    c.rect(1,12,35,17,W[3]); c.hl(1,35,12,W[4]); c.hl(1,35,16,W[1]); c.vl(17,12,17,W[2])
    if dusty:
        rnd=random.Random(2)
        for _ in range(26):
            x,y=rnd.randrange(2,34),rnd.choice([5,6,7,13,14,15]); c.px(x,y,(196,186,168))
        for x in (6,7,8,22,23): c.px(x,13,(170,166,150))
    c.outline(W,W[1]); drop_shadow(c,2,34,25,2); return c

def weeds(seed=0):
    rnd=random.Random(seed); c=C(16,16); L=GREEN
    for _ in range(6):
        x=rnd.randrange(2,14); h=rnd.randrange(5,11)
        for k in range(h):
            xx=x+(1 if k>h//2 and rnd.random()<0.5 else 0)
            c.px(xx,15-k,L[2] if k<3 else L[3])
        c.px(x,15-h,L[4])
    c.outline(L,L[1]); return c

def seed_bag():
    c=C(12,12); P=CARD
    c.rect(2,4,10,12,P[3]); c.rect(3,2,9,5,P[2]); c.hl(3,9,4,ROSE[2]); c.px(6,8,LEAF[3]); c.px(5,7,LEAF[4])
    c.hl(2,10,11,P[1]); c.outline(P,P[1]); return c

def letter():
    c=C(10,8); c.rect(0,0,10,8,CREAM[4]); c.hl(0,10,7,CARD[2]); c.px(4,3,ROSE[3]); c.px(5,3,ROSE[3])
    for i in range(5): c.px(i,i//1 if i<4 else 3,CARD[2]); c.px(9-i,i if i<4 else 3,CARD[2])
    c.outline(CREAM,CARD[2]); return c

def flour_sack():
    c=C(14,14); P=CREAM
    c.ellipse(1,3,13,14,P[3]); c.rect(4,1,10,5,P[2]); c.hl(4,10,4,CARD[2]); c.ellipse(4,7,10,12,P[4])
    c.px(6,9,CARD[2]); c.px(7,9,CARD[2]); c.outline(P,CARD[1]); return c

# A ginger tabby sitting and facing the viewer, cream chest and muzzle, green eyes, tail curled round its paws.
# Legend: . clear, o outline, 1-5 fur ramp (dark .. light), s stripe, w/c cream light/shade,
#         e eye, h eye shine, n nose, p inner ear.
CAT=[
"..o.......o.....",
".o5o.....o3o....",
".o4po...op2o....",
".o44ooooo322o...",
".o4s45s4s332o...",
"o444444443322o..",
"o44eh444eh322o..",
"o44wwwnww3322o..",
".o4cwwwwc322o...",
"..oo4wwww32oo...",
"..o4s4ww3s2o....",
".o44s4ww3s32o...",
".o4s44ww33s2o...",
".o444wwww3322ooo",
".o44wwowwo32334o",
"..oooooooooooooo",
]

def cat(sitting=True):
    c=C(16,16); F=ramp(28,0.62,0.86,step=8); W=ramp(40,0.14,0.80,step=6)
    pal={'o':F[0],'1':F[1],'2':F[2],'3':F[3],'4':F[4],'5':F[5],'s':F[1],'w':W[5],'c':W[3],
         'e':(70,96,52),'h':(236,232,170),'n':ROSE[3],'p':ROSE[4]}
    for y,row in enumerate(CAT):
        for x,ch in enumerate(row):
            if ch!='.': c.px(x,y,pal[ch])
    return c

def ladder():
    """A weathered wooden ladder leaning against the side of Cu Ti's woodshed (side quest: the cat).
    Two rails lit on the west, rungs every 5 px, the feet sunk in the grass."""
    c=C(12,38); W=wither(PLANK,0.45)
    for x0 in (1,8):
        c.vl(x0,1,38,W[4] if x0==1 else W[3]); c.vl(x0+1,1,38,W[2] if x0==1 else W[1])
        c.px(x0,0,W[3])
    for y in range(4,36,5):
        c.hl(3,8,y,W[3]); c.hl(3,8,y+1,W[1])
    c.px(5,19,W[1]); c.hl(3,6,29,W[2])                                      # a cracked rung, a knot
    c.outline(W,W[1])
    for x in (0,2,7,9): c.px(x+1,37,W[0])
    return c

def icon_ladder():
    """Inventory icon: the ladder standing upright, a little shorter than the tile."""
    c=C(16,16); W=wither(PLANK,0.3)
    for x0 in (2,10):
        c.vl(x0,0,16,W[1]); c.vl(x0+1,0,16,W[4]); c.vl(x0+2,0,16,W[2]); c.vl(x0+3,0,16,W[1])
    for y in range(2,15,4):
        c.hl(6,10,y,W[4]); c.hl(6,10,y+1,W[2]); c.hl(6,10,y+2,W[0])
    return c

def _fish(c, x, y, body, grilled=False):
    """A small fish lying east-west at (x,y): head on the left, forked tail on the right, 9x4 px."""
    F=body
    c.ellipse(x,y,x+7,y+4,F[3]); c.hl(x+1,x+6,y,F[4])                       # body, lit back
    c.px(x+7,y+1,F[2]); c.px(x+8,y,F[2]); c.px(x+8,y+3,F[2]); c.px(x+7,y+2,F[2])  # tail
    c.px(x+1,y+1,INK)                                                        # eye
    if grilled:
        for gx in (x+3,x+5): c.px(gx,y+1,F[1]); c.px(gx-1,y+2,F[1])          # grill marks
    else:
        c.px(x+4,y+2,F[2])                                                   # dried, a little wrinkled

DRYFISH=ramp(36,0.35,0.62,step=6)
GRILLFISH=ramp(26,0.62,0.66,step=8)

def fish_plate():
    """The plate of grilled fish set down at the foot of the ladder (side quest: the cat)."""
    c=C(14,8); P=CREAM
    c.ellipse(0,2,14,8,P[3]); c.ellipse(2,3,12,7,P[4]); c.hl(3,11,7,P[2])
    _fish(c,2,2,GRILLFISH,True)
    c.outline(P,CARD[2])
    c.px(5,0,(255,255,255,120)); c.px(8,1,(255,255,255,90))                 # a wisp of steam
    return c

def icon_dried_fish():
    """Two dried fish tied by the tails with a bit of string."""
    c=C(16,16); F=DRYFISH
    for y in (2,9):
        c.ellipse(1,y,11,y+5,F[3]); c.hl(2,10,y,F[4]); c.hl(3,9,y+4,F[2])    # body, lit back, shaded belly
        c.poly([(10,y+2),(14,y),(14,y+4)],F[3]); c.px(14,y,F[2]); c.px(14,y+4,F[2])   # tail
        c.px(3,y+1,INK); c.px(5,y+2,F[1]); c.px(7,y+2,F[1])                   # eye, ribs
    c.outline(F,F[1])
    c.vl(13,4,12,CARD[3]); c.px(14,7,CARD[3]); c.px(15,8,CARD[3])             # the string joining the tails
    return c

def icon_grilled_fish():
    c=C(16,16); P=CREAM
    c.ellipse(1,8,15,15,P[3]); c.ellipse(3,9,13,14,P[4]); c.hl(4,12,14,P[2])
    _fish(c,3,8,GRILLFISH,True)
    c.outline(P,CARD[2])
    for (x,y) in ((6,3),(7,2),(9,4),(10,3),(8,6)): c.px(x,y,(255,255,255,140))   # steam
    return c

def spirit(frame):
    """Bông: a tiny five-petal glowing flower, 4-frame bob/shimmer."""
    c=C(14,16); M=MOON
    oy=[0,1,1,0][frame]
    cx,cy=7,6+oy
    for k in range(5):
        a=-math.pi/2+k*2*math.pi/5
        px,py=cx+math.cos(a)*3.2,cy+math.sin(a)*3.2
        c.ellipse(int(px)-2,int(py)-2,int(px)+2,int(py)+2,LAV[4])
    c.ellipse(cx-2,cy-2,cx+2,cy+2,M[5]); c.px(cx,cy,(255,250,214))
    if frame%2==0: c.px(cx-5,cy-4,M[5]); c.px(cx+5,cy+3,M[4])
    else: c.px(cx+5,cy-4,M[5]); c.px(cx-5,cy+3,M[4])
    c.outline(LAV,LAV[2])
    c.px(cx,13,(120,110,150,90)); c.hl(cx-1,cx+2,14,(40,30,60,60))
    return c

MOON = ramp(266,0.22,0.86,step=8)

def soil_patch():
    c=C(32,24); D=DWOOD
    c.ellipse(0,2,32,24,D[2]); c.ellipse(2,3,30,21,D[3])
    for y in (8,13,18): c.hl(5,27,y,D[2])
    c.outline(D,D[1]); return c

def moonpetal(glow=True, big=False):
    w,h=(24,30) if big else (16,22)
    c=C(w,h); L=LEAF; cx=w//2
    c.vl(cx,h//2,h-1,L[2]); c.px(cx-1,h-5,L[3]); c.px(cx-2,h-6,L[3]); c.px(cx+1,h-8,L[3]); c.px(cx+2,h-9,L[3])
    r=4 if not big else 6; cy=h//2-2
    for k in range(5):
        a=-math.pi/2+k*2*math.pi/5
        px,py=cx+math.cos(a)*r*0.8,cy+math.sin(a)*r*0.8
        c.ellipse(int(px)-r//2-1,int(py)-r//2-1,int(px)+r//2+1,int(py)+r//2+1,LAV[4] if glow else CARD[2])
    c.ellipse(cx-2,cy-2,cx+2,cy+2,MOON[5] if glow else CARD[3])
    c.outline(LAV if glow else CARD,(LAV if glow else CARD)[2]); return c

if __name__=='__main__':
    items=[tree_oak(),tree_pine(),bush(),rock(),fence_h(),fence_post(),fence_h_broken(),flowerbed(),flowerbed(True),sign_post(),poster_wall(),bus_stop(),lamp_post(),bench_double(),bench_double(False),weeds(),seed_bag(),letter(),flour_sack(),cat(),soil_patch(),moonpetal(),moonpetal(big=True)]+[spirit(i) for i in range(4)]
    S=4; W=sum(i.w*S+8 for i in items); H=max(i.h for i in items)*S
    sheet=Image.new('RGBA',(W,H),(110,150,90,255)); x=0
    for i in items: sheet.alpha_composite(i.im.resize((i.w*S,i.h*S),Image.NEAREST),(x,H-i.h*S)); x+=i.w*S+8
    sheet.save('out/pv_props.png')
