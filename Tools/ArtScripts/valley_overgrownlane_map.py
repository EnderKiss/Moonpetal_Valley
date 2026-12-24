# Frame 5 - Valley_OvergrownLane: a narrow lane between overgrown hedges; an old stone gate on the
# north side opens onto a small alcove with the dusty double bench.
from vframe import *
f=Frame('OvergrownLane',40,18,seed=15)
f.bake=True                                                        # the game uses the painted ground (LevelBuilder 'ground')
f.cliff='earth'                                                    # earth banks with roots and vines, like the Square
f.exit('Fields','left',9); f.exit('GreenhouseYard','right',9)
f.road_curve([(0,9),(8,9.4),(16,8.9),(24,9.2),(32,8.8),(40,9)])     # the lane between the hedges
f.road_curve([(20,9),(20,6),(20,3.5)],r=1.2)                        # through the gate
f.road_blob(20,2.6,3.6,1.8)                                         # the alcove with the bench
f.prop('StoneGate','stone_gate_dry',320,112)
for i,x in enumerate(range(16,640,32)):
    if not 270<x<370: f.prop(f'HedgeN{i}',f'hedge_dry_{i%2}',x,112)
    f.prop(f'HedgeS{i}',f'hedge_dry_{(i+1)%2}',x,194)
f.prop('DoubleBench','bench_dusty',320,40)
f.tree_ring()
f.export()
