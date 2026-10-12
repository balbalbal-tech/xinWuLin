import unittest,json,copy,hashlib,io
from PIL import Image
import validate_results as c
CONTRACT=c.decode((c.ROOT/'NATIVE_CONTRACT.json').read_bytes())
P={'Path':'/fixture/Client.dll','Sha256':'a'*64,'Mvid':'12345678-1234-1234-1234-123456789012','DiskMvid':'12345678-1234-1234-1234-123456789012','LoadKind':'godot-byte-loaded-mvid-verified'}
def make(pixels=False):
 labels=CONTRACT['pixelLabels'if pixels else'nodeLabels'];o={'kind':'bounded_selection','actors':40,'meshes':2,'markerInstance':5,'sourceEffect':'sfx_ty1003','pixelChecksExecuted':pixels}
 v={'schema':'original-target-selection-native-v1','passed':True,'error':None,'checks':len(labels),'assertions':labels.copy(),'observations':[o],'images':[],'producer':P.copy(),'syntheticSnapshots':True,'network':False,'renderedPixelsCaptured':pixels,'occlusionPixelsVerified':pixels};images={}
 if pixels:
  for i,n in enumerate(CONTRACT['pixelFiles']):
   image=Image.new('RGBA',(1280,800),(0,0,0,255))
   if i==1:
    for x in range(100):image.putpixel((x,0),(255,255,255,255))
   buf=io.BytesIO();image.save(buf,format='PNG');b=buf.getvalue();images[n]=b;v['images'].append({'name':n[:-4],'path':n,'bytes':len(b),'sha256':hashlib.sha256(b).hexdigest()})
  v['observations'].insert(0,{'kind':'real_pixel_difference','selectedPixels':100,'occludedPixels':0})
 return v,images
def raw(v):return json.dumps(v,separators=(',',':')).encode()
class Test(unittest.TestCase):
 def test_nodes(self):v,b=make();self.assertEqual(c.validate(raw(v),P)['checks'],66)
 def test_pixels(self):v,b=make(True);self.assertTrue(c.validate(raw(v),P,True,b)['pixels'])
 def test_scope_mutations(self):
  for k,x in [('passed',False),('error','native_failure'),('checks',True),('syntheticSnapshots',False),('network',True),('renderedPixelsCaptured',True),('occlusionPixelsVerified',True),('schema','old')]:
   with self.subTest(k=k):v,_=make();v[k]=x;self.assertRaises(c.Invalid,c.validate,raw(v),P)
 def test_labels(self):
  for change in [lambda x:x.pop(),lambda x:x.reverse(),lambda x:x.append(x[0]),lambda x:x.__setitem__(2,'unknown')]:
   v,_=make();change(v['assertions']);self.assertRaises(c.Invalid,c.validate,raw(v),P)
 def test_owner_shape(self):
  for k,x in [('actors',39),('meshes',40),('markerInstance',0),('markerInstance',True),('sourceEffect','proxy_torus'),('pixelChecksExecuted',1)]:
   v,_=make();v['observations'][-1][k]=x;self.assertRaises(c.Invalid,c.validate,raw(v),P)
 def test_wrong_producer(self):v,_=make();v['producer']['Mvid']='wrong';self.assertRaises(c.Invalid,c.validate,raw(v),P)
 def test_duplicate(self):v,_=make();b=raw(v).replace(b'"passed":true',b'"passed":true,"passed":true');self.assertRaises(c.Invalid,c.validate,b,P)
 def test_nonfinite_utf8_overflow(self):
  for b in [b'{"x":NaN}',b'{"x":1e999}',b'{"x":Infinity}',b'\xff',b' '*4194305]:self.assertRaises(c.Invalid,c.decode,b)
 def test_pixel_claims_without_buffers(self):v,b=make(True);self.assertRaises(c.Invalid,c.validate,raw(v),P,True)
 def test_pixel_hash_and_size(self):
  for k,x in [('sha256','0'*64),('bytes',True),('bytes',1),('path','../escape.png')]:
   v,b=make(True);v['images'][0][k]=x;self.assertRaises(c.Invalid,c.validate,raw(v),P,True,b)
 def test_occlusion_lie(self):v,b=make(True);v['observations'][0]['occludedPixels']=1;self.assertRaises(c.Invalid,c.validate,raw(v),P,True,b)
 def test_selected_pixels_lie(self):v,b=make(True);v['observations'][0]['selectedPixels']=200;self.assertRaises(c.Invalid,c.validate,raw(v),P,True,b)
 def test_nodes_cannot_consume_pixels(self):v,b=make(True);self.assertRaises(c.Invalid,c.validate,raw(v),P,False,b)
 def test_png_crc(self):v,b=make(True);n=CONTRACT['pixelFiles'][0];d=bytearray(b[n]);d[-5]^=1;b[n]=bytes(d);v['images'][0]['sha256']=hashlib.sha256(b[n]).hexdigest();self.assertRaises(c.Invalid,c.validate,raw(v),P,True,b)
 def test_png_wrong_shape(self):
  out=io.BytesIO();Image.new('RGBA',(1,1)).save(out,format='PNG');self.assertRaises(c.Invalid,c.png,out.getvalue())
if __name__=='__main__':unittest.main()
