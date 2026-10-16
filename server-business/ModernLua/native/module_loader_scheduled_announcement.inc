/* Finite 7EDA68 announcement execution. Original byte module identity is retained.
   NEW: only a verified finite caller may install this mandatory online broadcast. */
typedef int (*announcement_fn)(void*,const unsigned char*,size_t);
typedef struct { announcement_fn send; void*context; } announcement_binding;
static int scheduled_message(lua_State*L){
 announcement_binding*b=lua_touserdata(L,lua_upvalueindex(1));
 if(lua_gettop(L)<1)return 0;
 size_t n=0;const char*s=lua_tolstring(L,1,&n);if(!s)return 0;
 /* Exact admitted scripts have short NUL-free GBK literals; never truncate them. */
 if(!n||n>=512||memchr(s,0,n))return luaL_error(L,"scheduled_announcement_text_domain");
 if(b->send(b->context,(const unsigned char*)s,n))return luaL_error(L,"scheduled_announcement_provider_failed");
 return 0;
}
static int scheduled_main(lua_State*L){
 loader*r=owner(L);int id=(int)luaL_checkinteger(L,1),reference=(int)luaL_checkinteger(L,2);
 announcement_binding*input=lua_touserdata(L,3);
 lua_pushcfunction(L,validate_function_entry);lua_pushinteger(L,id);lua_pushliteral(L,"main");lua_pushinteger(L,reference);lua_call(L,3,0);
 lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[id].table);int env=lua_gettop(L);
 lua_pushnumber(L,0);lua_setfield(L,env,"PlayerIndex");lua_pushnumber(L,0);lua_setfield(L,env,"PlayerId");lua_pushnumber(L,-1);lua_setfield(L,env,"SubWorld");
 lua_pushliteral(L,"main");lua_setfield(L,env,"CALL_FUNCTION_NAME");lua_pushstring(L,r->modules[id].path);lua_setfield(L,env,"CALL_SCRIPT_NAME");
 announcement_binding*b=lua_newuserdatauv(L,sizeof*b,0);*b=*input;lua_pushcclosure(L,scheduled_message,1);lua_setfield(L,env,"Msg2SubWorld");
 lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");lua_getfield(L,-1,"main");lua_remove(L,-2);
 if(!lua_isfunction(L,-1)||lua_iscfunction(L,-1))return luaL_error(L,"scheduled_main_function_required");
 lua_call(L,0,0);return 0;
}
API int module_loader_scheduled_main(loader*r,int id,uint32_t hash,int reference,announcement_fn send,void*context,int*result){
 if(!r||r->active||r->failed||!send||!result||id<=0||id>=r->count||r->modules[id].status!=1||r->modules[id].hash!=hash)return -1;
 int prior=r->current,prior_fallback=r->fallback,top=lua_gettop(r->L);announcement_binding binding={send,context};
 r->active=1;r->current=id;r->fallback=id;r->remaining=3000000;r->error[0]=0;
 lua_pushcfunction(r->L,scheduled_main);lua_pushinteger(r->L,id);lua_pushinteger(r->L,reference);lua_pushlightuserdata(r->L,&binding);
 lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,3,0,0);lua_sethook(r->L,NULL,0,0);
 if(status)fail_text(r,"scheduled main");
 *result=status?0:1;
 /* Do not leave a managed callback reachable beyond its synchronous lease. */
 lua_rawgeti(r->L,LUA_REGISTRYINDEX,r->modules[id].table);lua_pushnil(r->L);lua_setfield(r->L,-2,"Msg2SubWorld");
 lua_settop(r->L,top);r->current=prior;r->fallback=prior_fallback;r->active=0;return 0;
}
