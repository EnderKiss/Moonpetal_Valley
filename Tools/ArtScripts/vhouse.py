# Detailed 3/4 top-down house parts (see Docs/Nguyen-tac-do-hoa.md, "Nha cua"):
# a shingled roof with thickness, verge boards and a ridge cap; dormers and brick chimneys with cast shadows;
# lap-board, half-timbered plaster or fieldstone walls with corner posts, an eave shadow and a stone plinth;
# recessed windows with sills, shutters, curtains and warm light; doors with a lintel, canopy, stoop and lantern.
# Light from the top-left. Order: walls, roof, roof objects, openings, shading, outline, ground shadow.
import random
from kit import *
from vprops import STONE, SLATE, ROOFR, ROOFG, PLANK, GLASS, WARM

def mul(c, k): return tuple(max(0, min(255, int(v*k))) for v in c[:3])
def mix(a, b, t): return tuple(int(a[i]*(1-t)+b[i]*t) for i in range(3))
def dust(R, amt=0.3): return wither(R, amt)       # houses are lived in, but the valley's dust settles on them

def shade(c, x0, x1, y0, y1, fn):
    """Multiply every opaque pixel in the box by fn(x, y)."""
    for y in range(max(0, y0), min(c.h, y1)):
        for x in range(max(0, x0), min(c.w, x1)):
            p = c.get(x, y)
            if p[3] > 200: c.px(x, y, mul(p, fn(x, y)))

# ---------------- roof
def roof(c, x0, x1, y0, y1, R, rnd, sw=6, rh=4, ridge=True, style='shingle'):
    """Front slope from the ridge (y0) down to the eave (y1): ridge cap, staggered shingle rows lit at their
    top-left, a 3 px eave edge (roof thickness) and verge boards at both ends. style='thatch' draws bundled
    straw instead: streaky layers with soft wavy edges, a fat rolled ridge and a thick ragged eave."""
    H = y1-y0
    if style == 'thatch': return thatch(c, x0, x1, y0, y1, R, rnd, ridge)
    c.rect(x0, y0, x1, y1, R[2])
    y, r = y0+3, 0
    while y < y1-3:
        k = 1.06-0.14*(y-y0)/H                           # brighter toward the ridge
        sx = x0-(r % 2)*(sw//2)-rnd.randrange(0, 2)
        while sx < x1:
            v = rnd.random()
            base = R[3] if v < 0.8 else mix(R[3], R[2], 0.5) if v < 0.94 else mix(R[3], R[4], 0.5)   # quiet variation
            for yy in range(y, min(y+rh, y1-3)):
                for xx in range(max(x0, sx), min(x1, sx+sw)):
                    dy, dx = yy-y, xx-sx
                    if dy == 0: col = R[1]                               # shadow of the row above
                    elif dx == 0: col = R[2] if dy < rh-1 else R[1]      # seam between shingles
                    elif dy == 1 and dx < 3: col = mul(base, 1.1)        # lit top-left
                    elif dy == rh-1 and dx == sw-1: col = R[2]           # rounded bottom-right
                    else: col = base
                    c.px(xx, yy, mul(col, k))
            sx += sw
        y += rh; r += 1
    for x in range(x0, x1 if ridge else x0):                # ridge cap (a lean-to has none: it tucks under a wall)
        c.px(x, y0, R[4]); c.px(x, y0+1, R[5] if (x-x0) % 5 else R[3]); c.px(x, y0+2, R[3])
    for x in range(x0, x1):                                 # eave: lit shingle tips, then the dark edge
        c.px(x, y1-3, R[4]); c.px(x, y1-2, R[1]); c.px(x, y1-1, R[0])
    for y in range(y0, y1-1):                               # verge boards
        c.px(x0, y, R[4]); c.px(x0+1, y, R[3]); c.px(x1-1, y, R[0]); c.px(x1-2, y, R[1])
    for _ in range((x1-x0)*H//90):                          # dust and lichen specks
        c.px(rnd.randrange(x0+2, x1-2), rnd.randrange(y0+4, y1-4), R[4])

def thatch(c, x0, x1, y0, y1, R, rnd, ridge=True):
    H = y1-y0
    wav = [rnd.randrange(0, 2) for _ in range(x1-x0+2)]
    for y in range(y0, y1):
        k = 1.06-0.14*(y-y0)/H
        for x in range(x0, x1):
            ly = (y-y0-wav[x-x0]) % 7                        # 7 px layers, each lit at its top
            col = R[4] if ly == 1 else R[1] if ly == 0 else R[3]
            if ly > 1 and (x*7+(y-y0)//7*3) % 5 == 0: col = R[2]          # straw streaks
            elif ly > 1 and (x*3+y) % 11 == 0: col = R[4]
            c.px(x, y, mul(col, k))
    if ridge:
        for x in range(x0, x1):                              # rolled ridge
            for i, col in enumerate((R[4], R[5] if x % 4 else R[4], R[3], R[2], R[1])): c.px(x, y0+i, col)
    for x in range(x0, x1):                                  # thick, ragged eave
        d = wav[x-x0]
        c.px(x, y1-4, R[4]); c.px(x, y1-3, R[3]); c.px(x, y1-2, R[2]); c.px(x, y1-1, R[1] if d else R[0])
        if d: c.px(x, y1, R[0])
    for y in range(y0, y1):                                  # rounded verges
        c.px(x0, y, R[4]); c.px(x1-1, y, R[1]); c.px(x1-2, y, R[2])

def dormer(c, cx, yb, R, W, lit=True):
    """A small gable window sitting on the roof slope; its foot is at yb. Casts a shadow to the right."""
    shade(c, cx+10, cx+14, yb-12, yb+1, lambda x, y: 0.72)
    for x in range(cx-9, cx+10): c.px(x, yb, mul(c.get(x, yb), 0.7))
    c.rect(cx-8, yb-10, cx+8, yb, W[3])
    for y in range(yb-10, yb, 3): c.hl(cx-8, cx+8, y, W[2])
    c.vl(cx-8, yb-10, yb, W[4]); c.vl(cx+7, yb-10, yb, W[1])
    window(c, cx-4, yb-8, 8, 6, lit, sill=False)
    for i in range(12):                                     # gable roof facing us: lit left slope, dark right
        y = yb-11-i
        half = 11-i
        for x in range(cx-half, cx+half):
            left = x < cx
            col = R[4] if left else R[2]
            if (y-yb) % 3 == 0: col = R[3] if left else R[1]
            c.px(x, y, col)
        c.px(cx-half, y, R[5]); c.px(cx+half-1, y, R[0])
    c.hl(cx-11, cx+11, yb-11, R[1])

def chimney(c, x, yt, yb, B):
    """Brick chimney standing on the roof, cap on top, shadow falling to the right."""
    shade(c, x+10, x+14, yt+4, yb+3, lambda X, Y: 0.72)
    c.rect(x, yt, x+10, yb, B[3])
    for y in range(yt, yb, 3):
        c.hl(x, x+10, y, B[1])
        for jx in range(x+((y-yt)//3 % 2)*3, x+10, 6): c.vl(jx, y, y+3, B[1])
    c.vl(x, yt, yb, B[4]); shade(c, x+7, x+10, yt, yb, lambda X, Y: 0.78)
    c.rect(x-1, yt-3, x+11, yt, STONE[3]); c.hl(x-1, x+11, yt-3, STONE[4]); c.hl(x-1, x+11, yt-1, STONE[1])
    c.hl(x+2, x+8, yt-3, (52, 40, 46))

# ---------------- walls
def wall(c, x0, x1, y0, y1, kind, rnd, P, posts=None):
    """Front wall between x0..x1, y0..y1 (plinth not included). kind: plank / plaster / stone."""
    if kind == 'plank':
        c.rect(x0, y0, x1, y1, P[3])
        for y in range(y0, y1, 4):
            c.hl(x0, x1, y, P[1]); c.hl(x0, x1, y+1, mix(P[3], P[4], 0.6))
            for _ in range((x1-x0)//44+1):
                jx = rnd.randrange(x0+6, x1-6); c.vl(jx, y+1, min(y1, y+4), P[2]); c.px(jx+1, y+1, P[5])
            for _ in range((x1-x0)//24):
                c.px(rnd.randrange(x0+3, x1-3), y+2+rnd.randrange(0, 2), P[2])
    elif kind == 'vplank':                                   # vertical boards (barns, sheds)
        for x in range(x0, x1):
            r = (x-x0) % 5
            col = P[1] if r == 0 else P[4] if r == 1 else P[3]
            c.vl(x, y0, y1, col)
        for _ in range((x1-x0)//8):
            c.px(rnd.randrange(x0+2, x1-2), rnd.randrange(y0+2, y1-2), P[2])
    elif kind == 'plaster':
        c.rect(x0, y0, x1, y1, P[3])
        for y in range(y0, y1):
            for x in range(x0, x1):
                n = rnd.random()
                if n < 0.025: c.px(x, y, P[4])
                elif (y1-y) < 5 and n < 0.18: c.px(x, y, mix(P[3], P[2], 0.6))   # splash stains near the ground
        for _ in range(1):                                   # a hairline crack
            x, y = rnd.randrange(x0+6, x1-6), rnd.randrange(y0+6, y1-8)
            for k in range(5): c.px(x+(k+1)//2*(1 if k % 2 else 0), y+k, P[1])
    else:
        S = P; c.rect(x0, y0, x1, y1, S[1])
        for r, y in enumerate(range(y0, y1, 5)):
            sx = x0-rnd.randrange(0, 5)
            while sx < x1:
                w = rnd.randrange(5, 10); tone = S[3] if rnd.random() < 0.6 else S[2]
                for yy in range(y+1, min(y1, y+5)):
                    for xx in range(max(x0, sx+1), min(x1, sx+w)):
                        col = tone
                        if yy == y+1: col = S[4]
                        elif xx == sx+w-1 or yy == y+4: col = mul(tone, 0.85)
                        c.px(xx, yy, col)
                sx += w
    for px in (posts or []):                                 # timber posts and beams: (x0, x1) or ('beam', y)
        if px[0] == 'beam':
            y = px[1]; c.hl(x0, x1, y, DWOOD[3]); c.hl(x0, x1, y+1, DWOOD[2]); c.hl(x0, x1, y+2, DWOOD[1])
        else:
            a, b = px
            c.rect(a, y0, b, y1, DWOOD[2]); c.vl(a, y0, y1, DWOOD[3]); c.vl(b-1, y0, y1, DWOOD[1])
    shade(c, x0, x1, y0, y1, lambda x, y: 1.04-0.09*(x-x0)/(x1-x0))   # light from the left

def plinth(c, x0, x1, y0, y1, rnd):
    D = dust(STONE, 0.5); S = (D[0], D[0], D[1], D[2], D[3], D[4])   # one step darker, so the base sits below the wall
    c.rect(x0, y0, x1, y1, S[1])
    sx = x0-rnd.randrange(0, 4)
    while sx < x1:
        w = rnd.randrange(4, 9); tone = S[2] if rnd.random() < 0.4 else S[3]
        for xx in range(max(x0, sx+1), min(x1, sx+w)):
            for yy in range(y0+1, y1-1): c.px(xx, yy, tone)
            c.px(xx, y0+1, S[4])
        sx += w
    c.hl(x0-1, x1+1, y0, S[4]); c.hl(x0, x1, y1-1, S[0])

def eave_shadow(c, x0, x1, y):
    for k, a in enumerate((0.55, 0.68, 0.8, 0.9)): shade(c, x0, x1, y+k, y+k+1, lambda X, Y, a=a: a)

# ---------------- openings
def window(c, x, y, w, h, lit=True, shutters=None, box=False, sill=True, curtain=CREAM):
    """Recessed window: casing, glass with warm light or a reflection, cross mullion, sill, optional shutters."""
    F = DWOOD
    c.rect(x-1, y-1, x+w+1, y+h+1, F[2]); c.hl(x-1, x+w+1, y-1, F[3])
    for yy in range(y, y+h):
        for xx in range(x, x+w):
            if lit:
                col = mix((255, 238, 190), mul(WARM, 0.86), (yy-y)/max(1, h-1))
                if xx-x < 2 or x+w-1-xx < 2: col = curtain[4] if (yy+xx) % 3 else curtain[3]
            else:
                col = GLASS[2] if (xx-x)+(yy-y) not in range(3, 6) else GLASS[4]
            c.px(xx, yy, col)
    shade(c, x, x+w, y, y+1, lambda X, Y: 0.68); shade(c, x, x+1, y, y+h, lambda X, Y: 0.75)   # recess depth
    c.vl(x+w//2, y, y+h, F[1]); c.hl(x, x+w, y+h//2, F[1])
    c.px(x+1, y+1, (255, 250, 228) if lit else GLASS[5])
    if sill:
        c.hl(x-2, x+w+2, y+h+1, F[3]); c.hl(x-2, x+w+2, y+h+2, F[1])
        shade(c, x-2, x+w+2, y+h+3, y+h+4, lambda X, Y: 0.8)
    if shutters:
        S = shutters
        for sx, dark in ((x-5, False), (x+w+1, True)):
            c.rect(sx, y-1, sx+4, y+h+1, S[2] if dark else S[3])
            for yy in range(y, y+h, 2): c.hl(sx+1, sx+3, yy, S[1] if dark else S[2])
            c.vl(sx, y-1, y+h+1, S[1] if dark else S[4]); c.vl(sx+3, y-1, y+h+1, S[0] if dark else S[1])
    if box:                                                  # flower box with dry stalks and one hardy bloom
        P = PLANK
        c.rect(x-1, y+h+1, x+w+1, y+h+5, P[2]); c.hl(x-1, x+w+1, y+h+1, P[3]); c.hl(x-1, x+w+1, y+h+4, P[1])
        for i, sx in enumerate(range(x, x+w, 2)):
            ht = 2+(sx*7) % 3
            c.vl(sx, y+h+1-ht, y+h+1, STRAW[2] if i % 2 else STRAW[3])
        c.px(x+w//2+1, y+h-3, ROSE[4]); c.px(x+w//2+1, y+h-2, ROSE[2])

def door(c, x, y, w, h, D, R=None, lantern=True):
    """Door with frame and lintel, plank leaf with a small lit pane, stone stoop, optional canopy and lantern."""
    F = DWOOD
    c.rect(x-2, y-2, x+w+2, y+h, F[2]); c.vl(x-2, y-2, y+h, F[3]); c.vl(x+w+1, y-2, y+h, F[1])
    c.hl(x-3, x+w+3, y-3, F[3]); c.hl(x-3, x+w+3, y-2, F[1])
    c.rect(x, y, x+w, y+h, D[3])
    for sx in range(x+3, x+w-1, 4): c.vl(sx, y, y+h, D[2])
    c.vl(x, y, y+h, D[4]); c.vl(x+w-1, y, y+h, D[1])
    c.rect(x+3, y+3, x+w-3, y+8, F[1]); c.rect(x+4, y+4, x+w-4, y+7, WARM); c.vl(x+w//2, y+4, y+7, F[1])
    c.px(x+w-3, y+h//2+2, BRASS[4]); c.px(x+w-3, y+h//2+3, BRASS[2])
    shade(c, x, x+w, y, y+2, lambda X, Y: 0.66 if Y == y else 0.82); shade(c, x, x+1, y, y+h, lambda X, Y: 0.8)
    S = STONE                                                # stoop
    c.rect(x-4, y+h, x+w+4, y+h+3, S[3]); c.hl(x-4, x+w+4, y+h, S[4]); c.hl(x-4, x+w+4, y+h+2, S[1])
    c.vl(x+w+3, y+h, y+h+3, S[1])
    if R:                                                    # small canopy on two brackets
        y0 = y-9
        c.rect(x-5, y0, x+w+5, y0+5, R[3])
        c.hl(x-5, x+w+5, y0, R[4]); c.hl(x-5, x+w+5, y0+2, R[2])
        for sx in range(x-5, x+w+5, 4): c.px(sx, y0+3, R[2])
        c.hl(x-5, x+w+5, y0+4, R[1]); c.hl(x-5, x+w+5, y0+5, R[0])
        c.vl(x-5, y0, y0+5, R[4]); c.vl(x+w+4, y0, y0+5, R[0])
        shade(c, x-4, x+w+5, y0+6, y0+8, lambda X, Y: 0.72 if Y == y0+6 else 0.86)
        for bx, d in ((x-4, 1), (x+w+3, -1)):
            for k in range(3): c.px(bx+k*d, y0+6+k, F[1])
    if lantern:
        lx = x-8
        c.px(lx+1, y+3, F[1]); c.px(lx+2, y+3, F[1])
        c.rect(lx, y+4, lx+4, y+10, F[1]); c.rect(lx+1, y+5, lx+3, y+9, WARM); c.px(lx+1, y+5, (255, 250, 228))
        c.hl(lx, lx+4, y+10, F[0])

def downpipe(c, x, y0, y1):
    M = dust(METAL, 0.4)
    c.vl(x, y0, y1, M[2]); c.vl(x+1, y0, y1, M[1])
    for y in range(y0+4, y1, 10): c.px(x-1, y, M[2]); c.px(x+2, y, M[1])
    c.hl(x-1, x+3, y1, M[2])

# ---------------- shapes beyond a box
def gable_wing(c, a, b, ey, base, R, P, rnd, kind='plank', pitch=0.9, band=12, profile=None, posts=True):
    """A wing whose ridge runs toward us: walls a..b from the eave line ey down to base, a gable triangle of
    vertical boards above them, and a chevron of roof running back into the main roof (left slope lit,
    right slope in shade), with barge boards along the front. Casts a shadow onto whatever lies to its right."""
    cx = (a+b-1)/2; half = (b-a)/2+3
    apex = ey-half*pitch
    prof = profile or (lambda u: 1-u)                        # fraction of the full rise at u = distance from the middle
    barge = lambda x: ey-half*pitch*prof(min(1.0, abs(x-cx)/half))
    shade(c, int(cx+half)+1, int(cx+half)+5, int(apex-band), base, lambda x, y: 0.74)
    wall(c, a, b, ey, base-5, kind, rnd, P, posts=[(a, a+3), (b-3, b)] if posts else None)
    plinth(c, a, b, base-5, base, rnd)
    for x in range(a, b):                                    # gable boards
        for y in range(int(barge(x))+1, ey):
            col = P[2] if (x-a) % 4 == 0 else P[3]
            c.px(x, y, mul(col, 1.04-0.09*(x-a)/(b-a)))
    for x in range(int(cx-half), int(cx+half)+2):
        yb = barge(x); left = x < cx
        for y in range(int(yb-band), int(yb)+3):
            d = yb-y
            if d >= 0:                                       # roof slope, courses parallel to the barge
                col = R[4] if left else R[2]
                if int(d) % 3 == 0: col = R[3] if left else R[1]
                elif (x+int(d)//3*3) % 6 == 0: col = R[3] if left else R[1]
                if d > band-2: col = mul(col, 0.82)          # valley where it meets the main roof
                if abs(x-cx) < 1: col = R[5]                 # ridge
                c.px(x, y, col)
            elif d > -2: c.px(x, y, P[4] if left else P[2])  # barge board
            elif d > -3: c.px(x, y, P[1] if left else P[0])
            elif d > -5 and a <= x < b: c.px(x, y, mul(c.get(x, y), 0.72))   # shadow under the barge
    return apex

def gambrel(u):
    """Barn roof profile: a shallow upper pitch, then a steep lower one."""
    return 1-0.4*u if u < 0.5 else 0.8*(1-u)/0.5

def round_vent(c, x, y, r, F, lit=False):
    for yy in range(y-r, y+r+1):
        for xx in range(x-r, x+r+1):
            d = ((xx-x)**2+(yy-y)**2)**0.5
            if d <= r+0.3: c.px(xx, yy, F[1] if d > r-1 else (WARM if lit else GLASS[2]))
    c.hl(x-r+1, x+r, y, F[1]); c.vl(x, y-r+1, y+r, F[1]); c.px(x-1, y-1, (255, 250, 228) if lit else GLASS[5])

def hip_roof(c, x0, x1, y0, y1, R, rnd, hip):
    """Hipped roof: a trapezoid front slope with a lit hip face on the left and a shaded one on the right,
    so the silhouette narrows toward the ridge."""
    H = y1-y0
    tmp = C(c.w, c.h); roof(tmp, x0, x1, y0, y1, R, rnd)
    for y in range(y0, y1):
        t = (y1-1-y)/(H-1)
        xl, xf = x0+hip*t*0.5, x0+hip*t
        xr, xg = x1-hip*t*0.5, x1-hip*t
        for x in range(int(xl), int(xr)+1):
            if x < int(xf):                                  # lit hip face, one step above the front slope
                col = mix(R[3], R[4], 0.55) if (y1-y) % 4 else R[3]
                if x == int(xl): col = R[4]
            elif x > int(xg):                                # shaded hip face, one step below
                col = mix(R[2], R[3], 0.4) if (y1-y) % 4 else R[1]
                if x == int(xr): col = R[1]
            elif x == int(xf): col = R[4]                    # hip ridges
            elif x == int(xg): col = R[2]
            else: col = tmp.get(x, y)[:3]
            if y >= y1-3: col = (R[4], R[1], R[0])[y-(y1-3)]   # eave edge all the way round
            c.px(x, y, col)

def awning(c, x0, x1, y0, y1, A, B):
    """Striped canvas awning sloping toward us, with a scalloped valance and a shadow below."""
    for x in range(x0, x1):
        S = A if ((x-x0)//5) % 2 == 0 else B
        for y in range(y0, y1):
            t = (y-y0)/max(1, y1-y0-1)
            c.px(x, y, S[4] if y == y0 else mix(S[3], S[2], t*0.7))
        sc = (x-x0) % 5
        c.px(x, y1, S[2]); 
        if sc in (1, 2, 3): c.px(x, y1+1, S[2] if sc == 2 else S[1])
        if sc == 2: c.px(x, y1+2, S[1])
    c.vl(x0, y0, y1+1, mul(A[4], 1.0)); c.vl(x1-1, y0, y1+1, A[1])
    shade(c, x0+1, x1, y1+2, y1+6, lambda x, y: 0.62+0.08*(y-y1-2))

def deck(c, x0, x1, y0, y1, P):
    """Wooden porch floor seen from above, boards running across, a darker front edge."""
    for y in range(y0, y1-2):
        r = (y-y0) % 3
        c.hl(x0, x1, y, (P[4], P[3], P[1])[r])
    c.hl(x0, x1, y1-2, P[2]); c.hl(x0, x1, y1-1, P[0])
    for x in range(x0, x1, 11): c.vl(x, y0, y1-2, P[1])

def post(c, x, y0, y1):
    c.rect(x, y0, x+3, y1, DWOOD[2]); c.vl(x, y0, y1, DWOOD[4]); c.vl(x+2, y0, y1, DWOOD[1])
    c.hl(x-1, x+4, y0, DWOOD[3]); c.hl(x-1, x+4, y1-1, DWOOD[1])

def oven(c, cx, base, rx, ry, B, ember=True):
    """Bread oven: a brick dome against the wall, courses following its curve, a glowing mouth."""
    for y in range(base-ry, base):
        for x in range(cx-rx, cx+rx):
            dx, dy = (x-cx+0.5)/rx, (base-y)/ry
            if dx*dx+dy*dy > 1: continue
            r = (base-y)//3
            col = B[1] if (base-y) % 3 == 0 or (x+r*3) % 7 == 0 else B[3]
            c.px(x, y, mul(col, 1.15-0.32*(dx+1)/2-0.1*(1-dy)))
    mx = cx-4
    for y in range(base-8, base):
        for x in range(mx, mx+8):
            if ((x-mx-3.5)/4)**2+((base-y)/8)**2 <= 1:
                c.px(x, y, (46, 30, 34) if y < base-3 or not ember else ((255, 170, 90) if (x+y) % 2 else (214, 110, 60)))
    for x in range(mx-1, mx+9): c.px(x, base-9 if mx+1 < x < mx+6 else base-8, B[4])

def ground_gap_shadow(c, x0, x1, y0, y1):
    """Shadow on the bare ground in a gap between parts (e.g. in front of a set-back wall)."""
    for y in range(y0, y1):
        for x in range(x0, x1):
            if c.get(x, y)[3] == 0 and y-y0 < 3: c.px(x, y, (40, 30, 20, (80, 50, 24)[y-y0]))

# ---------------- finishing
def outline(c):
    """Selective outline: border pixels become a darker shade of themselves (strong at bottom/right)."""
    src = c.im.copy().load(); out = []
    op = lambda x, y: 0 <= x < c.w and 0 <= y < c.h and src[x, y][3] >= 200
    for y in range(c.h):
        for x in range(c.w):
            if not op(x, y): continue
            if not op(x, y+1) or not op(x+1, y): out.append((x, y, 0.5))
            elif not op(x, y-1) or not op(x-1, y): out.append((x, y, 0.72))
    for x, y, k in out: c.px(x, y, mul(src[x, y], k))

def ground_shadow(c, x0, x1, y, h=4):
    """Soft shadow on the ground under the house, offset a little to the right (light from the top-left).
    It is a dark warm tint at low alpha that fades out at both ends, so the grass under it keeps its hue."""
    for k in range(h):
        for x in range(x0+k+2, min(c.w, x1+2-k)):
            if c.get(x, y+k)[3] == 0:
                edge = min(x-(x0+k+2), (x1+1-k)-x)
                a = int((80-k*18)*min(1, (edge+1)/4))
                if a > 0: c.px(x, y+k, (40, 30, 20, a))

class House:
    """Lays out one house: canvas, roof band, wall band and plinth. Call parts in order, then finish()."""
    def __init__(s, w, wall_h, roof_h, top=0, seed=0, ov=4):
        s.rnd = random.Random(seed); s.w, s.ov = w, ov
        s.ry0 = top; s.ry1 = top+roof_h
        s.wy0 = s.ry1-2; s.wy1 = s.ry1+wall_h                # wall band (plinth is the last 5 px of it)
        s.c = C(w, s.wy1+4)                           # 4 rows below the plinth for the ground shadow, as before
        s.x0, s.x1 = ov, w-ov
    def walls(s, kind, P, posts=None):
        wall(s.c, s.x0, s.x1, s.wy0, s.wy1-5, kind, s.rnd, P, posts)
        plinth(s.c, s.x0, s.x1, s.wy1-5, s.wy1, s.rnd)
    def roof(s, R): roof(s.c, 0, s.w, s.ry0, s.ry1, R, s.rnd)
    def shadow_under_eave(s): eave_shadow(s.c, s.x0, s.x1, s.ry1)
    def finish(s):
        outline(s.c); ground_shadow(s.c, 2, s.w-2, s.wy1)
        return s.c
