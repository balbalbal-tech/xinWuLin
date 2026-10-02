#!/usr/bin/env python3
"""Offline original-texture compositing from actual headless CombatFx state snapshots.
Does not claim to be a GPU/game screenshot. Run after the isolated C# harness.
"""
import json
from pathlib import Path
from PIL import Image,ImageDraw
BASE=Path(__file__).resolve().parents[1]
frames=json.loads((Path(__file__).parent/'runtime-frames.json').read_text())
kinds=['strike','power','heal','levelup','loot'];times=[.12,.35,.75];W=330;H=410;S=112
sheet=Image.new('RGBA',(W*5,H*3),(21,27,35,255))
for frame in frames:
 col=kinds.index(frame['kind']);row=min(range(3),key=lambda i:abs(times[i]-frame['time']))
 panel=Image.new('RGBA',(W,H),(21,27,35,255));draw=ImageDraw.Draw(panel)
 draw.text((12,10),f"{frame['kind']} at {frame['time']:.2f}s",fill='white')
 draw.text((12,H-24),'Original art / offline layer preview',fill=(150,160,170))
 for layer in frame['layers']:
  image=Image.open(BASE/(layer['texture']+'.png')).convert('RGBA');w,h=image.size
  ox,oy=layer['uv_offset'];sx,sy=layer['uv_scale'];image=image.crop((round(ox*w),round(oy*h),round((ox+sx)*w),round((oy+sy)*h)))
  width=max(1,round(layer['size'][0]*S));height=max(1,round(layer['size'][1]*S));image=image.resize((width,height),Image.Resampling.BILINEAR)
  alpha=image.getchannel('A').point(lambda x:int(x*layer['alpha']));image.putalpha(alpha)
  x=round(W/2+layer['center'][0]*S-width/2);y=round(H*.68-layer['center'][1]*S-height/2);panel.alpha_composite(image,(x,y))
 sheet.alpha_composite(panel,(col*W,row*H))
sheet.convert('RGB').save(Path(__file__).with_name('combat-fx-preview.png'))
