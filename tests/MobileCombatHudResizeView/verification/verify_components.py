"""Raw new probe/bootstrap metadata. Never loads a managed assembly."""
import hashlib,json,runpy,struct,uuid,zlib
from types import SimpleNamespace
from pathlib import Path
def h(b):return hashlib.sha256(b).hexdigest()
def pin(q):return dict(path=str(q),bytes=q.stat().st_size,sha256=h(q.read_bytes()))
def verify_compile_inputs(plan):
    return runpy.run_path(str(Path(plan['guard_root'])/'compile_input_semantics.py'))['verify'](plan)

def component(plan,role):
    if role=='probe':verify_compile_inputs(plan)
    g=Path(plan['guard_root']);s=plan['components'][role];o=Path(s['output']);parser=runpy.run_path(str(g/'artifact_parser.py'))
    dll=o/'bin'/(s['name']+'.dll');pdb=dll.with_suffix('.pdb');captured=[];pe=parser['parse_pe'](dll.read_bytes(),metadata_callback=captured.append);md=parser['Metadata'](pdb.read_bytes(),portable=True);info=md.streams['#Pdb'];cv=pe['codeview']
    assert pe['assembly_name']==s['name'] and pe['dll_characteristic'] and pe['entry_point_token_or_rva']==0
    assert len(cv)==1 and cv[0]['guid']==str(uuid.UUID(bytes_le=info[:16])) and cv[0]['stamp']==int.from_bytes(info[16:20],'little') and cv[0]['age']==1 and cv[0]['pdb_path']==str(pdb)
    assert {str(k):v for k,v in md.external_counts.items()}==pe['metadata_table_rows']
    assert len(captured)==1
    script_paths=verify_script_attributes(captured[0],SimpleNamespace(**parser),{s['script_type']:s['script_path']})
    refs={r['name'] for r in pe['assembly_references']};assert {'GodotSharp','Jianxia2.Client'}<=refs
    if role=='bootstrap':assert 'MobileCombatHudProbeFixture' in refs
    source={x['path']:x for x in s['sources']};genroot=o/'generated'/role;generated={str(p):p for p in genroot.rglob('*.cs')};assert 1<=len(generated)<=32
    if role=='probe':assert {str(q.relative_to(genroot)) for q in generated.values()}==set(s['expected_generated_relative_paths']), 'exact official generator output role closure'
    expected=set(source)|set(generated);seen=set();documents=[];byrid={};algorithms={}
    for rid,row in md.rows(48):
        b=md.blob(row[0]);assert b and b[0]<128;offset=1;parts=[]
        while offset<len(b):index,offset=parser['compressed'](b,offset);parts.append(md.blob(index).decode('utf-8'))
        name=chr(b[0]).join(parts);assert name in expected and name not in seen;seen.add(name);q=Path(name);assert q.resolve()==q and not q.is_symlink();data=q.read_bytes();algo=md.guid(row[1]);checksum=md.blob(row[2])
        if name in source:assert algo=='8829d00f-11b8-4213-878b-770e8597ac16' and pin(q)==source[name]
        else:assert q.is_relative_to(genroot) and algo in ('8829d00f-11b8-4213-878b-770e8597ac16','ff1816ec-aa5e-4d10-87f7-6f4963833460')
        algorithm='SHA256' if algo=='8829d00f-11b8-4213-878b-770e8597ac16' else 'SHA1';assert hashlib.new(algorithm.lower(),data).digest()==checksum;algorithms[algorithm]=algorithms.get(algorithm,0)+1
        documents.append(dict(path=name,bytes=len(data),sha256=h(data),recorded_algorithm=algorithm,recorded_checksum=checksum.hex(),generated=name in generated));byrid[rid]=(name,data)
    assert seen==expected
    scriptroot=genroot/'Godot.SourceGenerators'/'Godot.SourceGenerators.ScriptPathAttributeGenerator'
    scriptdoc=scriptroot/(s['script_type']+'_ScriptPath.generated.cs');assemblydoc=scriptroot/'AssemblyScriptTypes.generated.cs'
    scriptdocs={q for q in generated.values() if q.parent==scriptroot}
    assert scriptdocs=={scriptdoc,assemblydoc}, 'exact two generated script registration documents'
    assert ('[ScriptPathAttribute("'+s['script_path']+'")]') in scriptdoc.read_text(encoding='utf-8-sig'), 'exact generated future deployment script role'
    assert ('typeof(global::'+s['script_type']+')') in assemblydoc.read_text(encoding='utf-8-sig'), 'exact generated assembly script type'
    embedded=set()
    for _,row in md.rows(55):
        parent,kind,value=row
        if md.guid(kind)!='0e8a571b-6926-466e-b4ad-8ab04611f5fe':continue
        rid=parent>>5;assert parent&31==22 and rid in byrid;name,expecteddata=byrid[rid];assert name in generated and name not in embedded;data=md.blob(value);length=struct.unpack('<i',data[:4])[0];assert 0<=length<=1048576
        if length:
            d=zlib.decompressobj(-15);actual=d.decompress(data[4:],length+1);assert d.eof and not d.unused_data and not d.unconsumed_tail and len(actual)==length
        else:actual=data[4:]
        assert actual==expecteddata;embedded.add(name)
    assert embedded==set(generated)
    ref=o/'ref'/(s['name']+'.dll');refpe=parser['parse_pe'](ref.read_bytes());assert refpe['assembly_name']==s['name'] and refpe['entry_point_token_or_rva']==0
    key=bytes.fromhex(pe['assembly_public_key']);assert bool(key)==bool(pe['assembly_flags']&1), 'raw public key flag consistency'
    token=hashlib.sha1(key).digest()[-8:][::-1].hex() if key else 'null'
    assembly_identity=dict(name=pe['assembly_name'],version=pe['assembly_version'],culture=pe['assembly_culture'],flags=pe['assembly_flags'],public_key_hex=pe['assembly_public_key'],public_key_token=token)
    full_name=pe['assembly_name']+', Version='+pe['assembly_version']+', Culture='+(pe['assembly_culture'] or 'neutral')+', PublicKeyToken='+token
    return dict(role=role,name=s['name'],mvid=pe['mvid'],full_name=full_name,assembly_identity=assembly_identity,dll=pin(dll),pdb=pin(pdb),reference_dll=pin(ref),codeview=cv,pdb_id=info[:20].hex(),assembly_references=pe['assembly_references'],documents=documents,original_sources=len(source),generated_sources=len(generated),algorithms=algorithms,script_paths=script_paths,script_registration_source='PE CustomAttribute ScriptPath + AssemblyHasScripts',loaded=False)
def accept(plan,proofs):
    o=Path(plan['output']);assert set(proofs)=={'probe','bootstrap'}
    for role in proofs:
        assert proofs[role]==component(plan,role)
        assert (Path(plan['components'][role]['output'])/(role+'-csc.log')).read_bytes()==b'', 'nologo/warnaserror successful compile log is empty'
    compatibility=bootstrap_compatibility(plan)
    return dict(status='NEW_RESIZE_PROBE_PLUS_FIXED_BOOTSTRAP_COMPILE_METADATA_ONLY',components=proofs,bootstrap_compatibility=compatibility,GameUi_executed=False,Main_executed=False,native_executed=False)

def bootstrap_compatibility(plan):
    """Raw binding gate. Does not load assemblies or imply new Probe execution."""
    parser=runpy.run_path(str(Path(plan['guard_root'])/'artifact_parser.py'))
    def read(role):
        s=plan['components'][role];q=Path(s['output'])/'bin'/(s['name']+'.dll');captured=[]
        pe=parser['parse_pe'](q.read_bytes(),metadata_callback=captured.append);assert len(captured)==1
        return pe,captured[0]
    probe,pm=read('probe');bootstrap,bm=read('bootstrap')
    def identity(pe):
        key=bytes.fromhex(pe['assembly_public_key']);assert bool(key)==bool(pe['assembly_flags']&1)
        return dict(name=pe['assembly_name'],version=pe['assembly_version'],culture=pe['assembly_culture'],public_key_token=hashlib.sha1(key).digest()[-8:][::-1].hex() if key else '')
    def reference(r):
        key=bytes.fromhex(r['public_key_or_token'])
        token=hashlib.sha1(key).digest()[-8:][::-1].hex() if r['flags']&1 else key.hex()
        return dict(name=r['name'],version=r['version'],culture=r['culture'],public_key_token=token)
    def one(xs,message):
        xs=list(xs);assert len(xs)==1,message;return xs[0]
    target=identity(probe)
    rid,r=one(((i,r) for i,r in enumerate(bootstrap['assembly_references'],1) if r['name']==target['name']), 'one exact Probe assembly reference')
    assert reference(r)==target,'Bootstrap Probe name/version/culture/token mismatch'
    expected=plan['components']['probe']['script_type']
    def fullname(md,row):return (md.string(row[2])+'.' if md.string(row[2]) else '')+md.string(row[1])
    tr,ty=one(((i,r) for i,r in bm.rows(1) if fullname(bm,r)==expected),'one Bootstrap exact Probe TypeRef')
    assert ty[0]&3==2 and ty[0]>>2==rid,'Probe TypeRef resolves to exact AssemblyRef'
    members=[(i,r) for i,r in bm.rows(10) if r[0]&7==1 and r[0]>>3==tr]
    mr,member=one(members,'Bootstrap references only one exact Probe member')
    signature=bm.blob(member[2]);assert bm.string(member[1])=='.ctor' and signature==bytes.fromhex('200001'),'exact instance void parameterless constructor reference'
    types=dict(pm.rows(2));td,definition=one(((i,r) for i,r in types.items() if fullname(pm,r)==expected),'one exact Probe TypeDef')
    assert definition[0]&7==1 and not definition[0]&(0x20|0x80),'public concrete class'
    extends=definition[3];assert extends&3==1
    node=dict(pm.rows(1))[extends>>2];assert fullname(pm,node)=='Godot.Node','Probe exact Node base'
    node_ref=probe['assembly_references'][(node[0]>>2)-1];assert node[0]&3==2 and node_ref['name']=='GodotSharp','Node exact assembly reference'
    end=types[td+1][5] if td+1 in types else len(list(pm.rows(6)))+1
    constructors=[(i,r) for i,r in pm.rows(6) if definition[5]<=i<end and pm.string(r[3])=='.ctor' and pm.blob(r[4])==signature]
    method,ctor=one(constructors,'one matching Probe constructor definition')
    assert ctor[0]>0 and ctor[2]&7==6 and not ctor[2]&0x10 and ctor[2]&0x1800==0x1800,'public instance specialname rtspecialname implemented constructor'
    dependencies=[]
    for p in plan['compatibility_dependencies']:
        q=Path(p['path']);assert pin(q)==p
        pe=parser['parse_pe'](q.read_bytes());actual=identity(pe);used=[]
        for role,component_pe in [('probe',probe),('bootstrap',bootstrap)]:
            refs=[r for r in component_pe['assembly_references'] if r['name']==actual['name']]
            assert len(refs)<=1
            if refs:assert reference(refs[0])==actual,'fixed dependency identity mismatch';used.append(role)
        assert used,'unused fixed dependency'
        dependencies.append(dict(file=p,identity=actual,used_by=used))
    return dict(status='RAW_FIXED_BOOTSTRAP_CONSTRUCTOR_AND_VERSION_MATCH',probe_identity=target,bootstrap_identity=identity(bootstrap),probe_type=expected,bootstrap_assemblyref_rid=rid,bootstrap_typeref_rid=tr,bootstrap_memberref_rid=mr,constructor_signature=signature.hex(),probe_typedef_rid=td,probe_methoddef_rid=method,fixed_dependencies=dependencies,loaded=False)

def verify_script_attributes(md,p,expected):
 refs=dict(md.rows(1));members=dict(md.rows(10));types=dict(md.rows(2));paths={};assembly=None
 def fullname(row):return (md.string(row[2])+'.' if md.string(row[2]) else '')+md.string(row[1])
 def ser(b,off):
  assert off<len(b) and b[off]!=255
  n,off=p.compressed(b,off);assert n<4096;return p.take(b,off,n).decode('utf-8'),off+n
 for _,row in md.rows(12):
  parent,constructor,value=row
  if constructor&7!=3:continue
  member=members[constructor>>3]
  if member[0]&7!=1:continue
  typename=fullname(refs[member[0]>>3])
  if typename not in ('Godot.ScriptPathAttribute','Godot.AssemblyHasScriptsAttribute'):continue
  assert md.string(member[1])=='.ctor';b=md.blob(value);assert b[:2]==b'\x01\x00'
  if typename=='Godot.ScriptPathAttribute':
   assert parent&31==3;name=fullname(types[parent>>5]);value,end=ser(b,2);assert name not in paths and b[end:]==b'\0\0';paths[name]=value
  else:
   assert parent&31==14 and parent>>5==1 and assembly is None
   count=struct.unpack('<I',p.take(b,2,4))[0];assert count==len(expected);off=6;assembly=[]
   for _ in range(count):value,off=ser(b,off);assembly.append(value.split(',')[0].strip())
   assert b[off:]==b'\0\0' and len(set(assembly))==len(assembly)
 assert paths==expected and set(assembly or [])==set(expected),'raw script attribute registration mismatch'
 return paths
