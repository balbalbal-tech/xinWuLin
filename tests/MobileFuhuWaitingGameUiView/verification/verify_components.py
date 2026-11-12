"""Raw new Probe and immutable reused Bootstrap metadata. Never loads a managed assembly."""
import hashlib,json,runpy,struct,uuid,zlib
from types import SimpleNamespace
from pathlib import Path
def h(b):return hashlib.sha256(b).hexdigest()
def pin(q):return dict(path=str(q),bytes=q.stat().st_size,sha256=h(q.read_bytes()))
def component(plan,role):
    g=Path(plan['guard_root']);s=plan['components'][role];o=Path(s['output']);parser=runpy.run_path(str(g/'artifact_parser.py'))
    dll=o/'bin'/(s['name']+'.dll');pdb=dll.with_suffix('.pdb');captured=[];pe=parser['parse_pe'](dll.read_bytes(),metadata_callback=captured.append);md=parser['Metadata'](pdb.read_bytes(),portable=True);info=md.streams['#Pdb'];cv=pe['codeview']
    assert pe['assembly_name']==s['name'] and pe['dll_characteristic'] and pe['entry_point_token_or_rva']==0
    assert len(cv)==1 and cv[0]['guid']==str(uuid.UUID(bytes_le=info[:16])) and cv[0]['stamp']==int.from_bytes(info[16:20],'little') and cv[0]['age']==1 and cv[0]['pdb_path']==str(pdb)
    assert {str(k):v for k,v in md.external_counts.items()}==pe['metadata_table_rows']
    assert len(captured)==1
    script_paths=verify_script_attributes(captured[0],SimpleNamespace(**parser),{s['script_type']:s['script_path']})
    refs={r['name'] for r in pe['assembly_references']};assert {'GodotSharp','Jianxia2.Client'}<=refs
    assert set(plan['required_dependencies'][role])<=refs
    if role=='bootstrap':assert plan['components']['probe']['name'] in refs
    source={x['path']:x for x in s['sources']};genroot=o/'generated';generated={str(p):p for p in genroot.rglob('*.cs')};assert 1<=len(generated)<=32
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
def reused_bootstrap(plan):
    row=plan['reused_bootstrap_identity'];q=Path(row['path']);assert pin(q)==row
    previous=json.loads(q.read_text());actual=component(plan,'bootstrap');assert actual==previous
    source=plan['reused_bootstrap_source'];assert pin(Path(source['path']))==source
    assert len(plan['components']['bootstrap']['sources'])==1
    oldsource=plan['components']['bootstrap']['sources'][0];assert pin(Path(oldsource['path']))==oldsource
    assert Path(source['path']).read_bytes()==Path(oldsource['path']).read_bytes(),'reused Bootstrap source changed'
    cp=plan['previous_compile_plan'];assert pin(Path(cp['path']))==cp
    original=json.loads(Path(cp['path']).read_text());assert original['components']['bootstrap']==plan['components']['bootstrap']
    outer=plan['previous_compile_outer'];assert pin(Path(outer['path']))==outer
    proof=json.loads(Path(outer['path']).read_text());assert proof['commands_exit']==[0,0] and proof['new_components']['bootstrap']==actual
    assert actual['mvid']=='f472f79d-1361-45cf-8a96-341ff60a1b64' and actual['dll']['sha256']=='3ac9ded8e9a0b483b61719260e61cd85e1a1ac7d7eb17233eed342232aef0045'
    return dict(scope='IMMUTABLE_PREVIOUSLY_COMPILED_BOOTSTRAP_RAW_METADATA_NOT_REBUILT_OR_EXECUTED',component=actual,matching_current_source=source,original_compile_outer=outer,loaded=False)

def accept(plan,proofs):
    o=Path(plan['output']);assert set(proofs)=={'probe'}
    assert proofs['probe']==component(plan,'probe')
    assert (o/'probe-csc.log').read_bytes()==b'', 'nologo/warnaserror successful compile log is empty'
    assert proofs['probe']['original_sources']==2 and proofs['probe']['generated_sources']==8
    assert proofs['probe']['mvid']!='8394614b-30dd-4a23-9674-5ab33e3f0c22','new a3 Probe must not reuse old a2 output'
    reused=reused_bootstrap(plan);compatibility=bootstrap_compatibility(plan)
    return dict(status='NEW_A3_PROBE_AND_REUSED_BOOTSTRAP_RAW_COMPATIBILITY_ONLY',compiled_components=proofs,reused_bootstrap=reused,bootstrap_compatibility=compatibility,GameUi_executed=False,Main_executed=False,native_executed=False)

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
    return dict(status='RAW_REUSED_BOOTSTRAP_NEW_PROBE_CONSTRUCTOR_AND_VERSION_MATCH',probe_identity=target,bootstrap_identity=identity(bootstrap),probe_type=expected,bootstrap_assemblyref_rid=rid,bootstrap_typeref_rid=tr,bootstrap_memberref_rid=mr,constructor_signature=signature.hex(),probe_typedef_rid=td,probe_methoddef_rid=method,fixed_dependencies=dependencies,loaded=False)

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


def production_inputs(plan):
    """Raw existing production PE/PDB and relevant source checks. No CLR load."""
    parser=runpy.run_path(str(Path(plan['guard_root'])/'artifact_parser.py'))
    donors=json.loads(Path(plan['donor_identity']['path']).read_text())['donors']
    audit=json.loads(Path(plan['cctor_audit']['path']).read_text())
    sources=json.loads(Path(plan['source_pins']['path']).read_text())+audit['source_inputs']
    verified=[];source_matches={}
    for d in donors:
        dll=Path(d['dll']['path']);pdb=Path(d['pdb']['path']);assert pin(dll)==d['dll'] and pin(pdb)==d['pdb']
        pe=parser['parse_pe'](dll.read_bytes());assert pe['assembly_name']==d['name'] and pe['mvid']==d['mvid']
        md=parser['Metadata'](pdb.read_bytes(),portable=True);info=md.streams['#Pdb'];cv=pe['codeview']
        assert len(cv)==1 and cv[0]['guid']==str(uuid.UUID(bytes_le=info[:16])) and cv[0]['stamp']==int.from_bytes(info[16:20],'little') and cv[0]['age']==1
        if d['name']=='Jianxia2.Client':
            for _,row in md.rows(48):
                b=md.blob(row[0]);assert b;offset=1;parts=[]
                while offset<len(b):index,offset=parser['compressed'](b,offset);parts.append(md.blob(index).decode('utf-8'))
                path=chr(b[0]).join(parts)
                for source in sources:
                    rel=source['repo_path']
                    if path.endswith('/'+rel):
                        assert rel not in source_matches
                        data=Path(source['path']).read_bytes();assert h(data)==source['sha256'] and md.guid(row[1])=='8829d00f-11b8-4213-878b-770e8597ac16' and md.blob(row[2])==hashlib.sha256(data).digest()
                        source_matches[rel]=h(data)
        verified.append(dict(name=d['name'],mvid=pe['mvid'],dll=d['dll'],pdb=d['pdb'],codeview=cv,loaded=False))
    assert len(verified)==4 and len(source_matches)==len(sources)==20
    return dict(scope='FOUR_EXISTING_PRODUCTION_PE_PDB_AND_20_RELEVANT_CLIENT_DOCUMENTS_NOT_RUNTIME',donors=verified,client_documents=source_matches,loaded=False)


def rsp_inputs(plan,require_fresh=False):
    """Follow actual @rsp -> actual config -> source-root -> future ScriptPath.
    Never substitutes a nearby prepared editorconfig or source file.
    """
    import base64
    c=Path(plan['candidate']);project=c/'project';g=Path(plan['guard_root']);o=Path(plan['output']);assert plan['cwd']==str(project);refs=json.loads((c/'COMPILE-REFERENCES.json').read_text())
    reference_pins={x['path']:x for x in refs['references']};analyzers={x['path']:x for x in refs['analyzers']}
    if require_fresh:assert not o.exists() and not Path(plan['external']).exists()
    result=[]
    for command in plan['commands']:
        role=command['name'].removesuffix('-csc');spec=plan['components'][role];argv=command['argv']
        assert len(argv)==4 and argv[2]=='-noconfig' and argv[3]=='@'+str(g/(role+'.rsp'))
        rsp=Path(argv[3][1:]);lines=rsp.read_text().splitlines();assert lines and all(x.startswith('"') and x.endswith('"') and '"' not in x[1:-1] for x in lines)
        args=[x[1:-1] for x in lines]
        def one(prefix):
            xs=[x[len(prefix):] for x in args if x.startswith(prefix)];assert len(xs)==1;return xs[0]
        used_config=Path(one('-analyzerconfig:'));assert used_config==g/(role+'.editorconfig')
        assert used_config.is_absolute() and used_config.resolve()==used_config and not used_config.is_symlink()
        config={}
        for line in used_config.read_text().splitlines():
            assert '=' in line
            k,v=[x.strip() for x in line.split('=',1)];assert k not in config;config[k]=v
        root=str(project)+'/'
        assert config['is_global']=='true' and config['build_property.TargetFramework']=='net8.0' and config['build_property.RootNamespace']==spec['name']
        assert config['build_property.ProjectDir']==config['build_property.GodotProjectDir']==root
        assert base64.b64decode(config['build_property.GodotProjectDirBase64'],validate=True).decode()==root
        assert config['build_property.GodotDisabledSourceGenerators']==config['build_property.GodotSourceGenerators']==config['build_property.IsGodotToolsProject']==''
        source_args=[x for x in args if not x.startswith('-')];assert source_args==[x['path'] for x in spec['sources']]
        for row in spec['sources']:assert pin(Path(row['path']))==row and Path(row['path']).is_relative_to(project)
        script=next(x for x in source_args if not x.endswith('/GlobalUsings.cs'))
        assert 'res://'+str(Path(script).relative_to(project))==spec['script_path']
        for switch,expected in [('-out:',Path(spec['output'])/'bin'/(spec['name']+'.dll')),('-pdb:',Path(spec['output'])/'bin'/(spec['name']+'.pdb')),('-refout:',Path(spec['output'])/'ref'/(spec['name']+'.dll')),('-generatedfilesout:',Path(spec['output'])/'generated')]:assert one(switch)==str(expected) and expected.is_relative_to(o)
        actual_refs=[x[3:] for x in args if x.startswith('-r:')];assert len(actual_refs)==len(set(actual_refs))
        new_probe=str(Path(plan['components']['probe']['output'])/'bin'/(plan['components']['probe']['name']+'.dll'))
        assert set(actual_refs)==set(reference_pins)|({new_probe} if role=='bootstrap' else set())
        for path in actual_refs:
            if path!=new_probe:assert pin(Path(path))==reference_pins[path]
        actual_analyzers=[x[len('-analyzer:'):] for x in args if x.startswith('-analyzer:')];assert set(actual_analyzers)==set(analyzers) and len(actual_analyzers)==1
        for path in actual_analyzers:assert pin(Path(path))==analyzers[path]
        assert {'-target:library','-nologo','-nostdlib+','-langversion:12','-nullable:enable','-checked+','-unsafe-','-warnaserror+','-warn:8','-platform:anycpu','-checksumalgorithm:SHA256','-deterministic+','-optimize-','-debug:portable'}<=set(args)
        result.append(dict(role=role,rsp=pin(rsp),actual_analyzerconfig=pin(used_config),actual_project_root=root,actual_source_arguments=source_args,derived_script_path=spec['script_path'],output_root=spec['output'],fixed_reference_count=len(reference_pins),new_reference=(new_probe if role=='bootstrap' else None),original_PDB_SHA256=True,all_generated_embedded_required=True,originals_embedded_claim=False))
    return dict(scope='ACTUAL_ONE_PROBE_RSP_EDITORCONFIG_SOURCE_SCRIPT_PATH_CHAIN_NO_COMPILER',roles=result)
