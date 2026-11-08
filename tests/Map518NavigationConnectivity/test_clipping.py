import unittest
from validate_paths import covered,interval
class ClipTests(unittest.TestCase):
 def test_whole_segment_not_just_endpoints(self):
  left=[[0,0],[1,0],[1,1],[0,1]];right=[[2,0],[3,0],[3,1],[2,1]]
  self.assertFalse(covered([.5,.5],[2.5,.5],[left,right]))
 def test_shared_boundary_and_reverse_winding(self):
  a=[[0,0],[1,0],[1,1],[0,1]];b=[[1,0],[2,0],[2,1],[1,1]]
  self.assertTrue(covered([.5,.5],[1.5,.5],[a,list(reversed(b))]))
  self.assertFalse(covered([.5,1.01],[1.5,1.01],[a,b]))
 def test_zero_length_and_exterior(self):
  p=[[0,0],[1,0],[1,1],[0,1]]
  self.assertTrue(covered([.5,.5],[.5,.5],[p]))
  self.assertFalse(covered([5,5],[5,5],[p]))
if __name__=='__main__':unittest.main()
