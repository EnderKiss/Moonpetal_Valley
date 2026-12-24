# Greenhouse interior level: tiles, props, markers, JSON.
import json, os
from PIL import Image
from kit import *
import vinterior as I
W,H,T=20,12,16
OUT='out/Greenhouse'
for d in ('Tiles','Props'): os.makedirs(f'{OUT}/{d}',exist_ok=True)
sprites={}
def spr(n,c):
    sprites[n]=c; c.im.save(f'{OUT}/Props/{n}.png'); return n
for v in (0,1,3): I.floor_tile(v).save(f'{OUT}/Tiles/tile_gh_floor_{v}.png')
I.wall_tile(True).save(f'{OUT}/Tiles/tile_gh_glass.png'); I.wall_tile(False).save(f'{OUT}/Tiles/tile_gh_brick.png')
ground=[];walls=[]
for y in range(H):
    for x in range(W):
        ground.append(f'tile_gh_floor_{[0,1,0,0,1,3,0,1][(x*3+y*5)%8]}' if y>=3 else '')
        walls.append('tile_gh_glass' if y<2 else ('tile_gh_brick' if y==2 else ''))
spr('gh_shelf',I.shelf(True)); spr('gh_shelf_empty',I.shelf(False)); spr('gh_table',I.table(True,True))
spr('gh_table_nobook',I.table(False,True)); spr('gh_can',I.watering_can()); spr('gh_pot_dead',I.pot(True)); spr('gh_pot_seed',I.pot(False,True))
spr('gh_bed',I.raised_bed()); spr('gh_bed_seed',I.raised_bed('seed'))
props=[]; markers=[]
def prop(n,s,x,y,col=None): props.append(dict(id=n,sprite=s,x=x,y=y,col=col or []))
def mark(n,x,y,**k): markers.append(dict(id=n,x=x,y=y,**k))
prop('Shelf','gh_shelf',64,84,[46,8,0,2]); prop('Shelf2','gh_shelf_empty',256,84,[46,8,0,2])
prop('Table','gh_table',160,128,[38,8,0,2])
prop('Bed','gh_bed',248,150,[46,12,0,2])
prop('Can','gh_can',196,134,[])
for i,(x,y) in enumerate(((40,150),(56,156),(100,170))): prop(f'DeadPot{i}','gh_pot_dead',x,y,[10,4,0,2])
mark('spawn_door',160,172); mark('exit_door',160,190,w=40,h=8)
mark('seed_box',64,92,w=40,h=12); mark('notebook',148,132,w=20,h=10); mark('pot',182,132,w=16,h=10); mark('bed',248,156,w=44,h=10)
mark('bounds',0,0,w=W*T,h=H*T)
layout=dict(name='Greenhouse',width=W,height=H,tile=T,layers=[dict(name='Ground',order=-100,tiles=ground),dict(name='Walls',order=-98,tiles=walls,solid=True)],props=props,markers=markers)
json.dump(layout,open(f'{OUT}/Greenhouse.json','w'),ensure_ascii=False)
pv=Image.new('RGBA',(W*T,H*T),(30,30,40,255))
for i in range(W*H):
    x,y=i%W,i//W
    for n in (ground[i],walls[i]):
        if n: pv.alpha_composite(Image.open(f'{OUT}/Tiles/{n}.png').convert('RGBA'),(x*T,y*T))
for p in sorted(props,key=lambda p:p['y']):
    im=sprites[p['sprite']].im; pv.alpha_composite(im,(p['x']-im.width//2,p['y']-im.height))
pv.resize((W*T*3,H*T*3),Image.NEAREST).save('out/pv_gh.png')
