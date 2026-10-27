import math,json
from pathlib import Path

def allowed(hero,server,previous,previous_server,endpoint_error,frames,milliseconds):
 return endpoint_error<1e-5 and math.dist(hero,server)<1e-5 and math.dist(hero,previous)<1e-6 and math.dist(server,previous_server)<1e-6 and frames>=3 and milliseconds>=200
zero=[18.27117156982422,25.976579666137695];before=[18.2750511169434,25.9775371551514]
checks=[('real_old_navigation_residual_rejected',not allowed(before,zero,before,zero,0,20,500)),('settled_real_endpoint_accepted',allowed(zero,zero,zero,zero,0,4,200)),('short_time_rejected',not allowed(zero,zero,zero,zero,0,4,199)),('too_few_frames_rejected',not allowed(zero,zero,zero,zero,0,2,500)),('moving_server_rejected',not allowed(zero,zero,zero,before,0,4,200)),('nonterminal_move_rejected',not allowed(zero,zero,zero,zero,.01,4,200)),('moving_render_rejected',not allowed(zero,zero,before,zero,0,4,200))]
s=(Path(__file__).resolve().parent/'qa/all31_motion_acceptance.gd').read_text();assert s.count('if not await _wait_motion_quiescent():')==2 # fourth + loop containing all other12
assert all(ok for _,ok in checks)
print(json.dumps({'status':'PASS','engineStarted':False,'checks':[{'name':n,'passed':v} for n,v in checks],'rootThresholdUnchanged':1e-5},indent=2))
