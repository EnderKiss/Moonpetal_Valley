# Frame 3 - Valley_Square: the village square with the dry well, notice board, bakery and the postman's house.
# Layout v3 (sketch): three height tiers.
#   Upper terrace (north): the old road arrives, the bakery looks down over the square; a 2-tile stone wall
#   with wide steps (main road) and narrow steps (bakery) leads down. The postman's house stands in front of it.
#   Middle (the square): the well on a raised stone dais, the storehouse yard against the wall, Cu Ti's house.
#   South (same level as the square): the shared vegetable patch and a shallow river with a little bridge.
# Pink boxes in the preview (f.todo) are art that does not exist yet; tiers, faces and steps are sketch-only too.
from vframe import *
f=Frame('Square',44,28,seed=13)
f.bake=True
f.cliff='earth'                                                    # trying (10/11): earth bank with roots and vines; 'stone' = fieldstone wall                                                        # the game uses the painted ground (LevelBuilder 'ground')
f.exit('OldRoad','top',22.5); f.exit('Fields','right',14); f.exit('GreenhouseYard','bottom',10)
f.exit('Storehouse','inside',5,14)                                    # the storehouse door (Valley_Storehouse)

# ---- height tiers (2 = upper terrace, 1 = the square and everything south of it)
# uneven edges: the terrace bulges out under the bakery and the main steps, recedes between them
f.level_cols(0,[6,6,6,7,7,7,7,7,8,8,8,8,8,8,8,7,7,7,7,8,8,8,8,8,8,8,7,7,7,7],2)
f.level_cols(30,[6,5,4,4,4,4,4,3,3,5,5,5,5,5],2)                 # steps up behind the postman house, so the wall stays one piece
MAIN_STEPS='stair'                                                 # 'ramp' tries the dirt slope with wing walls (09/11)
f.ramp(21,23,9,10) if MAIN_STEPS=='ramp' else f.stair(21,23,9,10)             # the old road comes down to the square; steps as wide as the road
f.stair(11,12,9,10)                                                # bakery steps

# ---- ground: the square, roads, branches to each door
f.plaza(22,15,6.6,4.2)                                             # the square (focal area), cobbled
f.road_curve([(22.5,0),(22.5,5),(22.5,10),(22.5,11.5)],r=1.2,ruts=MAIN_STEPS=='ramp')   # north: from the old road, down the steps (no ruts: carts cannot use steps)
f.road_curve([(28,14.5),(33,13.6),(39,14),(44,14)])                 # east: to the fields
f.road_curve([(17.5,17),(14,19.5),(11,21),(10.5,24),(10,28)])       # south-west: over the bridge
f.road_curve([(12,8.4),(12,11.3),(13.6,12.6),(16,13)],r=1.0)   # bakery door, straight down the middle of its steps
f.road_curve([(5,15.3),(5.5,16.8),(8,17.9),(11,18.7),(14.2,19.5)],r=0.9)   # storehouse door, out to the south-west road
f.road_curve([(33.8,9.8),(32,11.6),(28,12.8)],r=1.0)                # postman door (middle of the platform)
f.road_curve([(37.5,23.4),(35,24.4),(31,24.5),(29,23.6),(28.2,21.4),(27.6,19),(26.5,18)],r=1.0)  # kid's house door: round the south and west of the yard
f.road_curve([(21,18.6),(21,21),(21,23.6)],r=1.0)                  # footpath from the square between the beds
f.bed(15,21,19,23); f.bed(22,21,26,23)                            # shared vegetable patch: two raised beds, the footpath between them
# the river: comes out of the west forest, runs under the bridge, swings south of the vegetable patch,
# then bends away south into the forest (the valley is withered: the water is low, banks and stones show)
f.river([(0,24.3),(4,25.2),(10,25.5),(14,26.3),(19,26.8),(24,26.2),(28,26.0),(31,27.3),(32.5,29)],r=1.25)
f.bridge(8,24)                                                     # plank bridge on the south-west road

# ---- the focal point: the well on the cobbled square; planters stand by the villagers' houses
f.prop('Well','well_dry',352,256)
f.ground_shadow(354,252,30,10)                                     # the well's weight darkens the cobbles round its base
for i,(x,y) in enumerate(((118,128),(470,168),(574,172),(630,376))): f.prop(f'Flowerbed{i}','flowerbed_dry',x,y)   # by the villagers' houses
f.prop('DoubleBench','bench_dusty',290,194)                         # at the foot of the wall, facing the well
f.prop('NoticeBoard','notice_board_dry',432,194)
f.prop('Lamp0','street_lamp_dry',222,234); f.prop('Lamp1','street_lamp_dry',468,250)

# ---- the bakery up on the terrace; its storehouse below it, against the wall (the flour is inside)
f.prop('Bakery','bakery',192,130)                                   # door centred over its steps (tiles 11-12)
f.mark('npc_baker',192,148)
f.prop('VillageSign','signpost_dry',400,132)                        # top of the main steps
f.mark('seedbag_sign',412,138)
f.prop('Storehouse','storehouse',80,236)
f.prop('PosterWall','poster_wall',152,180)                          # against the terrace wall
f.prop('Crates','crates_dry',127,226)                              # the bakery's crates by the storehouse

# ---- the postman's house, in front of the terrace wall
f.prop('PostmanHouse','postman_house',540,150)
f.prop('Mailbox','mailbox_dry',597,158)
f.prop('Parcels','parcels_dry',618,166)
f.mark('npc_postman',540,168)
f.mark('seedbag_stairs',498,158)

# ---- Cu Ti's house (east, middle tier) with its yard: the washing line and the toys
f.prop('KidHouse','kid_house',600,360)
f.prop('LaundryLine','laundry_line_dry',523,318)
f.prop('Toys','toys_dry',519,344)
f.mark('npc_kid',600,382)
# the cat's side quest: the cat on the main roof; the ladder against the woodshed is placed at the 'ladder'
# marker by ValleySquareArea (a prop here would shift the random border trees and their ids)
f.mark('cat_roof',612,302); f.mark('ladder',656,366); f.mark('cat_ground',640,392)

# ---- the vegetable patch, between the square and the river
f.prop('Scarecrow','scarecrow_dry',386,376)
f.mark('letter_0',226,374)

# ---- forest edge: two staggered rows top and bottom, columns at the sides; clusters only at the edges
kinds=['tree_oak_dry_0','tree_oak_dry_1','tree_oak_dry_2','tree_pine_dry_0','tree_pine_dry_1']
W,H=f.W*T,f.H*T
def row(y,off,skip=None):
    for x in range(10+off,W,26):
        px,py=x+f.rnd.randrange(-4,5),y+f.rnd.randrange(-3,3)
        if skip and skip[0]<px<skip[1]: continue
        if not f.blocked(px,py,1): f.prop(f'Tree{len(f.props)}',f.rnd.choice(kinds),px,py)
row(40,0); row(62,13); row(H-2,0); row(H-22,13,(0,470))
for x0 in (12,34,W-12,W-34):
    for y in range(90,H-30,24):
        px,py=x0+f.rnd.randrange(-3,4),y+f.rnd.randrange(-4,5)
        if not f.blocked(px,py,1): f.prop(f'Tree{len(f.props)}',f.rnd.choice(kinds),px,py)
for px,py in ((14,318),(30,350),(12,392),(26,430),(10,470),(30,500),(14,560),(28,600),(692,282),(676,316),(694,350),(690,440)):
    if not f.blocked(px,py,0): f.prop(f'Tree{len(f.props)}',f.rnd.choice(kinds),px,py)
clusters=[(140,300,['bush_dry_0','bush_dry_2','rock_dry']),(470,300,['bush_dry_0','bush_dry_1']),
          (612,214,['bush_dry_2','rock_dry']),(520,420,['bush_dry_0','rock_dry','bush_dry_2'])]
for cx,cy,parts in clusters:
    for i,k in enumerate(parts):
        px,py=cx+[0,14,6][i],cy+[0,4,-8][i]
        if not f.blocked(px,py,0): f.prop(f'Cluster{len(f.props)}',k,px,py)
# ---- more trees and bushes in the empty grass (09/11): small groups, kept off roads, doors and exits
EXTRA=[('tree_oak_dry_1',58,334),('bush_dry_0',96,352),('tree_pine_dry_0',124,312),     # west, below the storehouse yard
       ('tree_pine_dry_1',48,104),('bush_dry_2',84,110),                                  # up on the terrace, west
       ('tree_oak_dry_2',292,98),('bush_dry_1',318,112),                                  # terrace, between bakery and road
       ('tree_oak_dry_0',466,104),                                                        # terrace, by the postman's house
       ('tree_oak_dry_2',642,104),('bush_dry_0',614,118),                                 # terrace, east
       ('bush_dry_2',466,292),                                                            # outside the corner of Cu Ti's yard
       ('bush_dry_0',226,344),('tree_pine_dry_0',176,428)]                                # by the south-west road, over the river
for k,(sp,x,y) in enumerate(EXTRA):
    if f.blocked(x,y,0): print('skipped',sp,x,y); continue
    f.prop(f'Extra{k}',sp,x,y)
# ---- a second round (10/11) for the grass that still looked bare
# spots found by searching for open grass (off roads, doors, exits and the beds, away from other props)
MORE=[('tree_oak_dry_1',152,344),('bush_dry_1',208,296),('bush_dry_1',56,376),('tree_pine_dry_0',112,432),   # west
      ('bush_dry_0',264,408),('bush_dry_2',320,400),                                                     # between the beds and the river
      ('bush_dry_0',544,256),('bush_dry_2',664,288),                                                     # east, below the road to the fields
      ('tree_pine_dry_1',392,80),('tree_oak_dry_0',328,72),('tree_pine_dry_0',608,40)]                  # up on the terrace
for k,(sp,x,y) in enumerate(MORE):
    if f.blocked(x,y,0): print('skipped',sp,x,y); continue
    f.prop(f'More{k}',sp,x,y)
# ---- placed by hand in the Unity scene (09/11), kept here so a rebuild does not lose them
MOVED={'Lamp0':(233,228),'Lamp1':(473,258),'DoubleBench':(271,179),
       'Tree65':(78,439),'Tree66':(206,287),'Tree67':(543,274)}
for p in f.props:
    if p['id'] in MOVED: p['x'],p['y']=MOVED[p['id']]
f.export()
