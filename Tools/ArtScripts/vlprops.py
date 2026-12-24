# Props for the six valley frames, each in a dry (withered) and a fresh (revived) version where it changes.
# Names: <prop>_dry / <prop>_fresh (animated: windmill_fresh_0..3). Pivot is the bottom centre (Props folder).
# Run from Tools/ArtScripts: python vlprops.py  ->  out/Valley/Shared/Props + out/pv_valley_props.png
import os, math, random
from PIL import Image
from kit import *
import vprops as VP
from vprops import STONE, PLANK, GLASS, ROOFR, WARM, drop_shadow
from terrain import GRASS
OUT='out/Valley/Shared/Props'
STATES=('dry','fresh')
RUST=ramp(18,0.55,0.58,step=8)
CLEAR=(0,0,0,0)
DRYLEAF=ramp(42,0.36,0.52,step=8)   # withered foliage: olive brown, not just a dull green

def w(R, state, amt=1.0): return wither(R,amt) if state=='dry' else R

def bricks(c, x0, y0, x1, y1, S):
    c.rect(x0,y0,x1,y1,S[2])
    for y in range(y0,y1,5):
        off=((y-y0)//5)%2*5
        for x in range(x0-5+off,x1,10):
            c.rect(max(x0,x+1),y+1,min(x1,x+9),min(y1,y+4),S[3]); c.hl(max(x0,x+1),min(x1,x+9),y+1,S[4])

def specks(c, rnd, n, cols, box):
    x0,y0,x1,y1=box
    for _ in range(n):
        x,y=rnd.randrange(x0,x1),rnd.randrange(y0,y1)
        if c.get(x,y)[3]: c.px(x,y,rnd.choice(cols))

# ---------------------------------------------------------------- frame 1: bus stop
def bus_shelter(state):
    c=C(48,44); M=w(METAL,state,0.6); G=w(GLASS,state); W=w(PLANK,state); rnd=random.Random(1)
    for x in (3,42):                                   # posts
        c.rect(x,8,x+3,42,M[2]); c.vl(x,8,42,M[3])
    c.rect(6,12,42,30,G[3]); c.hl(6,42,12,G[4])        # back glass
    for x in (18,30): c.vl(x,12,30,M[1])
    c.rect(8,30,40,34,W[3]); c.hl(8,40,30,W[4]); c.hl(8,40,33,W[1])   # bench
    for x in (10,37): c.rect(x,34,x+2,41,W[1])
    c.rect(0,4,48,10,M[3]); c.hl(0,48,4,M[5]); c.hl(0,48,9,M[1])     # roof
    if state=='dry':
        for x in range(30,42): c.px(x,12+(x-30)//2,G[1]); c.px(x,20-(x-30)//3,G[1])  # cracked pane
        c.rect(19,13,30,22,CLEAR)                                     # missing pane
        for x in range(26,33): c.px(x,4,CLEAR); c.px(x,5,CLEAR)       # dented roof edge
        specks(c,rnd,30,[RUST[2],RUST[3],RUST[4]],(0,4,48,42))
        c.rect(14,31,22,33,W[2])                                      # sagging plank
    c.outline(M,M[1]); drop_shadow(c,2,46,42,2); return c

def signpost_dir(state):
    c=C(32,40); W=w(PLANK,state); rnd=random.Random(2)
    c.rect(14,4,18,39,W[2]); c.vl(14,4,39,W[3])
    def board(y, right, tilt=0):
        b=C(32,40)
        if right: b.poly([(16,y),(26,y),(30,y+3+tilt),(26,y+6+tilt*2),(16,y+6)],W[3])
        else: b.poly([(16,y),(6,y),(2,y+3),(6,y+6),(16,y+6)],W[3])
        b.outline(W,W[4]); c.paste(b)
        ink=W[1] if state=='fresh' else W[2]
        for x in (range(18,25,2) if right else range(8,15,2)): c.px(x,y+3+(tilt if right else 0),ink)
    board(7,True); board(15,False)
    board(23,True, 3 if state=='dry' else 0)            # the lowest board hangs loose when withered
    if state=='dry': specks(c,rnd,6,[W[1]],(2,6,30,32))
    drop_shadow(c,11,21,39,1); return c

def fallen_tree():
    c=C(72,28); B=wither(DWOOD,0.4); L=LWOOD
    c.poly([(2,10),(10,4),(14,8),(12,22),(4,26),(0,18)],B[1])          # torn roots
    for (x0,y0,x1,y1) in ((2,12,8,10),(4,20,10,24),(6,6,11,9)): c.hl(min(x0,x1),max(x0,x1),y0,B[0])
    c.rect(10,10,62,22,B[2]); c.hl(10,62,10,B[3]); c.hl(10,62,21,B[1])
    for x in range(14,60,6): c.vl(x,12,20,B[1]); c.px(x+2,14,B[3])
    c.ellipse(56,8,68,24,L[3]); c.ellipse(58,10,66,22,L[4]); c.ellipse(60,13,64,19,L[3]); c.px(62,16,L[2])
    for (x,y) in ((24,9),(40,9),(32,22)):                              # broken branch stubs
        c.rect(x,y-4 if y<12 else y,x+3,y if y<12 else y+4,B[2])
    c.outline(B,B[2]); drop_shadow(c,6,66,23,3); return c

# ---------------------------------------------------------------- frame 3: village square
from vwell import well   # the village well

def notice_board(state):
    c=C(32,36); W=w(PLANK,state); P=w(CREAM,state); rnd=random.Random(5)
    for x in (4,26): c.rect(x,10,x+3,35,W[2]); c.vl(x,10,35,W[3])
    c.rect(1,5,31,24,W[1]); c.rect(3,7,29,22,W[3])
    c.rect(0,2,32,6,W[2]); c.hl(0,32,2,W[4])
    if state=='fresh':
        for (x,y,col) in ((5,9,CREAM),(14,8,ROSE),(22,10,LAV),(9,15,BRASS),(19,16,CREAM)):
            c.rect(x,y,x+6,y+5,col[4]); c.hl(x+1,x+5,y+2,col[2]); c.px(x+3,y,ROSE[2])
    else:
        c.poly([(6,9),(12,9),(12,13),(9,15),(6,14)],P[3]); c.hl(7,11,11,P[1])
        c.poly([(18,13),(25,12),(24,18),(19,19)],P[2]); c.px(21,13,RUST[2])
        specks(c,rnd,6,[W[1]],(3,7,29,22))
    c.outline(W,W[1]); drop_shadow(c,3,30,35,1); return c

def window(state):
    """Overlay for the old building walls: boarded up (dry) or lamp-lit (fresh)."""
    c=C(14,12); D=DWOOD
    c.rect(0,0,14,11,D[1])
    if state=='dry':
        c.rect(1,1,13,10,(40,34,44))
        P=wither(PLANK)
        for k in range(14):
            c.px(k,2+k*7//13,P[3]); c.px(k,3+k*7//13,P[2])
            c.px(k,9-k*7//13,P[3]); c.px(k,8-k*7//13,P[2])
    else:
        c.rect(1,1,13,10,WARM); c.vl(7,1,10,D[1]); c.hl(1,13,5,D[1]); c.px(2,2,(255,246,214))
    c.hl(0,14,11,D[2]); return c

# ---------------------------------------------------------------- frame 4: fields
def windmill(state, frame=0):
    c=C(64,92); S=w(STONE,state,0.6); R=w(ROOFR,state); W=w(PLANK,state)
    t=C(64,92); t.poly([(18,90),(46,90),(40,30),(24,30)],S[2])         # tapered tower
    for y in range(34,90,6):                                             # plank seams, on the tower only
        for x in range(64):
            if t.get(x,y)[3]: t.px(x,y,S[1])
    t.poly([(24,30),(25,30),(19,90),(18,90)],S[4])
    t.rect(28,74,36,90,DWOOD[1]); t.rect(29,76,35,90,w(DWOOD,state)[3])  # door
    t.rect(29,46,35,52,(40,34,44) if state=='dry' else WARM)
    t.outline(S,S[1])
    c.paste(t)
    cap=C(64,92); cap.poly([(20,32),(32,20),(44,32)],R[3]); cap.hl(21,44,31,R[1]); cap.outline(R,R[1]); c.paste(cap)
    cx,cy=32,26
    blades=[0,1,2,3]; lengths=[26,26,26,26]
    if state=='dry': blades=[0,1,3]; lengths=[26,12,26,22]                # one lost, one snapped
    base=(frame*22.5 if state=='fresh' else 12)
    sails=C(64,92)
    for b in blades:
        a=math.radians(base+b*90); L=lengths[b]
        ux,uy=math.cos(a),math.sin(a); vx,vy=-uy,ux
        for k in range(L):
            sails.px(round(cx+ux*k),round(cy+uy*k),W[1])
        if L>8:
            quad=[(cx+ux*7,cy+uy*7),(cx+ux*L,cy+uy*L),(cx+ux*L+vx*6,cy+uy*L+vy*6),(cx+ux*7+vx*6,cy+uy*7+vy*6)]
            q=C(64,92); q.poly([(round(x),round(y)) for x,y in quad],W[3] if state=='fresh' else wither(DWOOD,0.5)[2])
            for k in range(8,L,4):                                         # lattice
                for j in range(0,7): q.px(round(cx+ux*k+vx*j),round(cy+uy*k+vy*j),W[1])
            if state=='dry':                                               # a torn hole near the tip
                for k in range(L-8,L-3):
                    for j in range(3,6): q.px(round(cx+ux*k+vx*j),round(cy+uy*k+vy*j),CLEAR)
            sails.paste(q)
    sails.ellipse(cx-2,cy-2,cx+3,cy+3,DWOOD[1]); c.paste(sails)
    drop_shadow(c,16,48,90,2); return c

def scarecrow(state):
    c=C(24,40); W=DWOOD; Sh=w(ROSE,state); Hat=w(BRASS,state,0.7); rnd=random.Random(6)
    c.rect(11,10,13,39,W[2]); c.hl(2,22,17,W[2]); c.hl(2,22,18,W[1])
    s=C(24,40); s.poly([(6,15),(18,15),(19,29),(5,29)],Sh[3]); s.vl(12,16,29,Sh[2])
    s.hl(6,18,15,Sh[4])
    if state=='dry':
        for (x,y) in ((8,22),(9,22),(15,25),(16,26)): s.px(x,y,CLEAR)
    s.outline(Sh,Sh[2]); c.paste(s)
    for x in (1,2,21,22): c.px(x,16+(x%2),STRAW[4])                       # straw hands
    c.ellipse(8,5,16,14,CARD[3]); c.px(10,9,INK); c.px(13,9,INK); c.hl(10,14,11,CARD[1])
    h=C(24,40)
    if state=='dry': h.poly([(6,6),(17,3),(18,5),(7,8)],Hat[2]); h.rect(9,1,15,5,Hat[3])
    else:
        h.hl(4,20,6,Hat[2]); h.hl(5,19,5,Hat[3]); h.rect(8,1,16,5,Hat[3]); h.hl(8,16,4,ROSE[3]); h.px(15,3,CREAM[5])
    h.outline(Hat,Hat[1]); c.paste(h)
    drop_shadow(c,8,16,39,1); return c

# ---------------------------------------------------------------- frame 5: overgrown lane
def stone_gate(state):
    c=C(64,60); S=w(STONE,state,0.5); L=w(LEAF,state,0.9); rnd=random.Random(7)
    a=C(64,60)
    bricks(a,2,16,14,58,S); bricks(a,50,16,62,58,S)
    for y in range(0,30):
        for x in range(0,64):
            dx,dy=(x-32)/31,(y-22)/20; di=(x-32)/19,(y-22)/12
            if y<=22 and dx*dx+dy*dy<=1 and di[0]**2+di[1]**2>1: a.px(x,y,S[3] if (x+y)%9 else S[2])
    a.rect(2,14,14,17,S[4]); a.rect(50,14,62,17,S[4])
    a.outline(S,S[1]); c.paste(a)
    # Vines: up each pillar, then along the arch toward the keystone.
    path=[]
    for side in (0,1):
        x=9 if side==0 else 55
        for y in range(57,15,-1):
            x=max(4,min(12,x+rnd.choice((-1,0,0,1)))) if side==0 else max(52,min(60,x+rnd.choice((-1,0,0,1))))
            path.append((x,y))
        reach=0.95 if state=='fresh' else 0.55                            # withered vines stop short
        for k in range(0,int(40*reach)):
            a=math.pi*(1-k/80) if side==0 else math.pi*(k/80)
            path.append((round(32+math.cos(a)*25),round(22-math.sin(a)*16)+rnd.choice((0,0,1))))
    dead=wither(DWOOD,0.6)
    for i,(x,y) in enumerate(path):
        if state=='dry' and i%9<2: continue                               # gaps in the dead stems
        c.px(x,y,(dead[2] if state=='dry' else L[2]))
        if i%3==0:                                                        # leaf clusters
            for dx,dy in ((1,0),(-1,0),(0,-1)):
                if rnd.random()<(0.8 if state=='fresh' else 0.35): c.px(x+dx,y+dy,L[3] if dy else L[4])
    if state=='fresh':
        for (x,y) in rnd.sample(path,16): c.px(x+1,y,rnd.choice([ROSE[4],LAV[4],CREAM[5]]))
    drop_shadow(c,2,14,58,2); drop_shadow(c,50,62,58,2); return c

def hedge(state, v=0):
    """A 32 px hedge block that tiles side by side."""
    c=C(32,30); L=DRYLEAF if state=='dry' else LEAF; rnd=random.Random(v*3+(0 if state=='fresh' else 1))
    c.rect(0,10,32,28,L[2])
    for cx in (0,16,32): c.ellipse(cx-10,2,cx+10,20,L[3])
    for cx in (0,16,32): c.ellipse(cx-6,4,cx+4,12,L[4])
    c.hl(0,32,27,L[1]); c.hl(0,32,26,L[1])
    if state=='dry':
        T=wither(DWOOD)
        for _ in range(5):                                   # dead twigs poking out of the top
            x=rnd.randrange(2,30); y=rnd.randrange(3,8)
            c.px(x,y,T[2]); c.px(x+1,y-1,T[2]); c.px(x+1,y-2,T[1])
        specks(c,rnd,14,[L[1],T[1]],(0,4,32,26))
    else:
        specks(c,rnd,8,[L[5]],(0,4,32,14))
        for _ in range(3): x,y=rnd.randrange(2,30),rnd.randrange(8,22); c.px(x,y,ROSE[4]); c.px(x+1,y,ROSE[3])
    c.outline(L,L[1]); return c

# ---------------------------------------------------------------- frame 6: greenhouse yard
def glass_shards():
    c=C(16,8); G=GLASS
    for (x,y,l) in ((2,5,3),(7,3,4),(12,6,2),(5,7,2)):
        for k in range(l): c.px(x+k,y-k//2,G[4] if k%2 else G[5])
    return c

from vlamp import street_lamp   # the village street lamp
import vflora as VF              # trees and bushes
import vsquareprops as VSQ       # crates, mailbox, parcels, laundry line, toys (Square)
import vfence as VFN             # split-rail fence pieces

# ---------------------------------------------------------------- old valley props in both states
def legacy(fn, state):
    """Draws an existing vprops prop with withered ramps swapped in for the dry version."""
    if state=='fresh': return fn()
    saved=(VP.LEAF,VP.PLANK,VP.DWOOD,VP.STONE)
    VP.LEAF,VP.PLANK,VP.DWOOD,VP.STONE=DRYLEAF,wither(PLANK),wither(DWOOD,0.5),wither(STONE,0.5)
    try: return fn()
    finally: VP.LEAF,VP.PLANK,VP.DWOOD,VP.STONE=saved

# ---------------------------------------------------------------- export + preview
def build():
    p={}
    for s in STATES:
        p[f'bus_shelter_{s}']=bus_shelter(s); p[f'signpost_{s}']=VSQ.signpost(s)
        p[f'well_{s}']=well(s); p[f'notice_board_{s}']=VSQ.notice_board(s); p[f'window_{s}']=window(s)
        p[f'scarecrow_{s}']=scarecrow(s); p[f'stone_gate_{s}']=stone_gate(s); p[f'street_lamp_{s}']=street_lamp(s)
        for v in range(2): p[f'hedge_{s}_{v}']=hedge(s,v)
        for k in ('crates','mailbox','parcels','laundry_line','toys'): p[f'{k}_{s}']=getattr(VSQ,k)(s)
        for i in range(3): p[f'tree_oak_{s}_{i}']=VF.tree_oak(s,i); p[f'bush_{s}_{i}']=VF.bush(s,i)
        for i in range(2): p[f'tree_pine_{s}_{i}']=VF.tree_pine(s,i)
        for k in ('fence_h','fence_hl','fence_hr','fence_v','fence_bl','fence_br','fence_post'): p[f'{k}_{s}']=getattr(VFN,k)(s)
        p[f'rock_{s}']=legacy(VP.rock,s)
    p['fence_h_broken_dry']=VFN.fence_h_broken('dry')
    p['windmill_dry']=windmill('dry')
    for f in range(4): p[f'windmill_fresh_{f}']=windmill('fresh',f)
    p['fallen_tree']=fallen_tree(); p['glass_shards']=glass_shards()
    return p

def preview(p):
    S=3; pad=6
    rows={'dry':[k for k in p if '_dry' in k or k in ('fallen_tree','glass_shards')],'fresh':[k for k in p if '_fresh' in k]}
    bg={'dry':STRAW[3],'fresh':GRASS[3]}
    width=max(sum(p[k].w*S+pad for k in r) for r in rows.values())
    hmax={s:max(p[k].h for k in r)*S for s,r in rows.items()}
    sheet=Image.new('RGBA',(width,sum(hmax.values())+pad),(20,18,26,255)); y=0
    for s,r in rows.items():
        band=Image.new('RGBA',(width,hmax[s]),bg[s]+(255,)); x=0
        for k in r:
            im=p[k].im.resize((p[k].w*S,p[k].h*S),Image.NEAREST); band.alpha_composite(im,(x,hmax[s]-im.height)); x+=im.width+pad
        sheet.alpha_composite(band,(0,y)); y+=hmax[s]+pad
    sheet.save('out/pv_valley_props.png')

if __name__=='__main__':
    os.makedirs(OUT,exist_ok=True)
    props=build()
    for k,c in props.items(): c.save(f'{OUT}/{k}.png')
    preview(props)
    print(len(props),'props')
