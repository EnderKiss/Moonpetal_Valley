# River banks (Quest 2): water tiles, the bridge (broken / repaired), lantern halves, stalls, houses, item icons.
import random, math
from kit import *
from terrain import GRASS, DIRT, T
from vprops import STONE, SLATE, ROOFR, ROOFG, PLANK, GLASS, WARM, MOON, drop_shadow, fence_h
import vbuild as B
from PIL import Image

WATER = ramp(200,0.45,0.62,step=8)
SHALLOW = ramp(185,0.35,0.74,step=8)
REED = ramp(70,0.45,0.60)
PAPER = ramp(38,0.30,0.92,step=6)
LANT = ramp(20,0.65,0.85,step=8)

def water_tile(code, ford=False, frame=0):
    """Dual-grid water: code bits 1=TL,2=TR,4=BL,8=BR corner is water. Grass bank edge with a sandy rim."""
    import numpy as np
    from terrain import path_mask
    S=64; f=path_mask(code,S); inside=(f>0.62).reshape(T,4,T,4).mean(axis=(1,3))>0.5
    rim=(f>0.45).reshape(T,4,T,4).mean(axis=(1,3))>0.5
    W=SHALLOW if ford else WATER
    c=C(T,T); rnd=random.Random(code*7+frame*101+(50 if ford else 0))
    for y in range(T):
        for x in range(T):
            if rim[y,x] and not inside[y,x]: c.px(x,y,DIRT[4])
            if inside[y,x]: c.px(x,y,W[3])
    src=c.im.copy().load()
    for y in range(T):
        for x in range(T):
            if src[x,y][3]==0 or src[x,y][:3]!=W[3]: continue
            up=y>0 and src[x,y-1][:3]!=W[3]
            if up: c.px(x,y,W[2])          # bank casts a dark lip on the water's top edge
    # ripples
    for _ in range(2):
        x,y=rnd.randrange(1,T-4),rnd.randrange(2,T-1)
        if all(c.get(x+k,y)[:3]==W[3] for k in range(3)):
            c.hl(x,x+3,y,W[4]); c.px(x+1,y-1,W[5]) if frame%2 else None
    if ford and code==15:
        for (x,y) in ((3,4),(10,10)):
            c.ellipse(x,y,x+5,y+4,STONE[3]); c.hl(x+1,x+4,y,STONE[4]); c.hl(x+1,x+4,y+3,STONE[1])
    return c

def bridge(broken=True, span=9):
    """Plank bridge across the river, seen from above. Width = span tiles, two planks lanes tall (32 px)."""
    w=span*T; c=C(w,40); P=PLANK
    gap=range(3*T+4, 6*T-4) if broken else range(0)
    for x in range(0,w,4):
        if x in gap: continue
        sh=P[3] if (x//4)%2 else P[4]
        c.rect(x,6,x+4,34,sh); c.vl(x,6,34,P[2])
    # rails
    for y in (4,34):
        for x in range(0,w):
            if x in gap: continue
            c.px(x,y,DWOOD[2]); c.px(x,y+1,DWOOD[1]); c.px(x,y-1,DWOOD[3])
    for x in range(2,w,24):
        if x in gap or x+3 in gap: continue
        c.rect(x,1,x+3,8,DWOOD[2]); c.rect(x,31,x+3,39,DWOOD[2]); c.hl(x,x+3,1,DWOOD[4])
    if broken:   # splintered ends
        for e,d in ((gap.start,-1),(gap.stop,1)):
            for k,(dx,dy) in enumerate(((0,9),(1,14),(0,20),(2,25),(1,29))):
                c.px(e-1-dx if d<0 else e+dx,6+dy,P[2])
    c.outline(DWOOD,DWOOD[1])
    return c

def pillar():
    c=C(12,20); S=STONE
    c.rect(1,2,11,20,S[2]); c.hl(1,11,2,S[4]);
    for y in range(5,20,5): c.hl(1,11,y,S[1])
    c.outline(S,S[1]); return c

def lantern_big(lit=True):
    """The two old chiefs' festival lantern, both halves joined."""
    c=C(28,36); F=DWOOD; Pp=LANT if lit else PAPER
    c.vl(13,0,6,F[2]); c.vl(14,0,6,F[2])
    c.ellipse(2,5,26,33,Pp[3]); c.ellipse(5,8,22,29,Pp[4] if lit else Pp[3]);
    if lit: c.ellipse(9,12,18,25,(255,236,176))
    for x in (7,14,20): c.vl(x,7,32,F[2])
    c.vl(14,6,34,F[1])     # the seam where the halves meet
    c.hl(4,24,6,F[2]); c.hl(4,24,32,F[2]); c.rect(9,33,19,36,F[2])
    c.outline(F,F[1]); return c

def lantern_half(side='E', hung=False):
    """One half of the old lantern: frame bent, paper torn."""
    c=C(16,30 if hung else 24); F=DWOOD; Pp=PAPER; oy=6 if hung else 0
    if hung: c.vl(8,0,7,F[1])
    full=C(28,28); full.ellipse(0,0,28,28,Pp[3])
    for y in range(28):
        for x in range(14):
            sx=x if side=='W' else x+14
            if full.get(sx,y)[3]: c.px(x+(2 if side=='E' else 0),y+oy-2 if hung else y-4+2,Pp[3])
    rnd=random.Random(1 if side=='E' else 2)
    for _ in range(14):
        x,y=rnd.randrange(1,15),rnd.randrange(oy,oy+22)
        if c.get(x,y)[3] and c.get(x,y)[:3]==Pp[3]: c.px(x,y,(0,0,0,0))
    for x in ((4,10) if side=='E' else (5,11)): c.vl(x,oy,oy+21,F[2])
    c.vl(1 if side=='E' else 14,oy,oy+22,F[1])
    c.outline(F,F[1]); return c

def woodpile():
    c=C(40,28); W=PLANK
    for row,(y,n) in enumerate(((16,5),(9,4),(2,3))):
        for i in range(n):
            x=2+row*4+i*8
            c.ellipse(x,y,x+9,y+9,W[2]); c.ellipse(x+2,y+2,x+7,y+7,W[4]); c.px(x+4,y+4,W[2])
    c.outline(W,W[1]); drop_shadow(c,2,38,26,2); return c

def nail_chest():
    c=C(22,16); W=DWOOD
    c.rect(1,4,21,16,W[3]); c.rect(1,2,21,6,W[2]); c.hl(1,21,2,W[4]); c.vl(11,4,16,BRASS[3])
    c.px(10,8,BRASS[4]); c.hl(3,19,10,W[2]); c.outline(W,W[1]); return c

def rope_coil():
    c=C(16,12); R=CARD
    c.ellipse(1,2,15,12,R[2]); c.ellipse(3,3,13,10,R[3]); c.ellipse(5,4,11,8,R[2]); c.ellipse(6,5,10,7,R[1])
    for k in range(0,14,3): c.px(2+k,6+(k%2),R[4])
    c.outline(R,R[1]); return c

def fish_crate(full=True):
    c=C(18,14); W=PLANK
    c.rect(1,3,17,14,W[3]); c.hl(1,17,3,W[4]); c.hl(1,17,8,W[2]); c.vl(1,3,14,W[2]); c.vl(16,3,14,W[2])
    if full:
        for i,x in enumerate((3,8,12)):
            c.ellipse(x,1,x+5,5,METAL[4] if i%2 else METAL[3]); c.px(x+1,2,INK)
    c.outline(W,W[1]); return c

def market_stall():
    c=C(48,44); W=PLANK
    for x in (3,43): c.rect(x,10,x+3,42,W[2])
    for x in range(0,48):
        col=ROSE[3] if (x//6)%2 else CREAM[4]; c.vl(x,2,12,col); c.px(x,12,ROSE[2] if (x//6)%2 else CREAM[3])
    c.hl(0,48,2,ROSE[4])
    c.rect(2,28,46,36,W[3]); c.hl(2,46,28,W[4]); c.rect(2,36,46,40,W[2])
    c.outline(DWOOD,DWOOD[1]); drop_shadow(c,2,46,42,2); return c

def reeds(seed=0):
    rnd=random.Random(seed); c=C(16,20); L=REED
    for _ in range(5):
        x=rnd.randrange(2,14); h=rnd.randrange(8,17)
        for k in range(h): c.px(x+(1 if k>h*2//3 else 0),19-k,L[2] if k<4 else L[3])
        if rnd.random()<0.6: c.rect(x,19-h-2,x+2,19-h+2,DWOOD[2])
    c.outline(L,L[1]); return c

def boat():
    c=C(40,18); W=DWOOD
    c.ellipse(0,2,40,18,W[2]); c.ellipse(3,4,37,14,W[3]); c.ellipse(5,5,35,12,W[1])
    c.vl(20,5,12,W[3]); c.outline(W,W[1]); return c

def clothesline():
    c=C(48,30); W=PLANK
    for x in (2,44): c.rect(x,4,x+2,30,W[2])
    for x in range(3,45): c.px(x,6+int(2*math.sin((x-3)/41*math.pi)),CREAM[2])
    for x,col in ((10,ROSE),(20,LAV),(32,CREAM)): c.rect(x,8,x+7,17,col[3]); c.hl(x,x+7,8,col[4])
    c.outline(DWOOD,DWOOD[1]); return c

def knit_chair():
    c=C(18,22); W=PLANK
    c.rect(2,2,16,10,W[3]); c.hl(2,16,2,W[4]); c.rect(2,10,16,14,W[2]); c.vl(3,14,22,W[1]); c.vl(14,14,22,W[1])
    c.outline(W,W[1]); return c

def yarn_basket():
    c=C(14,10); c.ellipse(1,2,13,10,CARD[2]); c.ellipse(3,0,7,5,LAV[3]); c.ellipse(7,1,11,5,ROSE[3])
    c.outline(CARD,CARD[1]); return c

# ---------- buildings ----------
def east_chief_house():
    c=B.house(104,40,38,'plank',ROOFR,21); y=38
    B.door(c,46,y+16,12,18)
    B.window(c,14,y+8); B.window(c,76,y+8)
    c.vl(70,y+8,y+30,PLANK[1]); c.hl(66,74,y+8,METAL[2])   # a hammer and saw on the wall
    return B.finish(c,ROOFR)

def woodshed():
    c=C(72,60); W=PLANK
    rnd=random.Random(5)
    B.roof(c,0,72,0,26,SLATE,rnd)
    for x in (4,66): c.rect(x,24,x+3,58,DWOOD[2])
    c.rect(7,26,66,56,DWOOD[1])
    for row,(yy,n) in enumerate(((44,6),(36,5),(28,4))):
        for i in range(n):
            x=9+row*4+i*9
            c.ellipse(x,yy,x+10,yy+10,W[2]); c.ellipse(x+2,yy+2,x+8,yy+8,W[4])
    c.outline(DWOOD,DWOOD[1]); drop_shadow(c,2,70,58,3); return c

def west_chief_house(with_half=True):
    c=B.house(96,40,36,'stone',SLATE,22); y=36
    B.door(c,40,y+16)
    B.window(c,12,y+8); B.window(c,70,y+8)
    if with_half:
        h=lantern_half('W',hung=True); c.im.alpha_composite(h.im,(56,y-6))
    return B.finish(c,SLATE)

def granny_house():
    c=B.house(88,36,34,'plaster',ROOFG,23,chimney=True); y=34
    B.door(c,38,y+14)
    B.window(c,10,y+8); B.window(c,64,y+8)
    c.rect(62,y+19,78,y+22,PLANK[2]); c.px(66,y+18,ROSE[4]); c.px(70,y+18,LAV[4]); c.px(74,y+18,BRASS[4])
    return B.finish(c,ROOFG)

def knitter_house():
    c=B.house(80,34,32,'plank',ROOFR,24,chimney=False); y=32
    B.door(c,34,y+13)
    B.window(c,10,y+7); B.window(c,58,y+7)
    return B.finish(c,ROOFR)

def fisher_hut():
    c=B.house(72,32,30,'plank',SLATE,25,chimney=False); y=30
    B.door(c,30,y+12)
    B.window(c,8,y+6,10,9);
    for x in range(52,66,4): c.vl(x,y+4,y+14,METAL[3]); c.px(x,y+14,METAL[4])   # drying fish
    return B.finish(c,SLATE)

# ---------- item icons (16x16, like the others) ----------
def icon_moon_seed():
    c=C(16,16); M=MOON
    for (x,y) in ((3,7),(8,4),(9,10)):
        c.ellipse(x,y,x+5,y+5,M[3]); c.px(x+1,y+1,M[5]); c.px(x+3,y+3,M[2])
    c.outline(M,M[1]); c.px(13,2,(255,255,255)); c.px(2,13,(255,255,255)); return c

def icon_letter(kind):
    c=C(16,16); P=CREAM
    c.rect(1,4,15,13,P[4]); c.hl(1,15,12,CARD[2])
    for i in range(7): c.px(1+i,4+i*5//7,CARD[2]); c.px(14-i,4+i*5//7,CARD[2])
    if kind=='girl': c.ellipse(9,8,13,12,ROSE[3]); c.px(10,9,ROSE[5])      # little heart sticker
    else: c.rect(10,8,13,11,LAV[3]); c.px(11,9,LAV[5])                       # pressed flower
    c.outline(P,CARD[1]); return c

def icon_fish_crate():
    c=fish_crate(True); out=C(16,16); out.im.alpha_composite(c.im.resize((16,13),Image.NEAREST),(0,2)); return out

def icon_lamp_half(side):
    h=lantern_half(side); out=C(16,16); im=h.im.resize((11,16),Image.NEAREST); out.im.alpha_composite(im,(3 if side=='W' else 2,0)); return out

def icon_petal_unity():
    c=C(16,16); G=ramp(44,0.55,0.92,step=8)
    c.poly([(8,1),(13,7),(8,15),(3,7)],G[3]); c.poly([(8,3),(10,7),(8,12)],G[4]); c.vl(8,3,13,G[5])
    c.outline(G,G[1]); c.px(14,1,(255,255,255)); c.px(1,12,(255,255,255)); return c

if __name__=='__main__':
    items=[bridge(True),bridge(False),pillar(),lantern_big(True),lantern_big(False),lantern_half('E'),lantern_half('W',True),woodpile(),nail_chest(),rope_coil(),fish_crate(),market_stall(),reeds(),boat(),clothesline(),knit_chair(),yarn_basket()]
    S=3; W=sum(i.w*S+8 for i in items); H=max(i.h for i in items)*S
    sheet=Image.new('RGBA',(W,H),(110,150,90,255)); x=0
    for i in items: sheet.alpha_composite(i.im.resize((i.w*S,i.h*S),Image.NEAREST),(x,H-i.h*S)); x+=i.w*S+8
    sheet.save('out/pv_river_props.png')
    bl=[east_chief_house(),woodshed(),west_chief_house(),granny_house(),knitter_house(),fisher_hut()]
    W=sum(i.w*S+8 for i in bl); H=max(i.h for i in bl)*S
    sheet=Image.new('RGBA',(W,H),(110,150,90,255)); x=0
    for i in bl: sheet.alpha_composite(i.im.resize((i.w*S,i.h*S),Image.NEAREST),(x,H-i.h*S)); x+=i.w*S+8
    sheet.save('out/pv_river_buildings.png')
    ic=[icon_moon_seed(),icon_letter('girl'),icon_letter('granny'),icon_fish_crate(),icon_lamp_half('E'),icon_lamp_half('W'),icon_petal_unity()]
    sheet=Image.new('RGBA',(len(ic)*18,16),(80,80,90,255))
    for k,i in enumerate(ic): sheet.alpha_composite(i.im,(k*18,0))
    sheet.resize((sheet.width*6,96),Image.NEAREST).save('out/pv_river_icons.png')
    wt=Image.new('RGBA',(16*16,32),(110,150,90,255))
    for code in range(16):
        if code: wt.alpha_composite(water_tile(code).im,(code*16,0)); wt.alpha_composite(water_tile(code,True).im,(code*16,16))
    wt.resize((wt.width*3,96),Image.NEAREST).save('out/pv_water.png')
