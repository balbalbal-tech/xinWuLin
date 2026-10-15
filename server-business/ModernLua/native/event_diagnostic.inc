/* Finite same-center diagnostic dispatch. No arbitrary event execution export. */
#include <time.h>
typedef int (*diagnostic_callback)(void *,int,const char *,size_t,int64_t,int *,int64_t *);
typedef struct {diagnostic_callback call;void *context;int fire,show,send,ready;} diagnostic_state;
static diagnostic_state *diagnostic(lua_State *L){lua_getfield(L,LUA_REGISTRYINDEX,"owned_diagnostic");diagnostic_state *d=lua_touserdata(L,-1);lua_pop(L,1);return d;}
static int diagnostic_call(lua_State *L,int op,const char *text,size_t n,int64_t arg,int64_t *result){
    event_lua *r=owner(L);diagnostic_state *d=diagnostic(L);
    if(!r->active||!d||!d->fire||!d->call)return luaL_error(L,"diagnostic_call_scope");
    if(d->call(d->context,op,text,n,arg,&r->remaining,result))return luaL_error(L,"diagnostic_provider_failure_%d",op);
    return 0;
}
static int diagnostic_time(lua_State *L){if(lua_gettop(L))return luaL_error(L,"diagnostic_time_arguments");int64_t v=0;diagnostic_call(L,4,NULL,0,0,&v);if(v>9007199254740991LL||v< -9007199254740991LL)return luaL_error(L,"diagnostic_time_range");lua_pushnumber(L,(lua_Number)v);return 1;}
static int diagnostic_localtime(lua_State *L){
    if(lua_gettop(L)!=1)return 0;
    lua_Number v=luaL_checknumber(L,1);if(!isfinite(v)||v< -9007199254740991.0||v>9007199254740991.0)return luaL_error(L,"diagnostic_calendar_range");
    int64_t t=(int64_t)v;struct tm out;
#if defined(_WIN32)
    __time64_t time=(__time64_t)t;if(_localtime64_s(&out,&time))return luaL_error(L,"diagnostic_localtime_failed");
#else
    time_t time=(time_t)t;if((int64_t)time!=t||!localtime_r(&time,&out))return luaL_error(L,"diagnostic_localtime_failed");
#endif
    lua_pushinteger(L,out.tm_year+1900);lua_pushinteger(L,out.tm_mon+1);lua_pushinteger(L,out.tm_mday);lua_pushinteger(L,out.tm_hour);lua_pushinteger(L,out.tm_min);lua_pushinteger(L,out.tm_sec);return 6;
}
static int diagnostic_log(lua_State *L){
    int op=(int)lua_tointeger(L,lua_upvalueindex(1));size_t n;const char *text;int64_t result=0;
    if(op==2){if(lua_gettop(L)!=3||luaL_checkinteger(L,1)!=6||luaL_checkinteger(L,3)!=1)return luaL_error(L,"diagnostic_log_domain");text=luaL_checklstring(L,2,&n);}
    else{if(lua_gettop(L)!=1)return luaL_error(L,"diagnostic_print_domain");text=luaL_checklstring(L,1,&n);}
    if(n>16384||memchr(text,0,n))return luaL_error(L,"diagnostic_log_length");
    diagnostic_call(L,op,text,n,op==2?0x01000006:0,&result);
    if(op==2){lua_pushnumber(L,(lua_Number)result);return 1;}return 0;
}
static int diagnostic_team(lua_State *L){if(lua_gettop(L))return luaL_error(L,"diagnostic_team_arguments");lua_getglobal(L,"PlayerIndex");if(luaL_checkinteger(L,-1)!=0)return luaL_error(L,"diagnostic_positive_player_unsupported");lua_pop(L,1);lua_pushinteger(L,0);return 1;}
static int diagnostic_send(lua_State *L){
    diagnostic_state *d=diagnostic(L);if(!d||!d->fire||!owner(L)->active||lua_gettop(L)!=2||d->send||d->show)return luaL_error(L,"diagnostic_send_scope");
    const char *path=luaL_checkstring(L,1);size_t n;const char *code=luaL_checklstring(L,2,&n);
    if(strcmp(path,"\\settings\\static_script\\isolate\\base\\event_center\\base_handler\\main.lua")||n>8192||n<16||strncmp(code,"handle_event_5h(",16))return luaL_error(L,"diagnostic_target_domain");
    d->send=1;int64_t result=0;event_lua *r=owner(L);
    int failed=d->call(d->context,1,code,n,0,&r->remaining,&result);d->send=0;
    if(failed)return luaL_error(L,"diagnostic_send_provider_failure");
    if(result){lua_pushinteger(L,1);return 1;}return 0;
}
static int diagnostic_mod(lua_State *L){lua_Number a=luaL_checknumber(L,1),b=luaL_checknumber(L,2);if(b==0)return luaL_error(L,"diagnostic_mod_zero");lua_pushnumber(L,fmod(a,b));return 1;}
static int diagnostic_floor(lua_State *L){lua_pushnumber(L,floor(luaL_checknumber(L,1)));return 1;}
static int diagnostic_environment(lua_State *L){
    const char *names[]={"GetTime","GmTime","GetTeamSize","SendScript2VM","floor","mod"};lua_CFunction f[]={diagnostic_time,diagnostic_localtime,diagnostic_team,diagnostic_send,diagnostic_floor,diagnostic_mod};
    for(int i=0;i<6;i++){lua_pushcfunction(L,f[i]);lua_setglobal(L,names[i]);}
    lua_pushinteger(L,2);lua_pushcclosure(L,diagnostic_log,1);lua_setglobal(L,"WriteGsLog");lua_pushinteger(L,3);lua_pushcclosure(L,diagnostic_log,1);lua_setglobal(L,"print");
    luaopen_table(L);lua_setglobal(L,"table");luaopen_string(L);lua_getfield(L,-1,"gsub");lua_setglobal(L,"gsub");lua_pop(L,1);return 0;
}
EXPORT int event_lua_diagnostic_prepare(event_lua *r,const unsigned char *s,size_t n,diagnostic_callback cb,void *ctx){
    if(!r||r->active||!s||!cb||n>65536||r->initialized!=1)return -1;
    lua_getfield(r->L,LUA_REGISTRYINDEX,"owned_diagnostic");int exists=!lua_isnil(r->L,-1);lua_pop(r->L,1);if(exists)return -1;
    diagnostic_state *d=lua_newuserdatauv(r->L,sizeof *d,0);memset(d,0,sizeof *d);d->call=cb;d->context=ctx;lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_diagnostic");
    int status=protected_call(r,diagnostic_environment);if(status)return status;
    status=luaL_loadbufferx(r->L,(const char *)s,n,"@verified-existing-center-diagnostics","t");
    if(status==LUA_OK){r->remaining=r->budget;lua_sethook(r->L,hook,LUA_MASKCOUNT,100);status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);}
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);d->ready=status==LUA_OK;return status;
}
static int diagnostic_fire_call(lua_State *L){
    lua_pushinteger(L,0);lua_setglobal(L,"PlayerIndex");lua_pushinteger(L,0);lua_setglobal(L,"PlayerId");lua_pushinteger(L,-1);lua_setglobal(L,"SubWorld");
    lua_getglobal(L,"fire_event");lua_pushliteral(L,"event_server_time");lua_pushinteger(L,5);lua_pushinteger(L,0);lua_call(L,3,0);return 0;
}
EXPORT int event_lua_diagnostic_fire(event_lua *r){if(!r||r->active||r->diagnostic_completed==INT32_MAX)return -1;
    diagnostic_state *d=diagnostic(r->L);if(!d||!d->ready||d->fire)return -1;d->fire=1;int status=protected_call(r,diagnostic_fire_call);d->fire=0;if(status==LUA_OK)r->diagnostic_completed++;return status;}
EXPORT int event_lua_diagnostic_show(event_lua *r,int kind){
    if(!r||!r->active||(kind!=1&&kind!=2))return -1;
    diagnostic_state *d=diagnostic(r->L);if(!d||!d->fire||!d->send||d->show)return -1;
    int top=lua_gettop(r->L);d->show=1;
    /* Same no-Player caller context, source two-global copy; no budget reset. */
    lua_pushinteger(r->L,0);lua_setglobal(r->L,"PlayerIndex");lua_pushinteger(r->L,-1);lua_setglobal(r->L,"SubWorld");
    lua_getglobal(r->L,kind==1?"show_event":"show_isolate");int status=lua_pcall(r->L,0,0,0);
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,top);d->show=0;return status;
}
