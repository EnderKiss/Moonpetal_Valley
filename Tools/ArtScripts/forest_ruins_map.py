# Forest frame 3 - Forest_Ruins: the ruins at the heart of the forest. Four carved stone murals, broken
# pillars, the last ancient Moonpetal and, behind it, the Moonlight Tree. The villagers come up here
# one by one (helper_<npc> markers) to tend the flower together.
from fframe import *
f=frame('Ruins',40,30,seed=43)
f.exit('Glade','bottom',20)
f.road_curve([(20,30),(20.3,25),(20.5,20.5)])                        # up from the glade
f.road_blob(20.5,17.2,5.6,3.6)                                       # worn ground around the flower and the tree's roots
f.ground_shadow(328,222,46,12)                                       # the great tree's foot
for i,(cx,cy) in enumerate(((13,23),(27,23),(13,27),(27,27))):
    f.prop(f'Mural{i}',f'mural_{i}',*cell(cx,cy),[36,8,0,2])
for i,(cx,cy,broken) in enumerate(((10,19,0),(30,19,1),(9,25,1),(31,25,0),(15,16,1),(25,16,0))):
    f.prop(f'Pillar{i}','pillar_broken' if broken else 'pillar',*cell(cx,cy),[12,6,0,2])
f.mark('moon_tree',*cell(20,13)); f.mark('tree_roots',328,234,48,16)
f.mark('ancient_flower',*cell(20,18))
f.mark('gather_zone',320,400,96,24)
helpers=['Gardener','Baker','Postman','Kid','EastChief','WestChief','Girl','GrannySen','Fishmonger','Knitter']
spots=[(17,20),(23,20),(16,22),(24,22),(18,22),(22,22),(17,24),(23,24),(18,26),(22,26)]
for n,(cx,cy) in zip(helpers,spots): f.mark(f'helper_{n}',*cell(cx,cy))
blooms(f,((16,15),(24,15),(11,21),(29,21),(15,28),(25,28),(11,26),(29,26)))
woods(f,[(20,21,13.5,9.6),(20,10.5,10.5,7),(20,27.5,12.5,5)],extra=((8,15),(32,15)))
f.scatter(UNDER,10,(110,230,540,460))
f.export()
