# Small props for the Square, each dry (withered valley) and fresh (revived):
#   crates_<s>        - wooden crates stacked in the bakery's storehouse yard
#   mailbox_<s>       - the postman's mailbox on a post (flag down and faded when dry, up and red when fresh)
#   parcels_<s>       - a stack of tied parcels by the postman's door
#   laundry_line_<s>  - two T posts and a sagging line in Cu Ti's yard
#   toys_<s>          - a child's wooden cart, a ball and blocks left in the yard
#   bench (bench_dusty / bench_clean) and notice_board_<s> - the square's bench and notice board
#   poster_wall       - the Seed Giving festival poster pasted on the terrace wall
#   signpost_<s>      - the fingerpost at the top of the main steps (also used by other frames)
# Light from the top-left, outline in each object's own dark tone. Pivot is the bottom centre. Used by vlprops.
import random
from kit import *
from vprops import PLANK, drop_shadow

RUST=ramp(18,0.55,0.58,step=8)
RED=ramp(2,0.58,0.70,step=9)
BLUE=ramp(212,0.40,0.66,step=9)
TWINE=ramp(40,0.30,0.74,step=7)
GLASS_=ramp(170,0.25,0.70,step=8)   # greenhouse glass on the festival poster

def w(R, state, amt=1.0): return wither(R,amt) if state=='dry' else R

def _crate(c, x0, y0, wd, ht, W, M, rnd, broken=False):
    """A slatted crate seen from the front-top: lid, three slats, corner battens, an iron corner."""
    lid=3
    c.rect(x0,y0,x0+wd,y0+lid,W[3]); c.hl(x0,x0+wd,y0,W[4]); c.hl(x0,x0+wd,y0+lid-1,W[2])
    for k,y in enumerate(range(y0+lid,y0+ht,3)):
        yb=min(y+3,y0+ht)
        c.rect(x0,y,x0+wd,yb,W[2 if k%2 else 3]); c.hl(x0,x0+wd,yb-1,W[1])
    if broken:                                            # a snapped slat: dark gap with a splinter
        c.rect(x0+3,y0+lid+3,x0+wd-4,y0+lid+5,W[0]); c.px(x0+wd-5,y0+lid+3,W[3])
    for x in (x0,x0+wd-2):                                # corner battens
        c.rect(x,y0+lid,x+2,y0+ht,W[1 if x>x0 else 4]); c.vl(x+1,y0+lid,y0+ht,W[2])
    c.px(x0,y0+lid,M[4]); c.px(x0+wd-1,y0+ht-1,M[1])
    for _ in range(2):
        x,y=rnd.randrange(x0+3,x0+wd-3),rnd.randrange(y0+lid+1,y0+ht-1); c.hl(x,x+2,y,W[1])   # grain

def crates(state):
    c=C(30,26); rnd=random.Random(3); dry=state=='dry'
    W=wither(ramp(30,0.32,0.68,step=8),0.3) if dry else PLANK; M=w(METAL,state,0.5)
    _crate(c,1,9,16,15,W,M,rnd,broken=dry)               # big crate, back left
    _crate(c,15,13,13,11,W,M,rnd)                        # smaller one in front, right
    _crate(c,4,1,11,9,W,M,rnd)                           # one stacked on top
    if dry:
        S=wither(CREAM,0.6)                              # an empty, slumped flour sack against them
        c.poly([(20,13),(26,12),(27,15),(19,15)],S[2]); c.hl(20,26,12,S[3])
        for (x,y) in ((2,24),(3,24),(27,24)): c.px(x,y,STRAW[3])
    else:
        S=CREAM                                          # a full flour sack and a loaf basket on top
        c.rect(17,6,26,13,S[3]); c.hl(17,26,6,S[5]); c.vl(25,6,13,S[2]); c.px(21,5,S[4]); c.px(22,5,S[4])
        c.hl(19,24,9,TERRA[3])
    c.outline(W,W[0]); drop_shadow(c,2,29,24,2); return c

def mailbox(state):
    c=C(14,30); dry=state=='dry'
    W=w(PLANK,state,0.5); R=wither(RED,0.75) if dry else RED; M=w(METAL,state,0.5)
    c.rect(6,13,8,28,W[2]); c.vl(6,13,28,W[3]); c.vl(7,13,28,W[1])        # post
    c.rect(4,26,10,28,W[1])                                              # foot
    c.rect(1,5,12,14,R[3]); c.hl(1,12,5,R[4])                            # box with a rounded lid
    c.hl(2,11,4,R[4]); c.hl(3,10,3,R[5] if not dry else R[4])
    c.vl(1,5,14,R[4]); c.vl(11,5,14,R[1]); c.hl(1,12,13,R[1])
    c.rect(2,8,7,12,R[2]); c.hl(2,7,8,R[1])                              # door
    c.px(6,10,M[4])                                                      # latch
    if dry:
        c.px(3,6,RUST[2]); c.px(9,11,RUST[1]); c.px(4,12,RUST[2])
        c.vl(12,9,13,M[2]); c.px(12,13,M[3])                             # flag hanging down
        c.hl(2,6,12,R[0])                                                # door ajar: dark slit
    else:
        c.vl(12,3,9,M[2]); c.rect(12,3,14,6,RED[4]); c.px(12,3,RED[5])   # flag up
        c.rect(3,6,7,8,CREAM[5]); c.hl(3,7,7,CREAM[3])                   # a letter peeking out
    c.outline(R,R[0]); drop_shadow(c,3,12,28,2); return c

def _parcel(c, x0, y0, wd, ht, P, T):
    top=3
    c.rect(x0,y0,x0+wd,y0+top,P[4]); c.hl(x0,x0+wd,y0,P[5])
    c.rect(x0,y0+top,x0+wd,y0+ht,P[3]); c.vl(x0+wd-1,y0+top,y0+ht,P[2]); c.hl(x0,x0+wd,y0+ht-1,P[2])
    m=x0+wd//2
    c.vl(m,y0,y0+ht,T[3]); c.hl(x0,x0+wd,y0+top+(ht-top)//2,T[3])     # twine both ways
    c.px(m,y0+top+(ht-top)//2,T[5]); c.px(m-1,y0-1,T[4]); c.px(m+1,y0-1,T[4])  # knot and bow

def parcels(state):
    c=C(26,18); dry=state=='dry'
    P=wither(CARD,0.55) if dry else CARD; T=w(TWINE,state,0.4)
    _parcel(c,1,6,14,10,P,T); _parcel(c,14,9,10,7,P,T); _parcel(c,4,1,9,6,P,T)
    if dry:
        c.rect(2,13,6,16,P[2]); c.px(3,14,P[1]); c.px(20,13,P[1])          # damp stains
        c.px(9,3,P[2]); c.hl(15,22,12,P[2])
    else:
        c.rect(10,10,13,13,ROSE[4]); c.px(11,11,BLUE[4])                  # stamps
        c.rect(19,11,22,13,BLUE[4])
    c.outline(P,P[0]); drop_shadow(c,2,25,16,2); return c

def laundry_line(state):
    c=C(50,32); dry=state=='dry'
    W=w(PLANK,state,0.6); L=w(TWINE,state,0.5)
    for x in (3,45):                                                      # two T posts
        c.rect(x,4,x+2,30,W[2]); c.vl(x,4,30,W[3]); c.hl(x-2,x+4,4,W[3]); c.hl(x-2,x+4,5,W[1])
    sag=5 if dry else 3
    line=[]
    for x in range(4,47):                                                # the line, sagging in the middle
        t=(x-4)/42; y=5+round(sag*4*t*(1-t)); line.append((x,y)); c.px(x,y,L[2])
    def hang(x, cloth, wd, ht, R):
        y=dict(line)[x]
        if cloth=='shirt':
            c.rect(x,y+1,x+wd,y+ht,R[3]); c.hl(x,x+wd,y+1,R[4]); c.vl(x+wd-1,y+1,y+ht,R[2])
            c.rect(x-2,y+1,x,y+4,R[3]); c.rect(x+wd,y+1,x+wd+2,y+4,R[2])     # sleeves
            c.vl(x+wd//2,y+2,y+ht-1,R[2])
        elif cloth=='sock':
            c.rect(x,y+1,x+2,y+5,R[3]); c.rect(x,y+5,x+4,y+7,R[3]); c.hl(x,x+2,y+1,R[4])
        else:                                                             # a towel or rag
            c.rect(x,y+1,x+wd,y+ht,R[3]); c.hl(x,x+wd,y+1,R[4]); c.vl(x+wd-1,y+1,y+ht,R[2])
            for k in range(x,x+wd,2): c.px(k,y+ht,R[3])                   # fringe
        c.px(x,y,W[4]); c.px(x+wd-1,y,W[4])                               # pegs
    if dry:
        hang(16,'rag',7,8,wither(BLUE,0.8)); hang(33,'sock',3,6,wither(ROSE,0.8))
        for x in (25,28,40): c.px(x,dict(line)[x],W[4])                   # empty pegs left behind
        c.px(5,29,STRAW[3]); c.px(46,28,STRAW[3]); c.px(47,29,STRAW[2])
    else:
        hang(9,'shirt',7,9,BLUE); hang(21,'towel',8,10,CREAM); hang(32,'shirt',6,8,ROSE); hang(41,'sock',3,6,BRASS)
    for x in (3,45): c.outline(W,W[1])
    drop_shadow(c,1,7,30,2); drop_shadow(c,43,49,30,2); return c

def toys(state):
    c=C(24,16); dry=state=='dry'
    W=w(PLANK,state,0.6); B=w(RED,state,0.8); K=w(BLUE,state,0.8); Y=w(BRASS,state,0.8)
    # a little wooden cart (tipped on its side when dry)
    if dry:
        c.rect(2,6,11,12,W[2]); c.hl(2,11,6,W[3]); c.vl(10,6,12,W[1])
        c.rect(3,12,6,15,W[1]); c.px(4,13,W[3])                            # a wheel up in the air
        c.hl(11,16,9,W[1])                                                 # the pull stick in the dust
    else:
        c.rect(2,6,12,11,W[3]); c.hl(2,12,6,W[4]); c.vl(11,6,11,W[1])
        for x in (3,9): c.rect(x,11,x+3,14,W[1]); c.px(x+1,12,W[4])        # wheels
        c.hl(12,17,8,W[2]); c.rect(4,3,7,6,K[4]); c.rect(7,4,10,6,Y[4])    # pull stick, blocks in the cart
    # a ball, lit top-left
    c.ellipse(15,9,21,15,B[3]); c.px(16,10,B[5]); c.px(17,10,B[4]); c.hl(17,20,13,B[2]); c.vl(19,10,14,B[2])
    c.hl(16,20,12,Y[4] if not dry else B[2])                               # a stripe
    if not dry: c.rect(19,3,22,6,Y[4]); c.hl(19,22,3,Y[5])                # a block lying apart
    c.outline(W,W[0]); drop_shadow(c,2,22,15,1); return c

HONEY=ramp(32,0.48,0.74,step=8)     # oiled bench wood
CORK=ramp(30,0.40,0.56,step=7)
SHINGLE=ramp(14,0.40,0.62,step=8)
MOSS=ramp(80,0.35,0.52,step=8)

def bench(state):
    """A two-seat wooden bench seen 3/4 from above: slatted backrest on posts, armrests, a seat of three
    planks with gaps, a front apron and stubby legs. Dry: grey split wood, a slat gone, dust and a dead leaf.
    Fresh: honey wood, a folded blanket and a little pot of flowers."""
    c=C(36,26); dry=state=='dry'; rnd=random.Random(11)
    W=wither(HONEY,0.55) if dry else HONEY; M=w(METAL,state,0.5)
    for x in (3,31):                                       # back posts, behind everything
        c.rect(x,2,x+2,14,W[2]); c.vl(x,2,14,W[3]); c.px(x,2,W[4]); c.px(x+1,2,W[3])
    c.rect(17,4,19,13,W[1])                                # middle back post
    for k,y in enumerate((4,8)):                           # backrest slats
        if dry and k==1:                                   # the lower slat: broken off on the right
            c.rect(2,y,19,y+3,W[3]); c.hl(2,19,y,W[4]); c.hl(2,19,y+2,W[1])
            c.px(19,y+1,W[4]); c.px(20,y+2,W[3]); c.rect(30,y,34,y+3,W[2]); c.px(29,y+2,W[2])
            continue
        c.rect(2,y,34,y+3,W[3]); c.hl(2,34,y,W[4]); c.hl(2,34,y+2,W[1])
        for x in (11,26): c.px(x,y+1,W[2])                 # grain
    for x in (3,31): c.px(x+1,5,M[3]); c.px(x+1,9,M[3])     # bolt heads
    for x0 in (1,31):                                      # armrests: a post and a rounded rail
        c.rect(x0+1,13,x0+3,22,W[1]); c.vl(x0+1,13,22,W[2])
        c.rect(x0,11,x0+4,13,W[3]); c.hl(x0,x0+4,11,W[4]); c.px(x0+3,12,W[2])
    for k,y in enumerate((14,16,18)):                      # seat: three planks seen from above
        c.rect(4,y,32,y+2,W[3] if k<2 else W[2]); c.hl(4,32,y,W[4] if k==0 else W[3])
        c.hl(4,32,y+1,W[2] if k<2 else W[1])
    c.rect(4,20,32,22,W[1]); c.hl(4,32,20,W[2])            # front apron
    for x in (5,29):                                       # front legs
        c.rect(x,22,x+3,25,W[1]); c.vl(x,22,25,W[2])
    if dry:
        c.hl(9,15,15,W[1]); c.px(15,16,W[1])               # a split in the seat
        for _ in range(16):                                # dust on the seat and slats
            x,y=rnd.randrange(5,31),rnd.choice((14,15,16,17,4,5,8))
            if c.get(x,y)[3]: c.px(x,y,(190,180,160))
        L=ramp(42,0.36,0.52,step=8)                      # withered leaf
        c.px(23,15,L[3]); c.px(24,15,L[2]); c.px(24,16,L[1]); c.px(22,16,L[3])   # a dead leaf
        c.px(2,22,MOSS[2]); c.px(33,21,MOSS[2]); c.px(3,21,MOSS[3])             # moss at the feet
    else:
        B=ROSE                                             # a folded blanket on the left seat
        c.rect(7,13,15,17,B[3]); c.hl(7,15,13,B[4]); c.hl(7,15,16,B[2]); c.vl(14,13,17,B[2])
        for x in (8,10,12): c.px(x,15,CREAM[4])
        P=TERRA                                            # a little pot of flowers on the right seat
        c.rect(24,13,28,17,P[3]); c.hl(24,28,13,P[4]); c.vl(27,13,17,P[2])
        for (x,y,col) in ((24,11,BRASS[4]),(26,10,ROSE[4]),(28,11,CREAM[5]),(25,12,LEAF[3]),(27,12,LEAF[3])): c.px(x,y,col)
    c.outline(W,W[1]); drop_shadow(c,3,33,25,2); return c

def notice_board(state):
    """The village notice board: a little shingled pent roof over a framed cork board on two posts, a ledge
    under it. Dry: faded, torn and curling notices, a lost shingle, a cobweb, weeds at the feet.
    Fresh: bright notices pinned straight, a festival poster and a flower garland along the frame."""
    c=C(32,36); dry=state=='dry'; rnd=random.Random(5)
    W=wither(HONEY,0.5) if dry else HONEY; R=wither(SHINGLE,0.25) if dry else SHINGLE
    K=wither(CORK,0.5) if dry else CORK; P=wither(CREAM,0.5) if dry else CREAM
    for x in (4,25):                                       # posts
        c.rect(x,6,x+3,35,W[2]); c.vl(x,6,35,W[3]); c.vl(x+2,6,35,W[1])
    c.rect(2,8,30,25,W[1]); c.rect(3,9,29,24,W[2])         # frame
    c.hl(3,29,9,W[3]); c.vl(3,9,24,W[3])
    c.rect(5,11,27,23,K[3])                                # cork board
    for _ in range(40):
        x,y=rnd.randrange(5,27),rnd.randrange(11,23); c.px(x,y,K[2] if rnd.random()<0.6 else K[4])
    c.hl(5,27,11,K[1]); c.vl(5,11,23,K[2])                 # the frame shades the board's top and left
    c.rect(2,25,30,27,W[3]); c.hl(2,30,25,W[4]); c.hl(2,30,26,W[1])   # ledge
    # roof: shingles in three rows, overhanging, dark eave line and a shadow on the frame
    c.poly([(0,7),(32,7),(29,0),(3,0)],R[2])
    for row,y in enumerate((0,2,4)):
        off=2 if row%2 else 0
        for x in range(1+off-2,32,4):
            c.rect(max(0,x),y,min(32,x+3),y+2,R[3]); c.px(max(0,x),y,R[4])
        c.hl(0,32,y+2 if y+2<7 else 6,R[1])
    c.hl(2,30,0,R[4]); c.hl(0,32,6,R[1]); c.hl(0,32,7,R[0])
    c.hl(3,29,8,W[0])                                      # eave shadow on the frame
    def note(x,y,wd,ht,col,pin,tilt=0,lines=2):
        for k in range(ht):
            sx=x+(k*tilt)//max(1,ht)
            c.hl(sx,sx+wd,y+k,col[4] if k else col[5])
        for j in range(lines):
            yy=y+2+j*2
            if yy<y+ht-1: c.hl(x+1,x+wd-1-(j%2)*2,yy,col[2])
        c.px(x+wd//2,y,pin)
    if dry:
        note(7,12,6,7,P,RUST[2],lines=3)                   # a yellowed notice
        c.px(12,18,K[3]); c.px(11,18,K[3])                 # torn corner
        note(15,13,7,6,wither(CARD,0.6),METAL[3],tilt=1)  # a crooked one
        c.poly([(20,19),(25,19),(24,23),(21,22)],P[3]); c.px(22,20,P[1]); c.px(23,19,RUST[2])   # one half torn away
        c.px(8,21,P[3]); c.px(9,22,P[2])                   # a scrap left on a pin
        for k in range(4): c.px(26-k,12+k,(200,198,190)); c.px(26,12+k,(200,198,190))   # cobweb in the corner
        c.rect(14,2,17,4,R[0]); c.px(14,4,R[1])            # a lost shingle
        for x in (3,8,24,29): c.px(x,34,STRAW[3]); c.px(x,33,STRAW[4])                  # dry weeds at the feet
    else:
        note(6,12,7,6,CREAM,ROSE[4],lines=2)
        note(14,11,6,8,ROSE,BRASS[4],lines=3)
        note(21,13,5,5,LAV,ROSE[4],lines=1)
        note(7,19,8,4,BRASS,LEAF[3],lines=1)
        c.rect(17,19,26,23,CREAM[5]); c.px(19,20,ROSE[4]); c.px(21,21,LEAF[4]); c.px(23,20,BRASS[4])   # festival poster
        for x in range(3,30,3):                            # flower garland along the top of the frame
            c.px(x,9,LEAF[3]); c.px(x+1,10,LEAF[4])
            c.px(x,10,(ROSE,BRASS,LAV)[(x//3)%3][4])
        for x in (3,28): c.px(x,34,LEAF[3]); c.px(x,33,LEAF[4]); c.px(x+1,33,ROSE[4])
    c.outline(W,W[1]); drop_shadow(c,3,30,35,1); return c

def poster_wall(state='dry'):
    """The Seed Giving festival poster ("Le Trao Hat"), pinned on a small plank board on two stakes that stands
    at the foot of the terrace bank (pivot bottom centre).
    Dry: sun-bleached and pasted crooked, the top-right corner peeled and curling, the bottom torn, rain
    streaks, an older scrap of poster beside it. Fresh: a new poster pinned straight, bright colours."""
    c=C(48,34); dry=state=='dry'
    P=wither(ramp(44,0.22,0.86,step=8),0.5) if dry else CREAM; G=wither(LEAF,0.7) if dry else LEAF
    Rr=wither(ROSE,0.7) if dry else ROSE; Gl=wither(GLASS_,0.6) if dry else GLASS_; Bn=wither(TERRA,0.6) if dry else TERRA
    x0,y0,x1,y1=14,3,34,27                                        # the sheet
    tilt=1 if dry else 0
    def row(y): return (y-y0)*tilt//8                             # crooked: shifts right as it goes down
    for y in range(y0,y1):
        o=row(y); c.hl(x0+o,x1+o,y,(P[3] if dry else P[4]) if y>y0 else P[4])
        c.px(x1+o-1,y,P[3])                                       # right edge in the paper's own shade
    c.hl(x0,x1+row(y1-1),y1,(40,32,30,90))                        # a thin shadow under the sheet
    # title band
    for y in (y0+2,y0+3):
        o=row(y); c.hl(x0+3+o,x1-3+o,y,Rr[3])
    c.hl(x0+5+row(y0+5),x1-5+row(y0+5),y0+5,Rr[2])                # subtitle line
    # picture: a little greenhouse with a sprouting seed in front
    gx,gy=x0+5,y0+8
    o=row(gy+4)
    c.poly([(gx+o,gy+9),(gx+o,gy+4),(gx+5+o,gy),(gx+10+o,gy+4),(gx+10+o,gy+9)],Gl[3])
    c.vl(gx+5+o,gy+1,gy+9,Gl[1]); c.hl(gx+o,gx+11+o,gy+5,Gl[1]); c.px(gx+5+o,gy,Gl[4])
    c.rect(gx+4+o,gy+6,gx+7+o,gy+9,Bn[2])                         # door
    sx,sy=gx+2+row(gy+12),gy+12                                   # seed and sprout
    c.rect(sx+3,sy+1,sx+6,sy+3,Bn[3]); c.px(sx+3,sy+1,Bn[4])
    c.vl(sx+4,sy-2,sy+1,G[2]); c.px(sx+3,sy-2,G[3]); c.px(sx+5,sy-3,G[4]); c.px(sx+6,sy-3,G[3])
    for j,y in enumerate((y0+17,y0+19,y0+21)):                    # date and place, in small print
        o=row(y); c.hl(x0+3+o,x1-3-(j%2)*3+o,y,P[2])
    for (px_,py_) in ((x0+1,y0+1),(x1-2+row(y1-2),y1-2)): c.px(px_,py_,METAL[3])   # tacks
    if dry:
        # top-right corner peeled down and curling: the board shows where it was, the back of the paper shows
        for k in range(5):
            for j in range(5-k): c.px(x1-1-j+row(y0+k),y0+k,CLEAR)
        c.poly([(x1-6,y0),(x1-1,y0+5),(x1-6,y0+5)],P[2]); c.hl(x1-6,x1-1,y0+5,P[1])
        c.px(x1-6,y0,P[3])
        # bottom torn: a ragged edge
        for x in range(x0+2,x1-6):
            if (x*7)%5<2: c.px(x+row(y1-1),y1-1,CLEAR)
        c.px(x0+8+row(y1-2),y1-2,CLEAR); c.px(x0+9+row(y1-2),y1-2,CLEAR)
        for x in (x0+4,x0+12,x0+17):                              # rain streaks running down from the top
            for y in range(y0+6,y0+6+(x%5)+6): c.px(x+row(y),y,P[3])
    else:
        for x in range(x0+1,x1-1,3): c.px(x,y0+1,(BRASS,ROSE,LAV)[(x//3)%3][4])   # a bunting printed along the top
    # the poster is pinned on a small plank board on two stakes, standing in front of the bank
    b=C(48,34); Wd=wither(HONEY,0.5) if dry else HONEY
    for x in (13,32):                                             # stakes
        b.rect(x,20,x+3,33,Wd[2]); b.vl(x,20,33,Wd[3]); b.vl(x+2,20,33,Wd[1]); b.hl(x,x+3,33,Wd[0])
    for k,(ya,yb) in enumerate(((1,8),(8,15),(15,22),(22,29))):   # four planks, lit top edges, dark seams
        b.rect(10,ya,38,yb,Wd[3] if k%2==0 else Wd[2]); b.hl(10,38,ya,Wd[4]); b.hl(10,38,yb-1,Wd[1])
    for x in (11,36):                                             # nails into the stakes behind
        for y in (4,11,18,25): b.px(x+1 if x<20 else x,y,Wd[0])
    b.hl(12,20,9,Wd[1]); b.px(30,17,Wd[1]); b.px(31,17,Wd[1])     # grain
    if dry:
        b.px(37,1,(0,0,0,0)); b.px(37,2,Wd[1]); b.px(10,28,Wd[1])  # a chipped corner, a split
        for (x,y) in ((13,32),(14,31),(35,32)): b.px(x,y,MOSS[2])
    b.outline(Wd,Wd[1])
    b.paste(c)
    for x in range(12,40):                                        # its shadow on the ground
        if b.get(x,33)[3]==0: b.px(x,33,(28,22,34,70))
    return b

STONEP=ramp(30,0.14,0.66,step=8)

def signpost(state):
    """The village fingerpost: a squared post with a little pitched cap, three arrow boards of two planks
    each (lit top edge, a dark underside showing their thickness, carved letters, nails at the post),
    fieldstones and grass round its foot.
    Dry: grey split wood, letters worn faint, the lowest board hanging by one nail, moss and dry grass.
    Fresh: warm wood, letters painted cream, a twist of ivy with two small flowers."""
    c=C(32,40); dry=state=='dry'; rnd=random.Random(2)
    W=wither(HONEY,0.55) if dry else HONEY
    ink=W[1] if dry else CREAM[5]
    # post, with a pitched cap
    for y in range(4,39):
        c.px(14,y,W[4]); c.px(15,y,W[3]); c.px(16,y,W[2]); c.px(17,y,W[1])
    for y in (11,26,33): c.px(16,y,W[1])                         # grain
    c.hl(13,19,3,W[1]); c.hl(13,19,2,W[3]); c.hl(14,18,1,W[4]); c.px(15,0,W[4]); c.px(16,0,W[3])
    c.px(18,2,W[1])
    def board(y, right, ln=13, hang=False):
        b=C(32,40); x0=17 if right else 14
        if hang:                                                 # hanging from its top nail, sloping down
            pts=[(17,y),(27,y+5),(30,y+9),(27,y+12),(17,y+7)]
        elif right: pts=[(x0,y),(x0+ln-3,y),(x0+ln,y+3),(x0+ln-3,y+7),(x0,y+7)]
        else:       pts=[(x0,y),(x0-ln+3,y),(x0-ln,y+3),(x0-ln+3,y+7),(x0,y+7)]
        b.poly(pts,W[3])
        bb=b.im.load()
        for X in range(32):                                      # light the top edge, shade the underside
            col=[Y for Y in range(40) if bb[X,Y][3]]
            if not col: continue
            top,bot=min(col),max(col)
            b.px(X,top,W[4]); b.px(X,bot,W[1]); b.px(X,bot-1,W[2])
            if not hang and bot-top>=6: b.px(X,top+3,W[2])        # the seam between the two planks
        if hang:
            for k in range(10): b.px(18+k,y+3+k//2,W[2])
        c.paste(b)
        c.outline(W,W[1]) if False else None
        if hang:                                                 # worn letters along the slope
            for k in range(0,8,2): c.px(19+k,y+4+k//2,ink)
            c.px(17,y+1,W[0])                                    # the one nail left
        else:
            xs=range(x0+2,x0+ln-3) if right else range(x0-ln+4,x0-1)
            word='11101101110'                                    # a carved word or two, one line on the top plank
            for k,x in enumerate(xs):
                if word[k%len(word)]=='0' or (dry and rnd.random()<0.3): continue   # letters worn away
                c.px(x,y+2,ink)
            nx=x0+1 if right else x0-2
            c.px(nx,y+1,W[0]); c.px(nx,y+5,W[0])                 # nails at the post
    board(6,True,14); board(14,False,13)
    board(23,True,12,hang=dry)
    # outline the whole thing in its own dark wood
    c.outline(W,W[1])
    # fieldstones and grass round the foot
    for (x,y,wd) in ((10,37,4),(18,37,4),(12,38,3)):
        c.rect(x,y,x+wd,y+2,STONEP[2]); c.hl(x,x+wd,y,STONEP[4]); c.px(x+wd-1,y+1,STONEP[1])
    G=STRAW if dry else LEAF
    for x in (9,13,19,22):
        c.px(x,38,G[2]); c.px(x,37,G[3]); c.px(x+(1 if x%2 else -1),36,G[4])
    if dry:
        for (x,y) in ((14,34),(14,35),(15,36)): c.px(x,y,MOSS[2])
        c.px(16,8,W[1]); c.px(16,9,W[1]); c.px(15,10,W[1])          # a split down from the cap
    else:
        I=LEAF
        for (x,y) in ((14,30),(15,28),(17,26),(16,24),(14,22),(15,20)): c.px(x,y,I[3])
        c.px(13,29,I[4]); c.px(18,25,I[4]); c.px(13,21,ROSE[4]); c.px(18,27,BRASS[4])
    drop_shadow(c,8,24,39,1); return c

if __name__=='__main__':
    from PIL import Image
    items=[]
    for s in ('dry','fresh'): items+=[crates(s),mailbox(s),parcels(s),laundry_line(s),toys(s),bench(s),notice_board(s),poster_wall(s),signpost(s)]
    N=len(items)//2; S=4; wd=sum(c.w for c in items[:N])*S+N*8
    sheet=Image.new('RGBA',(wd,(36*S+8)*2),(186,168,116,255)); x=0
    for k,c in enumerate(items):
        if k==N: x=0
        sheet.alpha_composite(c.im.resize((c.w*S,c.h*S),Image.NEAREST),(x,(k//N)*(36*S+8)+36*S-c.h*S)); x+=c.w*S+8
    sheet.save('out/pv_square_props.png'); print('out/pv_square_props.png')
