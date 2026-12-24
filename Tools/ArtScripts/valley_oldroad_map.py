# Frame 2 - Valley_OldRoad: the old dirt road winding down the slope; a fallen tree blocks the side branch.
from vframe import *
f=Frame('OldRoad',26,30,seed=12)
f.bake=True                                                        # the game uses the painted ground (LevelBuilder 'ground')
f.cliff='earth'                                                    # earth banks with roots and vines, like the Square
f.exit('BusStop','top',13); f.exit('Square','bottom',13)
f.road_curve([(13,0),(13,5),(11.5,8.5),(9.6,12),(9.6,16),(11.5,20),(13,24),(13,30)])   # the old road winding down the slope
f.road_curve([(9.6,14.2),(5,14.6),(0,14.2)],r=1.2)                  # side branch, blocked by the fallen tree
f.prop('FallenTree','fallen_tree',64,236)
# the slope drops in an uneven earth bank right across the frame (two tiles high); the road goes down a cut
f.level_cols(0,[8,8,8,9,9,9,9,8,8,8,8,8,8,9,9,9,10,10,10,9,9,9,9,9,8,8],2)
f.ramp(9,11,9,10)                                                  # the cut, right where the road crosses the bank
f.prop('RoadSign','signpost_dry',204,232)                            # below the bank, beside the road
for i,x in enumerate(range(16,23)):                               # old fence on the lower ground, partly broken
    sp='fence_hl_dry' if i==0 else 'fence_hr_dry' if i==6 else 'fence_h_broken_dry' if i in (2,5) else 'fence_h_dry'
    f.prop(f'Fence{i}',sp,x*16+8,21*16)
f.prop('Lamp','street_lamp_dry',244,420)
f.mark('letter_1',128,280)
f.tree_ring()
f.scatter(['tree_oak_dry_0','tree_oak_dry_1','tree_pine_dry_0','bush_dry_1','rock_dry'],14,(20,40,400,470))
f.export()
