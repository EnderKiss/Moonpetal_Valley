# River bank villagers, same 32x32 sheet layout as vnpc.py.
from vnpc import *
RIVER_NPCS={
 'EastChief': dict(skin=SKIN, hair=ramp(22,0.45,0.50), body=ramp(10,0.45,0.55), legs=DWOOD, beard=True),
 'WestChief': dict(skin=SKIN, hair=ramp(30,0.05,0.75,step=4), body=ramp(200,0.30,0.50), legs=ramp(214,0.30,0.35), hat=ramp(200,0.25,0.40)),
 'Girl':      dict(skin=SKIN, hair=ramp(20,0.50,0.35), body=ramp(340,0.40,0.85), legs=ramp(214,0.40,0.45), bun=True),
 'GrannySen': dict(skin=SKIN2, hair=ramp(30,0.04,0.88,step=4), body=ramp(150,0.30,0.55), legs=DWOOD, bun=True, apron=CREAM),
 'Fishmonger':dict(skin=SKIN2, hair=ramp(25,0.45,0.35), body=ramp(195,0.40,0.60), apron=ramp(40,0.30,0.75), legs=ramp(214,0.35,0.35), hat=ramp(195,0.35,0.45)),
 'Knitter':   dict(skin=SKIN, hair=ramp(260,0.06,0.85,step=4), body=LAV, legs=DWOOD, bun=True),
}
if __name__=='__main__':
    import os; os.makedirs('out/npc',exist_ok=True)
    big=Image.new('RGBA',(64*len(RIVER_NPCS),96),(110,150,90,255))
    for i,(n,p) in enumerate(RIVER_NPCS.items()):
        sh=sheet(p, kid=(n=='Girl')); sh.save(f'out/npc/{n}.png'); big.alpha_composite(sh,(i*64,0))
    big.resize((big.width*3,288),Image.NEAREST).save('out/pv_river_npc.png')
