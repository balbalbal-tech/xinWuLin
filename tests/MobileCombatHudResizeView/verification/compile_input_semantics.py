"""Exact csc response-file -> editorconfig -> project/script identity gate. No CLR."""
import base64,hashlib,json
from pathlib import Path

def canonical(path):
    p=Path(path);assert p.is_absolute() and p.resolve()==p
    assert not any(q.is_symlink() for q in (p,*p.parents))
    return p

def verify_pin(record):
    p=canonical(record['path']);assert p.is_file()
    data=p.read_bytes();assert len(data)==record['bytes'] and hashlib.sha256(data).hexdigest()==record['sha256'],str(p)
    return data

def validate_texts(plan,response_text,editorconfig_text):
    c=plan['compile_input_contract'];role=plan['components']['probe'];g=canonical(plan['guard_root']);o=canonical(role['output'])
    assert role['output']==plan['output'] and g==canonical(plan['candidate'])
    rsp=canonical(c['response_file']['path']);cfg=canonical(c['editorconfig']['path'])
    assert rsp==g/'probe.rsp' and cfg==g/'probe.editorconfig'
    assert len(plan['commands'])==1 and plan['commands'][0]['name']=='probe-csc'
    assert plan['commands'][0]['argv']==[x['path'] for x in c['compiler_files']]+['-noconfig','@'+str(rsp)]
    assert len(c['compiler_files'])==2
    assert c['compiler_files'][0]['path']==str(Path(plan['root'])/'tools/dotnet-8.0.428/dotnet')
    assert c['compiler_files'][1]['path']==str(Path(plan['root'])/'tools/dotnet-8.0.428/sdk/8.0.428/Roslyn/bincore/csc.dll')
    lines=response_text.splitlines();assert lines and all(line.startswith('"') and line.endswith('"') for line in lines)
    args=[json.loads(line) for line in lines];assert all(type(x)is str and x for x in args)
    assert len(args)==len(set(args)), 'duplicate response argument'
    sources=[s['path'] for s in role['sources']];assert sources==c['source_paths'] and len(sources)==2 and len(set(sources))==2
    references=[x['path'] for x in c['references']];assert len(references)==168 and len(set(references))==168
    analyzers=[x['path'] for x in c['analyzers']];assert len(analyzers)==1 and analyzers[0].endswith('/packages/godot.sourcegenerators/4.6.3/analyzers/dotnet/cs/Godot.SourceGenerators.dll')
    assert c['exact_nonpath_flags']==['-target:library','-nologo','-nostdlib+','-langversion:12','-nullable:enable','-checked+','-unsafe-','-warnaserror+','-warn:8','-platform:anycpu','-checksumalgorithm:SHA256','-deterministic+','-optimize-','-debug:portable']
    expected=c['exact_nonpath_flags']+['-out:'+str(o/'bin'/(role['name']+'.dll')),'-pdb:'+str(o/'bin'/(role['name']+'.pdb')),'-refout:'+str(o/'ref'/(role['name']+'.dll'))]+['-r:'+x for x in references]+['-analyzer:'+x for x in analyzers]+['-analyzerconfig:'+str(cfg),'-generatedfilesout:'+str(o/'generated/probe')]+sources
    assert args==expected, 'exact ordered flags/reference/generator/config/output/source closure'
    entries={}
    for line in editorconfig_text.splitlines():
        assert '=' in line and not line.lstrip().startswith(('#','[',';'))
        k,v=(x.strip() for x in line.split('=',1));assert k and k not in entries;entries[k]=v
    project=canonical(str(g/'project'));project_dir=str(project)+'/'
    assert c['project_dir']==project_dir
    expected_config={'is_global':'true','build_property.TargetFramework':'net8.0','build_property.RootNamespace':role['name'],
        'build_property.GodotProjectDir':project_dir,'build_property.ProjectDir':project_dir,
        'build_property.GodotProjectDirBase64':base64.b64encode(project_dir.encode('utf-8')).decode('ascii'),
        'build_property.GodotDisabledSourceGenerators':'','build_property.GodotSourceGenerators':'','build_property.IsGodotToolsProject':''}
    assert entries==expected_config, 'actual editorconfig exact keys/values, no old project directory or generator disable'
    decoded=base64.b64decode(entries['build_property.GodotProjectDirBase64'],validate=True).decode('utf-8')
    assert decoded==entries['build_property.ProjectDir']==entries['build_property.GodotProjectDir']==project_dir
    relative=[]
    for name in sources:
        q=canonical(name);assert q.is_file() and q.is_relative_to(project)
        relative.append(q.relative_to(project).as_posix())
    script_type=role['script_type'];assert c['script_type']==script_type
    matching=[p for p in relative if Path(p).name==script_type.rsplit('.',1)[-1]+'.cs'];assert len(matching)==1
    derived='res://'+matching[0];assert derived==role['script_path']==c['script_path'], 'source relative to actual ProjectDir matches precise ScriptPath'
    return {'response_file':str(rsp),'editorconfig':str(cfg),'project_dir':project_dir,'decoded_project_dir':decoded,
        'ordered_arguments':len(args),'sources':relative,'references':len(references),'analyzers':analyzers,
        'script_type':script_type,'derived_script_path':derived,'actual_compiler_inputs_verified':True,'managed_code_loaded':False}

def verify(plan):
    c=plan['compile_input_contract']
    rsp=verify_pin(c['response_file']).decode('utf-8');cfg=verify_pin(c['editorconfig']).decode('utf-8')
    for x in c['compiler_files']+c['references']+c['analyzers']+plan['components']['probe']['sources']:verify_pin(x)
    result=validate_texts(plan,rsp,cfg)
    role=plan['components']['probe'];name=role['script_type'].rsplit('.',1)[-1];namespace=role['script_type'].rsplit('.',1)[0]
    target=next(x for x in role['sources'] if Path(x['path']).name==name+'.cs')
    source=Path(target['path']).read_text()
    assert source.count('namespace '+namespace+';')==1 and source.count('public partial class '+name+' : Node')==1, 'exact pinned source declaration'
    result['exact_pinned_source_declaration']=True
    return result
