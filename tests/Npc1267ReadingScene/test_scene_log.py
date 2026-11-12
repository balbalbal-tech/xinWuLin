"""Synthetic logs only: never start Godot or mark actual scene cases passed."""
import copy,json,unittest
import verify_scene_log as v

def records():
 rows=[]
 for i,name in enumerate(v.LABELS):
  for _ in range(v.POINTERS[i%4]):rows.append(dict(kind='pointer',target='关闭',bounds=[1,1,20,20],viewport=[0,0,960 if i<4 else 1280,540 if i<4 else 720],Disabled=False))
  for stage in v.LAYOUTS[i%4]:rows.append(dict(kind='layout',stage=stage,text='synthetic only',body=[1,1,20,20],panel=[1,1,20,20],confirm=[1,1,20,20],dismiss=[1,1,20,20],viewport=[0,0,960 if i<4 else 1280,540 if i<4 else 720],lines=1,visible=1,fontSize=16,minimum=[20,20]))
  for _ in range(v.PENDING[i%4]):rows.append(dict(kind='pending_begin',text='等待来源对白 本地剩余上界约119秒 写入请求在途',localRemaining=118999,retainedSnapshot=True))
  rows.append(dict(kind='scene_case',name=name,assertions=(i+1)*100))
 rows.append(dict(kind='NPC1267_SCENE_PASS',cases=v.LABELS,assertions=801,sourcePages=4,actualControls=True,viewportPointerInput=True,injectedNativeFocusNotification=True,syntheticClockAndReplies=True,HostStoreMainNetwork=False,osPointerFocus=False,pixelRendering=False))
 return rows

def encode(rows):return (v.BANNER+'\n\n'+'\n'.join(json.dumps(x,ensure_ascii=False)for x in rows)+'\n').encode()
class Tests(unittest.TestCase):
 def test_complete_synthetic_structure_is_not_native_proof(self):self.assertFalse(v.verify(encode(records()))['native_execution_verified'])
 def test_missing_case(self):
  r=records();r=[x for x in r if x.get('name')!=v.LABELS[2]]
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_duplicate_case(self):
  r=records();p=next(i for i,x in enumerate(r)if x['kind']=='scene_case');r.insert(p,copy.deepcopy(r[p]))
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_out_of_order_case(self):
  r=records();cases=[x for x in r if x['kind']=='scene_case'];cases[0]['name'],cases[1]['name']=cases[1]['name'],cases[0]['name']
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_extra_case(self):
  r=records();r.insert(-1,dict(kind='scene_case',name='extra',assertions=800))
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_missing_final(self):
  with self.assertRaises(ValueError):v.verify(encode(records()[:-1]))
 def test_duplicate_final(self):
  r=records();r.append(r[-1])
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_record_after_final(self):
  r=records();r.append(r[0])
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_wrong_final_case_list(self):
  r=records();r[-1]['cases']=v.LABELS[::-1]
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_nonincreasing_assertions(self):
  r=records();[x for x in r if x['kind']=='scene_case'][1]['assertions']=100
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_wrong_final_assertions(self):
  r=records();r[-1]['assertions']=800
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_scope_overclaim(self):
  r=records();r[-1]['HostStoreMainNetwork']=True
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_boolean_as_integer(self):
  r=records();r[-1]['assertions']=True
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_explicit_failure(self):
  r=records();r.insert(2,dict(kind='NPC1267_SCENE_FAIL'))
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_unknown_kind(self):
  r=records();r[0]['kind']='unapproved'
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_extra_field(self):
  r=records();r[0]['pass']=True
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_duplicate_json_field(self):
  b=encode(records()).replace(b'"kind": "pointer"',b'"kind":"pointer","kind":"pointer"',1)
  with self.assertRaises(ValueError):v.verify(b)
 def test_nonfinite(self):
  r=records();r[0]['bounds'][0]=float('nan')
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_missing_pointer(self):
  with self.assertRaises(ValueError):v.verify(encode(records()[1:]))
 def test_extra_pointer(self):
  r=records();r.insert(0,r[0])
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_wrong_layout_order(self):
  r=records();[x for x in r if x['kind']=='layout'][0]['stage']='confirmation'
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_stale_wait_text(self):
  r=records();[x for x in r if x['kind']=='pending_begin'][0]['text']+='到访原landmark8'
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_truncated(self):
  with self.assertRaises(ValueError):v.verify(encode(records())[:-1])
 def test_wrong_engine_header(self):
  with self.assertRaises(ValueError):v.verify(encode(records()).replace(b'4.6.3',b'4.6.2',1))
 def test_engine_warning(self):
  with self.assertRaises(ValueError):v.verify(encode(records()).replace(b'\n\n',b'\nWARNING: unexpected\n',1))
 def test_fixture_cap(self):
  r=records();[x for x in r if x['kind']=='layout'][0]['text']='x'*70000
  with self.assertRaises(ValueError):v.verify(encode(r))
 def test_combined_cap(self):
  with self.assertRaises(ValueError):v.verify(b' '*131073)
 def test_invalid_utf8(self):
  with self.assertRaises(ValueError):v.verify(v.BANNER.encode()+b'\n\xff\n')
 def test_equal_dual_logs(self):
  b=encode(records());self.assertTrue(v.verify_dual(b,b)['two_logs_equal'])
 def test_mismatched_dual_logs(self):
  b=encode(records())
  with self.assertRaises(ValueError):v.verify_dual(b,b+b'\n')
 def test_missing_engine_log(self):
  with self.assertRaises(ValueError):v.verify_dual(encode(records()),b'')
 def test_two_log_budget(self):
  with self.assertRaises(ValueError):v.verify_dual(b'x'*65537,b'x'*65537)
 def test_headless64_viewport_rejected(self):
  r=records();r[0]['viewport']=[0,0,64,64]
  with self.assertRaises(ValueError):v.verify(encode(r))
if __name__=='__main__':unittest.main(verbosity=2)
