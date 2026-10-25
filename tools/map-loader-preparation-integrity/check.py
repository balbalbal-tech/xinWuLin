#!/usr/bin/env python3
"""Static regression guard, not a Godot state/graphics test. Run from repository root."""
import hashlib,json,pathlib,re
p=pathlib.Path('client/World/MapLoader.cs')
s=p.read_text(); method=s.split('public void LoadMap(string mapPath)',1)[1].split('public void UnloadMap()',1)[0]
prepare,commit=method.split('        UnloadMap();',1)
assert method.count('        UnloadMap();')==1
fields=['MapId','MapName','DisplayName','CameraSize','SourceSpriteCount','SourceTileCellCount','VisibleTileCellCount','TilemapCount','Name','SourceSpawn','SourceBounds','_sourceGround','_navigation','_navVertices','_navIndices']
for field in fields:
 assert not re.search(r'(?<![\w])'+re.escape(field)+r'\s*=',prepare),field
for required in ['NewMapBundleIdentityContract.Validate(', 'SourceGroundSampler.FromJson(', 'NavigationMesh.FromJson(', 'if (!preparedNavigation.IsNative)', 'var preparedIndices =']:
 assert required in prepare,required
assert prepare.count('GetFileAsBytes(')==3
assert 'GetFileAsBytes(nativePath)' in prepare and 'GetFileAsBytes(groundPath)' in prepare and 'GetFileAsBytes(renderingPath)' in prepare
assert 'AddSourceRenderers(rendering.RootElement)' in commit
assert 'ImageTexture.CreateFromImage' not in prepare and 'ResourceLoader.Load' not in prepare
# Mutation regression: a field write moved before commit must be detectable.
mutated=prepare+'\nMapId = 42;\n'
assert re.search(r'(?<![\w])MapId\s*=',mutated)
print(json.dumps({'status':'PASS','scope':'static preparation order only; no engine invocation','sha256':hashlib.sha256(p.read_bytes()).hexdigest(),'noMemberAssignmentBeforeUnload':True,'sameParsedSidecarsConsumed':True,'renderRuntimeTested':False},indent=2))
