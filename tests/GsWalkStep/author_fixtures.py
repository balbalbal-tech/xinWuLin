"""Independent literal source oracle; does not import/read candidate code or output.
Coordinates here use origin0, cell(2,2), native(64,64), fixed1024.
Run deliberately when reviewing a fixture change, never automatically in tests.
"""
import json,pathlib
R=pathlib.Path(__file__).resolve().parent
# Values independently read from pinned source DWORDs, not generated trig.
X=[0,-100,-199,-297,-391,-482,-568,-649,-724,-791,-851,-903,-946,-979,-1004,-1019,-1024,-1019,-1004,-979,-946,-903,-851,-791,-724,-649,-568,-482,-391,-297,-199,-100,0,100,199,297,391,482,568,649,724,791,851,903,946,979,1004,1019,1024,1019,1004,979,946,903,851,791,724,649,568,482,391,297,199,100]
Y=[1024,1019,1004,979,946,903,851,791,724,649,568,482,391,297,199,100,0,-100,-199,-297,-391,-482,-568,-649,-724,-791,-851,-903,-946,-979,-1004,-1019,-1024,-1019,-1004,-979,-946,-903,-851,-791,-724,-649,-568,-482,-391,-297,-199,-100,0,100,199,297,391,482,568,649,724,791,851,903,946,979,1004,1019]
directions=[
 {'name':name,'delta':[dx,dy],'distance':dist,'q':q,'direction':d,'table':[x,y]}
 for name,dx,dy,dist,q,d,x,y in [
 ('east',100,0,100,0,48,1024,0),('west',-100,0,100,0,16,-1024,0),
 ('north_native',0,100,100,1024,0,0,1024),('south_native',0,-100,100,-1024,32,0,-1024),
 ('north_east',100,100,141,726,56,724,724),('north_west',-100,100,141,726,8,-724,724),
 ('south_west',-100,-100,141,-726,24,-724,-724),('south_east',100,-100,141,-726,40,724,-724),
 ('exact_table_tie_retains5',11,18,21,877,59,482,903),
 ('one_below_tie_selects6',47,77,90,876,58,568,851),
 ('negative_idiv_truncates_zero',100,-1,100,-10,48,1024,0)]]
speeds=[{'speed':s,'substeps':steps} for s,steps in [(0,[]),(1,[1]),(30,[30]),(31,[31]),(32,[31,1]),(33,[31]),(65535,[31])]]
near=[{'delta':d,'offsetFraction':f,'near':n} for d,f,n in [([15,0],0,True),([15,5],0,True),([16,0],0,False),([16,0],1023,False)]]
boundaries=[
 {'name':'positive_equality_x','cell':[2,2],'offset':[1024,0],'delta':[31744,0],'probeCell':[3,2],'probeOffset':[0,0],'commitCell':[2,2],'commitOffset':[32768,0]},
 {'name':'negative_x','cell':[2,2],'offset':[0,0],'delta':[-1024,0],'probeCell':[1,2],'probeOffset':[31744,0],'commitCell':[1,2],'commitOffset':[31744,0]},
 {'name':'positive_equality_y','cell':[2,2],'offset':[0,1024],'delta':[0,31744],'probeCell':[2,3],'probeOffset':[0,0],'commitCell':[2,2],'commitOffset':[0,32768]},
 {'name':'next_positive_after_equality','cell':[2,2],'offset':[32768,0],'delta':[1024,0],'probeCell':[3,2],'probeOffset':[1024,0],'commitCell':[3,2],'commitOffset':[1024,0]},
 {'name':'diagonal_normalizes_x_then_y','cell':[2,2],'offset':[16384,16384],'delta':[22444,22444],'probeCell':[3,3],'probeOffset':[6060,6060],'commitCell':[3,3],'commitOffset':[6060,6060]}]
context=[
 {'outcome':'near','before':[11,22,33,44],'after':[0,0,33,0],'beforeDirection':7,'afterDirection':7},
 {'outcome':'clear','before':[11,22,33,44],'after':[11,0,33,44],'beforeDirection':7,'afterDirection':48},
 {'outcome':'source255','before':[11,22,33,44],'after':[11,22,33,44],'beforeDirection':7,'afterDirection':7}]
# All values below literal from 64+31=95 and (95-80)^2=225<256.
partial={'name':'speed32_retains31_before_near_stop','start':[2,2,0,0], 'target':[80,64], 'speed':32,
 'attemptedSteps':[31,1], 'sourceReturns':[1,0], 'successfulSubsteps':1, 'final':[2,2,31744,0],
 'direction':48, 'context':[0,0,33,0], 'triggerReads':[[2,2]],'oldTriggerCache':123,'newTriggerCache':0,
 'removeAddCounts':[[1,0],[0,1]],'stopped':True,'finalMovementFlagWrites':False,'nativePosition':[95,64]}
f={'schema':'gs-walk-step-literal-v1','oracle':'independent-static-source-no-original-execution','sourceElfSha256':'ecc288502bfbfd5df3bf8e844d67bf9f97d00b518043d7951d68d0b893a225cf',
 'tables':{'X':X,'Y':Y},'directions':directions,'speeds':speeds,'near':near,'boundaries':boundaries,'context':context,'partial':partial}
(R/'fixtures.json').write_text(json.dumps(f,indent=2)+'\n')
