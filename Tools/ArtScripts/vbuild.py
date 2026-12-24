# Buildings in 3/4 top-down view: roof slab on top, front wall with door and windows below.
import random
from kit import *
from vprops import STONE, SLATE, ROOFR, ROOFG, PLANK, GLASS, WARM, drop_shadow, MOON
from PIL import Image

def roof(c, x0, x1, y0, y1, R, rnd):
    """Shingled roof slab seen from above-front, with eaves overhang and ridge."""
    c.rect(x0,y0,x1,y1,R[3])
    for y in range(y0+3,y1-1,4):
        c.hl(x0,x1,y,R[1]); c.hl(x0,x1,y+1,R[2])
        off=(y//4)%2*4
        for x in range(x0+off,x1,8): c.vl(x,y+1,y+4,R[2])
    c.hl(x0,x1,y0,R[5]); c.hl(x0,x1,y0+1,R[4])           # ridge cap
    c.rect(x0,y1-2,x1,y1,R[1]); c.hl(x0,x1,y1-2,R[2])      # eave edge
    for _ in range((x1-x0)//6):
        x,y=rnd.randrange(x0+2,x1-2),rnd.randrange(y0+3,y1-3)
        c.px(x,y,R[4])

def wall(c, x0, x1, y0, y1, kind):
    if kind=='plank':
        W=PLANK; c.rect(x0,y0,x1,y1,W[3])
        for y in range(y0+3,y1,4): c.hl(x0,x1,y,W[2])
        c.hl(x0,x1,y0,W[1]); c.vl(x0,y0,y1,W[4]); c.vl(x1-1,y0,y1,W[2])
    elif kind=='stone':
        S=STONE; c.rect(x0,y0,x1,y1,S[2])
        for y in range(y0,y1,5):
            off=((y-y0)//5)%2*5
            for x in range(x0-5+off,x1,10):
                c.rect(max(x0,x+1),y+1,min(x1,x+9),min(y1,y+4),S[3]); c.hl(max(x0,x+1),min(x1,x+9),y+1,S[4])
        c.hl(x0,x1,y0,S[1])
    else:  # plaster
        P=CREAM; c.rect(x0,y0,x1,y1,P[3]); c.hl(x0,x1,y0,P[2]); c.hl(x0,x1,y0+1,P[2])
        for x in range(x0,x1,1):
            if (x*7)%11==0: c.px(x,y1-2,P[2])
    c.rect(x0,y1-3,x1,y1,STONE[1]); c.hl(x0,x1,y1-3,STONE[2])   # foundation

def window(c,x,y,w=12,h=10,lit=True):
    W=DWOOD
    c.rect(x,y,x+w,y+h,W[1]); c.rect(x+1,y+1,x+w-1,y+h-1,WARM if lit else GLASS[3])
    c.vl(x+w//2,y+1,y+h-1,W[1]); c.hl(x+1,x+w-1,y+h//2,W[1])
    c.px(x+2,y+2,(255,246,214) if lit else GLASS[5])
    c.hl(x-1,x+w+1,y+h,W[2])   # sill

def door(c,x,y,w=12,h=18,col=None):
    R=col or DWOOD
    c.rect(x,y,x+w,y+h,R[1]); c.rect(x+1,y+1,x+w-1,y+h,R[3]); c.vl(x+w//2,y+2,y+h,R[2])
    c.px(x+w-3,y+h//2+1,BRASS[4]); c.hl(x-1,x+w+1,y-1,R[1])

def house(w, wall_h, roof_h, wallkind, R, seed=0, chimney=True):
    rnd=random.Random(seed)
    H=roof_h+wall_h+4; c=C(w,H)
    ov=4
    wall(c, ov, w-ov, roof_h-2, roof_h+wall_h, wallkind)
    roof(c, 0, w, 6 if chimney else 0, roof_h, R, rnd)
    if chimney:
        cx=w-ov-18; c.rect(cx,0,cx+8,12,STONE[2]); c.hl(cx,cx+8,0,STONE[4]); c.rect(cx-1,0,cx+9,2,STONE[3])
    for k,a in ((0,110),(1,70),(2,35)):                 # shadow under the eaves
        for x in range(ov,w-ov):
            p=c.get(x,roof_h+k)
            if p[3]: c.px(x,roof_h+k,tuple(int(v*(1-a/255*0.6)) for v in p[:3]))
    drop_shadow(c, 2, w-2, roof_h+wall_h, 4)
    return c

def finish(c, R):
    c.outline(DWOOD,DWOOD[1]); return c

BAKERY_SCHEMES = {
    # wall plaster, awning stripe, dark accent (sign board, shelf back, door), roof
    'cream': dict(P=CREAM, A=ROSE, D=ramp(16,0.55,0.50), R=ROOFR),
    'blue':  dict(P=CREAM, A=ramp(210,0.38,0.66,step=8), D=ramp(218,0.45,0.40,step=8), R=ROOFR),
    'sage':  dict(P=ramp(92,0.14,0.82,step=8), A=ramp(140,0.30,0.58,step=8), D=ramp(150,0.40,0.36,step=8), R=ROOFR),
    'plum':  dict(P=CREAM, A=ramp(290,0.30,0.62,step=8), D=ramp(285,0.40,0.34,step=8), R=ROOFR),
    'village':  dict(P=ramp(300,0.08,0.91,step=8), A=ramp(285,0.32,0.58,step=8), D=ramp(280,0.42,0.32,step=8), R=ROOFR),   # village rule: limewash + clay, purple only in the trim
    'lavender': dict(P=ramp(270,0.10,0.88,step=8), A=ramp(285,0.32,0.58,step=8), D=ramp(280,0.42,0.32,step=8), R=SLATE),
    'violet': dict(P=CREAM, A=ramp(275,0.28,0.66,step=8), D=ramp(265,0.40,0.36,step=8), R=ramp(262,0.26,0.56,step=8)),
    'pink':  dict(P=ramp(10,0.20,0.88,step=8), A=ramp(20,0.45,0.42,step=8), D=ramp(22,0.50,0.30,step=8), R=SLATE),
}

def bakery(scheme='village'):
    """Bà bán bánh: a half-timbered plaster bakery under a hipped roof, a striped awning over a wooden porch,
    shop windows full of loaves, a terracotta bread oven on a stone base under a small shelter on the right, and
    on the porch a chalk price board. The front is symmetric about the door and the block is centred on the
    sprite's pivot. The shopfront uses one cool accent colour (sign, shelf backs, door, awning) so the golden
    bread is the only warm-bright thing on it and reads at a glance."""
    import vhouse as VH
    SC=BAKERY_SCHEMES[scheme]
    R=VH.dust(SC['R'],0.3); P=VH.dust(SC['P'],0.25); B=VH.dust(TERRA,0.35)
    A=VH.dust(SC['A'],0.2); D=VH.dust(SC['D'],0.15)
    CR=ramp(34,0.66,0.86,step=9)                                # bright golden crust
    rnd=random.Random(1); c=C(136,98); o=18                     # o: left margin, body spans o..o+100; same margin on the right holds the oven
    cx=o+50
    VH.wall(c,o+4,o+96,44,81,'plaster',rnd,P,posts=[(o+4,o+7),(cx-10,cx-8),(cx+8,cx+10),(o+93,o+96),('beam',44)])
    VH.plinth(c,o+4,o+96,81,86,rnd)
    VH.hip_roof(c,o,o+100,12,46,R,rnd,hip=22)
    VH.eave_shadow(c,o+4,o+96,46)
    # sign board above the door: dark accent board, pale trim, a golden loaf with two wheat ears
    c.rect(cx-17,47,cx+17,57,DWOOD[1]); c.rect(cx-16,48,cx+16,56,CREAM[4])
    c.rect(cx-15,49,cx+15,55,D[1]); c.hl(cx-15,cx+15,49,D[2])
    c.hl(cx-4,cx+4,50,CR[5]); c.hl(cx-5,cx+5,51,CR[4]); c.hl(cx-6,cx+6,52,CR[3]); c.hl(cx-5,cx+5,53,CR[2])
    for x in (cx-3,cx,cx+3): c.px(x,51,CR[1]); c.px(x+1,50,CR[1])
    for sx,d in ((cx-12,1),(cx+11,-1)):                         # wheat ears
        for k in range(5): c.px(sx+(k//2)*d,54-k,CREAM[4] if k%2 else STRAW[4])
    c.px(cx-17,46,DWOOD[1]); c.px(cx+16,46,DWOOD[1])            # hanging hooks
    # two matching shop windows, the door in the middle. Warm lamp light at the top, a dark accent-coloured
    # shelf in the lower half: the loaves are lighter than the shelf and warmer than everything around them
    def boule(x,y):
        c.hl(x+1,x+4,y,CR[4]); c.hl(x,x+5,y+1,CR[3]); c.hl(x,x+5,y+2,CR[2]); c.hl(x+1,x+4,y+3,CR[1])
        c.px(x+1,y,CR[5]); c.px(x+1,y+1,CR[5]); c.px(x+3,y+1,CR[1]); c.px(x+4,y,CR[1])   # highlight and a score
    def baguette(x,y,L):
        c.hl(x+1,x+L-1,y,CR[5]); c.hl(x,x+L,y+1,CR[3]); c.hl(x+1,x+L-1,y+2,CR[1])
        for k in range(x+2,x+L-1,3): c.px(k,y+1,CR[1])
    def roll(x,y): c.hl(x+1,x+3,y,CR[5]); c.hl(x,x+4,y+1,CR[3]); c.hl(x+1,x+3,y+2,CR[1])
    for x in (o+13,cx+13):
        VH.window(c,x,68,24,11,curtain=VH.dust(CREAM,0.1))
        c.rect(x+2,72,x+22,79,D[1]); c.hl(x+2,x+22,72,D[2])               # dark shelf back below the lamp light
        c.hl(x,x+24,78,DWOOD[3]); c.hl(x,x+24,79,DWOOD[1])                 # shelf board
        c.vl(x+12,68,72,DWOOD[1])                                          # mullion only in the upper pane
        boule(x+2,74); roll(x+8,75)
        baguette(x+13,75,7); roll(x+18,75)
    VH.door(c,cx-7,57,14,24,D if scheme!='cream' else VH.dust(DWOOD,0.2),lantern=False)
    VH.awning(c,o+4,o+96,57,64,A,VH.dust(CREAM,0.2))
    # porch deck and posts
    VH.deck(c,o+2,o+98,86,94,VH.dust(PLANK,0.35))
    VH.post(c,o+6,66,90); VH.post(c,o+91,66,90)
    # bread oven beside the house, under a small open shelter that shares the clay roof: a terracotta dome on a
    # waist-high stone base, an arched mouth with fire inside, a wooden peel, a clay flue with smoke
    ax0,ax1=o+96,o+116; ox=(ax0+ax1)//2; K=VH.dust(ramp(16,0.62,0.60,step=8),0.12)
    for x in range(ax0,ax1): c.vl(x,60,86,VH.mul(PLANK[2] if (x-ax0)%4 else PLANK[1],0.72))   # shaded plank back
    VH.wall(c,ax0+2,ax1-2,76,86,'stone',rnd,VH.dust(STONE,0.4))  # stone base
    c.hl(ax0+1,ax1-1,76,STONE[4]); c.hl(ax0+1,ax1-1,77,STONE[2])
    for y in range(64,76):                                       # the dome
        for x in range(ox-8,ox+8):
            dx,dy=(x-ox+0.5)/8,(76-y)/12
            r=dx*dx+dy*dy
            if r>1: continue
            col=K[3] if (x*5+y*3)%13 else K[2]                   # rough clay
            if r>0.78: col=K[4] if dx<0 else K[1]                # rim: lit left, shaded right
            c.px(x,y,VH.mul(col,1.08-0.2*(dx+1)/2))
    for y in range(68,76):                                       # arched mouth: soot dark at the top, fire below
        for x in range(ox-5,ox+5):
            e=((x-ox+0.5)/5)**2+((76-y)/8)**2
            if e>1: continue
            if e>0.62: col=K[5]                                  # lit arch rim
            elif y<71: col=(52,36,38)
            else: col=((255,226,150),(255,180,96),(226,116,62))[(x+y)%3 if y<75 else 2]
            c.px(x,y,col)
    for k in range(15):                                          # wooden peel leaning on the right post
        c.px(ax1-6+k//8,66+k,PLANK[3] if k%2 else PLANK[2])
    c.rect(ax1-7,79,ax1-3,85,PLANK[3]); c.hl(ax1-7,ax1-3,79,PLANK[4]); c.vl(ax1-4,79,85,PLANK[1])
    VH.post(c,ax1-3,62,86)                                       # one post: the left side rests on the house wall
    VH.roof(c,ax0,ax1+2,52,62,R,rnd,ridge=False)                 # starts at the wall corner, never over the house
    VH.eave_shadow(c,ax0,ax1-3,62)
    VH.shade(c,ax0,ax0+3,52,86,lambda x,y: 0.7+0.08*(x-ax0))     # the house shades the joint
    VH.chimney(c,ox-3,46,56,K)                                   # clay flue through the shelter roof
    for i,(sx,sy) in enumerate(((ox,41),(ox+2,38),(ox+1,35),(ox+3,32),(ox+2,29))):   # smoke, fading upward
        a=196-i*36                                               # under 200, so the outline pass leaves it alone
        for dx,dy in ((0,0),(1,0),(0,-1),(1,-1)): c.px(sx+dx,sy+dy,(214,208,200,a))
    # on the porch a chalk price board
    bx=o+27                                                      # A-frame chalk board: pale wood frame, so it
    W=VH.dust(PLANK,0.1)                                         # stands out from the dark plinth behind it
    c.vl(bx+1,88,93,W[2]); c.vl(bx+8,88,93,W[1])                 # legs
    c.rect(bx,78,bx+10,89,W[4]); c.vl(bx+9,78,89,W[2]); c.hl(bx,bx+10,88,W[2])
    c.rect(bx+1,79,bx+9,88,D[0]); c.hl(bx+1,bx+9,79,D[1])
    c.hl(bx+3,bx+6,81,CR[4]); c.hl(bx+2,bx+7,82,CR[3])           # a chalk loaf and two price lines
    c.hl(bx+2,bx+7,84,(220,220,206)); c.hl(bx+2,bx+5,86,(196,196,184)); c.px(bx+7,86,(236,190,170))
    VH.outline(c)
    VH.ground_shadow(c,o+2,o+100,94); VH.ground_shadow(c,ax0,ax1,86,3)
    return c

def postman_house():
    """Chú đưa thư: a small station-style post office. Plain wood boards under a clay hipped roof with a clock,
    a long canopy on four posts with a cream saw-tooth valance, a red door with a brass mail slot, a red post
    sign, a timetable board, and a parcel cart on the plank platform. Village rule: shared materials (wood,
    clay, stone), the house's own colour (post red) only on the door and the sign."""
    import vhouse as VH
    WD=VH.dust(ramp(32,0.36,0.78,step=8),0.3); OR=VH.dust(CREAM,0.15)          # plain wood walls, cream valance
    RE=VH.dust(ramp(4,0.60,0.68,step=8),0.15); R=VH.dust(ROOFR,0.25)           # red door, clay roof
    PR=VH.dust(ramp(2,0.62,0.76,step=8),0.08)
    rnd=random.Random(22); c=C(96,92)
    VH.wall(c,6,90,36,76,'plank',rnd,WD,posts=[(6,9),(87,90)]); VH.plinth(c,6,90,76,80,rnd)
    VH.hip_roof(c,2,94,8,38,R,rnd,hip=16)
    VH.chimney(c,70,4,18,VH.dust(ROOFR,0.4))
    cx,cy=48,22                                                 # clock in the roof
    for y in range(cy-5,cy+6):
        for x in range(cx-5,cx+6):
            d=((x-cx)**2+(y-cy)**2)**0.5
            if d<=5.3: c.px(x,y,DWOOD[1] if d>4 else CREAM[5])
    c.vl(cx,cy-3,cy+1,DWOOD[0]); c.hl(cx,cx+3,cy,DWOOD[0])
    # canopy with an orange saw-tooth valance
    VH.roof(c,0,96,38,50,R,rnd,ridge=False)
    for x in range(1,95):
        k=x%4
        for y in range(50,50+(3 if k in (1,2) else 2 if k else 1)): c.px(x,y,OR[3] if y==50 else OR[2])
    VH.eave_shadow(c,6,90,53)
    VH.door(c,41,52,14,24,RE,lantern=False)
    c.hl(44,52,66,BRASS[4]); c.hl(44,52,67,(48,36,40))            # brass mail slot
    VH.window(c,14,58,16,11)
    VH.window(c,66,58,16,11)
    c.rect(32,58,38,70,DWOOD[1]); c.rect(33,59,37,69,CREAM[4])    # timetable board
    for y in (61,63,65,67): c.hl(34,36,y,(120,110,100))
    # platform deck and canopy posts
    VH.deck(c,2,94,80,88,VH.dust(PLANK,0.35))
    for px in (3,33,60,90): VH.post(c,px,50,86)
    # parcel cart and a few parcels
    c.rect(68,76,86,80,PLANK[2]); c.hl(68,86,76,PLANK[4])
    for wx in (70,82): c.rect(wx,80,wx+4,84,DWOOD[1]); c.px(wx+1,81,METAL[3])
    c.rect(70,69,78,76,CARD[3]); c.hl(70,78,69,CARD[4]); c.vl(74,69,76,(160,70,60))
    c.rect(78,71,85,76,CARD[2]); c.hl(78,85,71,CARD[4])
    c.rect(10,74,17,80,CARD[3]); c.hl(10,17,74,CARD[4])
    # post sign on the canopy fascia: red board, cream envelope
    sx,sy,w,h=14,40,13,9
    c.rect(sx,sy,sx+w,sy+h,DWOOD[1]); c.rect(sx+1,sy+1,sx+w-1,sy+h-1,PR[3]); c.hl(sx+1,sx+w-1,sy+1,PR[5]); c.hl(sx+1,sx+w-1,sy+h-2,PR[1])
    ex0,ex1,ey0,ey1=sx+3,sx+w-3,sy+3,sy+h-3
    c.rect(ex0,ey0,ex1,ey1,CREAM[5]); c.hl(ex0,ex1,ey1-1,CREAM[3])
    for k in range((ex1-ex0)//2): c.px(ex0+k,ey0+k*2//3,PR[1]); c.px(ex1-1-k,ey0+k*2//3,PR[1])
    VH.outline(c); VH.ground_shadow(c,2,94,88)
    return c

BLUE_F=ramp(212,0.40,0.66,step=9)

def kid_house():
    """Cu Tí's family: a front-gable house in butter-yellow lap boards under a blue slate roof. Cu Tí's round
    attic window sits in the gable under a string of paper bunting; a blue door with a canopy, two windows with
    sage shutters and flower boxes; a brick chimney on the back slope; on the right an open woodshed lean-to
    with stacked logs and a rain barrel in front."""
    import vhouse as VH
    R=VH.dust(SLATE,0.2); P=VH.dust(ramp(44,0.44,0.86,step=8),0.2); W=VH.dust(PLANK,0.3)
    D=VH.dust(ramp(210,0.36,0.60,step=8),0.2); G=VH.dust(ramp(140,0.24,0.56,step=8),0.3)
    B=VH.dust(ramp(12,0.42,0.56,step=8),0.3)                         # chimney brick
    rnd=random.Random(3); c=C(104,96); base=91
    # woodshed lean-to first, so the main gable overlaps its left edge
    VH.roof(c,73,103,58,70,R,rnd,ridge=False)
    c.rect(76,70,100,base-5,(46,34,30))                               # open front: dark inside
    VH.shade(c,76,100,70,73,lambda x,y:0.7)
    L=VH.dust(ramp(34,0.40,0.70,step=8),0.2)                          # cut log ends, pale wood with a darker ring
    for row,y in enumerate(range(74,base-6,4)):
        for x in range(77+(row%2)*2,97,5):
            for dx,dy in ((1,0),(2,0),(0,1),(3,1),(0,2),(3,2),(1,3),(2,3)): c.px(x+dx,y+dy,L[1])
            c.px(x+1,y+1,L[4]); c.px(x+2,y+1,L[3]); c.px(x+1,y+2,L[3]); c.px(x+2,y+2,L[2])
    for x in (76,98): c.rect(x,68,x+2,base-5,W[2]); c.vl(x,68,base-5,W[3])   # corner posts
    VH.plinth(c,76,100,base-5,base,rnd)
    # main body: one front gable in lap boards
    VH.gable_wing(c,14,78,54,base,R,P,rnd,kind='plank',pitch=0.86,band=22)
    VH.chimney(c,22,9,27,B)
    VH.round_vent(c,46,38,4,DWOOD,lit=True)                           # Cu Tí's attic window
    # paper bunting across the gable
    flags=[ROSE,BRASS,BLUE_F,CREAM]
    for k,x in enumerate(range(26,68)):
        t=(x-26)/41; y=46+round(3*4*t*(1-t))
        c.px(x,y,W[1])
        if (x-26)%6==2:
            F=wither(flags[k%4],0.55)
            c.rect(x-1,y+1,x+2,y+2,F[3]); c.px(x,y+3,F[2])
    VH.window(c,22,63,11,10,shutters=G,box=True)
    VH.window(c,59,63,11,10,shutters=G,box=True)
    VH.door(c,40,63,13,23,D,R)
    # rain barrel in front of the woodshed
    bx=88
    c.rect(bx,79,bx+10,base,W[2]); c.vl(bx,79,base,W[3]); c.vl(bx+9,79,base,W[1])
    for y in (81,87): c.hl(bx,bx+10,y,METAL[2])
    c.hl(bx,bx+10,79,W[4]); c.hl(bx+1,bx+9,80,WATER[1])
    VH.outline(c); VH.ground_shadow(c,12,102,base)
    return c

def cottage():
    """Ông làm vườn: a fieldstone cottage under thatch. A side-gable main block with a stone chimney, a
    front-gable stone wing on the left holding the door (his hoe hangs beside it), and a timber porch on the
    right with pots of dry seedlings. Windows are dark: he is not home."""
    import vhouse as VH
    TH=VH.dust(ramp(40,0.42,0.62,step=8),0.35); S=wither(ramp(30,0.24,0.64,step=9),0.3); W=VH.dust(PLANK,0.35)   # warm fieldstone, like the terrace walls
    G=VH.dust(ramp(120,0.30,0.48,step=8),0.3)                    # mossy green shutters
    rnd=random.Random(4); c=C(96,92)
    # main block
    VH.wall(c,34,92,38,72,'stone',rnd,S); VH.plinth(c,34,92,72,77,rnd)
    VH.roof(c,30,96,12,40,TH,rnd,style='thatch')
    VH.chimney(c,74,12,28,S)
    VH.eave_shadow(c,34,92,40)
    VH.window(c,58,56,12,10,lit=False,shutters=G)
    VH.window(c,78,56,8,10,lit=False)
    # porch along the main block
    VH.deck(c,40,94,77,86,W)
    VH.roof(c,44,96,48,56,TH,rnd,ridge=False,style='thatch')
    VH.eave_shadow(c,46,92,56)
    VH.post(c,48,56,84); VH.post(c,89,56,84)
    for i,px in enumerate((60,66,80)):                           # terracotta pots with dry seedlings
        c.rect(px,79,px+5,83,TERRA[2]); c.hl(px-1,px+6,79,TERRA[4]); c.hl(px,px+5,82,TERRA[1])
        for k in range(3): c.vl(px+1+k*2,76+(k+i)%2,79,STRAW[2+(k%2)])
    c.rect(72,80,77,83,METAL[2]); c.hl(72,77,80,METAL[4]); c.px(78,81,METAL[2]); c.px(79,80,METAL[2])   # watering can
    # stone wing with the door
    VH.gable_wing(c,4,40,50,86,TH,S,rnd,kind='stone',pitch=0.9,band=12,posts=False)
    VH.round_vent(c,22,42,3,DWOOD,lit=False)
    VH.door(c,15,57,14,24,VH.dust(ramp(28,0.42,0.48,step=8),0.3),lantern=False)
    c.vl(33,60,80,PLANK[2]); c.hl(31,36,60,METAL[2]); c.hl(31,36,61,METAL[1])          # the hoe by the door
    VH.ground_gap_shadow(c,40,96,86,88)
    VH.outline(c); VH.ground_shadow(c,2,94,86)
    return c

def _plank_door(c, x0, y0, x1, y1, D, T):
    """One door leaf of vertical boards with a pale top and bottom rail and an X brace 2 px wide."""
    c.rect(x0,y0,x1,y1,D[3])
    for x in range(x0,x1,3): c.vl(x,y0,y1,D[2])
    c.vl(x0,y0,y1,D[4]); c.vl(x1-1,y0,y1,D[1])
    c.hl(x0,x1,y0,T[3]); c.hl(x0,x1,y0+1,T[2]); c.hl(x0,x1,y1-2,T[2]); c.hl(x0,x1,y1-1,T[1])
    n=x1-x0-2
    for i in range(n):
        t=i/(n-1); ya=y0+2+round(t*(y1-y0-5)); yb=y1-3-round(t*(y1-y0-5))
        c.px(x0+1+i,ya,T[2]); c.px(x0+1+i,ya+1,T[1]); c.px(x0+1+i,yb,T[2]); c.px(x0+1+i,yb-1,T[1])

def _flour_sign(c, x, y, D):
    """A hanging board 14x12 in the bakery's dark purple with a cream border: a fat cream flour sack tied at the
    neck, a golden wheat ear leaning on it. Hangs from an iron bracket on the beam."""
    CR=ramp(34,0.66,0.86,step=9)
    c.hl(x+1,x+13,y-3,METAL[2]); c.px(x+13,y-4,METAL[3])                 # bracket
    c.px(x+3,y-2,METAL[1]); c.px(x+11,y-2,METAL[1]); c.px(x+3,y-1,METAL[1]); c.px(x+11,y-1,METAL[1])
    c.rect(x,y,x+15,y+12,DWOOD[1]); c.rect(x+1,y+1,x+14,y+11,CREAM[3]); c.rect(x+2,y+2,x+13,y+10,D[1])
    c.hl(x+2,x+13,y+2,D[2])
    s,t=x+4,y+3                                                         # sack 7 wide, 7 tall
    c.px(s+2,t,CREAM[5]); c.px(s+4,t,CREAM[5])                           # ears of the tie
    c.hl(s+2,s+5,t+1,CR[2])                       # the tie
    c.rect(s+1,t+2,s+6,t+3,CREAM[5]); c.rect(s,t+3,s+7,t+7,CREAM[5])
    c.vl(s+6,t+3,t+7,CREAM[3]); c.hl(s+1,s+7,t+6,CREAM[3]); c.px(s,t+3,CREAM[4])
    for k in range(5): c.px(x+11-k//2,y+9-k,CR[4] if k%2 else CR[3])     # wheat ear on the right
    c.px(x+12,y+5,CR[5]); c.px(x+10,y+5,CR[3])

def storehouse():
    """The bakery's flour store: one low block in the bakery's colours (limewash plaster, clay roof, timber posts),
    one wide purple double door in the middle with a cream frame, and a hanging flour sign. The door is the way
    into the store room (Valley_Storehouse). Nothing else on it, so it reads at a glance next to the bakery."""
    import vhouse as VH
    SC=BAKERY_SCHEMES['village']
    R=VH.dust(SC['R'],0.3); P=VH.dust(SC['P'],0.25); D=VH.dust(SC['D'],0.15); T=VH.dust(CREAM,0.15)
    rnd=random.Random(41); c=C(76,64)
    a,b=8,68
    VH.wall(c,a,b,30,54,'plaster',rnd,P,posts=[(a,a+3),(b-3,b),('beam',30)])
    VH.plinth(c,a,b,54,59,rnd)
    VH.roof(c,a-4,b+4,8,32,R,rnd)
    VH.eave_shadow(c,a,b,32)
    x0,x1,y0,y1=28,48,37,54
    c.rect(x0-2,y0-2,x1+2,y1,T[3]); c.hl(x0-2,x1+2,y0-2,T[4]); c.vl(x0-2,y0-2,y1,T[4]); c.vl(x1+1,y0-2,y1,T[1])
    m=(x0+x1)//2
    _plank_door(c,x0,y0,m,y1,D,T); _plank_door(c,m,y0,x1,y1,D,T)
    c.vl(m,y0,y1,VH.mul(D[0],0.8))
    c.rect(m-3,45,m+3,46,METAL[2]); c.px(m-3,45,METAL[4])                # latch bar
    VH.eave_shadow(c,x0-2,x1+2,y0-1)
    _flour_sign(c,51,36,D)
    VH.outline(c); VH.ground_shadow(c,4,72,59)
    return c

def greenhouse(dusty=True):
    """Big glass house with an arched roof and a wooden frame."""
    w,h=144,116; c=C(w,h); M=PLANK
    GL=GLASS
    glass_main=(176,198,196) if dusty else GL[4]
    glass_dark=(150,170,170) if dusty else GL[3]
    # arched roof
    c.ellipse(4,0,w-4,96,M[1])
    c.ellipse(6,2,w-6,94,glass_main)
    for y in range(52,h): c.hl(0,w,y,(0,0,0,0))
    # front wall: low brick base + tall glass panes
    c.rect(6,48,w-6,100,M[1]); c.rect(8,50,w-8,88,glass_main)
    c.rect(6,88,w-6,104,ROOFR[2]);
    for y in range(90,104,4):
        c.hl(6,w-6,y,ROOFR[1]); off=((y-90)//4)%2*4
        for x in range(6+off,w-6,8): c.vl(x,y,y+4,ROOFR[1])
    for x in range(8,w-8,14): c.vl(x,4 if 30<x<w-30 else 14,88,M[1])
    for y in (26,50,69): c.hl(6,w-6,y,M[1])
    # glass reflections and dust
    rnd=random.Random(9)
    for x0 in range(10,w-10,14):
        for k in range(8): c.px(x0+k,54+k*2,(232,244,240) if not dusty else (200,214,210))
    if dusty:
        for _ in range(90):
            x,y=rnd.randrange(8,w-8),rnd.randrange(6,88)
            if c.get(x,y)[:3] in (glass_main,): c.px(x,y,(160,150,130))
    # door in the middle
    dx=w//2-10
    c.rect(dx,62,dx+20,100,M[1]); c.rect(dx+1,63,dx+19,100,glass_dark); c.vl(dx+10,63,100,M[1])
    c.px(dx+8,82,BRASS[4]); c.px(dx+12,82,BRASS[4])
    # vine
    for y in range(30,90,3): c.px(10+(y%7)//3,y,LEAF[3]); c.px(11+(y%5)//2,y+1,LEAF[2])
    c.outline(DWOOD,DWOOD[1])
    drop_shadow(c,4,w-4,104,5)
    return c

if __name__=='__main__':
    items=[bakery(),postman_house(),kid_house(),cottage(),storehouse(),greenhouse(),greenhouse(False)]
    S=3; W=sum(i.w*S+10 for i in items); H=max(i.h for i in items)*S
    sheet=Image.new('RGBA',(W,H),(110,150,90,255)); x=0
    for i in items: sheet.alpha_composite(i.im.resize((i.w*S,i.h*S),Image.NEAREST),(x,H-i.h*S)); x+=i.w*S+10
    sheet.save('out/pv_buildings.png')
