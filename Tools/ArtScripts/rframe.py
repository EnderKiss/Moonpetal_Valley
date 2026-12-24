# Shared by the five river frame layouts (river_<frame>_map.py), which are built like the valley frames
# (vframe.Frame) but green instead of withered. Running this file redraws the river's own props into
# out/River/Props; trees, bushes, rocks and signposts come from the valley's shared props.
# Exits must match the C# area classes (Assets/Editor/River*Area.cs).
import os
from vframe import *
import rprops as R, vprops as P

RIVER='River'
TREES=[f'tree_oak_fresh_{i}' for i in range(3)]+[f'tree_pine_fresh_{i}' for i in range(2)]
GREEN=['tree_oak_fresh_0','tree_oak_fresh_1','tree_pine_fresh_0','bush_fresh_0','bush_fresh_1','bush_fresh_2','rock_fresh']

def frame(id, W, H, seed):
    f=Frame(id, W, H, seed=seed, region=RIVER, state='fresh')
    f.bake=True                                                    # the game uses the painted ground (LevelBuilder 'ground')
    return f

def export_props():
    d=f'out/{RIVER}/Props'; os.makedirs(d,exist_ok=True)
    items={'bridge_broken':R.bridge(True),'bridge_fixed':R.bridge(False),'pillar':R.pillar(),
           'lantern_lit':R.lantern_big(True),'lantern_unlit':R.lantern_big(False),
           'east_house':R.east_chief_house(),'woodshed':R.woodshed(),
           'west_house':R.west_chief_house(True),'west_house_empty':R.west_chief_house(False),
           'granny_house':R.granny_house(),'knitter_house':R.knitter_house(),'fisher_hut':R.fisher_hut(),
           'woodpile':R.woodpile(),'nail_chest':R.nail_chest(),'rope_coil':R.rope_coil(),
           'fish_crate':R.fish_crate(True),'fish_crate_empty':R.fish_crate(False),'market_stall':R.market_stall(),
           'boat':R.boat(),'clothesline':R.clothesline(),'knit_chair':R.knit_chair(),'yarn_basket':R.yarn_basket(),
           'soil_patch':P.soil_patch(),'moonpetal':P.moonpetal(),'moonpetal_big':P.moonpetal(big=True),'page':P.letter()}
    for k,c in items.items(): c.im.save(f'{d}/{k}.png')
    print(len(items),'river props')

if __name__=='__main__':
    export_props()
