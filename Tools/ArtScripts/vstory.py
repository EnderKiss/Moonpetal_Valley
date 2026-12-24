# Small story sprites for the valley's first chapter (Quest 1 and the village side quests), drawn dry/withered
# like the rest of the valley before it revives:
#   overgrown_bed_<0..2>  - a garden bed lost under knee-high weeds (the three beds Elowen clears)
#   keepsake_trowel / keepsake_sign / keepsake_gloves - grandmother's things found under the weeds
#   crooked_row           - the row of daisies the gardener planted slanted across the plot
#   bread_bench, flower_bench - the second loaf and the pressed flower left on the double bench.
#                           Both have empty rows under them so that, with the pivot at the bottom, they sit
#                           on the seat and still sort just in front of the bench.
#   pot_soil, pot_sprout_<0..2>, pot_bloom - Cu Ti's pot with grandmother's seed, growing chapter by chapter
#   carry_hoe, carry_bread, carry_bucket, carry_kite, carry_lantern - what the villagers bring up to the forest
#   kite (-> River/Props)  - Na's kite hanging in the sky over the east bank
# Item icons (16x16): LetterBaker, LetterKid, Bread, PressedFlower, Kite, BlankLetter.
# Run from Tools/ArtScripts: python vstory.py -> out/Valley/Shared/Props/*.png, out/Items/*.png, out/pv_story.png
import os, random, math
from PIL import Image
from kit import *
from vprops import PLANK, MOON

SEAT = 9                                   # empty rows under things lying on the bench seat
CRUST = ramp(28,0.58,0.76,step=8)
DRYW = ramp(50,0.46,0.66,step=8)           # weeds gone to straw
LIVEW = wither(GREEN,0.30)                 # the few still green
HEAD = wither(CREAM,0.5)                   # dry daisy heads
SILVER = ramp(150,0.22,0.84,step=8)        # the silver-green of a Moonpetal sprout
PAPER = ramp(42,0.18,0.92,step=6)

def overgrown_bed(seed=0):
    """Knee-high weeds over a bed: a dark tangle at the foot, straw-dry blades with a few green ones and
    pale seed heads above it, tallest in the middle."""
    rnd=random.Random(40+seed); c=C(44,26)
    for x in range(2,42):                                           # the tangle at the foot
        h=3+int(2*math.sin(x*0.9+seed)+rnd.random()*2)
        for i in range(h): c.px(x,25-i,LIVEW[1] if (x+i)%3 else DRYW[1])
    blades=[]
    for _ in range(64):
        x=rnd.randrange(2,42); edge=min(x-1,42-x)/20.0
        blades.append((x,int(8+rnd.random()*11*min(1.0,0.45+edge)),rnd.random()))
    for (x,h,k) in sorted(blades,key=lambda b:-b[1]):               # tall ones first, short ones in front
        L=LIVEW if k<0.28 else DRYW; lean=rnd.choice((-1,0,0,1))
        for i in range(h):
            xx=x+(lean if i>h*0.55 else 0)
            c.px(xx,25-i,L[1] if i<3 else L[2] if i<h*0.45 else L[3] if i<h-2 else L[4])
        if k>0.72:                                                  # a seed head
            hx=x+lean; c.px(hx,25-h,HEAD[4]); c.px(hx,24-h,HEAD[5]); c.px(hx+1,25-h,HEAD[3])
    for x in range(1,43):
        if c.get(x,25)[3]==0: c.px(x,25,(28,22,34,70))
    return c

def keepsake_trowel():
    c=C(13,7); M=wither(METAL,0.3); W=wither(PLANK,0.3)
    c.poly([(0,3),(3,1),(6,2),(6,5),(3,6)],M[3]); c.hl(1,6,2,M[4]); c.hl(2,6,5,M[1])      # blade, rusty edge
    c.px(2,4,ramp(18,0.5,0.6)[2]); c.px(4,3,ramp(18,0.5,0.6)[3])
    c.rect(6,3,8,5,M[2])                                                                   # neck
    c.rect(8,2,13,5,W[3]); c.hl(8,13,2,W[4]); c.hl(8,13,4,W[2]); c.px(10,3,W[1])           # worn handle, a carved mark
    c.outline(W,INK); return c

def keepsake_sign():
    c=C(11,13); W=wither(PLANK,0.35)
    c.rect(4,6,6,13,W[2]); c.vl(4,6,13,W[3])                                               # stake
    c.rect(0,1,11,7,W[3]); c.hl(0,11,1,W[4]); c.hl(0,11,6,W[1])                            # plaque
    for x in (2,3,5,6,8): c.px(x,3,INK)                                                    # two scrawled words
    for x in (2,4,5,7,8): c.px(x,4,INK)
    c.outline(W,W[0]); return c

def keepsake_gloves():
    c=C(13,8); G=wither(CARD,0.25)
    for ox in (0,6):
        c.rect(ox+1,2,ox+6,8,G[3]); c.hl(ox+1,ox+6,2,G[4]); c.hl(ox+1,ox+6,7,G[1])         # cuff and palm
        for fx in (1,3,5): c.px(ox+fx,1,G[3]); c.px(ox+fx,0,G[4])                          # fingers
        c.px(ox+6,4,G[2])                                                                  # thumb
    c.rect(2,4,4,6,ROSE[2]); c.px(2,4,ROSE[3])                                             # a patch
    c.px(9,4,INK)                                                                          # the hole in the thumb
    c.outline(G,G[0]); return c

def crooked_row():
    """Dry daisies planted on a slant: seven plants climbing from bottom-left to top-right, each on its own
    little mound, so the row cuts across the straight beds of the plot."""
    rnd=random.Random(7); c=C(60,36); S=wither(GREEN,0.45); D=ramp(24,0.42,0.50,step=6); Y=ramp(40,0.6,0.7)
    for k in range(7):
        bx=5+k*8; by=33-k*3
        c.hl(bx-3,bx+5,by,D[1]); c.hl(bx-2,bx+4,by-1,D[2]); c.hl(bx-1,bx+3,by-2,D[3])   # mound
        for x in range(bx-3,bx+5):
            if c.get(x,by+1)[3]==0: c.px(x,by+1,(28,22,34,70))
        h=8+rnd.randrange(3); bend=1 if k%2 else 0
        for i in range(h):                                                              # stalk
            xx=bx+1+(bend if i>h-4 else 0); c.px(xx,by-3-i,S[1] if i<2 else S[2])
        c.px(bx,by-5,S[3]); c.px(bx-1,by-6,S[3]); c.px(bx+2,by-7,S[3]); c.px(bx+3,by-8,S[2])  # leaves
        hx=bx+1+bend; hy=by-3-h                                                         # drooping dry head
        for (dx,dy) in ((-1,-1),(0,-1),(1,-1),(-2,0),(2,0),(-1,1),(0,1),(1,1)): c.px(hx+dx,hy+dy,HEAD[5] if dy<0 else HEAD[4] if dy==0 else HEAD[2])
        c.px(hx-1,hy,HEAD[4]); c.px(hx+1,hy,HEAD[3]); c.px(hx,hy,Y[2])
    return c

def _loaf(c, x, y, w=12, h=6):
    F=CRUST
    c.ellipse(x,y,x+w,y+h,F[3]); c.hl(x+2,x+w-2,y,F[4]); c.hl(x+2,x+w-2,y+h-1,F[2])
    for k in range(3):                                                                     # three scored cuts
        sx=x+3+k*(w-5)//3
        c.px(sx,y+1,PAPER[4]); c.px(sx+1,y+2,PAPER[3])
    c.px(x+1,y+h-2,F[2]); c.px(x+w-2,y+2,F[2])

def bread_bench():
    c=C(12,6+SEAT); _loaf(c,0,0); c.outline(CRUST,CRUST[0]); return c

def flower_bench():
    """A sheet folded in four with a pebble on it and the edge of a pressed flower showing."""
    c=C(11,6+SEAT); P=PAPER
    c.rect(1,2,10,6,P[4]); c.hl(1,10,5,P[2]); c.vl(5,2,6,P[2])
    c.px(8,1,HEAD[4]); c.px(9,2,MOON[4]); c.px(9,1,MOON[5])                                # petal tips
    c.outline(P,wither(CARD,0.2)[1])
    c.rect(3,2,5,4,wither(METAL,0.2)[2]); c.px(3,2,wither(METAL,0.2)[4])                   # pebble
    return c

def _pot(c):
    T=wither(TERRA,0.25)
    c.rect(1,12,11,14,T[3]); c.hl(1,11,12,T[4]); c.hl(1,11,13,T[2])                        # rim
    c.poly([(2,14),(10,14),(9,19),(3,19)],T[3]); c.vl(2,14,17,T[4]); c.vl(9,14,19,T[1]); c.hl(3,9,19,T[1])
    c.hl(2,10,11,ramp(24,0.45,0.36)[2]); c.px(4,11,ramp(24,0.45,0.36)[3])                  # damp soil
    return T

def pot(stage):
    """stage: 'soil', 0, 1, 2 or 'bloom'."""
    c=C(12,20); T=_pot(c); S=SILVER; G=ramp(140,0.34,0.56,step=8)
    c.outline(T,T[0])
    if stage==0:                                                    # a sprout still wearing its seed husk
        c.px(6,10,G[3]); c.px(6,9,S[4]); c.px(5,8,CARD[2]); c.px(6,8,CARD[3]); c.px(7,9,S[3])
    elif stage==1:                                                  # two leaves
        c.vl(6,7,11,G[3]); c.px(5,7,S[4]); c.px(4,6,S[5]); c.px(3,6,S[3]); c.px(7,8,S[4]); c.px(8,7,S[5]); c.px(9,7,S[3])
    elif stage==2:                                                  # taller, a closed bud
        c.vl(6,4,11,G[3]); c.px(5,9,S[4]); c.px(4,8,S[5]); c.px(3,8,S[3]); c.px(7,7,S[4]); c.px(8,6,S[5]); c.px(9,6,S[3])
        c.px(6,3,LAV[4]); c.px(6,2,LAV[5]); c.px(5,3,LAV[3]); c.px(7,3,LAV[3])
    elif stage=='bloom':
        c.vl(6,6,11,G[3]); c.px(5,9,S[4]); c.px(4,8,S[5]); c.px(7,8,S[4]); c.px(8,7,S[5])
        for (dx,dy) in ((0,-2),(-2,-1),(2,-1),(-1,1),(1,1)):
            c.px(6+dx,3+dy,LAV[4]); c.px(6+dx,2+dy,LAV[5])
        c.px(5,2,LAV[3]); c.px(7,2,LAV[3]); c.px(6,3,MOON[5]); c.px(6,2,(255,255,255))
    return c

# ---------------------------------------------------------------- item icons
def _envelope(seal):
    c=C(16,16); P=PAPER; E=wither(CARD,0.2)
    c.rect(1,4,15,13,P[4]); c.hl(1,15,12,P[2]); c.hl(1,15,4,P[5])
    for i in range(7): c.px(1+i,4+i*5//7,E[2]); c.px(14-i,4+i*5//7,E[2])                   # the flap
    c.rect(7,8,9,10,seal[3]); c.px(7,8,seal[4]); c.px(8,9,seal[2])                         # wax seal
    c.hl(3,7,11,E[2])                                                                      # a name in her slanted hand
    c.outline(P,E[1]); return c

def icon_letter_baker(): return _envelope(ROSE)
def icon_letter_kid(): return _envelope(LEAF)

def icon_bread():
    c=C(16,16); _loaf(c,1,5,14,8); c.outline(CRUST,CRUST[0])
    for (x,y) in ((6,2),(7,1),(10,3)): c.px(x,y,(255,255,255,130))                         # still warm
    return c

def icon_pressed_flower():
    c=C(16,16); P=PAPER; E=wither(CARD,0.2); G=ramp(140,0.34,0.50,step=8); F=ramp(266,0.20,0.74,step=8)
    c.rect(2,2,14,14,P[3]); c.hl(2,14,13,P[1]); c.vl(8,2,14,P[2]); c.hl(2,14,8,P[2])       # sheet folded in four
    c.outline(P,E[1])
    c.vl(8,8,13,G[2]); c.px(7,11,G[3]); c.px(9,10,G[3])                                    # stem and leaves
    for (dx,dy) in ((0,-3),(2,-2),(3,0),(2,2),(-2,2),(-3,0),(-2,-2),(0,3)):                # eight flat petals
        c.px(8+dx,6+dy,F[3]); c.px(8+dx//2 if abs(dx)>1 else 8+dx,6+dy//2 if abs(dy)>1 else 6+dy,F[2])
    for (dx,dy) in ((0,-2),(1,-1),(2,0),(1,1),(0,2),(-1,1),(-2,0),(-1,-1)): c.px(8+dx,6+dy,F[2])
    for (dx,dy) in ((0,-1),(1,0),(0,1),(-1,0)): c.px(8+dx,6+dy,F[1])
    c.px(8,6,ramp(40,0.6,0.8)[3])
    return c

# ---------------------------------------------------------------- chapters 2 and 3
KITE = ramp(4,0.55,0.86,step=8)

def _kite(c, x, y, w, h, tail=True):
    """A paper diamond kite with its cross spars, and a red wool tail."""
    K=KITE; cx=x+w//2; cy=y+h*2//5
    c.poly([(cx,y),(x+w-1,cy),(cx,y+h-1),(x,cy)],K[3])
    c.poly([(cx,y),(cx,y+h-1),(x,cy)],K[4])                                               # lit half
    c.vl(cx,y,y+h,wither(PLANK,0.2)[1]); c.hl(x,x+w,cy,wither(PLANK,0.2)[1])              # spars
    c.outline(K,K[1])
    if tail:
        tx,ty=cx,y+h
        for k in range(7):
            c.px(tx+(1 if k%4<2 else -1)+k//3,ty+k,ROSE[3] if k%2 else ROSE[2])

def kite():
    c=C(20,30); _kite(c,2,0,15,20); return c

def carry_kite():
    c=C(12,18); _kite(c,1,0,9,12,tail=False)
    for k in range(5): c.px(5+(k%2),12+k,ROSE[3])
    return c

def carry_hoe():
    """The gardener's old hoe, standing with its blade on the ground."""
    c=C(8,22); W=wither(PLANK,0.3); M=wither(METAL,0.3)
    c.vl(3,0,20,W[3]); c.vl(4,0,20,W[1])
    c.rect(0,18,5,22,M[3]); c.hl(0,5,18,M[4]); c.hl(0,5,21,M[1]); c.px(2,20,W[0])
    return c

def carry_bread():
    c=C(12,7); _loaf(c,0,0); c.outline(CRUST,CRUST[0])
    for x in range(1,11): c.px(x,6,(28,22,34,70))
    return c

def carry_bucket():
    """A wooden pail of river water."""
    c=C(11,12); W=wither(PLANK,0.2); B=ramp(200,0.42,0.74,step=8)
    c.poly([(1,3),(10,3),(8,11),(2,11)],W[3]); c.vl(1,3,9,W[4]); c.vl(8,3,11,W[1])
    c.hl(1,10,5,METAL[2]); c.hl(2,9,9,METAL[2])                                           # hoops
    c.hl(2,9,3,B[3]); c.px(3,3,B[5]); c.px(6,3,B[4])                                      # water
    c.outline(W,W[0])
    for x in (2,3,7,8): c.px(x,1,METAL[3])                                                # handle
    c.hl(3,8,0,METAL[3]); c.px(1,2,METAL[3]); c.px(9,2,METAL[3])
    return c

def carry_lantern():
    """The two chiefs' festival lantern, mended, carried up unlit."""
    c=C(11,15); F=wither(PLANK,0.1); P=ramp(34,0.45,0.90,step=8)
    c.ellipse(1,3,10,14,P[3]); c.ellipse(3,5,8,12,P[4])
    for x in (3,5,7): c.vl(x,3,14,F[1])
    c.hl(2,9,3,F[2]); c.hl(2,9,13,F[2])
    c.outline(P,F[1]); c.vl(5,0,3,F[2]); return c

def icon_kite():
    c=C(16,16); _kite(c,3,0,10,11,tail=False)
    for k in range(4): c.px(8+(k%2),11+k,ROSE[3])
    c.px(10,15,ROSE[2]); return c

def icon_blank_letter():
    c=_envelope(wither(CARD,0.3))
    for x in range(3,8): c.px(x,11,PAPER[4])                                              # no name on it
    return c

PROPS=lambda: dict(
    carry_hoe=carry_hoe(), carry_bread=carry_bread(), carry_bucket=carry_bucket(), carry_kite=carry_kite(), carry_lantern=carry_lantern(),
    overgrown_bed_0=overgrown_bed(0), overgrown_bed_1=overgrown_bed(1), overgrown_bed_2=overgrown_bed(2),
    keepsake_trowel=keepsake_trowel(), keepsake_sign=keepsake_sign(), keepsake_gloves=keepsake_gloves(),
    crooked_row=crooked_row(), bread_bench=bread_bench(), flower_bench=flower_bench(),
    pot_soil=pot('soil'), pot_sprout_0=pot(0), pot_sprout_1=pot(1), pot_sprout_2=pot(2), pot_bloom=pot('bloom'))
RIVER=lambda: dict(kite=kite())
ICONS=lambda: dict(Kite=icon_kite(), BlankLetter=icon_blank_letter(), LetterBaker=icon_letter_baker(), LetterKid=icon_letter_kid(), Bread=icon_bread(), PressedFlower=icon_pressed_flower())

def export():
    os.makedirs('out/Valley/Shared/Props',exist_ok=True); os.makedirs('out/Items',exist_ok=True)
    for k,c in PROPS().items(): c.save(f'out/Valley/Shared/Props/{k}.png')
    for k,c in ICONS().items(): c.save(f'out/Items/{k}.png')
    os.makedirs('out/River/Props',exist_ok=True)
    for k,c in RIVER().items(): c.save(f'out/River/Props/{k}.png')

if __name__=='__main__':
    export()
    items=list(PROPS().values())+list(RIVER().values())+list(ICONS().values())
    S=5; W=sum(i.w*S+10 for i in items); H=max(i.h for i in items)*S
    sheet=Image.new('RGBA',(W,H),(128,124,84,255)); x=0
    for i in items: sheet.alpha_composite(i.im.resize((i.w*S,i.h*S),Image.NEAREST),(x,H-i.h*S)); x+=i.w*S+10
    sheet.save('out/pv_story.png'); print('out/pv_story.png', sheet.size)
