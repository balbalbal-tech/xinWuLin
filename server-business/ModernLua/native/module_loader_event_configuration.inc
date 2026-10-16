/* E2E0B5 and E2E02E: immutable actual table owner; no game event dispatch. */
typedef int (*event_configuration_fn)(void*,int,double,int32_t*);
typedef struct {event_configuration_fn callback;void*context;} event_configuration_binding;
static int event_configuration_call(lua_State*L){
    int operation=(int)lua_tointeger(L,lua_upvalueindex(2));
    if(operation==1&&lua_gettop(L)<1)return 0;
    event_configuration_binding*b=lua_touserdata(L,lua_upvalueindex(1));
    int32_t result=0;double argument=operation==1?(double)lua_tonumber(L,1):0;
    if(!b||!b->callback||b->callback(b->context,operation,argument,&result))
        return luaL_error(L,"module_event_configuration_provider_failed");
    lua_pushnumber(L,(lua_Number)result);return 1;
}
static int install_event_configuration(lua_State*L){
    loader*r=owner(L);event_configuration_binding*input=lua_touserdata(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,"source_event_configuration_installed");
    if(!lua_isnil(L,-1))return luaL_error(L,"module_event_configuration_already_installed");
    lua_pop(L,1);
    event_configuration_binding*b=lua_newuserdatauv(L,sizeof(*b),0);*b=*input;
    int binding=lua_gettop(L);lua_pushvalue(L,binding);
    lua_setfield(L,LUA_REGISTRYINDEX,"source_event_configuration_installed");
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
    const char*names[]={"GetEventCount","GetEventOpen"};
    for(int operation=0;operation<2;operation++){
        lua_pushstring(L,names[operation]);lua_pushvalue(L,binding);lua_pushinteger(L,operation);
        lua_pushcclosure(L,event_configuration_call,2);lua_rawset(L,-3);
    }
    return 0;
}
API int module_loader_event_configuration_version(void){return 1;}
API int module_loader_install_event_configuration(loader*r,event_configuration_fn callback,void*context){
    if(!r||!callback||r->active||r->failed||r->count!=1)return -1;
    r->active=1;r->remaining=3000000;r->error[0]=0;
    event_configuration_binding binding={callback,context};
    lua_pushcfunction(r->L,install_event_configuration);lua_pushlightuserdata(r->L,&binding);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);lua_sethook(r->L,NULL,0,0);
    if(status){fail_text(r,"event configuration install");r->failed=1;}
    lua_settop(r->L,0);r->active=0;return status;
}
