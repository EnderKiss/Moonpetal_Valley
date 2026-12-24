# Footsteps on stone steps (footstep_stone_0..2.wav): a short, dull knock of a shoe landing on a step -
# a low thump with a quick, gritty scuff on top. Softer than wood so it stays cosy, but clearly "harder".
# Run from Tools/ArtScripts: python sfx_stone_step.py  ->  Assets/Audio/SFX/
import wave, numpy as np
RATE=44100
OUT='../../Assets/Audio/SFX'

def lowpass(x, a):
    y=np.zeros_like(x); acc=0.0
    for i,v in enumerate(x): acc+=a*(v-acc); y[i]=acc
    return y

def step(seed, pitch):
    rng=np.random.default_rng(seed)
    n=int(RATE*0.16); t=np.arange(n)/RATE
    # thump: a falling low tone plus filtered noise, quick decay
    f=110*pitch*(1+0.6*np.exp(-t*60))
    thump=np.sin(2*np.pi*np.cumsum(f)/RATE)*np.exp(-t*38)
    body=lowpass(rng.normal(0,1,n),0.06)*np.exp(-t*30)*2.2
    # scuff: bright grit in the first few milliseconds
    grit=(rng.normal(0,1,n)-lowpass(rng.normal(0,1,n),0.3))*np.exp(-t*170)*0.35
    s=thump*0.8+body+grit
    att=np.minimum(1,t/0.002)                                   # no click at the start
    s=s*att
    s=s/np.max(np.abs(s))*0.8
    return (s*32767).astype(np.int16)

for i,(seed,p) in enumerate(((3,1.0),(7,0.92),(11,1.08))):
    with wave.open(f'{OUT}/footstep_stone_{i}.wav','wb') as w:
        w.setnchannels(1); w.setsampwidth(2); w.setframerate(RATE); w.writeframes(step(seed,p).tobytes())
print('footstep_stone_0..2.wav')
