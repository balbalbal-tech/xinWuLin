"""Read-only bounded consumer. Actual DLL identity comes from the build/PDB owner.
Node-mode cannot claim pixels. Pixel-mode re-reads four exact native captures and
independently compares their decoded pixels; no image is synthesized here.
"""
from pathlib import Path
import hashlib,json,struct,zlib,io,math,re
from PIL import Image
ROOT=Path(__file__).resolve().parent
class Invalid(ValueError):pass
def need(ok,label):
 if not ok:raise Invalid(label)
def obj(pairs):
 out={}
 for k,v in pairs:
  need(k not in out,'duplicate_key');out[k]=v
 return out
def number(value):
 x=float(value);need(math.isfinite(x),'nonfinite_json');return x
def decode(raw):
 need(type(raw)is bytes and 0<len(raw)<=4*1024*1024,'result_byte_limit')
 try:return json.loads(raw.decode('utf-8',errors='strict'),object_pairs_hook=obj,parse_float=number,parse_constant=lambda x:(_ for _ in()).throw(Invalid('nonfinite_json')))
 except(UnicodeError,json.JSONDecodeError)as e:raise Invalid('invalid_json')from e
def integer(x,lo=0,hi=2**63-1):return type(x)is int and lo<=x<=hi
def bounded_read(path,limit):
 p=Path(path);need(p.is_file()and not p.is_symlink(),'regular_file')
 with p.open('rb')as f:b=f.read(limit+1)
 need(0<len(b)<=limit,'file_limit');return b
def png(raw):
 need(type(raw)is bytes and 0<len(raw)<=16*1024*1024 and raw.startswith(b'\x89PNG\r\n\x1a\n'),'png_header')
 at=8;chunks=[];compressed=b'';ended=False
 while at<len(raw):
  need(at+12<=len(raw),'png_chunk_bounds');n=struct.unpack('>I',raw[at:at+4])[0];kind=raw[at+4:at+8];need(n<=16*1024*1024 and at+12+n<=len(raw),'png_chunk_size');body=raw[at+8:at+8+n]
  need(zlib.crc32(kind+body)&0xffffffff==struct.unpack('>I',raw[at+8+n:at+12+n])[0],'png_crc');chunks.append(kind)
  if kind==b'IHDR':
   need(len(chunks)==1 and n==13,'png_ihdr');w,h,bit,color,compression,filter_,interlace=struct.unpack('>IIBBBBB',body);need((w,h)==(1280,800)and bit==8 and color in(2,6)and(compression,filter_,interlace)==(0,0,0),'png_shape');expected=800*(1+1280*(4 if color==6 else 3))
  if kind==b'IDAT':compressed+=body
  at+=12+n
  if kind==b'IEND':need(n==0 and at==len(raw),'png_end');ended=True;break
 need(ended and chunks.count(b'IHDR')==1 and b'IDAT'in chunks,'png_complete')
 d=zlib.decompressobj();out=d.decompress(compressed,expected+1);need(len(out)==expected and d.eof and not d.unused_data and not d.unconsumed_tail,'png_decompressed_bound')
 with Image.open(io.BytesIO(raw))as image:return image.convert('RGBA').tobytes()
def diff(a,b):return sum(sum(abs(a[i+j]-b[i+j])for j in range(3))>12 for i in range(0,len(a),4))
def validate(raw,expected_producer,pixels=False,image_buffers=None):
 need(type(pixels)is bool,'pixel_mode_bool');v=decode(raw);c=decode((ROOT/'NATIVE_CONTRACT.json').read_bytes())
 need(type(v)is dict and set(v)=={'schema','passed','error','checks','assertions','observations','images','producer','syntheticSnapshots','network','renderedPixelsCaptured','occlusionPixelsVerified'},'result_keys')
 need(v['schema']=='original-target-selection-native-v1'and v['passed']is True and v['error']is None,'result_pass')
 labels=c['pixelLabels'if pixels else'nodeLabels'];need(v['assertions']==labels and integer(v['checks'])and v['checks']==len(labels),'exact_ordered_checks')
 need(type(expected_producer)is dict and set(expected_producer)=={'Path','Sha256','Mvid','DiskMvid','LoadKind'}and expected_producer['Mvid']==expected_producer['DiskMvid']and v['producer']==expected_producer and expected_producer['LoadKind'] in ('godot-byte-loaded-mvid-verified','assembly-location-mvid-verified') and type(expected_producer['Sha256']) is str and re.fullmatch('[0-9a-f]{64}',expected_producer['Sha256']) is not None and type(expected_producer['Mvid']) is str and re.fullmatch('[0-9a-f]{8}(?:-[0-9a-f]{4}){3}-[0-9a-f]{12}',expected_producer['Mvid']) is not None,'actual_producer_join')
 need(v['syntheticSnapshots']is True and v['network']is False and v['renderedPixelsCaptured']is pixels and v['occlusionPixelsVerified']is pixels,'scope')
 observations=v['observations'];need(type(observations)is list and len(observations)==(2 if pixels else 1),'observation_count');o=observations[-1]
 need(type(o)is dict and set(o)=={'kind','actors','meshes','markerInstance','sourceEffect','pixelChecksExecuted'}and o['kind']=='bounded_selection'and integer(o['actors'])and o['actors']==40 and integer(o['meshes'])and o['meshes']==2 and integer(o['markerInstance'],1)and o['sourceEffect']=='sfx_ty1003'and o['pixelChecksExecuted']is pixels,'bounded_owner_evidence')
 images=v['images'];need(type(images)is list,'images_list')
 if not pixels:need(images==[] and image_buffers in(None,{}),'node_mode_has_no_pixels')
 else:
  need(type(image_buffers)is dict and set(image_buffers)==set(c['pixelFiles'])and len(images)==4,'four_actual_image_buffers')
  pix=[]
  for row,name in zip(images,c['pixelFiles']):
   need(type(row)is dict and set(row)=={'name','path','bytes','sha256'}and row['path']==name and row['name']==name[:-4],'image_exact_filename');b=image_buffers[name]
   need(integer(row['bytes'],1,16*1024*1024)and row['bytes']==len(b)and row['sha256']==hashlib.sha256(b).hexdigest(),'image_same_buffer_identity');pix.append(png(b))
  changed,occluded=diff(pix[0],pix[1]),diff(pix[2],pix[3]);q=observations[0]
  need(type(q)is dict and set(q)=={'kind','selectedPixels','occludedPixels'}and q['kind']=='real_pixel_difference'and integer(q['selectedPixels'])and integer(q['occludedPixels'])and(q['selectedPixels'],q['occludedPixels'])==(changed,occluded)and changed>=80 and occluded==0,'independent_pixel_difference')
 return {'passed':True,'checks':len(labels),'pixels':pixels,'occlusionPixelsVerified':pixels,'syntheticSnapshots':True,'network':False,'sha256':hashlib.sha256(raw).hexdigest()}
if __name__=='__main__':
 import argparse
 p=argparse.ArgumentParser();p.add_argument('result');p.add_argument('--producer',required=True);p.add_argument('--pixels',action='store_true');a=p.parse_args();raw=bounded_read(a.result,4*1024*1024);producer=decode(bounded_read(a.producer,16384));images=None
 if a.pixels:images={n:bounded_read(Path(a.result).parent/n,16*1024*1024)for n in decode((ROOT/'NATIVE_CONTRACT.json').read_bytes())['pixelFiles']}
 print(json.dumps(validate(raw,producer,a.pixels,images)))
