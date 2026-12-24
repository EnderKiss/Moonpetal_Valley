import colorsys
def _rot(h, target, amt):
    d=((target-h+540)%360)-180
    if abs(d)<amt: return target%360
    return (h+amt*(1 if d>0 else -1))%360
def ramp(h, s, v, n=6, step=10):
    """Hue-shifted ramp, index 0 darkest, index 3 = base colour (value v).
    Lighter swatches drift toward yellow, darker toward purple-blue; saturation peaks in the middle."""
    VM=[0.36,0.55,0.77,1.0,1.17,1.30]
    SM=[0.85,1.0,1.05,1.0,0.80,0.58]
    out=[]
    for i in range(n):
        k=i-3
        hh=_rot(h,58,step*k) if k>0 else _rot(h,255,step*(-k))
        vv=min(0.98,v*VM[i]); ss=max(0.04,min(0.95,s*SM[i]))
        r,g,b=colorsys.hsv_to_rgb(hh/360,ss,vv)
        out.append((round(r*255),round(g*255),round(b*255)))
    return out
WOOD   = ramp(26, 0.52, 0.62)     # floor
DWOOD  = ramp(16, 0.55, 0.50)     # dark furniture wood
LWOOD  = ramp(32, 0.45, 0.72)     # light wood (desk, table)
WALL   = ramp(228,0.20, 0.72, step=8)
CREAM  = ramp(42, 0.16, 0.93, step=8)
GREEN  = ramp(95, 0.40, 0.55)
LEAF   = ramp(110,0.50, 0.58)
LAV    = ramp(268,0.30, 0.68, step=10)
ROSE   = ramp(358,0.45, 0.70, step=10)
BRASS  = ramp(44, 0.60, 0.82)
METAL  = ramp(212,0.12, 0.72, step=6)
TERRA  = ramp(14, 0.55, 0.72)
CARD   = ramp(34, 0.42, 0.78)
SKY    = ramp(220,0.25, 0.62, step=6)
INK    = (46,34,48)

# ---- withered ("hoang") ramps: the valley before it revives ----
def wither(R, amt=1.0):
    """Withered twin of a ramp: hue drifts toward dusty brown, saturation drops, a little darker.
    amt 0 = unchanged, 1 = fully withered. Draw a prop once with R and once with wither(R)."""
    out=[]
    for (r,g,b) in R:
        h,s,v=colorsys.rgb_to_hsv(r/255,g/255,b/255)
        hh=_rot(h*360,34,45*amt)
        ss=s*(1-0.5*amt); vv=v*(1-0.08*amt)
        rr,gg,bb=colorsys.hsv_to_rgb(hh/360,ss,vv)
        out.append((round(rr*255),round(gg*255),round(bb*255)))
    return out
STRAW  = ramp(50, 0.40, 0.56, step=7)   # dry grass
STONE_DUST = wither(ramp(30,0.20,0.70,step=8),0.3)   # small stones lying on the ground
WATER  = ramp(200,0.42, 0.70, step=8)   # ditch / well water
if __name__=='__main__':
    from PIL import Image, ImageDraw
    rows=[('WOOD',WOOD),('DWOOD',DWOOD),('LWOOD',LWOOD),('WALL',WALL),('CREAM',CREAM),('GREEN',GREEN),('LEAF',LEAF),('LAV',LAV),('ROSE',ROSE),('BRASS',BRASS),('METAL',METAL),('TERRA',TERRA),('CARD',CARD),('SKY',SKY),('STRAW',STRAW),('WATER',WATER),('wGREEN',wither(GREEN)),('wLEAF',wither(LEAF)),('wWOOD',wither(WOOD)),('wROSE',wither(ROSE))]
    im=Image.new('RGB',(6*30+70,len(rows)*30),(255,255,255)); d=ImageDraw.Draw(im)
    for r,(n,R) in enumerate(rows):
        d.text((2,r*30+10),n,fill=(0,0,0))
        for i,c in enumerate(R): d.rectangle((70+i*30,r*30,70+i*30+29,r*30+29),fill=c)
    im.save('pv_palette.png')
