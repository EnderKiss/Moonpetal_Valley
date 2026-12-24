# Outdoor terrain tiles (16x16): grass variants, dirt path via dual-grid marching squares.
import random, math
from kit import *
from PIL import Image
random.seed(7)
GRASS = ramp(98, 0.46, 0.62, step=9)
DIRT  = ramp(30, 0.36, 0.78, step=8)
T=16

def grass(v):
    c=C(T,T); rnd=random.Random(v*31+5)
    c.rect(0,0,T,T,GRASS[3])
    # a few tufts: light tips over a dark root
    n={0:2,1:3,2:4,3:3}[v]
    for _ in range(n):
        x,y=rnd.randrange(1,T-2),rnd.randrange(2,T-1)
        c.px(x,y,GRASS[2]); c.px(x+1,y,GRASS[2])
        c.px(x,y-1,GRASS[4]); c.px(x+1,y-2,GRASS[4]); c.px(x+2,y-1,GRASS[4])
    for _ in range(4):
        x,y=rnd.randrange(T),rnd.randrange(T); c.px(x,y,GRASS[2] if rnd.random()<0.5 else GRASS[4])
    if v==3:   # tiny wild flowers
        for _ in range(2):
            x,y=rnd.randrange(2,T-2),rnd.randrange(3,T-2)
            col=rnd.choice([CREAM[5],LAV[4],BRASS[4]]); c.px(x,y,col); c.px(x,y+1,GRASS[2])
    return c

def path_mask(code, S=64):
    """code bits: 1=TL,2=TR,4=BL,8=BR corner is dirt. Returns SxS float mask (blobby rounded)."""
    import numpy as np
    m=np.zeros((S,S))
    corners={1:(0,0),2:(S,0),4:(0,S),8:(S,S)}
    yy,xx=np.mgrid[0:S,0:S]+0.5
    field=np.zeros((S,S))
    for bit,(cx,cy) in corners.items():
        if code&bit:
            d=np.hypot(xx-cx,yy-cy)/S
            field+=np.exp(-(d/0.55)**2*1.0)*1.6
    # wobble so edges look organic but tile seamlessly (depends only on position inside tile edges symmetric)
    return field

def path_tile(code):
    import numpy as np
    S=64
    f=path_mask(code,S)
    th=0.62
    inside=f>th
    # downsample to 16x16 with majority
    small=inside.reshape(T,4,T,4).mean(axis=(1,3))>0.5
    c=C(T,T); rnd=random.Random(code*13+1)
    for y in range(T):
        for x in range(T):
            if small[y,x]:
                c.px(x,y,DIRT[3])
    # edge shading: pixel above-left of edge darker (rim of grass casting shadow on dirt top edge)
    src=c.im.copy().load()
    for y in range(T):
        for x in range(T):
            if src[x,y][3]==0: continue
            up = y==0 and False or (y>0 and src[x,y-1][3]==0)
            dn = y<T-1 and src[x,y+1][3]==0
            lf = x>0 and src[x-1,y][3]==0
            rt = x<T-1 and src[x+1,y][3]==0
            if up or lf or rt: c.px(x,y,DIRT[2])
            elif dn: c.px(x,y,DIRT[4])
    # pebbles
    for _ in range(3):
        x,y=rnd.randrange(1,T-1),rnd.randrange(1,T-1)
        if c.get(x,y)[3] and c.get(x,y)[:3]==DIRT[3] and c.get(x+1,y)[:3]==DIRT[3]:
            c.px(x,y,DIRT[4]); c.px(x,y+1,DIRT[2]) if c.get(x,y+1)[:3]==DIRT[3] else None
    return c

if __name__=='__main__':
    import os; os.makedirs('out/tiles',exist_ok=True)
    for v in range(4): grass(v).save(f'out/tiles/tile_grass_{v}.png')
    for code in range(1,16): path_tile(code).save(f'out/tiles/tile_path_{code}.png')
    # preview: a little map
    import numpy as np
    W,H=20,12; dirt=np.zeros((H+1,W+1),bool)
    for y in range(H+1):
        for x in range(W+1):
            if 8<=x<=10 or (5<=y<=6 and x>=3): dirt[y,x]=True
    pv=Image.new('RGBA',(W*T,H*T))
    for y in range(H):
        for x in range(W):
            pv.alpha_composite(grass(random.choice([0,0,1,2,3])).im,(x*T,y*T))
            code=(1 if dirt[y,x] else 0)|(2 if dirt[y,x+1] else 0)|(4 if dirt[y+1,x] else 0)|(8 if dirt[y+1,x+1] else 0)
            if code: pv.alpha_composite(path_tile(code).im,(x*T,y*T))
    pv.resize((W*T*3,H*T*3),Image.NEAREST).save('out/pv_terrain.png')
