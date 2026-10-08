"""Independent numeric/source checks; does not claim to execute the Godot adapter."""
import math
from pathlib import Path
import random
import unittest
ROOT=Path(__file__).resolve().parents[2]

def mul(a,b):return [[sum(a[i][k]*b[k][j] for k in range(3)) for j in range(3)] for i in range(3)]
def mv(a,v):return [sum(a[i][k]*v[k] for k in range(3)) for i in range(3)]
def rot(axis,t):
 c,s=math.cos(t),math.sin(t)
 return ([[1,0,0],[0,c,-s],[0,s,c]],[[c,0,s],[0,1,0],[-s,0,c]],[[c,-s,0],[s,c,0],[0,0,1]])[axis]
def quat_mul(a,b):
 x,y,z,w=a; X,Y,Z,W=b
 return (w*X+x*W+y*Z-z*Y,w*Y-x*Z+y*W+z*X,w*Z+x*Y-y*X+z*W,w*W-x*X-y*Y-z*Z)
def quat_axis(i,t):
 q=[0,0,0,math.cos(t/2)];q[i]=math.sin(t/2);return q
def quat_vector(q,v):
 return quat_mul(quat_mul(q,(*v,0)),(-q[0],-q[1],-q[2],q[3]))[:3]
H=[[1,0,0],[0,1,0],[0,0,-1]]
class TransformFields(unittest.TestCase):
 def test_independent_matrix_quaternion_reflection_and_order(self):
  rng=random.Random(11069)
  for _ in range(1000):
   x,y,z=[rng.uniform(-math.pi,math.pi) for i in range(3)]
   q=quat_mul(quat_mul(quat_axis(1,y),quat_axis(0,x)),quat_axis(2,z))
   unity=mul(mul(rot(1,y),rot(0,x)),rot(2,z)); godot=mul(mul(rot(1,-y),rot(0,-x)),rot(2,z))
   v=[rng.uniform(-10,10) for i in range(3)]
   for a,b in zip(mv(godot,mv(H,v)),mv(H,quat_vector(q,v))):self.assertAlmostEqual(a,b,places=11)
   for a,b in zip(mv(godot,mv(H,v)),mv(H,mv(unity,v))):self.assertAlmostEqual(a,b,places=11)
   reflected=(-q[0],-q[1],q[2],q[3])
   for a,b in zip(quat_vector(reflected,mv(H,v)),mv(H,quat_vector(q,v))):self.assertAlmostEqual(a,b,places=11)
 def test_signed_scale_and_parent_inverse_property(self):
  for parent in (.1,.7,1.4):
   P=rot(1,parent);inv=list(map(list,zip(*P))); R=mul(rot(2,.3),rot(0,.9))
   for sx,sy,sz in ((0,0,0),(1,1,1),(2,3,4),(-2,-2,-2)):
    S=[[sx,0,0],[0,sy,0],[0,0,sz]]
    world=mul(P,mul(mul(inv,R),S));expected=mul(R,S)
    for row1,row2 in zip(world,expected):
     for a,b in zip(row1,row2):self.assertAlmostEqual(a,b,places=12)
 def test_source_order_is_preserved(self):
  original=(ROOT/'client/SkillVisual/OriginalCode/SpellEffect.cs.txt').read_text()
  body=original.split('private void OnSfxLoadFinish(',1)[1]
  tokens=['m_isForceNoRotation = noRotation','if (noRotation)','else if (Quat != Vector3.zero)','if (offsetvalue != 0f)','if (isFollow)','if (scale != 0f)','component.SetScale(scale)']
  indices=[body.index(t) for t in tokens];self.assertEqual(indices,sorted(indices))
  self.assertIn('sfxObj.transform.localPosition = Vector3.zero',body)
  self.assertIn('Quaternion.Euler(num, Quat.y, Quat.z) * sfxTarget.RotationReal',body)
 def test_adapter_has_explicit_bounded_contract(self):
  helper=(ROOT/'client/SkillVisual/SourceCastEffectTransform.cs').read_text()
  player=(ROOT/'client/SkillVisual/SourceCastEffectPlayer.cs').read_text()
  self.assertIn('new Quaternion(-q.X, -q.Y, q.Z, q.W)',helper)
  self.assertIn('if (pose!.UnityDirectionReal.X < 0) euler.X = -euler.X',helper)
  self.assertIn('Euler(euler) * ConvertQuaternion(pose.UnityRotationReal)',helper)
  self.assertIn('if (b.Follow) visual.Position = Vector3.Zero',helper)
  self.assertIn('RootOnlyScaleVerified = false',player)
  self.assertIn('unverified_effect_instance_scale',player)
  self.assertIn('missing_unamended_source_pose',player)
  self.assertNotIn('unsupported_authored_scale_rotation_directional_offset',player)
  self.assertIn('unsupported_parent_transform',helper)
  self.assertIn("SourceCastEffectTransform.ReadFactoryScale(visual, p.Asset.SourceRootScale)",player)
  self.assertIn("source_root_scale_metadata_required",helper)
  self.assertIn("euler.LengthSquared() >= 9.99999944e-11f",helper)
  self.assertIn("unsupported_top_level_asset",player)
  self.assertIn("p.LiveAge = 0;",player)
  self.assertNotIn("p.Age - p.Binding.DelayMs",player)
if __name__=='__main__':unittest.main(verbosity=2)
