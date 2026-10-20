#!/usr/bin/env python3
"""Exact-source geometry and attachment regression, not native rendered pixels."""
import argparse
import hashlib
import json
import math
from pathlib import Path

parser = argparse.ArgumentParser()
parser.add_argument('--assets', required=True, type=Path, help='Verified original selection-source.json and two PNGs directory')
parser.add_argument('--output', required=True, type=Path, help='Fresh output directory for projected evidence')
args = parser.parse_args()
root = Path(__file__).resolve().parents[2]
args.output.mkdir(parents=True, exist_ok=False)
checks = []
def check(ok, label):
    if not ok: raise AssertionError(label)
    checks.append(label)
    print('PASS ' + label)
expected = {
    'selection-source.json': '8f718941d708478d16af937bf5d6919927f33c674b682f81766ce3199a46d790',
    'aureole_01.png': '31b1d04266a9b52ae61d80b7dd0170b4c1501e5d71b00fcc8829d8e28327932f',
    'white_01.png': '0365e22b7f84c8c2704b0e85bf09fb8149f2a51579700dbe59fc2492188486f0',
}
for name, digest in expected.items():
    check(hashlib.sha256((args.assets / name).read_bytes()).hexdigest() == digest, 'exact source bytes: ' + name)
data = json.loads((args.assets / 'selection-source.json').read_text())
check(data['Mesh'] == 'xuanzhong_0' and len(data['Vertices']) == 72 and len(data['Indices']) == 96, 'original four-wedge mesh, not a generated torus')

def rotation(point, angle):
    x, y, z = point
    return x, math.cos(angle)*y-math.sin(angle)*z, math.sin(angle)*y+math.cos(angle)*z

def angle(layer):
    q = layer['LocalRotation']
    return -2*math.atan2(q[0], q[3])-layer['StartRotationX']

def extent(points):
    return [max(v[k] for v in points)-min(v[k] for v in points) for k in range(3)]

vertices = [(v[0], v[1], -v[2]) for v in data['Vertices']]
a = angle(data['Layers'][0])
restored = [rotation(v, a) for v in vertices]
wrong = [rotation(v, a-math.pi/3) for v in vertices]
restored_extent, wrong_extent = extent(restored), extent(wrong)
corrected_ratio = restored_extent[2]/restored_extent[0]
wrong_ratio = wrong_extent[2]/wrong_extent[0]
check(abs(a+math.pi/6) < 1e-6, 'authored reflected child composition is minus30 X')
check(abs(corrected_ratio-.5667804239) < 1e-8 and abs(wrong_ratio-1) < 1e-6, 'actual mesh projection restores oblique footprint instead of screen-facing circle')
check(all(abs(abs(math.sin(angle(layer)))-.5) < 1e-6 for layer in data['Layers']), 'original local-aligned halo projection is one-half height')
main = (root / 'client/World/TargetSelection/OriginalTargetSelection.cs').read_text()
local = (root / 'client/World/TargetSelection/OriginalTargetSelection.Local.cs').read_text()
check(main.count('GlobalTransform=target.GlobalTransform;') == 2 and local.count('GlobalTransform=target.GlobalTransform;') == 1,
      'both Bind variants and per-frame update use original controller root')
check('NewTopDownSelectionTransform' not in main+local and 'SourceProjectionTransform' not in main+local,
      'no extra camera-facing or model amendment transform')
check('depth_test_disabled' not in main and 'depth_draw_never' in main and 'blend_mix' in main, 'original depth-test/material contract retained')
# Pulse is uniform scaling, so it cannot turn the authored oblique shape round.
for scale in (.1, 1, 1.225224):
    scaled = extent([(x*scale,y*scale,z*scale) for x,y,z in restored])
    check(abs(scaled[2]/scaled[0]-corrected_ratio) < 1e-10, 'uniform source pulse preserves projection at scale ' + str(scale))

result = {'label':'CPU projected source geometry only; no native pixel acceptance', 'checks':checks,
          'source_sha256':expected, 'before_height_width':wrong_ratio, 'after_height_width':corrected_ratio,
          'before_halo_height_width':1, 'after_halo_height_width':.5,
          'camera':'unchanged reconstruction orthographic minus90 X; original Unity camera pitch not established'}
(args.output / 'projection-results.json').write_text(json.dumps(result, indent=2)+'\n')
import matplotlib
matplotlib.use('Agg')
import matplotlib.pyplot as plt
from matplotlib.collections import PolyCollection
fig, axes = plt.subplots(1, 2, figsize=(12, 5.8), facecolor='#172b25')
for ax, points, title, ratio in zip(axes, [wrong, restored],
        ['Before: extra NEW -60 X rotation', 'Corrected: original root attachment'], [1, .5]):
    ax.set_facecolor('#172b25')
    halo = plt.imread(args.assets / 'aureole_01.png')
    # This flat illustration does not simulate source shader filtering/depth.
    ax.imshow(halo, extent=(-.38,.38,-.38*ratio,.38*ratio), origin='upper', alpha=.7)
    polygons = [[(points[index][0]*1.18,points[index][2]*1.18)
                 for index in data['Indices'][start:start+3]] for start in range(0, len(data['Indices']), 3)]
    ax.add_collection(PolyCollection(polygons, facecolors='white', edgecolors='none', alpha=.9))
    ax.plot([0],[0],'+',color='#ffb183',markersize=12)
    ax.set_xlim(-.47,.47); ax.set_ylim(-.47,.47); ax.set_aspect('equal'); ax.tick_params(colors='white')
    ax.set_title(title,color='white',fontsize=13); ax.set_xlabel('unchanged world X',color='white')
    ax.set_ylabel('screen vertical / world Z',color='white')
fig.suptitle('PROJECTED SOURCE GEOMETRY, NOT AN IN-GAME SCREENSHOT',color='white',fontsize=14)
fig.text(.5,.075,'Original 72-vertex mesh and halo texture. No new art, camera angle, yaw or scale rule.',ha='center',color='white',fontsize=11)
fig.text(.5,.035,'Mesh H/W: 1.0000 -> 0.5668. Halo H/W: 1.0 -> 0.5. Actor / terrain occlusion not simulated.',ha='center',color='white',fontsize=11)
fig.tight_layout(rect=[0,.13,1,.94]); fig.savefig(args.output/'before-after-projection.png',dpi=150)
print('FINALPASS', len(checks), 'source geometry / attachment checks; native renderer not run')
