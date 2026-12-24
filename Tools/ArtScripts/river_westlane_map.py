# River frame 4 - River_WestLane: the quiet lane behind the west bank. Granny Sen's house and the porch
# where old Nhan knits. The lane runs from the ford (south) up to the west bank hamlet (north).
from rframe import *
f=frame('WestLane',40,28,seed=34)
f.exit('Ford','bottom',30); f.exit('WestBank','top',30)
f.road_curve([(30,28),(30.3,20),(29.7,10),(30,0)])                   # the lane
f.road_curve([(29.8,9.4),(20,9.6),(10.5,9.3)],r=1.2)                 # to granny Sen's door
f.road_curve([(30.2,20),(22,20.4),(15.5,20.2)],r=1.2)                # to the knitter's porch
f.prop('GrannyHouse','granny_house',120,128,[80,30,0,4])
f.prop('Clothesline','clothesline',70,196,[4,4,-21,0])
f.prop('KnitterHouse','knitter_house',180,300,[72,28,0,4])
f.prop('KnitChair','knit_chair',224,318,[])
f.prop('YarnBasket','yarn_basket',246,328,[10,6,0,2])
f.mark('granny',156,158); f.mark('knitter',224,330)
f.tree_ring(TREES)
f.scatter(GREEN,8,(300,180,440,300))
f.scatter(GREEN,6,(40,360,420,430))
f.scatter(GREEN,5,(520,40,620,420))
f.export()
