# The bakery's store room (scene Valley_Storehouse): floor, wall and wall-cap tiles, the props inside,
# and the shade/light overlay. Colours follow the bakery: limewash plaster, dark timber, purple trim.
# Used by valley_storehouse_map.py.
import random
from kit import *
from vprops import PLANK
import vbuild as VB
import vhouse as VH
from vhouse import mix

T = 16
_BK = VB.BAKERY_SCHEMES['village']
PLASTER = VH.dust(_BK['P'], 0.25)
TRIM = VH.dust(_BK['D'], 0.15)
FLOOR = VH.dust(PLANK, 0.15)
BOARD = VH.dust(ramp(28, 0.42, 0.56, step=8), 0.2)       # wainscot, shelves, barrels: a darker wood than the floor
CAP = DWOOD
SACK = VH.dust(CREAM, 0.1)
BURLAP = VH.dust(ramp(38, 0.26, 0.70, step=8), 0.2)
FLOUR = (238, 232, 226)
CRUST = ramp(34, 0.66, 0.86, step=9)


# ---------------- tiles
def floor_tile(v):
    """Warm floor of horizontal boards 4 px tall; joints move with the variant. v 4..5 carry spilt flour."""
    c = C(T, T); rnd = random.Random(100+v); F = FLOOR
    for r in range(4):
        y = r*4
        c.rect(0, y, T, y+4, F[3] if (r+v) % 3 else mix(F[3], F[2], 0.35))
        c.hl(0, T, y, F[2]); c.hl(0, T, y+1, mix(F[3], F[4], 0.5))
        if (r+v) % 2 == 0:                                   # boards are 32 px long: a joint on every other board
            jx = (3+v*5+r*7) % T
            c.vl(jx, y+1, y+4, mix(F[2], F[1], 0.5)); c.px(jx+1, y+1, F[4])
        if rnd.random() < 0.5: c.px(rnd.randrange(T), y+2+rnd.randrange(2), F[2])   # grain
    if v == 2: c.px(9, 6, F[1]); c.px(10, 6, F[2])                                  # a knot
    if v >= 4:
        for _ in range(9 if v == 4 else 5):
            x, y = rnd.randrange(T), rnd.randrange(T); c.px(x, y, mix(c.get(x, y)[:3], FLOUR, 0.65))
    return c


def threshold_tile(side):
    """The open doorway in the front wall: floor boards, a worn sill and daylight spilling in from outside.
    side 'l' or 'r' says which half of the 2-tile doorway this is (the posts sit on the outer sides)."""
    c = floor_tile(1)
    for y in range(10, T):
        a = int(40+(y-10)*22)
        for x in range(T): c.px(x, y, mix(c.get(x, y)[:3], (255, 236, 196), a/255))
    c.hl(0, T, 8, BOARD[1]); c.hl(0, T, 9, BOARD[3])
    post = 0 if side == 'l' else T-3
    c.rect(post, 0, post+3, T, CAP[2]); c.vl(post if side == 'l' else post+2, 0, T, CAP[1])
    return c


def wall_tile(row, post=False):
    """Back wall, 3 tiles tall. Row 0: the wall cap (top of the wall seen from above) over plaster.
    Row 1: plaster. Row 2: plaster, a rail, then a board wainscot and a skirting at the floor."""
    c = C(T, T); rnd = random.Random(row*7+post); P = PLASTER
    c.rect(0, 0, T, T, P[3])
    for y in range(T):
        for x in range(T):
            n = rnd.random()
            if n < 0.03: c.px(x, y, P[4])
            elif n < 0.05: c.px(x, y, mix(P[3], P[2], 0.5))
    if row == 0:
        c.rect(0, 0, T, 5, CAP[2]); c.hl(0, T, 0, CAP[3]); c.hl(0, T, 4, CAP[1]); c.hl(0, T, 5, mix(P[3], P[1], 0.5))
    if row == 2:
        c.hl(0, T, 3, BOARD[4]); c.hl(0, T, 4, BOARD[3]); c.hl(0, T, 5, BOARD[1])
        for x in range(T):
            col = BOARD[1] if x % 4 == 0 else BOARD[3] if x % 4 == 1 else BOARD[2]
            c.vl(x, 6, 14, col)
        c.hl(0, T, 14, CAP[2]); c.hl(0, T, 15, CAP[1])
    if post:
        y0 = 5 if row == 0 else 0
        y1 = 3 if row == 2 else T
        c.rect(6, y0, 10, y1, CAP[2]); c.vl(6, y0, y1, CAP[3]); c.vl(9, y0, y1, CAP[1])
    return c


def cap_tile(kind):
    """Top of a side or front wall seen from above: a beam 6 px wide on the room side, dark outside.
    kind: 'l' (left wall), 'r', 'f' (front wall), 'fl' / 'fr' (front corners)."""
    c = C(T, T); W = CAP
    def vbeam(x0, y1=T):
        c.rect(x0, 0, x0+6, y1, W[2]); c.vl(x0, 0, y1, W[3] if x0 else W[1]); c.vl(x0+5, 0, y1, W[1] if x0 else W[3])
        for y in range(3, y1, 8): c.px(x0+2, y, W[1])
    def hbeam(x0, x1):
        c.rect(x0, 0, x1, 6, W[2]); c.hl(x0, x1, 0, W[3]); c.hl(x0, x1, 5, W[1])
        for x in range(x0+4, x1, 8): c.px(x, 2, W[1])
    if kind == 'l': vbeam(T-6)
    if kind == 'r': vbeam(0)
    if kind == 'f': hbeam(0, T)
    if kind == 'fl': hbeam(T-6, T); c.hl(T-6, T, 5, W[1]); c.vl(T-6, 0, 6, W[1])
    if kind == 'fr': hbeam(0, 6); c.vl(5, 0, 6, W[1])
    return c


# ---------------- props (pivot at the bottom centre)
def window():
    """Small four-pane window high on the back wall, morning light behind dusty glass, purple frame."""
    c = C(22, 20); F = TRIM
    c.rect(0, 0, 22, 18, F[2]); c.rect(1, 1, 21, 17, F[3])
    c.rect(3, 3, 19, 15, (250, 236, 200))
    for k in range(6): c.px(5+k, 4+k, (255, 250, 232)); c.px(6+k, 4+k, (255, 250, 232))
    c.vl(10, 3, 15, F[2]); c.vl(11, 3, 15, F[1]); c.hl(3, 19, 8, F[2]); c.hl(3, 19, 9, F[1])
    c.rect(-1, 17, 23, 20, BOARD[3]); c.hl(0, 22, 17, BOARD[4]); c.hl(0, 22, 19, BOARD[1])   # sill
    c.px(4, 16, SACK[4]); c.px(5, 16, SACK[3])                                             # a flour puff on the sill
    c.outline(F, F[1]); return c


def shelf():
    """Tall shelf against the back wall: jars of sugar and honey, stacked bread tins, a folded cloth, a sieve."""
    c = C(40, 46); W = BOARD; rnd = random.Random(7)
    c.rect(1, 2, 5, 46, W[2]); c.rect(35, 2, 39, 46, W[2]); c.vl(1, 2, 46, W[3]); c.vl(35, 2, 46, W[3])
    c.rect(5, 2, 35, 44, mix(W[1], PLASTER[2], 0.3))
    for y in (13, 27, 41):
        c.rect(0, y, 40, y+3, W[3]); c.hl(0, 40, y, W[4]); c.hl(0, 40, y+2, W[1])
    for i, x in enumerate((7, 14, 21)):                      # jars with cloth lids tied in purple
        body = (CREAM[4], CRUST[3], CREAM[5])[i]
        c.rect(x, 5, x+6, 13, (205, 214, 214)); c.rect(x+1, 6, x+5, 13, body)
        c.rect(x, 3, x+6, 5, TRIM[3]); c.hl(x, x+6, 5, TRIM[1]); c.px(x+1, 7, (255, 255, 255))
    c.ellipse(27, 4, 34, 13, BOARD[3]); c.ellipse(28, 5, 33, 12, (196, 184, 168)); c.px(30, 8, BOARD[2])   # sieve
    for k, x in enumerate((7, 7, 9)):                         # bread tins
        y = 26-k*4
        c.rect(x, y-3, x+12, y, METAL[3]); c.hl(x, x+12, y-3, METAL[4]); c.hl(x, x+12, y-1, METAL[1])
    c.rect(22, 21, 33, 27, TRIM[3]); c.hl(22, 33, 21, TRIM[4]); c.hl(22, 33, 24, TRIM[2])                 # folded cloths
    for x in range(7, 33, 6):                                  # small sacks on the bottom shelf
        c.rect(x, 34, x+5, 41, SACK[3]); c.hl(x+1, x+4, 33, SACK[2]); c.vl(x+4, 34, 41, SACK[1]); c.px(x+1, 35, SACK[4])
    c.outline(W, W[1]); VH.ground_shadow(c, 0, 40, 45); return c


def _big_sack(c, x, y, S, w=12, h=10, stamp=True):
    """A plump flour sack lying down, bottom-left corner at (x, y)."""
    c.ellipse(x, y-h, x+w, y, S[3]); c.ellipse(x+1, y-h+1, x+w-3, y-3, S[4])
    c.hl(x+2, x+w-2, y-1, S[1])
    c.vl(x+w-3, y-h+2, y-2, S[2])                                                   # seam where the neck is tied
    if stamp: c.hl(x+1, x+w-3, y-4, TRIM[3]); c.hl(x+2, x+w-4, y-3, TRIM[2])                                        # the bakery's purple band


def sack_pile():
    """Flour sacks stacked in a neat pyramid on a low pallet, a little spilt flour at the foot."""
    c = C(58, 38); S = SACK
    c.rect(2, 32, 56, 36, BOARD[3]); c.hl(2, 56, 32, BOARD[4]); c.hl(2, 56, 35, BOARD[1])
    for x in range(6, 56, 12): c.vl(x, 33, 36, BOARD[1])
    for x in (3, 16, 29, 42): _big_sack(c, x, 32, S)
    for x in (9, 22, 35): _big_sack(c, x, 24, S)
    for x in (15, 28): _big_sack(c, x, 16, S)
    _big_sack(c, 22, 8, S, stamp=False)
    c.outline(S, S[1])
    for x, y in ((0, 37), (1, 36), (56, 37), (57, 36), (4, 37)): c.px(x, y, FLOUR + (200,))
    VH.ground_shadow(c, 1, 57, 36); return c


def barrel(lid='scoop'):
    """A flour barrel with iron hoops. lid 'scoop': open with a wooden scoop in the flour; 'closed': a round lid."""
    c = C(16, 20); W = BOARD
    c.rect(1, 4, 15, 19, W[3]); c.vl(1, 4, 19, W[4]); c.vl(14, 4, 19, W[1])
    for x in (5, 9): c.vl(x, 5, 19, W[2])
    for y in (7, 15): c.hl(1, 15, y, METAL[2]); c.hl(1, 15, y+1, METAL[1])
    c.ellipse(1, 1, 15, 7, W[2])
    if lid == 'scoop':
        c.ellipse(2, 2, 14, 6, FLOUR); c.px(4, 3, (255, 255, 255))
        c.vl(10, -1, 4, W[4]); c.vl(11, -1, 4, W[2]); c.rect(8, 3, 12, 5, W[3])
    else:
        c.ellipse(2, 1, 14, 6, W[4]); c.hl(5, 11, 3, W[2]); c.px(8, 2, METAL[3])
    c.outline(W, W[1]); VH.ground_shadow(c, 1, 15, 19); return c


def crate():
    """A low open crate of empty burlap sacks, folded."""
    c = C(22, 14); W = BOARD; B = BURLAP
    c.rect(1, 4, 21, 13, W[3]); c.hl(1, 21, 4, W[4]); c.hl(1, 21, 8, W[2]); c.vl(1, 4, 13, W[4]); c.vl(20, 4, 13, W[1])
    c.rect(3, 1, 19, 5, B[3]); c.hl(3, 19, 1, B[4]); c.hl(4, 18, 3, B[2]); c.px(6, 2, B[2])
    c.outline(W, W[1]); VH.ground_shadow(c, 1, 21, 13); return c


# ---------------- overlay: wall shadow and the patch of light from the window
def overlay(W, H, window_x, floor_y0, floor_y1):
    """A W x H pixel picture of soft shade along the back and left walls plus the warm light from the window
    falling down and to the right (light comes from the top left). Sliced into tiles by the map script."""
    from PIL import Image
    im = Image.new('RGBA', (W, H), (0, 0, 0, 0)); p = im.load()
    for y in range(floor_y0, floor_y0+4):                     # under the back wall
        for x in range(16, W-16): p[x, y] = (40, 26, 40, 70-(y-floor_y0)*16)
    for x in range(16, 19):                                   # along the left wall
        for y in range(floor_y0, floor_y1):
            if p[x, y][3] == 0: p[x, y] = (40, 26, 40, 50-(x-16)*15)
    for y in range(floor_y0+2, floor_y0+40):                  # light patch: a slanted quad with soft rows
        t = (y-floor_y0)/40
        a = int(60*(1-t)+22)
        x0 = window_x-7+int(t*18); x1 = window_x+9+int(t*22)
        for x in range(x0, x1):
            p[x, y] = (255, 232, 176, a)
    return im
