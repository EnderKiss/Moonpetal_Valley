# A small plank footbridge carrying a north-south road over a stream, drawn as 4x3 ground tiles
# (tile_bridge_dry_{col}_{row}) so people walk on it like on the road. The two middle columns are the deck
# (walkable, the ditch is cleared under them by vframe.Frame.bridge); the outer columns hold the handrails.
# 3/4 view, light from the top-left:
#   - fieldstone footings on both banks carry the rail posts; the boards rest on two side beams whose east
#     face shows dark, the west one catches the light;
#   - two pairs of piles stand in the water along the sides, with a pale ring where they meet the water;
#   - handrails: square posts with a lit cap, a top rail and a lower rail; the west rail shades the deck;
#   - the deck and the east rail throw a shadow east onto the water.
#   Withered (dry): grey dusty boards, one board gone (water shows through), a cracked board, the east top
#   rail snapped between two posts, moss on the footings.
# Run from Tools/ArtScripts: python vbridge.py -> out/Valley/Shared/Tiles/tile_bridge_dry_*.png + out/pv_bridge.png
import os, random
from PIL import Image
from kit import *
from vprops import PLANK

T=16
W,H=4*T,3*T
WOODB=wither(PLANK,0.45)                   # weathered boards, a little grey with dust
BEAM=wither(DWOOD,0.35)
STONEB=wither(ramp(30,0.20,0.66,step=8),0.2)
MOSSB=ramp(80,0.35,0.50,step=8)
SHADE=(30,26,30)
X0,X1=16,47                                # deck, inclusive (the two middle tile columns)
Y0,Y1=3,45                                 # deck rows Y0..Y1-1, resting on both banks
RISE=7                                     # rail height

def stone(c, x0, y0, wd, ht, moss=False):
    """A squared fieldstone, lit top-left, own dark rim bottom-right."""
    S=STONEB
    c.rect(x0,y0,x0+wd,y0+ht,S[2]); c.hl(x0,x0+wd,y0,S[4]); c.vl(x0,y0,y0+ht,S[3])
    c.hl(x0,x0+wd,y0+ht-1,S[0]); c.vl(x0+wd-1,y0+1,y0+ht,S[1])
    c.px(x0,y0,S[3]); c.px(x0+wd-1,y0,S[3])                         # rounded corners
    if moss: c.px(x0+1,y0,MOSSB[3]); c.px(x0+2,y0,MOSSB[4]); c.px(x0+1,y0+1,MOSSB[2])

def bridge():
    c=C(W,H); rnd=random.Random(11)
    # shadow on the water east of the deck
    for y in range(Y0+4,Y1-2):
        for k,a in enumerate((130,90,45)): c.px(X1+6+k,y,SHADE+(a,))
    # piles in the water along both sides, with a pale ring at the waterline
    for py in (Y0+13,Y1-14):
        for px_ in (X0-3,X1+1):
            c.rect(px_,py,px_+3,py+7,BEAM[1]); c.vl(px_,py,py+7,BEAM[2] if px_<X0 else BEAM[1]); c.vl(px_+2,py,py+7,BEAM[0])
            for k in range(-1,5): c.px(px_+k,py+7,(214,222,206,170) if k%2==0 else (190,204,190,120))
            c.px(px_-1,py+6,(214,222,206,120)); c.px(px_+4,py+6,(214,222,206,120))
    # side beams under the boards
    c.rect(X0-2,Y0+1,X0,Y1,BEAM[2]); c.vl(X0-2,Y0+1,Y1,BEAM[3])
    c.rect(X1+1,Y0+1,X1+3,Y1,BEAM[0]); c.vl(X1+1,Y0+1,Y1,BEAM[1])
    # boards, 4 px each: lit top row, body, dark gap
    gone=5; cracked=8
    for i,y in enumerate(range(Y0,Y1,4)):
        tone=(2,3,2,3,3,2,3,2,2,3,3)[i%11]
        l=X0-(rnd.random()<0.4); r=X1+(rnd.random()<0.4)
        if i==gone:                                                   # a missing board: water below, beams showing
            c.rect(X0,y,X1+1,y+4,(58,74,70)); c.hl(X0,X1+1,y,(40,52,50))
            for k in range(X0+3,X1-2,7): c.px(k,y+2,(150,170,160))
            c.rect(X0-2,y,X0,y+4,BEAM[2]); c.rect(X1+1,y,X1+3,y+4,BEAM[0])
            continue
        c.hl(l,r+1,y,WOODB[tone+1]); c.rect(l,y+1,r+1,y+3,WOODB[tone]); c.hl(l,r+1,y+3,WOODB[0])
        c.px(l,y+1,WOODB[tone+1]); c.px(r,y+2,WOODB[tone-1])             # rounded board ends
        if rnd.random()<0.7:                                          # grain
            gx=rnd.randrange(l+5,r-8); c.hl(gx,gx+rnd.randrange(3,7),y+2,WOODB[tone-1])
        if i==cracked: c.hl(X0+9,X0+18,y+1,WOODB[0]); c.px(X0+18,y+2,WOODB[0])
        for nx in (X0,X1): c.px(nx,y+1,BEAM[0])                       # nail heads over the beams
        if rnd.random()<0.25:                                         # dust in the gap
            c.px(rnd.randrange(l+2,r-2),y+3,WOODB[2])
    for y in range(Y0+1,Y1-1):                                        # the west rail's shadow on the deck
        if c.get(X0+1,y)[3]: c.px(X0+1,y,WOODB[1]); c.px(X0+2,y,WOODB[min(2,1+(y%4!=0))])
    # fieldstone footings on both banks, under the end posts
    for (x,y) in ((X0-8,Y0-1),(X1+1,Y0-1),(X0-8,Y1-6),(X1+1,Y1-6)):
        stone(c,x,y,8,6,moss=(x<X0 and y<Y0+4))
    stone(c,X0-12,Y1-3,5,4); stone(c,X1+8,Y0+1,4,4,moss=True)          # loose stones beside them
    # handrails: square posts with a lit cap, a top rail and a lower rail
    for side,rx in (('w',X0-6),('e',X1+3)):
        lit=side=='w'
        cap,body,face=(BEAM[4],BEAM[3],BEAM[1]) if lit else (BEAM[3],BEAM[2],BEAM[0])
        posts=(Y0+2,(Y0+Y1)//2,Y1-3)
        for i,py in enumerate(posts):                                 # posts (py = foot)
            c.rect(rx,py-RISE,rx+3,py+1,body); c.vl(rx+2,py-RISE,py+1,face); c.vl(rx,py-RISE,py+1,cap if lit else body)
            c.hl(rx,rx+3,py-RISE-1,cap); c.px(rx+1,py-RISE-2,cap)
            c.px(rx+3,py,SHADE+(120,)); c.px(rx+3,py+1,SHADE+(60,))
        for seg,(a,b) in enumerate(zip(posts,posts[1:])):
            broken=(side=='e' and seg==1)
            top_a,top_b=a-RISE,b-RISE
            if broken:                                                # the east top rail snapped: two stubs, one hanging
                c.rect(rx,top_a,rx+3,top_a+6,body); c.px(rx+1,top_a+6,face)
                c.rect(rx,top_b-5,rx+3,top_b,body); c.vl(rx+2,top_b-5,top_b,face)
                for k in range(5): c.px(rx+3+(k>2),top_b-4+k*2,face)   # the broken end dangling outward
            else:
                c.rect(rx,top_a,rx+3,top_b,body); c.vl(rx,top_a,top_b,cap if lit else body); c.vl(rx+2,top_a,top_b,face)
            mid=RISE//2                                               # lower rail, slightly behind
            c.vl(rx+1,a-mid,b-mid,face)
    return c

def tiles():
    im=bridge().im
    return {f'tile_bridge_dry_{tx}_{ty}':im.crop((tx*T,ty*T,tx*T+T,ty*T+T)) for ty in range(3) for tx in range(4)}

if __name__=='__main__':
    out='out/Valley/Shared/Tiles'; os.makedirs(out,exist_ok=True)
    for name,im in tiles().items(): im.save(f'{out}/{name}.png')
    b=bridge().im; pv=Image.new('RGBA',(W+16,H+16),(80,104,98,255)); pv.alpha_composite(b,(8,8))
    pv.resize((pv.width*8,pv.height*8),Image.NEAREST).save('out/pv_bridge.png')
    print('bridge: 12 tiles')
