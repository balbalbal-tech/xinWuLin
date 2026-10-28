"""Actual authority start/end binding; pure checks do not prove native navigation."""
import math
TOLERANCE=.001

def near(a,b):
 values=[a['x'],a['z'],b['x'],b['z']]
 assert all(isinstance(v,(int,float)) and not isinstance(v,bool) and math.isfinite(v) for v in values),'invalid route coordinate'
 return math.hypot(a['x']-b['x'],a['z']-b['z'])<TOLERANCE

def validate_start(position,route):
 assert position['clientMapId']==route['mapId'],'route map differs from actual authority'
 assert near(position,route['start']),'route start differs from actual authority'
 points=route['waypoints'];assert 1<=len(points)<=256,'bounded native route required'
 for p in points:near(p,p)
 assert near(points[-1],route['end']),'declared end differs from final native waypoint'
 return points

def move_bound(client,route):
 # No movement packet is sent until current authoritative start and all points validate.
 points=validate_start(client.position,route)
 epoch=client.position['mapEpoch'];life=client.player['lifeSequence'];mapid=client.position['clientMapId']
 for p in points:
  client.move(p['x'],p['z'])
  assert client.position['clientMapId']==mapid and client.position['mapEpoch']==epoch,'unexpected map/epoch change during native route'
  assert client.player['lifeSequence']==life,'unexpected life change during native route'
  assert near(client.position,p),'actual endpoint State did not reach native waypoint'
 assert near(client.position,route['end'])
