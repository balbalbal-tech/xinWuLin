/* NEW typed two-VM registration adapter. No event business invocation/export. */
#include <stdint.h>
#include <stdlib.h>
#include <string.h>
#include <stdio.h>
#include "lua.h"
#include "lauxlib.h"
#include "lualib.h"
#if defined(_WIN32)
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif
typedef int (*watch_callback)(void *,const char *,size_t,const char *,size_t,const char *,size_t,int32_t,int32_t);
typedef struct {lua_State *L;watch_callback callback;void *context;size_t used,limit;int loaded,initialized,active,budget,remaining;char error[512];} armory_lua;
static armory_lua *owner(lua_State *L){return *(armory_lua **)lua_getextraspace(L);}
static void *allocate(void *ud,void *p,size_t old,size_t n){armory_lua *r=ud;if(!p)old=0;if(!n){free(p);r->used-=old;return NULL;}if(n>r->limit||r->used-old>r->limit-n)return NULL;void *q=realloc(p,n);if(q)r->used=r->used-old+n;return q;}
static void hook(lua_State *L,lua_Debug *ar){(void)ar;armory_lua *r=owner(L);r->remaining-=100;if(r->remaining<=0)luaL_error(L,"armory_instruction_budget");}
static void capture(armory_lua *r,int status){const char *s=lua_type(r->L,-1)==LUA_TSTRING?lua_tostring(r->L,-1):"non_string_error";snprintf(r->error,sizeof r->error,"lua_status_%d: %.460s",status,s);}
static int unknown(lua_State *L){
    const char *s=lua_tostring(L,2);
    /* These are absent declarations in the verified armory module. Returning
       nil only for this fixed read set preserves its optional callback scan. */
    const char *absent[]={"on_event_player_login","on_event_player_logout","on_event_daily_clear","on_event_weekly_clear","on_event_monthly_clear","t_isolate_task_list"};
    if(s)for(size_t i=0;i<sizeof absent/sizeof absent[0];i++)if(!strcmp(s,absent[i])){lua_pushnil(L);return 1;}
    return luaL_error(L,"armory_unsupported_global: %s",s?s:"<non-string>");
}
static int next_pair(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_settop(L,2);return lua_next(L,1)?2:0;}
static int pairs_fn(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_pushcfunction(L,next_pair);lua_pushvalue(L,1);lua_pushnil(L);return 3;}
static int type_fn(lua_State *L){luaL_checkany(L,1);lua_pushstring(L,luaL_typename(L,1));return 1;}
static int meta_fn(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);luaL_checktype(L,2,LUA_TTABLE);lua_settop(L,2);lua_setmetatable(L,1);return 1;}
static int length_fn(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_pushinteger(L,(lua_Integer)lua_rawlen(L,1));return 1;}
static int error_fn(lua_State *L){return luaL_error(L,"armory_source_error: %s",luaL_checkstring(L,1));}
static int assert_fn(lua_State *L){if(!lua_toboolean(L,1))return luaL_error(L,"armory_source_assert");return lua_gettop(L);}
static int watch_fn(lua_State *L){
    armory_lua *r=owner(L);if(!r->active)return luaL_error(L,"armory_registration_phase");
    int n=lua_gettop(L);if(n<3||n>4)return luaL_error(L,"armory_watch_argument_count");
    size_t el,fl,nl;const char *e=luaL_checklstring(L,1,&el),*f=luaL_checklstring(L,2,&fl),*fn=luaL_checklstring(L,3,&nl);
    if(!el||el>127||!fl||fl>255||!nl||nl>127||memchr(e,0,el)||memchr(f,0,fl)||memchr(fn,0,nl))return luaL_error(L,"armory_watch_string_domain");
    lua_Integer parameter=n==4?luaL_checkinteger(L,4):0;if(parameter<INT32_MIN||parameter>INT32_MAX)return luaL_error(L,"armory_watch_parameter_domain");
    /* The target function must be a real function in this currently executing
       VM. We never manufacture a successful callback token for a missing VM. */
    lua_getglobal(L,fn);if(!lua_isfunction(L,-1))return luaL_error(L,"armory_target_function_missing");lua_pop(L,1);
    int status=r->callback(r->context,e,el,f,fl,fn,nl,n==4,(int32_t)parameter);
    if(status)return luaL_error(L,"armory_route_failed_%d",status);
    lua_pushinteger(L,1);return 1;
}
static int environment(lua_State *L){
    const char *names[]={"pairs","type","setmetatable","getn","error","assert","WatchEvent"};
    lua_CFunction fns[]={pairs_fn,type_fn,meta_fn,length_fn,error_fn,assert_fn,watch_fn};
    for(int i=0;i<7;i++){lua_pushcfunction(L,fns[i]);lua_setglobal(L,names[i]);}
    luaopen_table(L);lua_getfield(L,-1,"insert");lua_setglobal(L,"tinsert");lua_getfield(L,-1,"unpack");lua_setglobal(L,"unpack");lua_pop(L,1);
    luaopen_string(L);lua_getfield(L,-1,"format");lua_setglobal(L,"format");lua_pop(L,1);
    lua_pushliteral(L,"");lua_pushnil(L);lua_setmetatable(L,-2);lua_pop(L,1);
    lua_pushglobaltable(L);lua_newtable(L);lua_pushcfunction(L,unknown);lua_setfield(L,-2,"__index");lua_setmetatable(L,-2);lua_pop(L,1);return 0;
}
EXPORT int armory_watch_api_version(void){return 1;}
EXPORT armory_lua *armory_watch_create(watch_callback cb,void *context,size_t limit,int budget){
    if(!cb||limit<65536||limit>16777216||budget<100||budget>10000000)return NULL;
    armory_lua *r=calloc(1,sizeof *r);if(!r)return NULL;r->callback=cb;r->context=context;r->limit=limit;r->budget=budget;
    r->L=lua_newstate(allocate,r,0);if(!r->L){free(r);return NULL;}*(armory_lua **)lua_getextraspace(r->L)=r;
    lua_pushcfunction(r->L,environment);if(lua_pcall(r->L,0,0,0)!=LUA_OK){lua_close(r->L);free(r);return NULL;}return r;
}
EXPORT int armory_watch_load(armory_lua *r,const unsigned char *source,size_t length){
    if(!r||r->active||r->loaded||!source||length>65536)return -1;
    r->loaded=-1;
    int status=luaL_loadbufferx(r->L,(const char *)source,length,"@verified-armory-registration","t");
    if(status==LUA_OK){r->remaining=r->budget;lua_sethook(r->L,hook,LUA_MASKCOUNT,100);status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);}
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);r->loaded=status==LUA_OK?1:-1;return status;
}
static int initialize(lua_State *L){lua_getglobal(L,"__prepare_armory_watchers");lua_call(L,0,0);return 0;}
EXPORT int armory_watch_initialize(armory_lua *r){
    if(!r||r->active||r->loaded!=1||r->initialized)return -1;
    r->initialized=-1;r->active=1;r->remaining=r->budget;r->error[0]=0;
    lua_pushcfunction(r->L,initialize);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);r->active=0;if(status==LUA_OK)r->initialized=1;return status;
}
static int inspect(lua_State *L){
    lua_getglobal(L,"IsolateTaskManager");lua_getfield(L,-1,"container");if(!lua_isnil(L,-1))return luaL_error(L,"armory_task_container_domain");lua_settop(L,0);
    lua_getglobal(L,"BatchWatchListMgr");lua_getfield(L,-1,"list");if(lua_rawlen(L,-1)!=1)return luaL_error(L,"armory_batch_count");lua_rawgeti(L,-1,1);lua_getfield(L,-1,"has_add_watch");if(lua_tointeger(L,-1)!=1)return luaL_error(L,"armory_batch_not_registered");lua_pop(L,1);
    lua_getfield(L,-1,"list");if(lua_rawlen(L,-1)!=1)return luaL_error(L,"armory_batch_rows");lua_rawgeti(L,-1,1);
    lua_rawgeti(L,-1,4);lua_getglobal(L,"on_event_server_start");if(!lua_isfunction(L,-1)||!lua_rawequal(L,-1,-2))return luaL_error(L,"armory_callback_reference_changed");lua_pop(L,2);
    lua_rawgeti(L,-1,3);lua_getglobal(L,"_isolate_sys_batch_watch_list_elem_handler");if(!lua_rawequal(L,-1,-2))return luaL_error(L,"armory_dispatch_reference_changed");lua_pop(L,2);
    lua_rawgeti(L,-1,2);lua_rawgeti(L,-1,1);if(lua_tointeger(L,-1)!=1)return luaL_error(L,"armory_batch_parameter_changed");
    return 0;
}
EXPORT int armory_watch_inspect(armory_lua *r){
    if(!r||r->active||r->initialized!=1)return -1;
    r->remaining=r->budget;r->error[0]=0;
    lua_pushcfunction(r->L,inspect);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);return status;
}
EXPORT const char *armory_watch_error(armory_lua *r){return r?r->error:"invalid_armory_runtime";}
EXPORT void armory_watch_close(armory_lua *r){if(r){lua_close(r->L);free(r);}}
