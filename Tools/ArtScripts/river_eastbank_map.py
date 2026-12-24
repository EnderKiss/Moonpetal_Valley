# River frame 1 - River_EastBank: the east bank hamlet. The road comes down from the valley's fields,
# passes the east chief's house and his wood store, the market stall and Na's corner, and splits:
# west to the broken bridge, south to the ford, east into the forest.
from rframe import *
f=frame('EastBank',48,30,seed=31)
f.exit('Fields','top',34); f.exit('Bridge','left',15); f.exit('Ford','bottom',14); f.exit('Forest','right',7)
f.road_curve([(34,0),(34.2,7),(34.4,12),(33,15)])                    # down from the fields
f.road_curve([(33,15),(24,15.3),(12,14.8),(0,15)])                   # west to the bridge
f.road_curve([(34.2,7),(41,6.6),(48,7)],r=1.2)                       # east into the forest
f.road_curve([(14,15),(13.6,22),(14,30)])                            # south to the ford
f.road_curve([(12.5,11.4),(12.5,15)],r=1.0)                          # the chief's door
f.road_curve([(26,15.3),(26,20.4)],r=1.0)                            # the market stall
f.prop('EastHouse','east_house',200,176,[96,34,0,4])
f.prop('Woodshed','woodshed',330,176,[64,22,0,4])
f.prop('Woodpile','woodpile',268,190,[34,10,0,2])
f.prop('MarketStall','market_stall',416,344,[44,10,0,2])
f.prop('Clothesline','clothesline',590,300,[4,4,-21,0])
f.prop('ForestSign','signpost_fresh',600,96)
f.mark('east_chief',200,206); f.mark('woodshed_search',330,184,40,16)
f.mark('market_counter',416,352,40,12)
f.mark('girl',120,268); f.mark('kite_sky',150,150)
f.mark('arrival_zone',544,84,56,40)
f.tree_ring(TREES)
f.scatter(GREEN,10,(380,150,740,460))
f.scatter(GREEN,6,(30,280,190,460))
f.export()
