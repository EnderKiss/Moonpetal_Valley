# Frame 4 - Valley_Fields: abandoned terraced fields, a dry ditch, the broken windmill,
# the gardener's overgrown plot and cottage, and the road down to the river.
from vframe import *
f=Frame('Fields',48,30,seed=14)
f.bake=True                                                        # the game uses the painted ground (LevelBuilder 'ground')
f.cliff='earth'                                                    # earth banks with roots and vines, like the Square
f.FACE_H={1:1,2:1,3:1}                                             # low banks between the terraces (one tile)
f.exit('Square','left',15); f.exit('OvergrownLane','right',15); f.exit('River','bottom',30)
f.road_curve([(0,15),(10,15.4),(20,14.8),(30,15.1),(40,14.7),(48,15)])   # the road from the square to the lane
f.road_curve([(30,15.1),(30.4,20),(29.8,25),(30,30)])                    # down to the river
f.level_rect(2,0,21,4,3); f.level_rect(2,5,21,8,2)                  # two terraces stepping down to the road, earth banks between
f.bed(3,2,20,4,framed=False); f.bed(3,6,20,8,framed=False)          # their abandoned fields
f.stair(17,18,5,5); f.stair(17,18,9,9)                              # steps up the banks, one above the other
f.ditch_rect(2,11,24,12); f.ditch_rect(23,0,24,12)                                  # irrigation ditch
f.prop('Windmill','windmill_dry',576,176)
f.prop('Scarecrow','scarecrow_dry',192,72)
# The gardener's plot south of the road, fenced, with the gap facing the road.
f.bed(6,19,17,25,framed=False)
# fence: corners and ends close the runs, the side runs use the north-south pieces, the gate gap is at x 11-12
YN,YS,XW,XE=18*16+12,26*16+12,5*16+8,18*16+8
for x in range(5,19):
    if x in (11,12): continue
    sp='fence_hl_dry' if x in (5,13) else 'fence_hr_dry' if x in (10,18) else 'fence_h_broken_dry' if x in (8,15) else 'fence_h_dry'
    f.prop(f'PlotFenceN{x}',sp,x*16+8,YN)
for x in range(5,19):
    sp='fence_bl_dry' if x==5 else 'fence_br_dry' if x==18 else 'fence_h_dry'
    f.prop(f'PlotFenceS{x}',sp,x*16+8,YS)
for y in range(19,26):
    f.prop(f'PlotFenceW{y}','fence_v_dry',XW,y*16+12); f.prop(f'PlotFenceE{y}','fence_v_dry',XE,y*16+12)
f.prop('Cottage','cottage',368,400)
f.road_curve([(23,25.4),(25,26.2),(29.8,26)],r=1.0)                 # the cottage door to the river road
f.prop('RiverSign','signpost_dry',528,400)
f.mark('planting_spot',192,352)
for i,(x,y) in enumerate(((128,320),(160,384),(224,320),(256,384),(208,400))): f.mark(f'weed_{i}',x,y)
f.mark('npc_gardener_step',368,420); f.mark('npc_gardener_garden',240,360)
f.mark('letter_2',420,256)
f.tree_ring()
f.scatter(['bush_dry_0','bush_dry_1','rock_dry','tree_oak_dry_1'],10,(330,40,760,220))
f.scatter(['bush_dry_2','rock_dry','tree_pine_dry_0'],6,(520,300,760,470))
f.export()
