# Shared helpers for the frame layouts: the valley (valley_<frame>_map.py), the river (river_<frame>_map.py)
# and the forest (forest_<frame>_map.py, state='night', see fframe.py).
# Frame(..., region='River', state='fresh') writes to out/River/<Id>, takes props from out/River/Props first
# (then the valley's shared props) and paints the ground green instead of withered.
# A frame is one Unity scene: ground tiles, roads, ditches, terrace fields and ledges in their DRY state,
# props, and markers. The game swaps dry tiles/props for fresh ones as the valley revives.
# Exits must match the C# area classes (Assets/Editor/Valley*Area.cs): exit_<Target> is the trigger,
# from_<Target> is where the player appears when arriving from <Target>.
# Needs: python vterrain.py and python vlprops.py first (they write out/Valley/Shared).
import json, os, random, hashlib
from PIL import Image
import vbuild as VB, vprops as VP, vplanter as VPL, vsquareprops as VSQ
T=16
SHARED='out/Valley/Shared'

# Footprint colliders [w, h, offset x, offset y] in pixels; several boxes = 4 numbers each.
COL={
    'tree':[10,6,0,2], 'bush':[16,6,0,2], 'rock':[12,6,0,2], 'fence_h':[16,6,0,2], 'fence_post':[6,10,0,2],
    'hedge':[32,10,0,2], 'bus_shelter':[46,8,0,2], 'signpost':[6,4,0,2], 'well':[44,14,0,5],
    'notice_board':[28,4,0,2], 'windmill':[28,12,0,2], 'scarecrow':[4,4,0,2], 'street_lamp':[4,4,0,2],
    'stone_gate':[12,8,-25,2,12,8,25,2], 'fallen_tree':[60,10,0,4], 'flowerbed':[34,8,0,2], 'bench':[32,8,0,2],
    'greenhouse':[136,40,0,4], 'bakery':[104,36,0,4,20,8,56,2], 'storehouse':[60,20,0,5], 'postman_house':[88,36,0,4],
    'kid_house':[90,34,-1,4], 'cottage':[88,34,0,4], 'poster_wall':[28,6,0,2],
    'crates':[28,8,0,2], 'mailbox':[6,4,0,2], 'parcels':[24,6,0,2], 'laundry_line':[4,4,-21,2,4,4,21,2], 'toys':[],
}
def col_for(sprite):
    for k,v in COL.items():
        if sprite.startswith(k): return v
    return []

def export_legacy():
    """Old valley buildings, garden props and small story sprites, redrawn into the shared folder so every frame uses one art folder."""
    d=f'{SHARED}/Props'; os.makedirs(d,exist_ok=True)
    items={'greenhouse':VB.greenhouse(True),'greenhouse_clean':VB.greenhouse(False),'bakery':VB.bakery(),
           'postman_house':VB.postman_house(),'kid_house':VB.kid_house(),'cottage':VB.cottage(),'storehouse':VB.storehouse(),
           'flowerbed_dry':VPL.flowerbed('dry'),'flowerbed_glow':VPL.flowerbed('glow'),
           'bench_dusty':VSQ.bench('dry'),'bench_clean':VSQ.bench('fresh'),'poster_wall':VSQ.poster_wall('dry'),
           # small story sprites: Quest 1 pickups, the cat, the planting spot and Bông
           'seed_bag':VP.seed_bag(),'letter':VP.letter(),'flour_sack':VP.flour_sack(),'cat':VP.cat(),'fish_plate':VP.fish_plate(),'ladder':VP.ladder(),
           'soil_patch':VP.soil_patch(),'moonpetal_big':VP.moonpetal(big=True)}
    items.update({f'weeds_{i}':VP.weeds(i) for i in range(3)})
    items.update({f'spirit_{i}':VP.spirit(i) for i in range(4)})
    for k,c in items.items(): c.save(f'{d}/{k}.png')

class Frame:
    def __init__(s, id, W, H, seed=1, region='Valley', state='dry'):
        assert W<=48 and H<=30, 'a frame is at most 48 x 30 tiles'
        s.id, s.W, s.H = id, W, H
        s.region, s.state = region, state                 # art region (out/<region>) and ground state (dry / fresh)
        s.fords=[]; s.walk=[]                              # shallow crossings (tile rects) and always-walkable pixel rects
        s.rnd=random.Random(seed)
        s.road=[[False]*(W+1) for _ in range(H+1)]      # corner grids (dual-grid autotile)
        s.ditch=[[False]*(W+1) for _ in range(H+1)]
        s.field=set(); s.ledges={}; s.pieces={}; s.decks=set()
        s.props=[]; s.markers=[]; s.ids=set(); s.sketch=[]
        s.level=[[1]*W for _ in range(H)]                 # height tiers per tile (sketch only for now)
        s.stairs=set(); s.ramps=set(); s._faces=None
        s.shadows=[]                                       # soft contact shadows on the ground (vground)
        s.bake=False                                       # True: export the painted ground as one picture (LevelBuilder 'ground')
        s.beds=[]; s.rivers=[]; s.riv=[[False]*(W+1) for _ in range(H+1)]   # rivers painted by vground (preview)
        s.paths=[]; s.plazas=[]                            # road curves and cobbled plazas, for vground (preview)

    # ---------------- ground
    def road_rect(s, x0, y0, x1, y1): s._fill(s.road, x0, y0, x1, y1)
    def ditch_rect(s, x0, y0, x1, y1): s._fill(s.ditch, x0, y0, x1, y1)
    def _fill(s, g, x0, y0, x1, y1):
        for y in range(max(0,y0), min(s.H,y1)+1):
            for x in range(max(0,x0), min(s.W,x1)+1): g[y][x]=True
    def road_path(s, pts, half=1):
        """A road through corner points, axis-aligned segments, 2*half+1 corners wide."""
        for (ax,ay),(bx,by) in zip(pts,pts[1:]):
            s.road_rect(min(ax,bx)-half, min(ay,by)-half, max(ax,bx)+half, max(ay,by)+half)
    def road_disk(s, cx, cy, r, g=None):
        g=s.road if g is None else g
        for y in range(max(0,int(cy-r)), min(s.H,int(cy+r)+1)+1):
            for x in range(max(0,int(cx-r)), min(s.W,int(cx+r)+1)+1):
                if (x-cx)**2+(y-cy)**2<=r*r: g[y][x]=True
    def road_curve(s, pts, r=1.5, g=None, ruts=True):
        """A road along any polyline (diagonals allowed), stamped as discs of radius r in corner units.
        ruts=False: a footpath as wide as a road, no wheel ruts painted (e.g. a road that ends in steps)."""
        if g is None: s.paths.append((pts,r if ruts else 0))
        for (ax,ay),(bx,by) in zip(pts,pts[1:]):
            n=max(1,int(max(abs(bx-ax),abs(by-ay))*4))
            for i in range(n+1): s.road_disk(ax+(bx-ax)*i/n, ay+(by-ay)*i/n, r, g)
    def ditch_curve(s, pts, r=1.0):
        """A winding ditch or dry stream along a polyline (corner units)."""
        s.road_curve(pts, r, s.ditch)
    def river(s, pts, r=1.3):
        """A shallow river along a polyline (corner units). For the tile layers it is a ditch (solid);
        the preview paints it per pixel (water, wet banks, stones, reeds) instead of the ditch tiles."""
        s.road_curve(pts, r, s.ditch); s.road_curve(pts, r, s.riv); s.rivers.append((pts, r))
    def ford(s, x0, y0, x1, y1):
        """A shallow crossing: the river inside these tiles is painted pale with stepping stones and can be walked."""
        s.fords.append((x0*T, y0*T, (x1+1)*T, (y1+1)*T))
    def walkable(s, x0, y0, x1, y1):
        """Pixels that never block, whatever is painted there (e.g. under a bridge that is a prop)."""
        s.walk.append((x0, y0, x1, y1))
    def bridge(s, x, y):
        """A plank bridge 4x3 tiles, top-left tile (x,y), carrying a north-south road over a ditch.
        The ditch runs on under it; under the two middle columns (the deck) its tiles go to a non-solid
        layer so people can cross, under the outer columns (the rails) they stay solid.
        Tiles come from vbridge.py (tile_bridge_dry_{col}_{row})."""
        s.piece('tile_bridge_dry', x, y, 4, 3)
        for ty in range(3):
            for tx in (1,2): s.decks.add((x+tx,y+ty))
    def piece(s, prefix, x, y, w, h):
        """A drawn ground piece (bridge, dais...) cut into w x h tiles {prefix}_{col}_{row}, top-left tile (x,y).
        It lies on the ground under people (layer Pieces); fully clear tiles are left out."""
        for ty in range(h):
            for tx in range(w):
                name=f'{prefix}_{tx}_{ty}'
                if Image.open(f'{SHARED}/Tiles/{name}.png').getbbox(): s.pieces[(x+tx,y+ty)]=name
    def road_blob(s, cx, cy, rx, ry, wobble=0.12):
        """An uneven oval patch of road (a square or yard), corner units."""
        import math
        a,b,c=(s.rnd.uniform(0,6.3) for _ in range(3))
        for y in range(s.H+1):
            for x in range(s.W+1):
                t=math.atan2(y-cy,x-cx)
                k=1+wobble*(math.sin(3*t+a)+0.6*math.sin(5*t+b)+0.4*math.sin(7*t+c))/2
                if ((x-cx)/rx)**2+((y-cy)/ry)**2<=k*k: s.road[y][x]=True
    def ground_shadow(s, cx, cy, rx, ry):
        """A soft oval of shade painted into the ground (pixels), e.g. where a heavy prop sits."""
        s.shadows.append((cx, cy, rx, ry))
    def plaza(s, cx, cy, rx, ry):
        """A cobbled plaza: an uneven oval of road whose stones thin out into the dirt at the rim (corner units).
        The cobbles are painted by vground (preview only); the tile layers still see plain road."""
        s.road_blob(cx, cy, rx, ry); s.plazas.append((cx, cy, rx, ry))
    # ---------------- height tiers (sketch): a cliff face hangs below every south-facing edge
    FACE_H={1:1,2:2,3:2}                                  # face height in tiles by the upper tier
    def level_rect(s, x0, y0, x1, y1, lv):
        for y in range(max(0,y0),min(s.H-1,y1)+1):
            for x in range(max(0,x0),min(s.W-1,x1)+1): s.level[y][x]=lv
        s._faces=None
    def level_cols(s, x0, rows, lv, north=True):
        """Uneven tier edge: rows[i] is the last tier row of column x0+i (north=True fills rows 0..r, else r..H-1)."""
        for i,r in enumerate(rows):
            x=x0+i
            if not 0<=x<s.W: continue
            for y in (range(0,r+1) if north else range(r,s.H)): s.level[y][x]=lv
        s._faces=None
    def stair(s, x0, x1, y0, y1):
        for y in range(y0,y1+1):
            for x in range(x0,x1+1): s.stairs.add((x,y))
    def ramp(s, x0, x1, y0, y1):
        for y in range(y0,y1+1):
            for x in range(x0,x1+1): s.ramps.add((x,y))
    def faces(s):
        """Tiles covered by a south-facing cliff face: {(x,y): 'face'|'stair'|'ramp'}."""
        if s._faces is None:
            s._faces={}
            for y in range(s.H-1):
                for x in range(s.W):
                    up,lo=s.level[y][x],s.level[y+1][x]
                    if up>lo:
                        for k in range(1,s.FACE_H[up]+1):
                            t=(x,y+k)
                            if t[1]<s.H: s._faces[t]='stair' if t in s.stairs else 'ramp' if t in s.ramps else 'face'
        return s._faces
    def todo(s, label, x0, y0, x1, y1, ellipse=False):
        """Sketch-only placeholder for art that does not exist yet (drawn in the preview, not exported)."""
        s.sketch.append((label,x0,y0,x1,y1,ellipse))
    def field_rect(s, x0, y0, x1, y1):
        for y in range(y0,y1+1):
            for x in range(x0,x1+1): s.field.add((x,y))
    def bed(s, x0, y0, x1, y1, framed=True):
        """A raised vegetable bed (tiles x0..x1, y0..y1): field tiles for the game, painted per pixel in the
        preview by vground (plank frame, ridged soil, plants). framed=False: an open field, no plank rim."""
        s.field_rect(x0, y0, x1, y1); s.beds.append((x0, y0, x1, y1, framed))
    def ledge(s, x0, x1, y):
        for x in range(x0,x1+1): s.ledges[(x,y)]='l' if x==x0 else 'r' if x==x1 else 'm'

    # ---------------- things
    def prop(s, id, sprite, x, y, col=None):
        assert id not in s.ids, id
        s.ids.add(id); s.props.append(dict(id=id,sprite=sprite,x=int(x),y=int(y),col=col if col is not None else col_for(sprite)))
    def mark(s, id, x, y, w=0, h=0): s.markers.append(dict(id=id,x=int(x),y=int(y),w=int(w),h=int(h)))
    def exit(s, target, side, at, aty=0):
        """Same geometry as ValleyTempLayout.AddExitMarkers in C#."""
        W,H=s.W*T,s.H*T; a=at*T; band,wide,inward=16,48,56
        if side=='top': tr=(a,band//2,wide,band); sp=(a,inward)
        elif side=='bottom': tr=(a,H-band//2,wide,band); sp=(a,H-inward)
        elif side=='left': tr=(band//2,a,band,wide); sp=(inward,a)
        elif side=='right': tr=(W-band//2,a,band,wide); sp=(W-inward,a)
        else: tr=(a,aty*T,24,12); sp=(a,aty*T+28)
        s.mark('exit_'+target,*tr); s.mark('from_'+target,*sp)

    # ---------------- planting trees where nothing else is
    def blocked(s, px, py, gap=2):
        tx,ty=px//T,py//T
        for dy in range(-gap,gap+1):
            for dx in range(-gap,gap+1):
                x,y=min(s.W,max(0,tx+dx)),min(s.H,max(0,ty+dy))
                if s.road[y][x] or s.ditch[y][x] or (x,y) in s.field or (x,y) in s.ledges: return True
                if (x,y) in s.faces() or (x,y+1) in s.faces(): return True
        for p in s.props:
            if abs(p['x']-px)<26 and abs(p['y']-py)<22: return True
            if p['col'] and abs(p['x']-px)<p['col'][0]/2+14 and p['y']-90<py<p['y']+14 and p['col'][0]>40: return True
        for m in s.markers:
            if abs(m['x']-px)<max(32,m['w']) and abs(m['y']-py)<max(32,m['h'])+16: return True   # keep exits clear
        return False
    def scatter(s, kinds, n, box, tries=400, gap=2):
        x0,y0,x1,y1=box; placed=0
        for _ in range(tries):
            if placed>=n: break
            x,y=s.rnd.randrange(x0,x1),s.rnd.randrange(y0,y1)
            if s.blocked(x,y,gap): continue
            k=s.rnd.choice(kinds); s.prop(f'{k.split("_")[0].capitalize()}{len(s.props)}',k,x,y); placed+=1
    def tree_ring(s, kinds=None):
        kinds=kinds or [f'tree_oak_{s.state}_{i}' for i in range(3)]+[f'tree_pine_{s.state}_{i}' for i in range(2)]
        W,H=s.W*T,s.H*T
        for x in range(12,W-8,26):
            for y in (30,H-4):
                px,py=x+s.rnd.randrange(-5,6),y+s.rnd.randrange(-3,1)
                if not s.blocked(px,py,1): s.prop(f'Tree{len(s.props)}',s.rnd.choice(kinds),px,py)
        for y in range(56,H-16,26):
            for x in (10,W-10):
                px,py=x+s.rnd.randrange(-3,4),y+s.rnd.randrange(-5,6)
                if not s.blocked(px,py,1): s.prop(f'Tree{len(s.props)}',s.rnd.choice(kinds),px,py)

    # ---------------- export
    def _code(s, g, x, y):
        return (1 if g[y][x] else 0)|(2 if g[y][x+1] else 0)|(4 if g[y+1][x] else 0)|(8 if g[y+1][x+1] else 0)
    def zone(s, x, y):
        """Smooth 0..1 value noise (about 6 tiles across): low = quiet flat ground, high = busy ground."""
        import math
        def r(i,j): return int(hashlib.md5(f'{s.id}z{i},{j}'.encode()).hexdigest()[:6],16)/0xffffff
        fx,fy=x/6,y/6; i,j=int(fx),int(fy); u,v=fx-i,fy-j
        u,v=u*u*(3-2*u),v*v*(3-2*v)
        return (r(i,j)*(1-u)+r(i+1,j)*u)*(1-v)+(r(i,j+1)*(1-u)+r(i+1,j+1)*u)*v
    def decor(s):
        """Overlay clusters (tufts, pebbles, leaves, dead flowers) of 1-3 tiles; clusters never touch edge to edge,
        they sit more often in busy zones and along walls, never on fields, ditches, walls, steps or under buildings."""
        W,H=s.W,s.H; out=['']*(W*H); owner={}
        if not getattr(s,'decorated',True): return out          # e.g. the forest: no overlay tiles drawn for its state
        F=s.faces()
        def road_tile(x,y): return s._code(s.road,x,y)==15
        def free(x,y):
            if not (0<=x<W and 0<=y<H) or (x,y) in owner: return False
            if (x,y) in F or (x,y) in s.field or (x,y) in s.ledges or (x,y) in s.pieces or s._code(s.ditch,x,y): return False
            if s._code(s.road,x,y) not in (0,15): return False                    # keep road edges clean
            px,py=x*T+8,y*T+8
            for p in s.props:
                c=p['col']
                if c and c[0]>40 and abs(p['x']-px)<c[0]/2+8 and p['y']-70<py<p['y']+8: return False
            return True
        rnd=random.Random(int(hashlib.md5(s.id.encode()).hexdigest()[:8],16))
        cells=[(x,y) for y in range(H) for x in range(W)]; rnd.shuffle(cells)
        cid=0
        for x,y in cells:
            if not free(x,y): continue
            near_wall=any((x+dx,y+dy) in F for dx in (-1,0,1) for dy in (-2,-1,1,2))
            p=0.07+0.3*s.zone(x,y)+(0.35 if near_wall else 0)
            if road_tile(x,y): p=0.06
            if rnd.random()>p: continue
            if any(owner.get((x+dx,y+dy)) is not None for dx,dy in ((1,0),(-1,0),(0,1),(0,-1))): continue
            if road_tile(x,y): fam='rpebble'
            else: fam=rnd.choices(['tuft','leaf','flower','pebble'],[0.5 if not near_wall else 0.7,0.2,0.15,0.15])[0]
            n={'tuft':3,'pebble':2,'rpebble':2,'leaf':2,'flower':2}[fam]
            group=[(x,y)]
            for _ in range(rnd.randrange(0,4)):
                gx,gy=rnd.choice(group); nx,ny=gx+rnd.choice((-1,1,0)),gy+rnd.choice((0,0,1))
                if (nx,ny) in group or not free(nx,ny) or road_tile(nx,ny)!=road_tile(x,y): continue
                if any(owner.get((nx+dx,ny+dy)) not in (None,cid) for dx,dy in ((1,0),(-1,0),(0,1),(0,-1))): continue
                group.append((nx,ny))
            for gx,gy in group:
                owner[(gx,gy)]=cid; out[gy*W+gx]=f'tile_decor_{s.state}_{fam}_{rnd.randrange(n)}'
            cid+=1
        return out
    def layers(s):
        ground=[];field=[];path=[];ditch=[];ledge=[]
        for y in range(s.H):
            for x in range(s.W):
                h=int(hashlib.md5(f'{s.id}{x},{y}'.encode()).hexdigest(),16)%10
                z=s.zone(x,y)
                if z<0.4: g=4+h%2                                   # quiet, nearly flat ground
                elif z>0.68: g=[1,2,3,2,1,3,2,1,2,3][h]             # thicker, livelier ground
                else: g=[0,0,0,1,1,2,0,0,3,1][h]
                st=s.state
                ground.append(f'tile_grass_{st}_{g}')
                field.append(f'tile_field_{st}_{(x*7+y*3)%3}' if (x,y) in s.field else '')
                c=s._code(s.road,x,y); path.append(f'tile_road_{st}_{c}' if c else '')
                c=s._code(s.ditch,x,y); ditch.append(f'tile_ditch_{st}_{c}' if c else '')
                ledge.append(f'tile_ledge_{st}_{s.ledges[(x,y)]}' if (x,y) in s.ledges else '')
        decor=s.decor()
        L=[dict(name='Ground',order=-100,tiles=ground,solid=False),dict(name='Field',order=-99,tiles=field,solid=False),
           dict(name='Decor',order=-95,tiles=decor,solid=False),
           dict(name='Path',order=-98,tiles=path,solid=False),dict(name='Ditch',order=-97,tiles=ditch,solid=True),
           dict(name='Ledge',order=-96,tiles=ledge,solid=True)]
        if s.decks:
            under=['']*(s.W*s.H)
            for x,y in s.decks:                             # the ditch under a bridge deck must not block the crossing
                i=y*s.W+x; under[i],ditch[i]=ditch[i],''
            L.insert(4,dict(name='DitchUnderBridge',order=-97,tiles=under,solid=False))
        if s.bake:                                          # baked ground: the cliff faces need colliders of their own
            F=s.faces()
            L.append(dict(name='Walls',order=-93,solid=True,
                          tiles=['tile_solid' if F.get((i%s.W,i//s.W))=='face' else '' for i in range(s.W*s.H)]))
        if s.pieces:                                        # bridges and other drawn pieces: on the ground, under people
            L.append(dict(name='Pieces',order=-94,solid=False,
                          tiles=[s.pieces.get((i%s.W,i//s.W),'') for i in range(s.W*s.H)]))
        return L
    def export(s):
        L=s.layers()
        d=f'out/{s.region}/{s.id}'; os.makedirs(d,exist_ok=True)
        layout=dict(name=f'{s.region}_{s.id}',width=s.W,height=s.H,tile=T,layers=L,props=s.props,markers=s.markers)
        if s.bake:
            # the ground as the preview paints it (grass, roads, cobbles, river, beds, cliffs, steps, bridge),
            # without props or markers; the game draws it as one sprite and keeps the tile layers as colliders
            s.ground_image(L).save(f'{d}/{s.id}_ground.png'); layout['ground']=f'{s.id}_ground.png'
            layout['blocks']=s.blocks()                     # river and walls, traced from the painting
            for l in L:                                      # so the coarse tile colliders for them go
                if l['name'] in ('Ditch','Walls'): l['solid']=False
            Image.new('RGBA',(T,T),(128,128,128,255)).save(f'{SHARED}/Tiles/tile_solid.png')
        json.dump(layout,open(f'{d}/{s.id}.json','w'),ensure_ascii=False)
        s.preview(L)
        print(f'{s.id}: {s.W}x{s.H} tiles, {len(s.props)} props, {len(s.markers)} markers')
    def preview_tiers(s, pv):
        """Height tiers painted by vcliff (walls, lips, steps, ramps, shadows)."""
        if all(v==1 for row in s.level for v in row): return
        import vcliff; vcliff.paint(s, pv)
    def ground_image(s, L):
        """Everything under people: painted ground, tile layers that draw, cliffs and steps (1x)."""
        import vground, numpy as np
        s.block=np.zeros((s.H*T,s.W*T),bool)               # walk-blocking mask, filled by vground (river) and vcliff (walls)
        pv=vground.paint(s, s.state)                       # grass, roads, ruts and cobbles painted per pixel
        for layer in L:
            if layer['name'] in ('Ground','Path','Walls'): continue
            for i,name in enumerate(layer['tiles']):
                if layer['name']=='Ditch' and s._code(s.riv,i%s.W,i//s.W): continue   # rivers are painted by vground
                if layer['name']=='Field' and any(b[0]<=i%s.W<=b[2] and b[1]<=i//s.W<=b[3] for b in s.beds): continue   # so are beds
                if name and '_rpebble_' not in name: pv.alpha_composite(s._tile(name),((i%s.W)*T,(i//s.W)*T))
        s.preview_tiers(pv)
        for y in range(s.H):                                # tile ditches (not rivers): block the quarters they cover
            for x in range(s.W):
                c=s._code(s.ditch,x,y)
                if not c or s._code(s.riv,x,y): continue
                for bit,(qx,qy) in ((1,(0,0)),(2,(1,0)),(4,(0,1)),(8,(1,1))):
                    if c&bit: s.block[y*T+qy*8:y*T+qy*8+8,x*T+qx*8:x*T+qx*8+8]=True
        for x,y in s.decks: s.block[y*T:(y+1)*T,x*T:(x+1)*T]=False   # bridge decks cross the river
        for x0,y0,x1,y1 in s.walk: s.block[y0:y1,x0:x1]=False
        return pv
    def blocks(s, cell=4):
        """The walk-blocking mask as boxes [x,y,w,h,...] in pixels: cells of `cell` px that are at least half
        blocked, merged into runs along each row, then runs stacked when the next rows repeat them."""
        import numpy as np
        H,W=s.block.shape; g=s.block[:H//cell*cell,:W//cell*cell].reshape(H//cell,cell,W//cell,cell).mean(axis=(1,3))>=0.5
        runs=[]
        for r in range(g.shape[0]):
            c=0
            while c<g.shape[1]:
                if g[r,c]:
                    c0=c
                    while c<g.shape[1] and g[r,c]: c+=1
                    runs.append([c0,r,c-c0,1])
                else: c+=1
        merged={}; out=[]
        for c0,r,w,h in runs:                                       # stack identical runs from the row above
            k=(c0,w,r-1)
            if k in merged:
                b=merged.pop(k); b[3]+=1; merged[(c0,w,r)]=b
            else:
                b=[c0,r,w,1]; out.append(b); merged[(c0,w,r)]=b
        return [v*cell for b in out for v in b]
    def _tile(s, name):
        if not hasattr(s,'_tiles'): s._tiles={}
        if name not in s._tiles: s._tiles[name]=Image.open(f'{SHARED}/Tiles/{name}.png').convert('RGBA')
        return s._tiles[name]
    def preview(s, L):
        cache={}
        def img(folder,name):
            if name not in cache:
                own=f'out/{s.region}/{folder}/{name}.png'                 # the region's own art first, then the valley's
                cache[name]=Image.open(own if os.path.exists(own) else f'{SHARED}/{folder}/{name}.png').convert('RGBA')
            return cache[name]
        pv=s.ground_image(L)
        for p in sorted(s.props,key=lambda p:p['y']):
            im=img('Props',p['sprite']); pv.alpha_composite(im,(p['x']-im.width//2,p['y']-im.height))
        from PIL import ImageDraw
        if s.sketch:
            ov=Image.new('RGBA',pv.size); od=ImageDraw.Draw(ov)
            for label,x0,y0,x1,y1,ell in s.sketch:
                (od.ellipse if ell else od.rectangle)((x0,y0,x1,y1),fill=(255,120,200,70),outline=(255,80,190,255))
            pv.alpha_composite(ov)
            sd=ImageDraw.Draw(pv)
            for label,x0,y0,x1,y1,ell in s.sketch: sd.text((x0+2,y0+1),label,fill=(255,255,255,255),stroke_width=1,stroke_fill=(120,0,80,255))
        dr=ImageDraw.Draw(pv)
        for m in s.markers:
            col=(230,60,60,255) if m['id'].startswith('exit_') else (80,160,255,255) if m['id'].startswith('from_') else (255,230,80,255)
            if m['w']: dr.rectangle((m['x']-m['w']//2,m['y']-m['h']//2,m['x']+m['w']//2,m['y']+m['h']//2),outline=col)
            else: dr.ellipse((m['x']-3,m['y']-3,m['x']+3,m['y']+3),outline=col)
        pv.resize((pv.width*2,pv.height*2),Image.NEAREST).save(f'out/pv_{s.region.lower()}_{s.id}.png')
