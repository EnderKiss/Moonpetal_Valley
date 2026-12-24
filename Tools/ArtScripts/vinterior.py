# Greenhouse interior: floor/wall tiles and props.
import random
from kit import *
from vprops import STONE, PLANK, GLASS, WARM, MOON, drop_shadow, soil_patch, moonpetal
from PIL import Image
T=16
BRICK=ramp(14,0.40,0.62,step=8)

def floor_tile(v):
    c=C(T,T); rnd=random.Random(v); S=STONE
    c.rect(0,0,T,T,S[3])
    for (x0,y0,x1,y1) in ((0,0,8,8),(8,0,16,8),(0,8,8,16),(8,8,16,16)):
        c.hl(x0,x1,y0,S[2]); c.vl(x0,y0,y1,S[2]); c.px(x0+1,y0+1,S[4])
    for _ in range(3):
        x,y=rnd.randrange(T),rnd.randrange(T); c.px(x,y,(150,140,120) if v%2 else S[2])   # dust
    if v==3:
        for k in range(4): c.px(4+k,10+k%2,LEAF[2])   # a weed in a crack
    return c

def wall_tile(top=False):
    """Glass wall of the greenhouse (back wall): frame, dusty panes, brick base on the lower tile."""
    c=C(T,T); M=PLANK
    if top:
        c.rect(0,0,T,T,(176,198,196)); c.vl(0,0,T,M[1]); c.hl(0,T,0,M[1]); c.hl(0,T,8,M[1])
        for k in range(6): c.px(3+k,2+k,(214,226,222))
        rnd=random.Random(1)
        for _ in range(6): c.px(rnd.randrange(T),rnd.randrange(T),(160,150,130))
    else:
        c.rect(0,0,T,T,BRICK[2])
        for y in range(0,T,4):
            c.hl(0,T,y,BRICK[1]); off=(y//4)%2*4
            for x in range(off,T,8): c.vl(x,y,y+4,BRICK[1])
        c.hl(0,T,0,M[1]); c.hl(0,T,1,M[2])
    return c

def shelf(with_box=True):
    c=C(48,40); W=PLANK
    c.rect(2,0,6,40,W[2]); c.rect(42,0,46,40,W[2])
    for y in (8,22,36):
        c.rect(0,y,48,y+3,W[3]); c.hl(0,48,y,W[4])
    rnd=random.Random(4)
    for x in range(8,40,7):                       # pots and seed packets
        c.rect(x,y-6 if False else 30,x+5,36,TERRA[3]); c.hl(x,x+5,30,TERRA[4])
    for x in range(8,36,5):
        c.rect(x,15,x+4,22,rnd.choice([CARD[3],CREAM[4],ROSE[3]])); c.hl(x,x+4,15,CREAM[5])
    if with_box:   # the small wooden box on the top shelf
        c.rect(16,1,30,8,DWOOD[3]); c.hl(16,30,1,DWOOD[4]); c.px(23,4,BRASS[4]); c.hl(16,30,7,DWOOD[1])
        c.px(22,0,MOON[5]); c.px(24,0,MOON[4])
    c.outline(W,W[1]); drop_shadow(c,0,48,40,0); return c

def table(with_book=True, with_pot=False):
    c=C(40,28); W=PLANK
    c.rect(1,4,39,12,W[3]); c.hl(1,39,4,W[4]); c.hl(1,39,11,W[1])
    for x in (3,34): c.rect(x,12,x+3,26,W[2])
    if with_book:
        c.rect(6,2,18,9,ROSE[2]); c.rect(7,2,18,8,CREAM[4]); c.vl(12,2,9,ROSE[1])
    if with_pot:
        c.rect(25,0,33,8,TERRA[3]); c.hl(24,34,0,TERRA[4]); c.rect(26,1,32,3,DWOOD[2])
    # watering can
    c.rect(20,13,27,19,METAL[3]) if False else None
    c.outline(W,W[1]); drop_shadow(c,1,39,27,2); return c

def watering_can():
    c=C(16,12); M=METAL
    c.rect(3,4,11,11,M[3]); c.hl(3,11,4,M[4]); c.vl(10,4,11,M[2])
    for k in range(4): c.px(11+k,6-k,M[3]); c.px(11+k,7-k,M[2])
    c.vl(1,3,8,M[2]); c.hl(1,4,3,M[2]); c.outline(M,M[1]); return c

def pot(dead=True, seed=False):
    c=C(14,16); P=TERRA
    c.rect(2,8,12,16,P[3]); c.hl(1,13,7,P[4]); c.hl(1,13,8,P[2]); c.vl(11,9,16,P[2])
    c.rect(3,8,11,10,DWOOD[2])
    if dead:
        for k,x in enumerate((5,7,9)): c.vl(x,2+k,8,CARD[2]); c.px(x+1,2+k,CARD[1])
    if seed:
        c.px(7,8,MOON[5]); c.px(6,8,MOON[3]); c.px(7,7,MOON[4])
    c.outline(P,P[1]); return c

def raised_bed(state='empty'):
    c=C(48,28); W=PLANK
    c.rect(0,6,48,26,W[2]); c.hl(0,48,6,W[4]); c.rect(3,8,45,20,DWOOD[2])
    for y in (11,15,18): c.hl(5,43,y,DWOOD[1])
    c.rect(0,20,48,26,W[3]); c.hl(0,48,20,W[4]); c.hl(0,48,25,W[1])
    if state=='seed':
        c.px(24,13,MOON[5]); c.px(23,13,MOON[3]); c.px(25,14,MOON[3])
    c.outline(W,W[1]); drop_shadow(c,0,48,27,2); return c

if __name__=='__main__':
    items=[floor_tile(0),floor_tile(1),floor_tile(3),wall_tile(True),wall_tile(False),shelf(),table(),watering_can(),pot(),pot(False,True),raised_bed(),raised_bed('seed')]
    S=4; W=sum(i.w*S+8 for i in items); H=max(i.h for i in items)*S
    sheet=Image.new('RGBA',(W,H),(90,90,100,255)); x=0
    for i in items: sheet.alpha_composite(i.im.resize((i.w*S,i.h*S),Image.NEAREST),(x,H-i.h*S)); x+=i.w*S+8
    sheet.save('out/pv_interior.png')
