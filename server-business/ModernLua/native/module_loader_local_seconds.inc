/* Fixed date("%S") consumer: F98AD8 -> time/localtime/strftime.
   The original %y%m%d capability and module_loader_create ABI remain intact. */
typedef int (*local_seconds_fn)(void*,int32_t*);
typedef struct {local_seconds_fn callback;void*context;} local_seconds_binding;
static int verified_local_seconds_date(lua_State*L){
    size_t n=0;
    if(lua_gettop(L)!=1||lua_type(L,1)!=LUA_TSTRING)return luaL_error(L,"construction_date_format_unsupported");
    const char*format=lua_tolstring(L,1,&n);
    if(n==6&&!memcmp(format,"%y%m%d",6))return date_call(L);
    if(n!=2||memcmp(format,"%S",2))return luaL_error(L,"construction_date_format_unsupported");
    local_seconds_binding*b=lua_touserdata(L,lua_upvalueindex(1));int32_t second=0;
    if(!b||!b->callback||b->callback(b->context,&second)||second<0||second>59)return luaL_error(L,"construction_seconds_failed");
    char text[2]={(char)('0'+second/10),(char)('0'+second%10)};
    lua_pushlstring(L,text,2);return 1;
}
static int install_local_seconds(lua_State*L){
    loader*r=owner(L);local_seconds_binding*input=lua_touserdata(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,"verified_local_seconds_installed");
    if(!lua_isnil(L,-1))return luaL_error(L,"module_seconds_already_installed");
    lua_pop(L,1);lua_pushboolean(L,1);lua_setfield(L,LUA_REGISTRYINDEX,"verified_local_seconds_installed");
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
    lua_pushliteral(L,"date");
    local_seconds_binding*b=lua_newuserdatauv(L,sizeof(*b),0);*b=*input;
    lua_pushcclosure(L,verified_local_seconds_date,1);lua_rawset(L,-3);
    return 0;
}
API int module_loader_install_local_seconds(loader*r,local_seconds_fn callback,void*context){
    if(!r||!callback||r->active||r->failed||r->count!=1)return -1;
    r->active=1;r->remaining=3000000;r->error[0]=0;
    local_seconds_binding binding={callback,context};
    lua_pushcfunction(r->L,install_local_seconds);lua_pushlightuserdata(r->L,&binding);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);lua_sethook(r->L,NULL,0,0);
    if(status){fail_text(r,"seconds install");r->failed=1;}
    lua_settop(r->L,0);r->active=0;return status;
}
