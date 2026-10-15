/* E4E575: actual startup configuration pair, signed I32 -> two Lua numbers.
   Optional capability: absent owner leaves GetRealmType unavailable. */
typedef int (*realm_type_fn)(void*,int32_t*,int32_t*);
typedef struct {realm_type_fn callback;void*context;} realm_type_binding;
static int realm_type_call(lua_State*L){
    realm_type_binding*b=lua_touserdata(L,lua_upvalueindex(1));int32_t realm=0,match=0;
    if(!b||!b->callback||b->callback(b->context,&realm,&match))return luaL_error(L,"module_realm_provider_failed");
    lua_pushnumber(L,(lua_Number)realm);lua_pushnumber(L,(lua_Number)match);return 2;
}
static int install_realm_type(lua_State*L){
    loader*r=owner(L);realm_type_binding*input=lua_touserdata(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,"source_realm_type_installed");
    if(!lua_isnil(L,-1))return luaL_error(L,"module_realm_already_installed");
    lua_pop(L,1);lua_pushboolean(L,1);lua_setfield(L,LUA_REGISTRYINDEX,"source_realm_type_installed");
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);lua_pushliteral(L,"GetRealmType");
    realm_type_binding*b=lua_newuserdatauv(L,sizeof(*b),0);*b=*input;
    lua_pushcclosure(L,realm_type_call,1);lua_rawset(L,-3);return 0;
}
API int module_loader_realm_type_version(void){return 1;}
API int module_loader_install_realm_type(loader*r,realm_type_fn callback,void*context){
    if(!r||!callback||r->active||r->failed||r->count!=1)return -1;
    r->active=1;r->remaining=3000000;r->error[0]=0;
    realm_type_binding binding={callback,context};
    lua_pushcfunction(r->L,install_realm_type);lua_pushlightuserdata(r->L,&binding);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);lua_sethook(r->L,NULL,0,0);
    if(status){fail_text(r,"realm install");r->failed=1;}
    lua_settop(r->L,0);r->active=0;return status;
}
