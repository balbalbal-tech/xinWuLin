
/* Original E5CCCA scalar conversion, backed by the actual host CRT provider.
   Wrong arity returns zero values. lua_tonumber preserves original conversion;
   managed LocalCalendarMkTime performs CVTTSD2SI and calls local_calendar.c. */
typedef int (*mktime_scalar_fn)(void*,int,const double*,double*);
typedef struct {mktime_scalar_fn callback;void*context;} mktime_scalar_binding;
static int verified_mktime_call(lua_State*L){
    int count=lua_gettop(L);
    if(count!=3&&count!=6)return 0;
    loader*r=owner(L);mktime_scalar_binding*b=lua_touserdata(L,lua_upvalueindex(1));
    if(!r->active||!b||!b->callback)return luaL_error(L,"module_mktime_binding_closed");
    double values[6]={0},result=0;
    for(int i=0;i<count;i++)values[i]=(double)lua_tonumber(L,i+1);
    if(b->callback(b->context,count,values,&result))return luaL_error(L,"module_mktime_provider_failed");
    lua_pushnumber(L,(lua_Number)result);return 1;
}
static int install_verified_mktime(lua_State*L){
    loader*r=owner(L);mktime_scalar_binding*input=lua_touserdata(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,"verified_mktime_binding");
    if(!lua_isnil(L,-1))return luaL_error(L,"module_mktime_already_installed");
    lua_pop(L,1);
    mktime_scalar_binding*b=lua_newuserdatauv(L,sizeof*b,0);*b=*input;
    int binding=lua_gettop(L);lua_pushvalue(L,binding);lua_setfield(L,LUA_REGISTRYINDEX,"verified_mktime_binding");
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
    lua_pushliteral(L,"MkTime");lua_pushvalue(L,binding);lua_pushcclosure(L,verified_mktime_call,1);lua_rawset(L,-3);
    return 0;
}
API int module_loader_install_mktime(loader*r,mktime_scalar_fn callback,void*context){
    if(!r||r->active||r->failed||r->count!=1||!callback)return -1;
    mktime_scalar_binding binding={callback,context};
    r->active=1;r->remaining=3000000;r->error[0]=0;
    lua_pushcfunction(r->L,install_verified_mktime);lua_pushlightuserdata(r->L,&binding);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);lua_sethook(r->L,NULL,0,0);
    if(status){fail_text(r,"MkTime install");r->failed=1;}
    lua_settop(r->L,0);r->active=0;return status;
}
