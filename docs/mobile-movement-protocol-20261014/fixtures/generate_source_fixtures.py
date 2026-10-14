#!/usr/bin/env python3
"""Independent Python byte oracle transcribed from pinned client source field order.
Does not import, execute, or call the C# candidate or its encoder. Not packet capture.
"""
import json, struct
from pathlib import Path
P=Path(__file__).resolve().parent
F=[]
def pack(fmt,*a):return struct.pack('<'+fmt,*a)
def v(x,y,z):return pack('3f',x,y,z)
g=pack('Q',0x1234000b01020304);epoch=pack('I',7)
p=v(1,2,3);d=v(0,0,1);target=v(8,9,10);face=v(11,12,13);point2=v(14,15,16)
# Global path index 3 with two remaining points, including a nonzero keep distance.
path=target+pack('fII',0.5,3,2)+target+point2
# Full transform intentionally exercises state/substate, both bools, and a nonempty path.
nt=v(21,22,23)+v(24,25,26)+v(27,90,29)+pack('ffiiBBi',2.5,-0.5,4,5,1,1,2)+target+point2
np=v(21,22,23)+v(24,25,26)+pack('f',270)
def add(name,op,di,b):F.append(dict(name=name,opcode=op,direction=di,payloadHex=b.hex(),payloadBytes=len(b),frameHex=(pack('HH',len(b)+4,op)+b).hex()))
for di,prefix in [('ClientToServer',b''),('ServerToClient',g)]:
 s='c2s' if not prefix else 's2c'
 add('path-start-'+s,47,di,prefix+epoch+p+d+path)
 add('path-sync-'+s,48,di,prefix+epoch+p+d+pack('I',4))
 add('path-stop-'+s,49,di,prefix+epoch+p+d+(pack('B',0) if not prefix else b''))
 add('fly-'+s,50,di,prefix+pack('ii',2,3))
 add('turn-'+s,51,di,prefix+epoch+pack('f',90))
 add('manual-sync-'+s,52,di,prefix+epoch+nt+pack('B',0))
 add('manual-stop-'+s,53,di,prefix+epoch+np+pack('B',1))
add('proof',54,'ClientToServer',pack('ffI',0.375,2.5,7)+p+d+pack('f',0.125)+target+d+pack('f',0.25))
add('speed-sync',56,'ServerToClient',pack('IIf',7,99,2.5))
add('speed-ack',57,'ClientToServer',pack('II',7,99))
add('clock-init',6,'ServerToClient',pack('Q',0x0102030405060708))
add('clock-report',7,'ClientToServer',pack('ffQ',0.125,0.0625,0x0102030405060708))
add('face',63,'ServerToClient',g+d)
add('relocate',64,'ServerToClient',g+p+d)
add('unit-start',215,'ServerToClient',g+p+d+face+path)
add('unit-sync',216,'ServerToClient',g+p+d+pack('I',4))
add('unit-stop',217,'ServerToClient',g+p+d)
add('unit-change-keep',218,'ServerToClient',g+pack('if',0,0.5))
add('unit-change-face',218,'ServerToClient',g+pack('i',1)+face)
add('unit-turn-start',219,'ServerToClient',g+p+d+v(1,0,0))
add('unit-turn-sync',220,'ServerToClient',g+p+d)
add('unit-turn-stop',221,'ServerToClient',g+p+d)
(P/'source-fixtures.json').write_text(json.dumps(dict(sourceRef='28a9d045635b830e32b03ef55364de13c1c4f6d8',origin='independent source-order synthetic LE oracle, not captured network traffic',cases=F),indent=2)+'\n')
print(len(F),'fixture cases written')
