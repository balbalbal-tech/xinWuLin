from pathlib import Path
import json,hashlib
root=Path(__file__).resolve().parents[2]; assets=root/'client/assets/characters'
a=json.loads((assets/'player_unity_10212.gltf').read_text());b=json.loads((assets/'player_unity_10212_training.gltf').read_text())
checks={k:a[k]==b[k] for k in ['meshes','materials','images','textures','skins','scenes','scene']}
anodes=json.loads(json.dumps(a['nodes']));bnodes=json.loads(json.dumps(b['nodes']));anodes[0].pop('name');bnodes[0].pop('name');checks['all_nodes_transforms_skin_bindings_except_root_label']=anodes==bnodes
checks['ordinary_binary_exact_prefix']=(assets/'player_unity_10212_training.bin').read_bytes().startswith((assets/'player_unity_10212.bin').read_bytes())
checks['existing_accessors_unchanged']=a['accessors']==b['accessors'][:len(a['accessors'])]
checks['existing_buffer_views_unchanged']=a['bufferViews']==b['bufferViews'][:len(a['bufferViews'])]
checks['existing_idle_run_unchanged']=a['animations']==b['animations'][:len(a['animations'])]
checks['only_attack_animation_added']=[x['name'] for x in b['animations'][len(a['animations']):]]==['attack']
assert all(checks.values()),checks
files=['player_unity_10212.gltf','player_unity_10212.bin','player_unity_10212_training.gltf','player_unity_10212_training.bin']
report={'passed':True,'checks':checks,'sha256':{f:hashlib.sha256((assets/f).read_bytes()).hexdigest() for f in files},'meaning':'Same original female10212 geometry/materials/textures/skin/base pose and idle/run; training resource appends verified attack animation and renames only root label. It is an existing NEW combat-selection adapter, not equipment appearance.','worldSelector':'client/Business/NoviceHuntingView.cs SyncNoviceHunting chooses training variant only for female adopted hunting; storage-preview does not alter this selector.'}
(root/'validation/storage-preview-integration/female-variant-source-audit.json').write_text(json.dumps(report,indent=2));print('FEMALE_VARIANT_SOURCE_AUDIT_PASS',len(checks))
