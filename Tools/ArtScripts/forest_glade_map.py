# Forest frame 2 - Forest_Glade: the moonlit glade. A pool of moonlight in the south-west, three stone
# mirrors on the paths and a moonstone; when the beam reaches the stone, the mist in the rock cleft to the
# north (the way to the ruins) clears.
from fframe import *
f=frame('Glade',40,28,seed=42)
f.exit('Entrance','bottom',20); f.exit('Ruins','top',20)
# a second rock ledge across the north of the glade; the mist fills its cleft
f.level_cols(0,[3,3,3,4,4,4,4,3,3,3,3,3,4,4,4,3,3,3,3,3,3,3,3,3,3,4,4,4,4,3,3,3,3,4,4,4,3,3,3,3],2)
f.ramp(19,21,4,5)
f.road_curve([(20,28),(20.3,22),(20.1,15.5),(20.4,10),(20.5,6)])     # the main path, south to north
f.road_curve([(20.5,6),(20.5,3),(20,0)])                             # through the cleft to the ruins
f.road_curve([(7.5,15.6),(14,15.3),(26,15.7),(32.5,15.5)],r=1.0)     # across the glade, mirror to mirror
f.road_curve([(7.5,15.6),(7.6,21.6)],r=1.0)                          # down to the moon pool
f.road_curve([(32.5,15.5),(32.6,9.6),(25.5,9.5)],r=1.0)              # up and round to the moonstone
f.prop('FallenLog','fallen_log',*cell(13,24),[40,8,0,2])
f.mark('moon_pool',*cell(7,22)); f.mark('mirror_0',*cell(7,15)); f.mark('mirror_1',*cell(32,15)); f.mark('mirror_2',*cell(32,9))
f.mark('moonstone',*cell(25,9))
f.mark('mist',328,4*T+18,48,36)
blooms(f,((10,12),(30,12),(15,21),(25,21),(17,26),(23,2)))
woods(f,[(20,16,17,10.2),(20,27,4,3),(20,2,4.5,2.6)],extra=((5,9),(35,8),(4,24),(36,23),(15,8)))
f.scatter(UNDER,12,(60,130,580,420))
f.export()
