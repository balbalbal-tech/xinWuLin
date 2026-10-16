/* Exact target of the typed original talk SendScript2VM. No fresh budget. */
typedef int (*npc_script_validate_fn)(void*,void*,int,int,int);
typedef struct {loader*r;void*token;int*remaining;npc_script_validate_fn validate;int module,reference,player,world,entered,unsupported;} npc_script_call;
static npc_script_call*npc_script_current(lua_State*L){
 lua_getfield(L,LUA_REGISTRYINDEX,"npc_script_borrow");npc_script_call*b=lua_touserdata(L,-1);lua_pop(L,1);
 if(!b||b->r!=owner(L)||!b->r->active||b->validate(b->r,b->token,b->module,b->player,6)){
  luaL_error(L,"npc_script_borrow_closed");
 }
 return b;
}
static void npc_script_hook(lua_State*L,lua_Debug*a){(void)a;npc_script_call*b=npc_script_current(L);*b->remaining-=100;if(*b->remaining<=0)luaL_error(L,"npc_script_shared_budget");}
static int npc_script_world_unavailable(lua_State*L){npc_script_call*b=npc_script_current(L);b->unsupported=1;return luaL_error(L,"npc_script_GetWorldPos_provider_unavailable");}
static int npc_script_main(lua_State*L){
 npc_script_call*b=npc_script_current(L);loader*r=b->r;
 lua_pushcfunction(L,validate_function_entry);lua_pushinteger(L,b->module);lua_pushliteral(L,"main");lua_pushinteger(L,b->reference);lua_call(L,3,0);
 lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[b->module].table);int env=lua_gettop(L);
 /* E75F5C copies only these two globals; no PlayerId assignment/restoration. */
 lua_pushnumber(L,b->player);lua_setfield(L,env,"PlayerIndex");lua_pushnumber(L,b->world);lua_setfield(L,env,"SubWorld");
 lua_pushcfunction(L,npc_script_world_unavailable);lua_setfield(L,env,"GetWorldPos");
 if(luaL_loadbufferx(L,"main()",6,"SendScript2VM","t"))return lua_error(L);
 lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");if(!lua_setupvalue(L,-2,1))return luaL_error(L,"npc_script_environment_missing");
 b->entered=1;lua_call(L,0,0);return 0;
}
API int module_loader_npc_main(loader*r,int module,uint32_t hash,int reference,int player,int world,void*token,int*remaining,npc_script_validate_fn validate,int*result,int*entered,int*unsupported){
 if(!r||r->active||r->failed||module<=0||module>=r->count||r->modules[module].status!=1||r->modules[module].hash!=hash||player<=0||player>=1800||!token||!remaining||*remaining<=0||!validate||!result||!entered||!unsupported)return -1;
 if(validate(r,token,module,player,6))return -1;
 int top=lua_gettop(r->L),prior=r->current,fallback=r->fallback;lua_Hook prior_hook=lua_gethook(r->L);int prior_mask=lua_gethookmask(r->L),prior_count=lua_gethookcount(r->L);
 npc_script_call binding={r,token,remaining,validate,module,reference,player,world,0,0};
 r->active=1;r->current=module;r->fallback=module;r->error[0]=0;
 lua_pushlightuserdata(r->L,&binding);lua_setfield(r->L,LUA_REGISTRYINDEX,"npc_script_borrow");
 lua_pushcfunction(r->L,npc_script_main);lua_sethook(r->L,npc_script_hook,LUA_MASKCOUNT,100);
 int status=lua_pcall(r->L,0,0,0);if(status)fail_text(r,"NPC main");
 lua_sethook(r->L,prior_hook,prior_mask,prior_count);
 *result=status?0:1;*entered=binding.entered;*unsupported=binding.unsupported;
 lua_rawgeti(r->L,LUA_REGISTRYINDEX,r->modules[module].table);lua_pushnil(r->L);lua_setfield(r->L,-2,"GetWorldPos");
 lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"npc_script_borrow");
 lua_settop(r->L,top);r->current=prior;r->fallback=fallback;r->active=0;return 0;
}
