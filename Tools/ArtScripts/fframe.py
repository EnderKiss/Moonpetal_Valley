# Shared by the three forest frame layouts (forest_<frame>_map.py), which are built like the valley frames
# (vframe.Frame) but at night: dark blue-green floor, cool rock cliffs, the valley's redrawn trees tinted
# toward night blue. Running this file redraws the forest's own props into out/Forest/Props
# (needs out/Valley/Shared/Props from vlprops.py for the trees, bushes, rock and signpost).
# Exits must match the C# area classes (Assets/Editor/Forest*Area.cs).
import os
from PIL import Image
from vframe import *
from pal import ramp
from vground import NIGHT_GRASS
import fprops as F

FOREST='Forest'
ROCK=ramp(225,0.14,0.55,step=6)                                    # cliff faces: the same cool rock as the ruins
TREES=[f'tree_oak_night_{i}' for i in range(3)]+[f'tree_pine_night_{i}' for i in (0,1,1)]
UNDER=['bush_night_0','bush_night_1','bush_night_2','rock_night','mushroom_0','mushroom_1','mushroom_2','mushroom_0','mushroom_1']
TREE_COL=[10,6,0,2]

def frame(id, W, H, seed):
    f=Frame(id, W, H, seed=seed, region=FOREST, state='night')
    f.bake=True                                                    # the game uses the painted ground (LevelBuilder 'ground')
    f.decorated=False                                              # no overlay tiles: the night floor is painted whole
    f.stone=ROCK; f.tuft=NIGHT_GRASS                               # vcliff: rock faces and the tufts at their feet
    return f

def cell(cx, cy):
    """Bottom-centre of a tile, in map pixels."""
    return cx*T+8, (cy+1)*T

def woods(f, clearings, extra=()):
    """Dense trees everywhere except inside the clearings (ellipses cx, cy, rx, ry in tiles), on or beside
    the paths, on the cliffs, around props already placed and around markers. extra: trees inside the clearings (cells)."""
    W,H=f.W*T,f.H*T; first=len(f.props); trees=[]; F_=f.faces()
    def open_(px,py):
        return any(((px/T-cx)/rx)**2+((py/T-cy)/ry)**2<1 for cx,cy,rx,ry in clearings)
    def taken(px,py):
        tx,ty=px//T,py//T
        for dy in (-1,0,1):
            for dx in (-1,0,1):
                x,y=min(f.W,max(0,tx+dx)),min(f.H,max(0,ty+dy))
                if f.road[y][x] or (x,y) in F_ or (x,y+1) in F_: return True
        if any(abs(p['x']-px)<26 and abs(p['y']-py)<22 for p in f.props[:first]): return True
        if any(abs(m['x']-px)<max(32,m['w']) and abs(m['y']-py)<max(32,m['h'])+16 for m in f.markers): return True
        return any(abs(ox-px)<18 and abs(oy-py)<16 for ox,oy in trees)
    def plant(px,py):
        trees.append((px,py)); f.prop(f'Tree{len(f.props)}',f.rnd.choice(TREES),px,py,TREE_COL)
    for y in range(24,H+20,20):
        for x in range(0,W+10,22):
            px,py=min(W-2,max(2,x+f.rnd.randrange(-6,7))),min(H,y+f.rnd.randrange(-5,6))
            if not open_(px,py) and not taken(px,py): plant(px,py)
    for cx,cy in extra: plant(*cell(cx,cy))

def blooms(f, cells):
    """Where Moonpetals come up along the path once the ancient flower blooms (bloom_<i> markers)."""
    for i,(cx,cy) in enumerate(cells): f.mark(f'bloom_{i}',*cell(cx,cy))

def night(im):
    """A daytime sprite pushed toward night blue-green."""
    im=im.convert('RGBA'); px=im.load()
    for y in range(im.height):
        for x in range(im.width):
            r,g,b,a=px[x,y]
            if a: px[x,y]=(int(r*0.62),int(g*0.72),min(255,int(b*0.85+18)),a)
    return im

def export_props():
    d=f'out/{FOREST}/Props'; os.makedirs(d,exist_ok=True)
    items={'boulder':F.boulder(),'fallen_log':F.fallen_log(),'moonstone':F.moonstone(),'moonstone_lit':F.moonstone(True),
           'moon_pool':F.moon_pool(),'mist_wall':F.mist_wall(56),'pillar':F.ruin_pillar(),'pillar_broken':F.ruin_pillar(True),
           'ancient_flower':F.ancient_flower(),'ancient_flower_bloom':F.ancient_flower(True),
           'moon_tree_dead':F.moon_tree(),'moon_tree_alive':F.moon_tree(True)}
    items.update({f'mushroom_{i}':F.mushroom(i) for i in range(3)})
    items.update({f'mirror_{k}':F.mirror(k) for k in 'NESW'})
    items.update({f'mural_{i}':F.mural(i) for i in range(4)})
    items.update({f'petals_{i}':F.bloom_petals(i) for i in range(3)})
    for k,c in items.items(): c.im.save(f'{d}/{k}.png')
    # the valley's redrawn trees, bushes, rock and signpost, at night
    src={f'tree_oak_night_{i}':f'tree_oak_fresh_{i}' for i in range(3)}
    src.update({f'tree_pine_night_{i}':f'tree_pine_fresh_{i}' for i in range(2)})
    src.update({f'bush_night_{i}':f'bush_fresh_{i}' for i in range(3)})
    src.update({'rock_night':'rock_fresh','signpost_night':'signpost_fresh'})
    for k,v in src.items(): night(Image.open(f'{SHARED}/Props/{v}.png')).save(f'{d}/{k}.png')
    print(len(items)+len(src),'forest props')

if __name__=='__main__':
    export_props()
