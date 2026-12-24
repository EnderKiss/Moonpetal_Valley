# River frame 2 - River_Bridge: the broken bridge. The river runs north-south through the middle; the two
# ends of the bridge face each other across it. The chiefs meet here, the kite is flown from the west end,
# and the Moonpetal is planted beside the east end once the bridge stands again.
# The bridge itself is a prop (broken / repaired, swapped by the game); its deck is kept walkable here and
# the game puts a wall in the gap until the bridge is repaired.
from rframe import *
f=frame('Bridge',48,26,seed=32)
f.exit('EastBank','right',13); f.exit('WestBank','left',13)
f.river([(24,-2),(24.5,6),(23.7,13),(24.3,20),(24,28)],r=4.5)
f.road_curve([(48,13),(38,13.2),(29,13)])                            # from the east bank to the bridge
f.road_curve([(19,13),(10,12.8),(0,13)])                             # from the bridge to the west bank
BX,BY=384,228                                                        # the bridge sprite: 144 x 40, pivot bottom centre
f.walkable(BX-72,BY-36,BX+72,BY-4)                                   # its deck
f.mark('bridge',BX,BY); f.mark('bridge_gap',BX,BY-20,44,40); f.mark('lantern',BX,BY-10)
f.prop('PillarW','pillar',BX-70,BY+8,[10,6,0,2]); f.prop('PillarE','pillar',BX+70,BY+8,[10,6,0,2])
f.mark('east_chief_bridge',BX+52,BY-14); f.mark('west_chief_bridge',BX-52,BY-14)
f.mark('girl_bridge',BX+120,BY+8); f.mark('granny_bridge',BX-92,BY+12)
f.mark('bridge_page',BX+86,BY+22); f.mark('river_unity',BX+144,BY-60)
f.mark('kite_sky',BX+150,BY-130)
for i,(x,y) in enumerate(((496,176),(556,172),(484,266),(524,236),(276,172),(236,176),(292,266),(248,236))): f.mark(f'flower_{i}',x,y)
f.tree_ring(TREES)
f.scatter(GREEN,7,(480,40,740,400))
f.scatter(GREEN,7,(30,40,290,400))
f.export()
