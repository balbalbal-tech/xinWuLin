import pathlib,json
P=pathlib.Path(__file__).parent
C=json.loads((P/'source-contract/mobile-world-contract.json').read_text());T=C['types']
O=P.parents[1]/'shared/MobileWorldProtocol'
scalars={'u8':('byte','U8',1),'i8':('sbyte','I8',1),'bool8':('bool','Bool',1),'u16':('ushort','U16',2),'i16':('short','I16',2),'u32':('uint','U32',4),'i32':('int','I32',4),'u64':('ulong','U64',8),'i64':('long','I64',8),'f32':('float','F32',4),'f64':('double','F64',8),'vec3':('Vector3f','Vec3',12),'vec4':('Vector4f','Vec4',16),'string16':('string?','String16',2),'bytes16':('byte[]?','Bytes16',2),'string7':('string?','String7',1),'varu32_7bit':('uint','VarU32',1),'ObjGUID':('ObjGuid','Guid',8),'InstGUID':('InstGuid','Instance',8)}
primitive=set(scalars)
def pas(s):return s[0].upper()+s[1:]
def cstype(s):return scalars[s][0] if s in primitive else s
def allfields(st):return st['fields']+[f for b in st.get('ordered_conditional_blocks',[]) for f in b['fields']]
def minimum_type(t):
 if t in primitive:return scalars[t][2]
 return minimum_fields(T[t]['fields'])
def minimum_fields(fs):
 total=0
 for f in fs:
  if 'when' in f:continue
  t=f['type']
  if t.endswith('[]'):total+=(minimum_type(f['count_prefix']) if f.get('count_prefix') else 0)+f.get('fixed_count',0)*minimum_type(t[:-2])
  else:total+=minimum_type(t)
 return total
models=['// Source-derived fields: jian2Code@'+C['ref']+'. See MOBILE_WORLD_CONTRACT.md.','namespace Jianxia2.MobileWorldProtocol;','']
for name,st in T.items():
 if name in primitive:continue
 models+=['public sealed class '+name,'{']
 for f in allfields(st):
  t=f['type'];n=pas(f['name'])
  if t.endswith('[]'):
   el=cstype(t[:-2]);fixed=f.get('fixed_count')
   if fixed is not None:
    typ=el+'[]'; init='['+', '.join('new()' for i in range(fixed))+']' if t[:-2] not in primitive else f'new {el}[{fixed}]'
   else:typ=f'List<{el}>';init='[]'
  else:
   typ=cstype(t);init='new()' if t not in primitive else None
  models.append(f'    public {typ} {n} {{ get; set; }}'+(f' = {init};' if init else ''))
 models+=['}','']
models+=['public abstract class ObjectCreateBody','{','    public abstract int PropertyCount32 { get; }','    public abstract int PropertyCount64 { get; }','    public int[] Values32 { get; set; } = [];','    public long[] Values64 { get; set; } = [];','    public LocatableTail Locatable { get; set; } = new();','    public UnitTail Unit { get; set; } = new();','}',
'public sealed class CreatureCreateBody : ObjectCreateBody','{','    public override int PropertyCount32 => 25;','    public override int PropertyCount64 => 24;','    public CreatureTail Creature { get; set; } = new();','    public CreatureCreateBody() { Values32 = new int[25]; Values64 = new long[24]; }','}',
'public class PlayerCreateBody : ObjectCreateBody','{','    public override int PropertyCount32 => 38;','    public override int PropertyCount64 => 80;','    public PlayerTail Player { get; set; } = new();','    public PlayerCreateBody() { Values32 = new int[38]; Values64 = new long[80]; }','}',
'public sealed class HeroCreateBody : PlayerCreateBody','{','    public HeroTail Hero { get; set; } = new();','}',
'public sealed record CreateObjectMessage(ObjGuid Guid, ObjectCreateBody Body);','public sealed record PlayerEnterMap(ObjGuid HeroGuid, InstGuid InstanceGuid, Vector3f Position, Vector3f Direction);','public sealed record PlayerLeaveMap(ObjGuid HeroGuid, InstGuid InstanceGuid);','public sealed record PlayerLoadMap(ObjGuid HeroGuid, InstGuid InstanceGuid, Vector4f LoadPosition);',
'public sealed record MmorpgLogin(string? DeviceModel, string? OperatingSystem, string? GraphicsDeviceName, string? GraphicsDeviceVersion, string? Platform, uint ChannelType, int LanguageType, uint GsId, uint AccountId, byte[]? Token, string? AccountSession, bool IsReconnect);','public sealed record MmorpgLoginResponse(uint DiscardedAccountField, int Error, string? ErrorText, byte[]? ReconnectToken);','public sealed record CharacterCreate(string? Name, uint CreateConfigId);','public sealed record CharacterCreateSuccess(uint PlayerId, uint? AreaId);']
(O/'WorldModels.cs').write_text('\n'.join(models)+'\n')

def condition(s,scope='v'):
 if s.startswith('status bit'):return f'({scope}.Status & (1u << {s.split()[2]})) != 0'
 if s.startswith('questProp.status'):return s.replace('questProp.status',scope+'.QuestProp.Status').replace(' & ',' & ').replace(' != 0',') != 0').replace(scope+'.QuestProp.Status','('+scope+'.QuestProp.Status')
 return {'masterGuid.raw != 0':scope+'.MasterGuid.Raw != 0','attachGuid.raw != 0':scope+'.AttachGuid.Raw != 0'}.get(s,scope+'.'+pas(s))
code=['// Explicit sequential readers/writers generated from the accepted pinned-source contract.','namespace Jianxia2.MobileWorldProtocol;','','public static partial class MobileWorldCodec','{']
for name,st in T.items():
 if name in primitive:continue
 for read in [True,False]:
  param='PacketReader r' if read else 'PacketWriter w, '+name+' v'
  if name=='QuestPrivateTail':param+=', uint status'
  code.append(f'    private static {name if read else "void"} {"Read" if read else "Write"}{name}({param})')
  code.append('    {')
  if read:code.append(f'        var v = new {name}();')
  else:code.append(f'        if (v is null) throw new ProtocolException("Missing {name}.");')
  ident=[0]
  def emitfield(f,indent='        '):
   t=f['type'];prop='v.'+pas(f['name']);when=f.get('when')
   if when:code.append(indent+'if ('+condition(when)+')');code.append(indent+'{');indent+='    '
   def expr(t):return 'r.'+scalars[t][1]+'()' if t in primitive else 'Read'+t+'(r'+(', v.QuestProp.Status' if t=='QuestPrivateTail' else '')+')'
   def write(t,src):return 'w.'+scalars[t][1]+'('+src+');' if t in primitive else 'Write'+t+'(w, '+src+(', v.QuestProp.Status' if t=='QuestPrivateTail' else '')+');'
   if t.endswith('[]'):
    el=t[:-2];n=f.get('fixed_count');pre=f.get('count_prefix');ident[0]+=1;j=ident[0];count=f'count{j}'
    if read:
     if n is None:
      code.append(indent+f'int {count} = r.Count(r.{scalars[pre][1]}(), {minimum_type(el)});')
      code.append(indent+prop+f' = new List<{cstype(el)}>({count});')
      code.append(indent+f'for (int i = 0; i < {count}; i++) {prop}.Add({expr(el)});')
     else:code.append(indent+f'for (int i = 0; i < {n}; i++) {prop}[i] = {expr(el)};')
    else:
     code.append(indent+f'if ({prop} is null) throw new ProtocolException("Missing {name}.{pas(f["name"])}.");')
     if n is None:
      maxval={'u8':255,'u16':65535,'u32':4294967295,'varu32_7bit':4294967295}[pre]
      code.append(indent+f'w.CheckCount({prop}.Count, {maxval}u);')
      code.append(indent+f'w.{scalars[pre][1]}(({scalars[pre][0]}){prop}.Count);')
      code.append(indent+f'foreach (var item in {prop}) '+write(el,'item'))
     else:
      code.append(indent+f'if ({prop}.Length != {n}) throw new ProtocolException("{name}.{pas(f["name"])} must contain {n} elements.");')
      code.append(indent+f'foreach (var item in {prop}) '+write(el,'item'))
   elif read:code.append(indent+prop+' = '+expr(t)+';')
   else:code.append(indent+write(t,prop))
   if when:code.append(indent[:-4]+'}')
  for f in st['fields']:emitfield(f)
  for block in st.get('ordered_conditional_blocks',[]):
   s=block['when']; cond=condition(s) if ' bit ' in s else '('+s.replace('questProp.status','status').replace(' != 0','')+') != 0'
   code.append('        if ('+cond+')');code.append('        {')
   for f in block['fields']:emitfield(f,'            ')
   code.append('        }')
  if read:code.append('        return v;')
  code+=['    }','']
code.append('}')
(O/'NestedWorldCodec.cs').write_text('\n'.join(code)+'\n')
print('Generated models and nested codec; byte grammar order taken from accepted contract.')
