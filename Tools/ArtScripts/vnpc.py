# Villager sprites, 32x32 cells like Elowen: rows = South, North, East (West = mirrored), 2 idle frames.
from kit import *
from PIL import Image
OUT=(46,30,34)
SKIN=ramp(24,0.32,0.95,step=6)
SKIN2=ramp(20,0.42,0.72,step=6)

def person(p, facing, frame, kid=False):
    c=C(32,32)
    bob=1 if frame==1 else 0
    S=p['skin']; H=p['hair']; B=p['body']; L=p['legs']
    head_top=(5 if not kid else 10)+bob
    hy=head_top; hcx=16
    feet=30
    body_top=hy+12
    # legs + shoes
    for lx in (13,17):
        c.rect(lx,feet-4,lx+2,feet,L[2]); c.hl(lx,lx+3,feet-1,DWOOD[1])
    # torso, tapered, shaded left-light/right-dark
    for y in range(body_top,feet-3):
        w=5 if y<body_top+2 else 6
        c.hl(hcx-w,hcx+w,y,B[3]); c.px(hcx-w,y,B[4]); c.px(hcx+w-1,y,B[2])
    c.hl(hcx-5,hcx+5,feet-4,B[2])
    if p.get('apron') and facing!='N':
        A=p['apron']
        x0,x1=(hcx-3,hcx+3) if facing=='S' else (hcx-1,hcx+4)
        c.rect(x0,body_top+3,x1,feet-3,A[4]); c.hl(x0,x1,body_top+3,A[5])
    if p.get('bag'):
        c.px(hcx-4,body_top,CARD[1]); 
        for k in range(6): c.px(hcx-4+k*2//2 if facing=='S' else hcx-2+k//2, body_top+k, CARD[1])
        if facing!='N': c.rect(hcx+2,body_top+6,hcx+6,body_top+10,CARD[2]); c.hl(hcx+2,hcx+6,body_top+6,CARD[3])
    # arms
    if facing in ('S','N'):
        for ax in (hcx-7,hcx+6):
            c.rect(ax,body_top+1,ax+1,body_top+7,B[2]); c.px(ax,body_top+7,S[2])
    else:
        c.rect(hcx-1,body_top+1,hcx+1,body_top+7,B[2]); c.px(hcx,body_top+7,S[3])
    # head (rounded)
    c.ellipse(hcx-6,hy+1,hcx+6,hy+13,S[3]); c.vl(hcx+5,hy+5,hy+10,S[2])
    # hair
    hair=C(32,32)
    if facing=='N':
        hair.ellipse(hcx-6,hy,hcx+6,hy+13,H[3])
    else:
        hair.ellipse(hcx-6,hy,hcx+6,hy+8,H[3])
        if facing=='S':
            hair.rect(hcx-6,hy+4,hcx-4,hy+10,H[3]); hair.rect(hcx+4,hy+4,hcx+6,hy+10,H[3])
        else:
            hair.rect(hcx-6,hy+3,hcx-1,hy+11,H[3])
    hair.hl(hcx-3,hcx+2,hy+1,H[4]); hair.px(hcx-4,hy+2,H[4])
    if p.get('bun'):
        bx=hcx if facing!='E' else hcx-6
        hair.ellipse(bx-3,hy-3,bx+3,hy+2,H[3]); hair.px(bx-1,hy-2,H[4])
    c.paste(hair)
    # face
    if facing=='S':
        ey=hy+7
        c.px(hcx-3,ey,OUT); c.px(hcx+2,ey,OUT); c.px(hcx-3,ey-1,OUT) if False else None
        c.px(hcx-4,ey+2,ROSE[3]); c.px(hcx+3,ey+2,ROSE[3]); c.hl(hcx-1,hcx+1,ey+3,S[1])
        if p.get('beard'):
            c.ellipse(hcx-4,ey+1,hcx+4,hy+15,H[4]); c.hl(hcx-1,hcx+1,ey+2,S[1])
    elif facing=='E':
        ey=hy+7
        c.px(hcx+3,ey,OUT); c.px(hcx+4,ey+2,ROSE[3])
        if p.get('beard'): c.ellipse(hcx+1,ey+1,hcx+7,hy+15,H[4])
    # hats
    if p.get('hat'):
        Hat=p['hat']
        if p.get('hatkind')=='straw':
            c.ellipse(hcx-10,hy+1,hcx+10,hy+6,Hat[4]); c.ellipse(hcx-5,hy-3,hcx+5,hy+4,Hat[3]); c.hl(hcx-5,hcx+5,hy+2,ROSE[2])
        else:
            c.ellipse(hcx-6,hy-1,hcx+6,hy+6,Hat[3]); c.hl(hcx-4,hcx+3,hy,Hat[4])
            if facing=='S': c.hl(hcx-5,hcx+5,hy+4,Hat[2]); c.hl(hcx-5,hcx+5,hy+5,Hat[2])
            elif facing=='E': c.rect(hcx+3,hy+4,hcx+9,hy+6,Hat[2])
    # dark outline (Elowen's style)
    src=c.im.copy().load()
    for y in range(32):
        for x in range(32):
            if src[x,y][3]==0 and any(0<=x+dx<32 and 0<=y+dy<32 and src[x+dx,y+dy][3]>0 for dx,dy in ((1,0),(-1,0),(0,1),(0,-1))):
                c.px(x,y,OUT)
    return c

def sheet(p, kid=False):
    s=Image.new('RGBA',(64,96),(0,0,0,0))
    for r,f in enumerate(('S','N','E')):
        for fr in range(2):
            s.alpha_composite(person(p,f,fr,kid).im,(fr*32,r*32))
    return s

NPCS={
 'Baker':   dict(skin=SKIN, hair=ramp(20,0.35,0.55), body=ROSE, apron=CREAM, legs=DWOOD, bun=True),
 'Gardener':dict(skin=SKIN2, hair=ramp(30,0.05,0.85,step=4), body=GREEN, legs=ramp(30,0.35,0.45), beard=True, hat=ramp(42,0.45,0.85), hatkind='straw'),
 'Postman': dict(skin=SKIN, hair=ramp(25,0.45,0.40), body=ramp(214,0.45,0.55), legs=ramp(214,0.35,0.35), hat=ramp(214,0.45,0.50), bag=True),
 'Kid':     dict(skin=SKIN, hair=ramp(35,0.55,0.50), body=ramp(45,0.60,0.85), legs=ramp(214,0.40,0.45)),
}
if __name__=='__main__':
    import os; os.makedirs('out/npc',exist_ok=True)
    big=Image.new('RGBA',(64*len(NPCS),96),(110,150,90,255))
    for i,(n,p) in enumerate(NPCS.items()):
        sh=sheet(p, kid=(n=='Kid')); sh.save(f'out/npc/{n}.png'); big.alpha_composite(sh,(i*64,0))
    elo=Image.open('/mnt/user-data/uploads/Moonpetal_Valley/Assets/Art/Characters/Elowen/Elowen_Idle.png').crop((0,0,32,32))
    big2=Image.new('RGBA',(big.width+32,96),(110,150,90,255)); big2.alpha_composite(big); big2.alpha_composite(elo,(big.width,0))
    big2.resize((big2.width*4,384),Image.NEAREST).save('out/pv_npc.png')
