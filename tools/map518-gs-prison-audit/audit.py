"""Read-only source claims. Does not execute Lua, grant travel, or equate protocol namespaces."""
from pathlib import Path
import base64,hashlib,json,re,argparse,copy
HERE=Path(__file__).resolve().parent

def verify(row):
 data=base64.b64decode(row['base64'],validate=True)
 if len(data)!=row['bytes'] or hashlib.sha256(data).hexdigest()!=row['sha256'] or hashlib.sha1(b'blob '+str(len(data)).encode()+b'\0'+data).hexdigest()!=row['gitBlob']:raise ValueError('source_pin')
 return data

def numbers(text,name):
 matches=re.findall(r'(?m)^'+re.escape(name)+r'\s*=\s*\{([^}]+)\}',text)
 if len(matches)!=1:raise ValueError('array_identity')
 values=matches[0].split(',')
 if any(not re.fullmatch(r'\s*\d+\s*',n) for n in values):raise ValueError('array_shape')
 return list(map(int,values))

def validate_mapping(mapping):
 if mapping['mobileMapId']!=518 or mapping['mobileTeleportId']!=759 or mapping['gsOrdinaryMap']!=701 or mapping['gsNamedTianlaoMap']!=702 or mapping['cityWarMaps']!=list(range(730,735)):raise ValueError('namespace_mismatch')
 if mapping['equivalentToMobile518'] or mapping['serverDispatch241240Recovered'] or mapping['travelGranted']:raise ValueError('unsupported_authority')

def audit(witness):
 files={r['path']:verify(r) for r in witness['files']}
 if len(files)!=13:raise ValueError('source_file_set')
 # Only decode ASCII code tokens; localized strings are not used as executable semantics.
 text={p:b.decode('ascii',errors='backslashreplace') for p,b in files.items()}
 head=text['script/task/prison/jail_head.lua'];ordinary=text['script/task/prison/gaoler_npc.lua'];jailer=text['script/task/prison/jailer_npc.lua'];city=text['script/gongcheng/prison/jailer_npc.lua'];cityhead=text['script/gongcheng/prison/prison_head.lua'];trigger=text['script/gongcheng/prison/trigger.lua'];penalty=text['script/task/prison/牢头.lua']
 entry=numbers(head,'tJailEnterPoint');exit=numbers(head,'tJailOutPoint');citymaps=numbers(text['script/gongcheng/prison/gaoler_npc.lua'],'tCityWarPrison');citypos=numbers(cityhead,'tCityWarPrisonPos')
 if entry!=[701,1381,3137] or exit!=[200,1397,2658] or citypos!=[1381,3137]:raise ValueError('gs_coordinates')
 required={
 'ordinary':(ordinary,['floor(nLevel^3*nPKValue/6)','if nPKValue > 0 then','if GetPKValue() > 0 then','Pay(nCash)','Pay(10000)','Earn(nCash)','Earn(10000)','SetCanRestorePK(1)']),
 'jailer':(jailer,['if GetPKValue() > 0 then','Pay(100000)','Earn(100000)','SetZoomPKValue(nPKValue*36000)','SetCanRestorePK(0)','tJailOutPoint[3],100']),
 'city':(city,['[730] = 1801','[734] = 1805','nStep > CITYWAR_MAX_STEP','Pay(nPay * 10000)','tCityWarOutPos[index][3], 100']),
 'timer':(trigger,['SetTriggerParam(nTrigger, 2, nStep + 1)','nStep + 1 < CITYWAR_MAX_STEP','UseScrollEnable(0)','UseScrollEnable(1)']),
 'penalty':(penalty,['GetPrisonLeftTime()','1440*2*GetBePrisonedNum()','nNeedPrisonTime * 5 *10000 / 60','NewWorld(200, 1373, 2700, 1)','SetPrisonLeftTime(0)'])}
 for label,(source,tokens) in required.items():
  if any(t not in source for t in tokens):raise ValueError('source_anchor_'+label)
 def constant(name):
  v=re.findall(r'(?m)^'+name+r'\s*=\s*(\d+)\s*$',cityhead)
  if len(v)!=1:raise ValueError('constant')
  return int(v[0])
 constants={n:constant(n) for n in ['CITYWAR_MAX_STEP','CITYWAR_STEP_TRIGGER','CITYWAR_ENTER_PRISON','CITYWAR_LEAVE_PRISON']}
 if constants!={'CITYWAR_MAX_STEP':120,'CITYWAR_STEP_TRIGGER':261,'CITYWAR_ENTER_PRISON':263,'CITYWAR_LEAVE_PRISON':264}:raise ValueError('city_constants')
 names={}
 for id in [701,702,*citymaps]:
  matches=re.findall(rb'(?m)^'+str(id).encode()+rb'_name=([^\r\n]+)',files['maps/map_list.ini'])
  if len(matches)!=1:raise ValueError('map_list_identity')
  names[str(id)]=matches[0].decode('gb18030')
  if not re.search(rb'(?m)^World_'+str(id).encode()+rb'=1\r?$',files['maps/worldset_1.ini']):raise ValueError('worldset_assignment')
 if names['701']!='大牢' or names['702']!='天牢':raise ValueError('map_names')
 rect=[]
 for raw in files['settings/trigger/rect.txt'].splitlines():
  cells=raw.split(b'\t')
  if cells[0].isdigit() and 1801<=int(cells[0])<=1810:
   if len(cells)!=9 or cells[7]!=b'\\script\\gongcheng\\prison\\trigger.lua':raise ValueError('rect_binding')
   rect.append({'id':int(cells[0]),'kind':int(cells[1]),'map':int(cells[2]),'callback':cells[8].decode('ascii')})
 if len(rect)!=10 or [r['map'] for r in rect]!=citymaps*2:raise ValueError('rect_scope')
 timer=[l.decode('ascii') for l in files['settings/trigger/time.txt'].splitlines() if b'\\script\\gongcheng\\prison\\trigger.lua' in l]
 if timer!=['1109\t0\t14\t\\script\\gongcheng\\prison\\trigger.lua\tOnTimer']:raise ValueError('timer_binding')
 enum=files['GAME_OPCODE.cs'].decode('ascii');body=enum[enum.index('{')+1:enum.rindex('}')];tokens=body.split(',');opcodes={}
 for index,token in enumerate(tokens):
  name=token.strip()
  if not name:continue
  if not re.fullmatch('[A-Za-z_][A-Za-z0-9_]*',name):raise ValueError('unsupported_opcode_expression')
  opcodes[name]=index
 selected={n:opcodes[n] for n in ['CMSG_SIMULATE_REPLY','CMSG_PANEL_PREPARE','SMSG_ADD_BUTTON','SMSG_ADD_BUTTON_EX','SMSG_PANEL_CLEAR']}
 if selected!={'CMSG_SIMULATE_REPLY':240,'CMSG_PANEL_PREPARE':241,'SMSG_ADD_BUTTON':228,'SMSG_ADD_BUTTON_EX':237,'SMSG_PANEL_CLEAR':242}:raise ValueError('mobile_opcode_identity')
 mapping={'mobileMapId':518,'mobileTeleportId':759,'gsOrdinaryMap':701,'gsNamedTianlaoMap':702,'cityWarMaps':citymaps,'equivalentToMobile518':False,'serverDispatch241240Recovered':False,'travelGranted':False};validate_mapping(mapping)
 return {'status':'VERIFIED_SEPARATE_GS_PRISON_RULE_CANDIDATES_NOT_MOBILE_AUTHORITY','mapping':mapping,'ordinary':{'entry':entry,'exit':exit,'surrenderMenuFormula':'floor(level^3*PK/6)','surrenderEntryPayment':'Pay(current cash), refund if NewWorld fails','visitPayment':10000,'bailPayment':100000,'callbacksMustNotBeAssumedToRevalidateMenuPredicates':True},'cityWar':{'entry':citypos,'constants':constants,'rectBindings':rect,'timerRawRow':timer[0],'timerUnitsRecovered':False,'exitCheck':'step > 120, not >= 120'},'penaltyHead':{'exit':[200,1373,2700],'authorityParameter':1,'entryMapBindingRecovered':False},'gsMapNames':names,'mobileOpcodes':selected,'matchingGsOpcodeDispatchRecovered':False,'prison702NpcBindingRecovered':False,'godPowerPermissionImplementationRecovered':False,'mapOpened':False}

def tests(witness,result):
 checks=1
 def reject(fn):
  nonlocal checks
  try:fn()
  except ValueError:checks+=1;return
  raise AssertionError('must reject')
 bad=copy.deepcopy(witness);bad['files'][0]['sha256']='0'*64;reject(lambda:audit(bad))
 for k,v in [('gsOrdinaryMap',518),('gsNamedTianlaoMap',518),('mobileTeleportId',518),('equivalentToMobile518',True),('serverDispatch241240Recovered',True),('travelGranted',True)]:
  m=copy.deepcopy(result['mapping']);m[k]=v;reject(lambda:validate_mapping(m))
 reject(lambda:numbers('t={701,foo,1}','t'));reject(lambda:numbers('t={701,1,1}\nt={702,1,1}','t'))
 return checks
if __name__=='__main__':
 p=argparse.ArgumentParser();p.add_argument('--output',type=Path,required=True);a=p.parse_args();w=json.loads((HERE/'source-witness.json').read_text());result=audit(w);checks=tests(w,result);a.output.parent.mkdir(parents=True,exist_ok=True);a.output.write_text(json.dumps(result,ensure_ascii=False,indent=2)+'\n');print(json.dumps({'status':result['status'],'checks':checks,'sourceFiles':len(w['files']),'mobileServerDispatchRecovered':False,'mapOpened':False}))
