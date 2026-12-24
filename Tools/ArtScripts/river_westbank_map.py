# River frame 5 - River_WestBank: the west bank hamlet. The west chief's house (half a lantern hangs under
# its eaves), his chest of nails and coil of rope, and Loc's fishing hut with the crates nobody can sell.
# The road leads east to the west end of the broken bridge, and south down the lane to the ford.
from rframe import *
f=frame('WestBank',44,26,seed=35)
f.exit('WestLane','bottom',30); f.exit('Bridge','right',13)
f.road_curve([(30,26),(30,18),(30.4,13)])                            # up from the lane
f.road_curve([(44,13),(30,13.2),(16,13),(12,13.1)])                  # the hamlet's road, east to the bridge
f.road_curve([(13,11.4),(13,13)],r=1.0)                              # the chief's door
f.road_curve([(30,19),(33,20.4),(36,20.6)],r=1.0)                    # the fishing hut
f.prop('WestHouse','west_house',208,176,[88,34,0,4])
f.prop('NailChest','nail_chest',272,196,[20,8,0,2])
f.prop('RopeCoil','rope_coil',146,194,[14,6,0,2])
f.prop('FisherHut','fisher_hut',608,316,[64,26,0,4])
f.prop('FishCrates','fish_crate',562,340,[16,8,0,2])
f.prop('FishCrates2','fish_crate',576,352,[16,8,0,2])
f.mark('west_chief',208,206); f.mark('west_lantern',248,182,20,16)
f.mark('fishmonger',640,340)
f.tree_ring(TREES)
f.scatter(GREEN,9,(40,250,440,400))
f.scatter(GREEN,6,(330,30,680,170))
f.export()
