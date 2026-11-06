"""Deterministic original synthesized effects. No external samples or licenses."""
from pathlib import Path
import math, random, wave, struct, json

ROOT = Path(__file__).resolve().parents[2]
OUT = ROOT / 'Assets/Resources/Legion/Audio/Sfx'
OUT.mkdir(parents=True, exist_ok=True)
RATE = 22050

def effect(name, duration, start, end, noise=0, notes=None):
    rng = random.Random(name)
    samples=[]; phase=0; low=0
    for i in range(int(RATE*duration)):
        t=i/RATE; p=t/duration
        frequency=start+(end-start)*p
        if notes: frequency=notes[min(len(notes)-1,int(p*len(notes)))]
        phase+=2*math.pi*frequency/RATE
        low=.65*low+.35*rng.uniform(-1,1)
        envelope=min(1,t/.004)*min(1,(duration-t)/.018)*math.exp(-p*(5 if noise else 2.5))
        value=((1-noise)*(math.sin(phase)+.18*math.sin(phase*2.01))+noise*low*2)*envelope
        samples.append(value)
    peak=max(abs(x) for x in samples) or 1
    # Conservative fixed peak, mono PCM; fade both boundaries to prevent clicks.
    with wave.open(str(OUT/(name+'.wav')),'wb') as f:
        f.setparams((1,2,RATE,0,'NONE','not compressed'))
        f.writeframes(struct.pack('<'+'h'*len(samples),*[int(x/peak*22000) for x in samples]))
    return dict(name=name,duration=duration,peak=22000/32768)

specs=[('Click',.055,900,650,.08),('Denied',.18,180,100,.15),
 ('Rifle',.095,190,70,.8),('Piercing',.16,850,110,.45),('Grenade',.14,140,65,.7),
 ('Melee',.10,280,80,.6),('Impact',.065,220,90,.7),('Explosion',.42,85,28,.88),
 ('EnemyDeath',.16,260,70,.7),('AllyDeath',.32,310,110,.28),
 ('Heal',.25,650,1100,.05),('Pickup',.075,1100,1650,.02),
 ('Warning',.48,400,400,.08,[440,660,440,660]),
 ('Command',.28,300,950,.12),('Upgrade',.45,300,900,.02,[523,659,784,1047]),
 ('Reward',.48,600,1200,.02,[659,784,1047]),('Victory',1.15,400,1000,.02,[523,659,784,1047,1047]),
 ('Defeat',.85,500,180,.06,[440,392,330,220])]
manifest=[effect(*s) for s in specs]
(ROOT/'Development/Release95/sfx-manifest.json').write_text(json.dumps(manifest,indent=2),encoding='utf-8')
print(f'Generated {len(manifest)} original mono effects')
