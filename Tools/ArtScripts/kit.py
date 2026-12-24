from PIL import Image
from pal import *
CLEAR=(0,0,0,0)
class C:
    def __init__(s,w,h): s.w=w; s.h=h; s.im=Image.new('RGBA',(w,h),CLEAR); s.p=s.im.load()
    def px(s,x,y,c):
        if 0<=x<s.w and 0<=y<s.h: s.p[x,y]=c if len(c)==4 else c+(255,)
    def get(s,x,y): return s.p[x,y] if 0<=x<s.w and 0<=y<s.h else CLEAR
    def rect(s,x0,y0,x1,y1,c):
        for y in range(max(0,y0),min(s.h,y1)):
            for x in range(max(0,x0),min(s.w,x1)): s.px(x,y,c)
    def hl(s,x0,x1,y,c): s.rect(x0,y,x1,y+1,c)
    def vl(s,x,y0,y1,c): s.rect(x,y0,x+1,y1,c)
    def ellipse(s,x0,y0,x1,y1,c):
        cx=(x0+x1-1)/2; cy=(y0+y1-1)/2; rx=(x1-x0)/2; ry=(y1-y0)/2
        for y in range(y0,y1):
            for x in range(x0,x1):
                if ((x-cx)/rx)**2+((y-cy)/ry)**2<=1.0: s.px(x,y,c)
    def poly(s,pts,c):
        from PIL import ImageDraw
        m=Image.new('L',(s.w,s.h),0); ImageDraw.Draw(m).polygon(pts,fill=255); mp=m.load()
        for y in range(s.h):
            for x in range(s.w):
                if mp[x,y]: s.px(x,y,c)
    def paste(s,o,x=0,y=0): s.im.alpha_composite(o.im,(x,y))
    def outline(s,R,light=None):
        """Selective outline on the shape's own border pixels: dark ramp[0] on bottom/right, ramp[1] on top/left."""
        light=light if light is not None else R[1]
        src=s.im.copy().load(); out=[]
        for y in range(s.h):
            for x in range(s.w):
                if src[x,y][3]<200: continue
                up=y==0 or src[x,y-1][3]<200; lf=x==0 or src[x-1,y][3]<200
                dn=y==s.h-1 or src[x,y+1][3]<200; rt=x==s.w-1 or src[x+1,y][3]<200
                if dn or rt: out.append((x,y,R[0]))
                elif up or lf: out.append((x,y,light))
        for x,y,c in out: s.px(x,y,c)
    def shadow(s,x0,x1,y,h=2,a=70):
        for k in range(h):
            for x in range(x0+k,x1-k):
                if s.get(x,y+k)[3]==0: s.px(x,y+k,(30,20,30,a-k*20))
    def save(s,p): s.im.save(p)
def layer(w,h): return C(w,h)
