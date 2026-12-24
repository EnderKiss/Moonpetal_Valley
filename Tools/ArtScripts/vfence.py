# Rustic split-rail fence for the valley frames, each in a dry (withered) and a fresh (revived) version.
# Pieces are 16x16 (one tile), pivot at the bottom centre, and chain edge to edge along a row:
#   fence_h_<s>        - a post in the middle, two rails running the full width (the middle of a run)
#   fence_hl_<s>       - the left end of a run: post, rails only to the right
#   fence_hr_<s>       - the right end of a run: post, rails only to the left
#   fence_h_broken_dry - a middle piece with the top rail snapped and hanging
#   fence_v_<s>        - a north-south run: post, rails running up to the post above
#   fence_bl_<s>, fence_br_<s> - bottom corners: rails to the right / left and up to the post above
#   fence_post_<s>     - a lone, thicker post (side fences seen end-on, gate posts, the top end of a side run)
# Posts: rounded tops, lit west face, dark east face, a dark foot in the grass. Rails: rough poles lit on top,
# nailed in front of the posts. Dry: grey split wood, a knot, a little moss; fresh: warm wood, a twist of ivy.
# Used by vlprops. Run from Tools/ArtScripts: python vfence.py -> out/pv_fence.png
import random
from kit import *
from vprops import PLANK

MOSS=ramp(80,0.35,0.52,step=8)
IVY=ramp(110,0.48,0.58,step=10)

def _wood(state): return wither(ramp(30,0.40,0.62,step=8),0.55) if state=='dry' else ramp(32,0.38,0.66,step=8)

def _post(c, W, x0, wd, top, state, seed):
    """A post from y=top down to the ground (y=15), wd px wide, lit on the west."""
    for y in range(top+1,16):
        for k in range(wd):
            c.px(x0+k,y,W[3] if k==0 else W[1] if k==wd-1 else W[2])
    for k in range(1,wd-1): c.px(x0+k,top,W[4] if k<wd-2 else W[3])   # rounded top
    c.px(x0,top+1,W[4])
    c.hl(x0,x0+wd,15,W[0])                                          # foot sunk in the grass
    rnd=random.Random(seed)
    c.px(x0+1+rnd.randrange(max(1,wd-2)),top+4+rnd.randrange(4),W[1])   # a knot
    if state=='dry':
        c.vl(x0+wd//2,top+1,top+4,W[1])                             # a split down from the top
        c.px(x0,14,MOSS[2]); c.px(x0,13,MOSS[3])

def _rails(c, W, x0, x1, state, seed, broken=False):
    """Two rough rails from x0 to x1 (exclusive): lit top row, shaded bottom row."""
    rnd=random.Random(seed)
    for y in (5,10):
        for x in range(x0,x1):
            if broken and y==5 and x>=11: continue
            c.px(x,y,W[4] if (x+y)%5 else W[3]); c.px(x,y+1,W[2]); c.px(x,y+2,W[0])
        if rnd.random()<0.7:
            gx=rnd.randrange(x0,max(x0+1,x1-3)); c.px(gx,y+1,W[1])     # grain
    if broken:                                                      # the snapped top rail: its end hangs down
        for k in range(5): c.px(11+k//2,5+k,W[3]); c.px(12+k//2,5+k,W[0])
        c.px(10,5,W[4])

def _finish(c, W, state, seed):
    if state=='fresh':                                              # a twist of ivy on the post
        for (x,y) in ((7,14),(8,13),(7,9),(8,8)): c.px(x,y,IVY[3])
        c.px(9,12,IVY[4]); c.px(6,4,IVY[4])
    for x in range(1,16):                                           # soft shadow on the grass under the rails
        if c.get(x,15)[3]==0: c.px(x,15,(28,22,34,50))

def fence_h(state):
    c=C(16,16); W=_wood(state)
    _post(c,W,6,4,2,state,1); c.outline(W,W[1]); _rails(c,W,0,16,state,2); _finish(c,W,state,3); return c

def fence_hl(state):
    c=C(16,16); W=_wood(state)
    _post(c,W,6,4,2,state,4); c.outline(W,W[1]); _rails(c,W,8,16,state,5); _finish(c,W,state,6); return c

def fence_hr(state):
    c=C(16,16); W=_wood(state)
    _post(c,W,6,4,2,state,7); c.outline(W,W[1]); _rails(c,W,0,8,state,8); _finish(c,W,state,9); return c

def fence_h_broken(state='dry'):
    c=C(16,16); W=_wood(state)
    _post(c,W,6,4,2,state,10); c.outline(W,W[1]); _rails(c,W,0,16,state,11,broken=True); _finish(c,W,state,12)
    return c

def _up(c, W):
    """Rails running north to the next post: a strip from the top of the tile down to this post,
    lit on the west, with its shadow on the grass to the east."""
    for y in range(0,3):
        c.px(7,y,W[4]); c.px(8,y,W[2])
        if c.get(9,y)[3]==0: c.px(9,y,(28,22,34,60))

def fence_v(state):
    """A post in a north-south run. No shadow line under it (that marks a cross fence); the post throws its
    shadow east instead, so the run reads as one line of posts joined by the rails."""
    c=C(16,16); W=_wood(state)
    _post(c,W,6,4,2,state,15); c.outline(W,W[1]); _up(c,W)
    c.px(7,5,W[4]); c.px(7,10,W[4])                                 # rail ends nailed to the post
    for y in range(4,16):
        if c.get(10,y)[3]==0: c.px(10,y,(28,22,34,60))
    if state=='fresh':
        for (x,y) in ((7,14),(8,13),(7,9),(8,8)): c.px(x,y,IVY[3])
    return c

def fence_bl(state):
    c=C(16,16); W=_wood(state)
    _post(c,W,6,4,2,state,17); c.outline(W,W[1]); _rails(c,W,8,16,state,18); _up(c,W); _finish(c,W,state,19); return c

def fence_br(state):
    c=C(16,16); W=_wood(state)
    _post(c,W,6,4,2,state,20); c.outline(W,W[1]); _rails(c,W,0,8,state,21); _up(c,W); _finish(c,W,state,22); return c

def fence_post(state):
    c=C(16,16); W=_wood(state)
    _post(c,W,5,6,1,state,13)
    c.outline(W,W[1])
    c.hl(6,10,5,W[1]); c.hl(6,10,10,W[1])                           # rail notches
    _finish(c,W,state,14); return c

if __name__=='__main__':
    from PIL import Image
    rows=[]
    for s in ('dry','fresh'):
        run=[fence_hl(s)]+[fence_h(s)]*3+[fence_hr(s)]+[fence_post(s)]+([fence_h_broken('dry')] if s=='dry' else [])
        rows.append(run)
    S=6; sheet=Image.new('RGBA',(16*8*S,16*2*S+8),(186,168,116,255))
    for r,run in enumerate(rows):
        for i,c in enumerate(run):
            sheet.alpha_composite(c.im.resize((16*S,16*S),Image.NEAREST),(i*16*S+(16*S if i>=5 else 0)//2,r*(16*S+8)))
    sheet.save('out/pv_fence.png'); print('out/pv_fence.png')
