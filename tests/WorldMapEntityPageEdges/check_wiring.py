from pathlib import Path
r=Path(__file__).resolve().parents[2]
s=(r/'client/UI/ConfiguredWorldMapView.cs').read_text()
line='AddEntityPageEdges(pages,pageCount,_npcPage,CurrentRows,page=>{_npcPage=page;FillNpcResults();});'
assert s.count(line)==1
assert s.index('bool CurrentRows() => Current(generation) && rowsGeneration == _npcRowsGeneration;')<s.index(line)
assert '_portalNearOrigin=null;' in s
print('PASS independent entity-page wiring, row generation and sort reset preserved; source-only')
