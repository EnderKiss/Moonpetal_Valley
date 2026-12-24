# Test ground for the stair feel (Moonpetal > Tests > Create Stair Test Scene): a piece of the Square
# around the main steps, painted like the preview (ground, walls, steps) but without props or markers,
# plus a JSON with the solid wall tiles and the stair flights so the Unity test scene can add colliders.
# Run from Tools/ArtScripts: python stair_test.py  ->  Assets/Art/Environment/Tests/StairTest/
import json, os, io, contextlib
OUT='../../Assets/Art/Environment/Tests/StairTest'
X0,Y0,X1,Y1=13,2,33,15            # crop in Square tiles (inclusive start, exclusive end)
T=16

with contextlib.redirect_stdout(io.StringIO()):
    import valley_square_map as M  # builds the Square frame (and refreshes its preview)
import vground
f=M.f
pv=vground.paint(f)
from PIL import Image
for layer in f.layers():
    if layer['name'] in ('Ground','Path'): continue
    for i,name in enumerate(layer['tiles']):
        if name and '_rpebble_' not in name:
            pv.alpha_composite(Image.open(f'out/Valley/Shared/Tiles/{name}.png').convert('RGBA'),((i%f.W)*T,(i//f.W)*T))
f.preview_tiers(pv)
crop=pv.crop((X0*T,Y0*T,X1*T,Y1*T))
os.makedirs(OUT,exist_ok=True)
crop.save(f'{OUT}/stair_test_ground.png')

F=f.faces()
solid=[dict(x=x-X0,y=y-Y0) for (x,y),k in sorted(F.items()) if k=='face' and X0<=x<X1 and Y0<=y<Y1]
# one flight per 4-connected group of stair tiles, with the step count vcliff paints
left={t for t,k in F.items() if k=='stair' and X0<=t[0]<X1 and Y0<=t[1]<Y1}; flights=[]
while left:
    st=[left.pop()]; g=set(st)
    while st:
        x,y=st.pop()
        for n in ((x+1,y),(x-1,y),(x,y+1),(x,y-1)):
            if n in left: left.remove(n); g.add(n); st.append(n)
    xs=[x for x,_ in g]; ys=[y for _,y in g]
    rows=max(ys)-min(ys)+1
    flights.append(dict(x=min(xs)-X0,y=min(ys)-Y0,w=max(xs)-min(xs)+1,h=rows,steps=max(2,round(rows*T/7))))
data=dict(tile=T,width=X1-X0,height=Y1-Y0,solid=solid,stairs=flights,
          spawn=dict(x=22.5-X0,y=4.5-Y0))   # on the upper road, above the main steps (tile units)
json.dump(data,open(f'{OUT}/stair_test.json','w'),indent=1)
print(OUT, crop.size, len(solid),'solid tiles', flights)
