# Forest frame 1 - Forest_Entrance: the path up from the river bank into the old forest. A rock ledge runs
# across the frame; the only way up is a narrow cleft, plugged by a boulder Elowen pushes through it.
from fframe import *
f=frame('Entrance',40,24,seed=41)
f.exit('River','bottom',20); f.exit('Glade','top',20)
# the ledge: the upper ground ends at row 6-7, the rock face hangs two tiles below it
f.level_cols(0,[6,6,6,7,7,7,6,6,6,6,7,7,7,7,6,6,6,6,6,6,6,6,6,6,7,7,7,6,6,6,6,7,7,7,7,6,6,6,6,6],2)
f.ramp(20,20,7,8)                                                    # the cleft, one tile wide (the boulder fits it exactly)
f.road_curve([(20,24),(20.3,18),(20.6,13),(20.5,9.6)])               # up from the river bank
f.road_curve([(20.5,9.6),(20.5,6)],r=0.9)                            # squeezing through the cleft
f.road_curve([(20.5,6),(20.3,3),(20,0)])                             # on to the glade
f.prop('ForestSign','signpost_night',388,300)
f.mark('arrival_zone',320,316,64,24)
f.mark('boulder',*cell(20,9)); f.mark('boulder_cleared',*cell(17,5))
blooms(f,((17,20),(23,16),(18,12),(22,3)))
woods(f,[(20,16.5,8.5,7.5),(20,23,4,3),(20,4,5.5,3.2)],extra=((13,19),(27,13)))
f.scatter(UNDER,9,(190,170,450,360))
f.scatter(UNDER,3,(250,20,400,90))
f.export()
