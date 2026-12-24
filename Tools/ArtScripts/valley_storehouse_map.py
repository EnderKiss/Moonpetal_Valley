# Valley_Storehouse: the bakery's store room, entered through the storehouse door in the Square.
# One small room (smaller than the screen, so the camera holds still on it): back wall with a window and a shelf,
# a pyramid of flour sacks, two barrels, a crate of empty sacks. The three flour pickups for the baker's side
# quest (markers flour_0..2) sit in front of the pile. The doorway in the front wall leads back to the Square.
# Writes the tiles and props into out/Valley/Shared (the shared valley art folder) and the layout into
# out/Valley/Storehouse/Storehouse.json. Exits must match Assets/Editor/ValleyStorehouseArea.cs.
import json, os, hashlib
from PIL import Image
import vstoreroom as R

T = 16
W, H = 14, 9                       # tiles; floor is cols 1..12, rows 3..7; the doorway is cols 6..7 of row 8
DOOR = (6, 7)
SHARED = 'out/Valley/Shared'
for d in ('Tiles', 'Props'): os.makedirs(f'{SHARED}/{d}', exist_ok=True)
os.makedirs('out/Valley/Storehouse', exist_ok=True)

images = {}
def tile(name, c):
    im = c if isinstance(c, Image.Image) else c.im
    if name not in images:
        images[name] = im; im.save(f'{SHARED}/Tiles/{name}.png')
    return name

# ---- tiles
for v in range(6): tile(f'tile_store_floor_{v}', R.floor_tile(v))
for side in 'lr': tile(f'tile_store_door_{side}', R.threshold_tile(side))
for row in range(3):
    tile(f'tile_store_wall_{row}', R.wall_tile(row)); tile(f'tile_store_wall_{row}_post', R.wall_tile(row, True))
for k in ('l', 'r', 'f', 'fl', 'fr'): tile(f'tile_store_cap_{k}', R.cap_tile(k))

POSTS = (4, 9)
PILE = (172, 66)
def floor_variant(x, y):
    px, py = x*T+8, y*T+8
    h = int(hashlib.md5(f'store{x},{y}'.encode()).hexdigest(), 16) % 8
    near_pile = abs(px-PILE[0]) < 40 and PILE[1]-8 < py < PILE[1]+30
    if near_pile: return 4 if h < 4 else 5
    return [0, 1, 0, 3, 1, 2, 0, 1][h]

floor, walls = [''] * (W*H), [''] * (W*H)
for y in range(H):
    for x in range(W):
        i = y*W+x
        if 1 <= x <= W-2 and 3 <= y <= H-2: floor[i] = f'tile_store_floor_{floor_variant(x, y)}'
        elif y == H-1 and x in DOOR: floor[i] = f'tile_store_door_{"l" if x == DOOR[0] else "r"}'
        elif x == 0: walls[i] = 'tile_store_cap_fl' if y == H-1 else 'tile_store_cap_l'
        elif x == W-1: walls[i] = 'tile_store_cap_fr' if y == H-1 else 'tile_store_cap_r'
        elif y == H-1: walls[i] = 'tile_store_cap_f'
        else: walls[i] = f'tile_store_wall_{y}' + ('_post' if x in POSTS else '')

# ---- overlay (shade + window light), sliced into tiles and de-duplicated by content
WINDOW_X = 112
ov = R.overlay(W*T, H*T, WINDOW_X, 3*T, (H-1)*T)
over = [''] * (W*H); seen = {}
for y in range(H):
    for x in range(W):
        cell = ov.crop((x*T, y*T, x*T+T, y*T+T))
        if cell.getbbox() is None or floor[y*W+x] == '': continue
        key = hashlib.md5(cell.tobytes()).hexdigest()
        if key not in seen: seen[key] = tile(f'tile_store_light_{len(seen)}', cell)
        over[y*W+x] = seen[key]

# ---- props
props, markers = [], []
def prop(id, sprite, c, x, y, col):
    c.im.save(f'{SHARED}/Props/{sprite}.png'); images['p:'+sprite] = c.im
    props.append(dict(id=id, sprite=sprite, x=x, y=y, col=col))
def mark(id, x, y, w=0, h=0): markers.append(dict(id=id, x=x, y=y, w=w, h=h))

prop('Window', 'store_window', R.window(), WINDOW_X, 34, [])
prop('Shelf', 'store_shelf', R.shelf(), 40, 54, [36, 6, 0, 2])
prop('SackPile', 'store_sack_pile', R.sack_pile(), PILE[0], PILE[1], [54, 14, 0, 3])
prop('Barrel0', 'store_barrel', R.barrel('scoop'), 196, 98, [12, 6, 0, 3])
prop('Barrel1', 'store_barrel_closed', R.barrel('closed'), 194, 120, [12, 6, 0, 3])
prop('Crate', 'store_crate', R.crate(), 34, 120, [20, 6, 0, 3])
for i, (x, y) in enumerate(((148, 86), (166, 92), (184, 84))): mark(f'flour_{i}', x, y)
mark('ladder', 88, 56)                                             # Cu Ti's ladder against the back wall (cat quest)

# exit back to the Square: same geometry as vframe.Frame.exit(..., 'bottom', ...)
a = (DOOR[0]+1)*T
mark('exit_Square', a, H*T-8, 48, 16); mark('from_Square', a, H*T-56)

layout = dict(name='Valley_Storehouse', width=W, height=H, tile=T,
              layers=[dict(name='Floor', order=-100, tiles=floor, solid=False),
                      dict(name='Walls', order=-98, tiles=walls, solid=True),
                      dict(name='Light', order=-95, tiles=over, solid=False)],
              props=props, markers=markers)
json.dump(layout, open('out/Valley/Storehouse/Storehouse.json', 'w'), ensure_ascii=False)

# ---- preview: the room as the camera shows it (320 x 180, room centred), with the flour pickups drawn in
screen = Image.new('RGBA', (320, 180), (0x1D, 0x1A, 0x27, 255))
room = Image.new('RGBA', (W*T, H*T))
for layer in layout['layers']:
    for i, name in enumerate(layer['tiles']):
        if name: room.alpha_composite(images[name], ((i % W)*T, (i//W)*T))
sack = Image.open(f'{SHARED}/Props/flour_sack.png').convert('RGBA') if os.path.exists(f'{SHARED}/Props/flour_sack.png') else None
things = [(p['y'], images['p:'+p['sprite']], p['x']) for p in props]
if sack: things += [(m['y'], sack, m['x']) for m in markers if m['id'].startswith('flour_')]
for y, im, x in sorted(things, key=lambda t: t[0]): room.alpha_composite(im, (x-im.width//2, y-im.height))
screen.alpha_composite(room, ((320-W*T)//2, (180-H*T)//2))
screen.resize((960, 540), Image.NEAREST).save('out/pv_valley_Storehouse.png')
print(f'Storehouse: {W}x{H} tiles, {len(props)} props, {len(markers)} markers, {len(seen)} light tiles')
