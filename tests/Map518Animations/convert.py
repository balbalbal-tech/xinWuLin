"""Pinned single-state root-sprite Animator subset, no generalized controller VM."""
import copy,gzip,hashlib,json,math,pathlib,re,struct,sys
ROOT=pathlib.Path(__file__).resolve().parents[2];HERE=pathlib.Path(__file__).resolve().parent
sys.path.insert(0,str(ROOT/'tools/map518-source-recovery'))
import recover,export_render
R=recover.require
PINS={'10041':'bb1624623fbee177f2a37a79233c9c602f5f14de','基地门1':'0aec66aa0930a340ff4cb287b93fbb1c970fe223','基地门2':'57b0ff7132b86930101234f9f9c5ad5ed674a440','火焰':'f2860ab026d9b5d5390b35689c3b8a9a9d6b1d2e','短烟':'ef3e581ca88c65d641c2d99dff9286a919999b14'}
def f32(x):return struct.unpack('<f',struct.pack('<f',float(x)))[0]
def decode_stream(words,mapping,start,stop):
 R(words[:2]==[0xff7fffff,1] and words[-2:]==[0x7f800000,0],'stream_sentinels')
 R((len(words)-2)%7==0,'stream_stride');frames=[]
 for offset in range(0,len(words)-2,7):
  time,count,index,a,b,c,value=words[offset:offset+7];time=struct.unpack('<f',struct.pack('<I',time))[0];value=struct.unpack('<f',struct.pack('<I',value))[0]
  R(count==1 and index==0 and (a,b,c)==(0,0,0),'unsupported_stream_key')
  R(math.isfinite(value) and value.is_integer() and 0<=value<len(mapping),'pptr_index')
  if offset==0:time=start
  R(math.isfinite(time) and start<=time<stop and (not frames or time>frames[-1]['time']),'frame_time')
  frames.append(dict(time=time,sprite=mapping[int(value)],mappingIndex=int(value)))
 R(len(frames)==len(mapping) and [x['mappingIndex'] for x in frames]==list(range(len(mapping))),'mapping_sequence')
 return frames

def convert():
 import UnityPy
 R(UnityPy.__version__=='1.25.4','decoder_version')
 env=UnityPy.load(*(recover.verify(ROOT/'tools/map518-source-recovery/input'/n,*pin) for n,pin in recover.PINS.items()));objects={export_render.key(o):o for o in env.objects}
 source=json.loads((ROOT/'docs/map518-render-components-20261108/render.source.json').read_text());render=json.loads(gzip.decompress((ROOT/'tests/Map518ClientRendering/resources/rendering.json.gz').read_bytes()))
 clips={};evidence={}
 for key,o in objects.items():
  if o.type.name!='AnimationClip':continue
  t=o.read_typetree();p=o.read();m=t['m_MuscleClip'];data=m['m_Clip']['data'];binding=t['m_ClipBindingConstant']['genericBindings']
  R(binding==[dict(path=0,attribute=0,script=dict(m_FileID=0,m_PathID=0),typeID=212,customType=23,isPPtrCurve=1)],'root_sprite_binding')
  R(not any(t[x] for x in ['m_Events','m_RotationCurves','m_CompressedRotationCurves','m_EulerCurves','m_PositionCurves','m_ScaleCurves','m_FloatCurves','m_PPtrCurves']),'unsupported_curves_or_events')
  R(not t['m_HasGenericRootTransform'] and not t['m_HasMotionFloatCurves'] and not t['m_Compressed'],'unsupported_motion')
  R(data['m_StreamedClip']['curveCount']==1 and data['m_DenseClip']['m_CurveCount']==0 and not data['m_DenseClip']['m_SampleArray'] and not data['m_ConstantClip']['data'],'unsupported_curve_storage')
  R(m['m_StartTime']==0 and m['m_StopTime']>0 and m['m_CycleOffset']==0 and not m['m_Mirror'],'clip_timing')
  mapping=[export_render.key(v.deref()) for v in p.m_ClipBindingConstant.pptrCurveMapping];R(all(x in render['meshes'] for x in mapping),'missing_frame_mesh')
  frames=decode_stream(data['m_StreamedClip']['data'],mapping,m['m_StartTime'],m['m_StopTime'])
  witness=(HERE/'source'/(t['m_Name']+'.anim')).read_bytes();R(hashlib.sha1(b'blob '+str(len(witness)).encode()+b'\0'+witness).hexdigest()==PINS[t['m_Name']],'source_witness_pin')
  text=witness.decode();times=[f32(x) for x in re.findall(r'    - time: ([^\n]+)',text.split('  m_PPtrCurves:',1)[1].split('  m_SampleRate:',1)[0])]
  R(times==[x['time'] for x in frames] and '    attribute: m_Sprite\n    path:\n    classID: 212' in text,'source_frame_times_and_binding')
  R(f32(re.search(r'm_StopTime: ([^\n]+)',text)[1])==m['m_StopTime'] and int(re.search(r'm_LoopTime: (\d+)',text)[1])==int(m['m_LoopTime']),'source_clip_timing')
  clips[key]=dict(clip=key,name=t['m_Name'],frames=[{k:v for k,v in f.items() if k!='mappingIndex'} for f in frames],duration=m['m_StopTime'],loop=m['m_LoopTime'])
  evidence[key]=dict(rawSha256=hashlib.sha256(o.get_raw_data()).hexdigest(),binding=binding,streamWords=data['m_StreamedClip']['data'],mapping=mapping,sourceWitnessGitBlob=PINS[t['m_Name']],sourceWitnessRevision='10997606fbcb870f23762487239e6a5fa9f7db72')
 animations={}
 for key,o in objects.items():
  if o.type.name!='AnimatorController':continue
  t=o.read_typetree();c=t['m_Controller'];R(len(c['m_LayerArray'])==len(c['m_StateMachineArray'])==1,'controller_layers')
  R(not t['m_StateMachineBehaviours'] and not c['m_Values']['data']['m_ValueArray'],'controller_scripts_or_parameters')
  machine=c['m_StateMachineArray'][0]['data'];R(machine['m_DefaultState']==0 and len(machine['m_StateConstantArray'])==1 and not machine['m_AnyStateTransitionConstantArray'],'state_machine')
  state=machine['m_StateConstantArray'][0]['data'];R(not state['m_TransitionConstantArray'] and state['m_BlendTreeConstantIndexArray']==[0] and len(state['m_BlendTreeConstantArray'])==1,'state_transitions')
  nodes=state['m_BlendTreeConstantArray'][0]['data']['m_NodeArray'];R(len(nodes)==1 and not nodes[0]['data']['m_ChildIndices'] and nodes[0]['data']['m_ClipID']==0,'blend_tree')
  R(state['m_Speed']==1 and state['m_CycleOffset']==0 and not state['m_Mirror'] and all(state[k]==0 for k in ['m_SpeedParamID','m_MirrorParamID','m_CycleOffsetParamID','m_TimeParamID']),'state_timing')
  refs=o.read().m_AnimationClips;R(len(refs)==1,'clip_count');clip=export_render.key(refs[0].deref());R(clip in clips and state['m_Loop']==clips[clip]['loop'],'clip_loop')
  animations[key]=dict(copy.deepcopy(clips[clip]),controller=key,speed=state['m_Speed']);evidence[key]=dict(rawSha256=hashlib.sha256(o.get_raw_data()).hexdigest(),controller=t)
 bygo={r['gameObject']:r for r in source['renderers']};drawbyid={d['id']:d for d in render['draws']};bindings=[]
 for a in source['animators']:
  if not(a['enabled'] and a['activeInHierarchy']):continue
  o=objects[a['id']];t=o.read_typetree();R(t['m_UpdateMode']==0 and t['m_CullingMode']==0 and not t['m_ApplyRootMotion'] and not t['m_Avatar']['m_PathID'],'animator_mode')
  r=bygo[a['gameObject']];d=drawbyid[int(r['id'].rsplit(':',1)[1])];R(a['controller'] in animations,'controller_binding');d['animation']=a['controller'];bindings.append(dict(animator=a['id'],renderer=r['id'],controller=a['controller'],rawSha256=hashlib.sha256(o.get_raw_data()).hexdigest()))
 R(len(bindings)==55 and len(clips)==5 and len(animations)==5,'expected_inventory')
 render['animations']=animations;render['omittedActiveAnimators']=0;render['status']='SOURCE_ROOT_SPRITE_ANIMATIONS_NOT_INSTALLED_NOT_OPEN'
 out=HERE/'resources';out.mkdir(exist_ok=True);raw=(json.dumps(render,sort_keys=True,separators=(',',':'),ensure_ascii=False,allow_nan=False)+'\n').encode();(out/'rendering.json.gz').write_bytes(gzip.compress(raw,mtime=0))
 report=dict(status=render['status'],controllers=5,clips=5,animatedInstances=55,totalFrames=sum(len(c['frames']) for c in clips.values()),sourceCommit=recover.REVISION,evidence=evidence,bindings=bindings,decodedSha256=hashlib.sha256(raw).hexdigest(),compressedSha256=hashlib.sha256((out/'rendering.json.gz').read_bytes()).hexdigest(),mapOpened=False)
 (out/'animation-source.json').write_text(json.dumps(report,ensure_ascii=False,indent=2)+'\n');print(json.dumps({k:v for k,v in report.items() if k not in ['evidence','bindings']}))
 return report
if __name__=='__main__':convert()
