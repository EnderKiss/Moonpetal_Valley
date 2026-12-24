# Valley ground tiles (16x16), each in a dry (withered) and a fresh (revived) version.
# Names pair up by state so the game can swap a whole set: tile_<kind>_dry_* <-> tile_<kind>_fresh_*.
#   grass_{state}_{0..3}      plain ground
#   road_{state}_{1..15}      dirt road, dual-grid autotile (bits 1=TL 2=TR 4=BL 8=BR corner is road)
#   ditch_{state}_{1..15}     irrigation ditch, same autotile; dry = cracked mud, fresh = water
#   ledge_{state}_{l,m,r}     terrace / slope edge: grass lip on top, earth face below (solid layer)
#   field_{state}_{0..2}      tilled terrace soil
# Run from Tools/ArtScripts: python vterrain.py  ->  out/Valley/Shared/Tiles + out/pv_valley_tiles.png
import os, random
import numpy as np
from PIL import Image
from kit import *
from terrain import GRASS, DIRT, path_mask
T=16
STATES=('dry','fresh')
OUT='out/Valley/Shared/Tiles'

DRYDIRT=wither(DIRT,0.6)
SOIL=ramp(22,0.48,0.46,step=8)
DRYSOIL=wither(SOIL,0.8)
def dirt_of(state): return DRYDIRT if state=='dry' else DIRT
def grass_of(state): return STRAW if state=='dry' else GRASS

# ---------------------------------------------------------------- grass
def grass(v, state):
    G=grass_of(state); c=C(T,T); rnd=random.Random(v*31+(5 if state=='fresh' else 9))
    c.rect(0,0,T,T,G[3])
    if v>=4:   # calm, nearly flat ground for the quiet zones between clusters
        for _ in range(3 if v==4 else 2):
            x,y=rnd.randrange(T),rnd.randrange(T); c.px(x,y,G[2] if rnd.random()<0.6 else G[4])
        return c
    n={0:2,1:3,2:4,3:3}[v]
    for _ in range(n):   # tufts: light tips over a dark root
        x,y=rnd.randrange(1,T-2),rnd.randrange(2,T-1)
        c.px(x,y,G[2]); c.px(x+1,y,G[2])
        c.px(x,y-1,G[4]); c.px(x+1,y-2,G[4]); c.px(x+2,y-1,G[4])
    for _ in range(4):
        x,y=rnd.randrange(T),rnd.randrange(T); c.px(x,y,G[2] if rnd.random()<0.5 else G[4])
    if state=='dry':
        D=DRYDIRT
        for _ in range(2 if v<2 else 3):   # bare patches showing through
            x,y=rnd.randrange(1,T-3),rnd.randrange(1,T-2)
            c.px(x,y,D[3]); c.px(x+1,y,D[3]); c.px(x,y+1,D[2])
        if v==3:   # dead stalks
            for _ in range(2):
                x,y=rnd.randrange(2,T-2),rnd.randrange(5,T-1)
                c.vl(x,y-2,y+1,G[1]); c.px(x,y-3,G[4])
    elif v==3:     # tiny wild flowers
        for _ in range(2):
            x,y=rnd.randrange(2,T-2),rnd.randrange(3,T-2)
            col=rnd.choice([CREAM[5],LAV[4],BRASS[4]]); c.px(x,y,col); c.px(x,y+1,GRASS[2])
    return c

# ---------------------------------------------------------------- shared autotile helpers
def mask(code, th):
    f=path_mask(code,64)
    return (f>th).reshape(T,4,T,4).mean(axis=(1,3))>0.5

def crack(c, rnd, D, cells, n):
    """Thin branching cracks on the given (x,y) cells only."""
    cells=set(cells)
    for _ in range(n):
        if not cells: return
        x,y=rnd.choice(sorted(cells))
        for _ in range(rnd.randrange(3,6)):
            if (x,y) not in cells: break
            c.px(x,y,D[2])
            x+=rnd.choice((-1,0,1)); y+=rnd.choice((-1,1,1))

# ---------------------------------------------------------------- road
def road(code, state):
    D=dirt_of(state); inside=mask(code,0.62); c=C(T,T); rnd=random.Random(code*13+(1 if state=='fresh' else 4))
    for y in range(T):
        for x in range(T):
            if inside[y,x]: c.px(x,y,D[3])
    src=c.im.copy().load()
    inner=[]
    for y in range(T):
        for x in range(T):
            if src[x,y][3]==0: continue
            up=y>0 and src[x,y-1][3]==0; dn=y<T-1 and src[x,y+1][3]==0
            lf=x>0 and src[x-1,y][3]==0; rt=x<T-1 and src[x+1,y][3]==0
            if up or lf or rt: c.px(x,y,D[2])
            elif dn: c.px(x,y,D[4])
            elif 1<=x<T-1 and 1<=y<T-1: inner.append((x,y))
    if state=='dry' and code%3==0:   # not every tile, so the cracks do not repeat in a grid
        crack(c,rnd,D,inner,1)
    for _ in range(3):   # pebbles
        x,y=rnd.randrange(1,T-1),rnd.randrange(1,T-1)
        if c.get(x,y)[3] and c.get(x,y)[:3]==D[3] and c.get(x+1,y)[:3]==D[3]:
            c.px(x,y,D[4])
            if c.get(x,y+1)[:3]==D[3]: c.px(x,y+1,D[2])
    return c

# ---------------------------------------------------------------- ditch
def ditch(code, state):
    """Sunken channel: a ring of bank (road dirt) around a bed; the bed's top rim sits in shadow."""
    D=dirt_of(state); bank=mask(code,0.62); bed=mask(code,1.0)
    c=C(T,T); rnd=random.Random(code*7+(3 if state=='fresh' else 8))
    B=wither(SOIL,0.5) if state=='dry' else WATER
    for y in range(T):
        for x in range(T):
            if bed[y,x]: c.px(x,y,B[3] if state=='fresh' else B[2])
            elif bank[y,x]: c.px(x,y,D[2] if (y>0 and not bank[y-1,x]) else D[3])
    # Water continues past the tile edge when both corners on that edge are ditch.
    open_top=(code&3)==3; open_bottom=(code&12)==12
    cells=[]
    def bed_at(x,y):
        if 0<=x<T and 0<=y<T: return bed[y,x]
        if y<0: return open_top and 0<=x<T and bed[0,x]
        if y>=T: return open_bottom and 0<=x<T and bed[T-1,x]
        return True                                         # past a side edge: the channel goes on
    if state=='dry':
        # sunken dry stream: the north bank face is in shadow, the south bank face catches the light,
        # the bed is pale cracked mud with a few pebbles
        BED=tuple(int(B[3][i]*0.8+B[2][i]*0.2) for i in range(3))     # darker and cooler than the road dirt
        for y in range(T):
            for x in range(T):
                if not bed[y,x]: continue
                up=next((k for k in range(1,4) if not bed_at(x,y-k)),None)       # rows below the north bank
                dn=next((k for k in range(1,3) if not bed_at(x,y+k)),None)       # rows above the south bank
                if up==1: c.px(x,y,D[0])
                elif up==2: c.px(x,y,B[1])
                elif up==3: c.px(x,y,B[2])
                elif dn==1: c.px(x,y,D[3])
                elif dn==2: c.px(x,y,D[2])
                else: c.px(x,y,BED); cells.append((x,y))
        if code!=15:                                         # the full tile repeats along the stream: keep it plain
            crack(c,rnd,B,cells,1)
            for _ in range(1):                               # a pebble: lit top, dark base
                if not cells: break
                x,y=rnd.choice(cells)
                if (x+1,y) in cells and (x,y+1) in cells:
                    c.px(x,y,D[4]); c.px(x+1,y,D[3]); c.px(x,y+1,B[1])
        for y in range(T):                                   # the bank lip: dry grass hangs over the north edge
            for x in range(T):
                if bank[y,x] and not bed[y,x] and bed_at(x,y+1) and rnd.random()<0.25: c.px(x,y,STRAW[1])
        return c
    for y in range(T):
        for x in range(T):
            if not bed[y,x]: continue
            if (y==0 and not open_top) or (y>0 and not bed[y-1,x]): c.px(x,y,B[1])        # shadow under the near bank
            elif (y==T-1 and not open_bottom) or (y<T-1 and not bed[y+1,x]): c.px(x,y,B[4] if state=='fresh' else B[3])
            else: cells.append((x,y))
    if state=='dry':
        crack(c,rnd,B,cells,2)
    else:
        for _ in range(3):   # glints
            if not cells: break
            x,y=rnd.choice(cells); c.px(x,y,WATER[5])
            if (x+1,y) in cells: c.px(x+1,y,WATER[4])
    return c

# ---------------------------------------------------------------- ledge
def ledge(part, state):
    G=grass_of(state); D=dirt_of(state); c=C(T,T); rnd=random.Random(ord(part)+(0 if state=='fresh' else 50))
    c.rect(0,0,T,4,G[3]); c.hl(0,T,0,G[4]); c.hl(0,T,3,G[2])
    c.rect(0,4,T,13,D[2]); c.hl(0,T,4,D[1])               # the lip's shadow on the face
    for y in (7,10):                                        # strata
        for x in range(T):
            if (x+y*3)%7<4: c.px(x,y,D[1])
            elif (x+y)%5==0: c.px(x,y,D[3])
    c.hl(0,T,12,D[1])
    for x in range(T):                                      # soft shadow on the ground below
        c.px(x,13,(28,22,34,90)); c.px(x,14,(28,22,34,45))
    for _ in range(3):                                      # hanging blades or dead roots
        x=rnd.randrange(1,T-1)
        c.px(x,4,G[2]); c.px(x,5,G[1] if state=='fresh' else D[0])
    if part=='l':
        for y in range(0,13): c.px(0,y,G[2] if y<4 else D[0])
        for y in range(13,15): c.px(0,y,(0,0,0,0))
    if part=='r':
        for y in range(0,13): c.px(T-1,y,G[1] if y<4 else D[0])
        for y in range(13,15): c.px(T-1,y,(0,0,0,0))
    return c

# ---------------------------------------------------------------- decor (transparent overlays, placed in clusters)
def _tuft(c, x, y, G, tall, seed=0):
    """A clump of blades fanning out from the root: short dark blades behind, long lit blades in front that
    curve outward, lit tips on the left, a soft shadow to the south-east; tall dry clumps carry seed heads."""
    rnd=random.Random(seed*31+x*7+y)
    for k in range(-2,6): c.px(x+k,y+1,(30,20,30,60 if k in (-2,5) else 90))
    n=7 if tall else 5
    blades=[]
    for i in range(n):
        u=i/(n-1)*2-1                                       # -1 (left) .. 1 (right)
        h=int(round((3+tall*2)*(1-0.45*abs(u))+rnd.choice((0,0,1))))+1
        blades.append((u,h,i%2))
    blades.sort(key=lambda b:b[2])                          # back blades first, front blades over them
    for u,h,front in blades:
        bx=x+1+round(u*1.6)
        for k in range(1,h+1):
            t=k/h; dx=round(u*(t*t)*2.2)                    # blades bow outward toward the tip
            col=G[1] if k==1 else G[2] if t<0.6 else G[3] if (u>0.2 or not front) else G[4]
            if k==h and u<0.3 and front: col=G[5]
            c.px(bx+dx,y-k+1,col)
    if tall and G[0][0]>G[0][1]:                            # dry: a couple of drooping seed heads
        for u in (-0.6,0.5):
            hx=x+1+round(u*1.6)+round(u*2.2); hy=y-(3+2)-1
            c.px(hx,hy,G[4]); c.px(hx+(1 if u>0 else -1),hy+1,G[3])
def _pebble(c, x, y, R, w):
    for k in range(w): c.px(x+k,y,R[3]); c.px(x+k,y+1,R[2])
    c.px(x,y,R[4]); c.px(x+w-1,y+1,R[1])
    for k in range(1,w+1): c.px(x+k,y+2,(30,20,30,70))
def decor(family, v, state):
    G=grass_of(state); D=dirt_of(state); c=C(T,T)
    rnd=random.Random(sum(map(ord,family))*7+v*13+(7 if state=='fresh' else 3))
    from pal import STONE_DUST
    if family=='tuft':
        spots=[(3,9),(9,13),(10,7),(2,15)][:2+v]
        for j,(x,y) in enumerate(spots): _tuft(c,x+rnd.randrange(-1,2),y+rnd.randrange(-1,2),G,rnd.random()<0.5,v*5+j)
    elif family=='pebble':
        for x,y,w in [(3,5,3),(9,9,2),(5,12,2),(11,4,2)][:2+v]: _pebble(c,x,y,STONE_DUST,w)
    elif family=='rpebble':
        for x,y,w in [(3,6,2),(10,4,2),(7,11,3)][:2+v]: _pebble(c,x,y,D,w)
    elif family=='leaf':
        L=wither(TERRA,0.5) if state=='dry' else GREEN
        for _ in range(4+v):
            x,y=rnd.randrange(1,T-3),rnd.randrange(2,T-2)
            c.px(x,y,L[3]); c.px(x+1,y,L[4] if rnd.random()<0.5 else L[2]); c.px(x,y+1,L[1])
    elif family=='flower':
        for _ in range(3+v):
            x,y=rnd.randrange(2,T-2),rnd.randrange(4,T-1)
            c.px(x,y,G[1]); c.px(x,y-1,G[2])
            if state=='dry': c.px(x,y-2,wither(TERRA,0.7)[1]); c.px(x+1,y-2,wither(TERRA,0.7)[2])
            else:
                col=rnd.choice([CREAM,LAV,BRASS,ROSE]); c.px(x,y-2,col[4]); c.px(x+1,y-2,col[3]); c.px(x,y-3,col[5])
    return c
DECOR={'tuft':3,'pebble':2,'rpebble':2,'leaf':2,'flower':2}

# ---------------------------------------------------------------- field
def field(v, state):
    S=DRYSOIL if state=='dry' else SOIL; c=C(T,T); rnd=random.Random(v*17+(2 if state=='fresh' else 6))
    shade=[S[1],S[2],S[3],S[4]]
    for y in range(T):
        c.hl(0,T,y,shade[y%4])
    if state=='dry':
        cells=[(x,y) for y in range(T) for x in range(T) if y%4==2]
        crack(c,rnd,S,cells,1)
        for _ in range(1+v):   # weeds poking out
            x,y=rnd.randrange(1,T-1),rnd.randrange(0,4)*4+3
            c.px(x,y,STRAW[3]); c.px(x,y-1,STRAW[4]); c.px(x+1,y-1,STRAW[2])
    else:
        for row in range(4):   # sprouts along each ridge
            for _ in range(1 if v==0 else 2):
                x=rnd.randrange(1,T-1); y=row*4+3
                c.px(x,y-1,GREEN[3]); c.px(x-1,y-2,GREEN[4]); c.px(x+1,y-2,GREEN[4])
    return c

# ---------------------------------------------------------------- export + preview
def export():
    os.makedirs(OUT,exist_ok=True)
    tiles={}
    for s in STATES:
        for v in range(6): tiles[f'tile_grass_{s}_{v}']=grass(v,s)
        for fam,n in DECOR.items():
            for v in range(n): tiles[f'tile_decor_{s}_{fam}_{v}']=decor(fam,v,s)
        for code in range(1,16):
            tiles[f'tile_road_{s}_{code}']=road(code,s)
            tiles[f'tile_ditch_{s}_{code}']=ditch(code,s)
        for p in 'lmr': tiles[f'tile_ledge_{s}_{p}']=ledge(p,s)
        for v in range(3): tiles[f'tile_field_{s}_{v}']=field(v,s)
    for name,c in tiles.items(): c.save(f'{OUT}/{name}.png')
    return tiles

def preview(tiles):
    W,H=22,14
    def corners(fn):
        g=np.zeros((H+1,W+1),bool)
        for y in range(H+1):
            for x in range(W+1): g[y,x]=fn(x,y)
        return g
    road_g=corners(lambda x,y: 9<=x<=11 or (3<=y<=4 and x<=10))
    ditch_g=corners(lambda x,y: 14<=x<=15 and y>=6)
    def code(g,x,y): return (1 if g[y,x] else 0)|(2 if g[y,x+1] else 0)|(4 if g[y+1,x] else 0)|(8 if g[y+1,x+1] else 0)
    rnd=random.Random(3)
    pv=Image.new('RGBA',(W*T*2+T,H*T),(20,18,26,255))
    for i,s in enumerate(STATES):
        ox=i*(W*T+T)
        for y in range(H):
            for x in range(W):
                im=Image.new('RGBA',(T,T)); im.alpha_composite(tiles[f'tile_grass_{s}_{rnd.choice([0,0,1,2,3])}'].im)
                if 17<=x<=20 and 7<=y<=12: im.alpha_composite(tiles[f'tile_field_{s}_{(x+y)%3}'].im)
                if y==6 and 16<=x<=21: im.alpha_composite(tiles[f'tile_ledge_{s}_'+('l' if x==16 else 'r' if x==21 else 'm')].im)
                cd=code(road_g,x,y)
                if cd: im.alpha_composite(tiles[f'tile_road_{s}_{cd}'].im)
                cd=code(ditch_g,x,y)
                if cd: im.alpha_composite(tiles[f'tile_ditch_{s}_{cd}'].im)
                pv.alpha_composite(im,(ox+x*T,y*T))
    pv.resize((pv.width*3,pv.height*3),Image.NEAREST).save('out/pv_valley_tiles.png')

if __name__=='__main__':
    preview(export())
