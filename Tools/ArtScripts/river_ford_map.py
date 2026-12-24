# River frame 3 - River_Ford: the ford far to the south, the only way across while the bridge is broken.
# The river is shallow and pale over the stones; a sign stands on each bank and an old boat lies on the west one.
from rframe import *
f=frame('Ford',48,26,seed=33)
f.exit('EastBank','top',38); f.exit('WestLane','top',10)
f.river([(24,-2),(23.6,7),(24.4,14),(23.8,21),(24,28)],r=4.5)
f.ford(18,11,30,16)
f.road_curve([(38,0),(38.3,8),(36,12.6),(29,13.8)])                  # down from the east bank
f.road_curve([(19.5,13.8),(12,13),(10.2,8),(10,0)])                    # up to the west lane
f.prop('FordSignE','signpost_fresh',530,196)
f.prop('FordSignW','signpost_fresh',236,196)
f.prop('Boat','boat',292,330,[36,10,0,2])
f.mark('ford_e',500,222,96,80)                                       # where the fish crate scene plays
f.tree_ring(TREES)
f.scatter(GREEN,8,(480,240,740,400))
f.scatter(GREEN,8,(30,240,280,400))
f.scatter(GREEN,4,(200,30,290,150))
f.export()
