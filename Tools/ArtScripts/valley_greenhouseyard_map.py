# Frame 6 - Valley_GreenhouseYard: the clearing around the broken greenhouse and grandmother's old garden.
# The back way (bottom) leads to the village square once the greenhouse has been visited.
from vframe import *
f=Frame('GreenhouseYard',36,26,seed=16)
f.bake=True                                                        # the game uses the painted ground (LevelBuilder 'ground')
f.cliff='earth'                                                    # earth banks with roots and vines, like the Square
f.exit('OvergrownLane','left',16); f.exit('Greenhouse','inside',18,9); f.exit('Square','bottom',26)
f.road_curve([(0,16),(6,16.4),(12,16.1),(18,15.8)])                  # from the lane
f.road_curve([(18,9.5),(18,12.5),(18.2,15.8)],r=1.3)                # up to the greenhouse door
f.road_curve([(18.2,15.8),(23,16.2),(25.6,18.5),(26,22),(26,26)])    # the back way to the square
f.road_blob(18,11.2,4.4,1.9)                                        # the yard in front of the door
f.prop('Greenhouse','greenhouse',288,140)
for i,(x,y) in enumerate(((112,292),(160,292),(112,340),(160,340),(400,236),(448,236))):
    f.prop(f'Flowerbed{i}','flowerbed_dry',x,y)
for i,(x,y) in enumerate(((236,156),(340,160),(300,178))): f.prop(f'Glass{i}','glass_shards',x,y,[])
f.prop('Lamp','street_lamp_dry',228,184)
f.prop('BackGateL','fence_post_dry',26*16-30,24*16); f.prop('BackGateR','fence_post_dry',26*16+30,24*16)
f.tree_ring()
f.scatter(['bush_dry_0','bush_dry_1','rock_dry'],6,(330,280,560,400))
f.export()
