import copy,struct,unittest
from convert import decode_stream
class Stream(unittest.TestCase):
 def test_exact_step_keys(self):
  words=[0xff7fffff,1,0,0,0,0,0,struct.unpack('<I',struct.pack('<f',.125))[0],1,0,0,0,0,0x3f800000,0x7f800000,0]
  self.assertEqual(decode_stream(words,['a','b'],0,.25),[dict(time=0,sprite='a',mappingIndex=0),dict(time=.125,sprite='b',mappingIndex=1)])
  for offset,value in [(0,0),(1,2),(2,1),(3,1),(6,0x3f000000),(7,0),(13,0x40000000),(14,0)]:
   bad=copy.copy(words);bad[offset]=value
   with self.assertRaises(ValueError):decode_stream(bad,['a','b'],0,.25)
  with self.assertRaises(ValueError):decode_stream(words[:-1],['a','b'],0,.25)
  with self.assertRaises(ValueError):decode_stream(words,['a','b'],0,.1)
if __name__=='__main__':unittest.main()
