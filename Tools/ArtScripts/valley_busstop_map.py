# Frame 1 - Valley_BusStop: the abandoned bus stop on the hilltop, looking down over the valley.
from vframe import *
f=Frame('BusStop',32,20,seed=11)
f.bake=True                                                        # the game uses the painted ground (LevelBuilder 'ground')
f.cliff='earth'                                                    # earth banks with roots and vines, like the Square
f.exit('Bus','top',16); f.exit('OldRoad','bottom',16)
f.road_curve([(16,0),(16,5),(16.4,9),(16,13),(16,20)])               # the road down from the bus stop
f.road_blob(16,3.6,7.2,2.0)                                         # the bus turnaround
# the hilltop ends in an earth bank (two tiles high, uneven); the road goes down through a cut in it
f.level_cols(0,[11,11,11,12,12,12,12,12,11,11,11,11,12,12,12,12,12,12,12,11,11,11,11,12,12,12,12,11,11,11,11,11],2)
f.ramp(15,17,13,14)
f.prop('BusShelter','bus_shelter_dry',80,84)
f.prop('BusSign','signpost_dry',304,128)
f.prop('Lamp','street_lamp_dry',128,100)
f.mark('arrival_zone',256,90,96,40)
f.tree_ring()
f.scatter(['bush_dry_0','bush_dry_1','bush_dry_2','rock_dry'],10,(20,230,500,316))
f.scatter(['tree_oak_dry_0','tree_pine_dry_1','rock_dry'],5,(20,110,500,200))
f.export()
