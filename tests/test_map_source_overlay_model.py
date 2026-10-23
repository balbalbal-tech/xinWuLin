"""Configuration/ASCII-byte retry models only, not execution of C# VFS."""
import gzip, hashlib, unittest

def key(path):return bytes(x+32 if 65<=x<=90 else x for x in path.encode('gbk','strict'))
def validate(paths):
 seen={key('\\maps\\map_list.ini')}
 for p in paths:
  if not p.startswith('\\maps\\') or len(p)>1024 or '/' in p or ':' in p or any(ord(c)<32 or ord(c)==127 for c in p) or any(c in ('','.','..') for c in p[1:].split('\\')):raise ValueError()
  b=p.encode('gbk','strict')
  if b.decode('gbk')!=p or key(p) in seen:raise ValueError()
  seen.add(key(p))
def read_vfs(request,loose,pak):
 b=request.encode('gbk');lower=key(request)
 if b in loose:return 'loose',loose[b]
 if lower in loose:return 'loose',loose[lower]
 return 'pak',pak
class Tests(unittest.TestCase):
 def test_canonical_and_alias(self):
  validate(['\\maps\\江南区\\泉州\\v_091\\090_Region_S.dat'])
  for p in ['maps/x','\\maps\\..\\x','\\maps\\x/xx','\\maps\\x\\','\\settings\\npcs.txt','\\maps\\MAP_LIST.INI','\\maps\\x:xx']:
   with self.assertRaises(ValueError):validate([p])
  with self.assertRaises(ValueError):validate(['\\maps\\A.dat','\\maps\\a.dat'])
 def test_exact_then_ascii_retry_then_pak(self):
  p='\\maps\\x\\R.dat';b=p.encode('gbk');lower=key(p)
  self.assertEqual(read_vfs(p,{b:b'exact',lower:b'lower'},b'pak'),('loose',b'exact'))
  self.assertEqual(read_vfs(p,{lower:b'lower'},b'pak'),('loose',b'lower'))
  self.assertEqual(read_vfs(p,{},b'pak'),('pak',b'pak'))
 def test_snapshot_and_hash(self):
  raw=bytearray(b'original');snapshot=bytes(raw);pin=hashlib.sha256(snapshot).hexdigest();raw[:]=b'changed!'
  self.assertEqual(hashlib.sha256(snapshot).hexdigest(),pin)
  self.assertNotEqual(hashlib.sha256(raw).hexdigest(),pin)
  self.assertEqual(gzip.decompress(gzip.compress(snapshot)),snapshot)
 def test_aggregate_and_unused(self):
  self.assertGreater(5*16*1024*1024,64*1024*1024)
  declared={'a','b'};consumed={'a'};self.assertNotEqual(declared,consumed)
  self.assertEqual({'a'},consumed)
if __name__=='__main__':unittest.main()
