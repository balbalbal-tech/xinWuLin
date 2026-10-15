/* NEW optional definitions-only profile, reusing the project's official Lua
   5.5.1 allocator/budget/protected-callback design. No original GS execution. */
#include <stdint.h>
#include <stdlib.h>
#include <string.h>
#include <stdio.h>
#include <math.h>
#include "lua.h"
#include "lauxlib.h"
#include "lualib.h"
#if defined(_WIN32)
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif
typedef int (*event_callback)(void *,int,const unsigned char *,size_t,int32_t,int64_t *);
typedef struct {
    lua_State *L; event_callback callback; void *context;
    size_t used,limit; int active,loaded,initialized,budget,remaining;
    const char *lookup; int32_t fields[7]; char error[512];
} event_lua;
static event_lua *owner(lua_State *L){return *(event_lua **)lua_getextraspace(L);}
static void *allocate(void *ud,void *ptr,size_t old,size_t size){
    event_lua *r=ud;if(!ptr)old=0;
    if(!size){free(ptr);r->used-=old;return NULL;}
    if(size>r->limit||r->used-old>r->limit-size)return NULL;
    void *p=realloc(ptr,size);if(p)r->used=r->used-old+size;return p;
}
static void hook(lua_State *L,lua_Debug *ar){(void)ar;event_lua *r=owner(L);r->remaining-=100;if(r->remaining<=0)luaL_error(L,"event_instruction_budget");}
static void capture(event_lua *r,int status){const char *s=lua_type(r->L,-1)==LUA_TSTRING?lua_tostring(r->L,-1):"non_string_error";snprintf(r->error,sizeof r->error,"lua_status_%d: %.460s",status,s);}
static int unknown(lua_State *L){return luaL_error(L,"event_unsupported_global: %s",lua_tostring(L,2));}
static int next_pair(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_settop(L,2);if(lua_next(L,1))return 2;return 0;}
static int table_pairs(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_pushcfunction(L,next_pair);lua_pushvalue(L,1);lua_pushnil(L);return 3;}
static int value_type(lua_State *L){luaL_checkany(L,1);lua_pushstring(L,luaL_typename(L,1));return 1;}
static int table_meta(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);luaL_checktype(L,2,LUA_TTABLE);lua_settop(L,2);lua_setmetatable(L,1);return 1;}
static int minimum(lua_State *L){lua_Number a=luaL_checknumber(L,1),b=luaL_checknumber(L,2);lua_pushnumber(L,a<b?a:b);return 1;}
static int team_event(lua_State *L){
    size_t n;const char *s=luaL_checklstring(L,1,&n);
    if(!n||n>122||memchr(s,0,n))return luaL_error(L,"event_team_name_domain");
    /* d6f1ac's fixed TEAM_ prefix in the admitted, nontruncated name domain. */
    lua_pushliteral(L,"TEAM_");lua_pushlstring(L,s,n);lua_concat(L,2);return 1;
}
static int host_call(lua_State *L){
    event_lua *r=owner(L);if(!r->active)return luaL_error(L,"event_missing_initialization_context");
    int op=(int)lua_tointeger(L,lua_upvalueindex(1));
    size_t n=0;const unsigned char *s=NULL;int32_t count=0;int64_t result=0;
    if(op==4){if(lua_gettop(L)!=0)return luaL_error(L,"event_time_arguments");}
    else {
        if(lua_gettop(L)!=(op==3?2:1)||lua_type(L,1)!=LUA_TSTRING)return luaL_error(L,"event_api_arguments");
        s=(const unsigned char *)lua_tolstring(L,1,&n);
        if(!n||n>127||memchr(s,0,n))return luaL_error(L,"event_name_domain");
        if(op==3){lua_Number v=luaL_checknumber(L,2);if(!isfinite(v)||v<0||v>INT32_MAX||floor(v)!=v)return luaL_error(L,"event_watch_count_domain");count=(int32_t)v;}
    }
    /* Managed callback returns before any Lua API/error operation; no longjmp
       crosses managed frames. Every registered API has a real owner effect. */
    int status=r->callback(r->context,op,s,n,count,&result);
    if(status)return luaL_error(L,"event_host_failed_%d",status);
    if(result>9007199254740991LL||result< -9007199254740991LL)return luaL_error(L,"event_number_domain");
    if((op==1||op==2)&&result<=0)return luaL_error(L,"event_registration_rejected");
    lua_pushnumber(L,(lua_Number)result);return 1;
}
static int initialize_environment(lua_State *L){
    const char *names[]={"DefineEvent","DefPlayerEventSwitch","SetEventWatchCount","GetTime"};
    for(int i=0;i<4;i++){lua_pushinteger(L,i+1);lua_pushcclosure(L,host_call,1);lua_setglobal(L,names[i]);}
    lua_pushcfunction(L,table_pairs);lua_setglobal(L,"pairs");
    lua_pushcfunction(L,value_type);lua_setglobal(L,"type");
    lua_pushcfunction(L,table_meta);lua_setglobal(L,"setmetatable");
    lua_pushcfunction(L,minimum);lua_setglobal(L,"min");
    lua_pushcfunction(L,team_event);lua_setglobal(L,"TeamEvent");
    luaopen_string(L);lua_getfield(L,-1,"sub");lua_setglobal(L,"strsub");lua_pop(L,1);
    lua_pushliteral(L,"");lua_pushnil(L);lua_setmetatable(L,-2);lua_pop(L,1);
    /* No io/os/package/debug/load/Include/cross-VM executor or event Fire API. */
    lua_pushglobaltable(L);lua_newtable(L);lua_pushcfunction(L,unknown);lua_setfield(L,-2,"__index");lua_setmetatable(L,-2);lua_pop(L,1);
    return 0;
}
EXPORT int event_lua_api_version(void){return 1;}
EXPORT event_lua *event_lua_create(event_callback callback,void *context,size_t limit,int budget){
    if(!callback||limit<65536||limit>16777216||budget<100||budget>10000000)return NULL;
    event_lua *r=calloc(1,sizeof *r);if(!r)return NULL;r->callback=callback;r->context=context;r->limit=limit;r->budget=budget;
    r->L=lua_newstate(allocate,r,0);if(!r->L){free(r);return NULL;}*(event_lua **)lua_getextraspace(r->L)=r;
    lua_pushcfunction(r->L,initialize_environment);if(lua_pcall(r->L,0,0,0)!=LUA_OK){lua_close(r->L);free(r);return NULL;}return r;
}
EXPORT int event_lua_load(event_lua *r,const unsigned char *source,size_t length){
    if(!r||r->active||r->loaded||!source||length>65536)return -1;
    r->loaded=-1;r->error[0]=0;
    int status=luaL_loadbufferx(r->L,(const char *)source,length,"@verified-event-definitions","t");
    if(status==LUA_OK){r->remaining=r->budget;lua_sethook(r->L,hook,LUA_MASKCOUNT,100);status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);}
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);r->loaded=status==LUA_OK?1:-1;return status;
}
static int invoke_initialize(lua_State *L){lua_getglobal(L,"__initialize_event_definitions");if(!lua_isfunction(L,-1))return luaL_error(L,"event_missing_entry");lua_call(L,0,0);return 0;}
static int protected_call(event_lua *r,lua_CFunction fn){
    r->error[0]=0;r->active=1;r->remaining=r->budget;
    lua_pushcfunction(r->L,fn);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);
    int status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);r->active=0;return status;
}
EXPORT int event_lua_initialize(event_lua *r){
    if(!r||r->active||r->loaded!=1||r->initialized)return -1;
    r->initialized=-1;int status=protected_call(r,invoke_initialize);if(status==LUA_OK)r->initialized=1;return status;
}
static int inspect_definition(lua_State *L){
    event_lua *r=owner(L);lua_getglobal(L,"EventImpl");lua_getfield(L,-1,"events");lua_getfield(L,-1,r->lookup);
    if(!lua_istable(L,-1))return luaL_error(L,"event_definition_missing");
    const char *keys[]={"nid","nkey","trigger_by_team","player_event_switch_type","nwatch"};
    for(int i=0;i<5;i++){
        lua_getfield(L,-1,keys[i]);lua_Number v=luaL_checknumber(L,-1);
        if(!isfinite(v)||v<INT32_MIN||v>INT32_MAX||floor(v)!=v)return luaL_error(L,"event_field_domain");
        r->fields[i]=(int32_t)v;lua_pop(L,1);
    }
    lua_getfield(L,-1,"handler");r->fields[5]=lua_istable(L,-1);lua_pop(L,1);
    lua_getfield(L,-1,"data_convert_func");r->fields[6]=lua_isfunction(L,-1);lua_pop(L,1);return 0;
}
EXPORT int event_lua_inspect(event_lua *r,const char *name,int32_t *fields){
    if(!r||r->active||r->initialized!=1||!name||!fields||strlen(name)>127)return -1;
    r->lookup=name;int status=protected_call(r,inspect_definition);r->lookup=NULL;
    if(status==LUA_OK)memcpy(fields,r->fields,sizeof r->fields);
    return status;
}
EXPORT const char *event_lua_error(event_lua *r){return r?r->error:"invalid_event_runtime";}
EXPORT void event_lua_close(event_lua *r){if(r){lua_close(r->L);free(r);}}

/* Optional registration-only extension. The caller supplies a verified support
   module; normal definitions initialization and old exports remain unchanged. */
static int array_length(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_pushinteger(L,(lua_Integer)lua_rawlen(L,1));return 1;}
static int watch_environment(lua_State *L){
    lua_pushcfunction(L,array_length);lua_setglobal(L,"getn");
    luaopen_table(L);lua_getfield(L,-1,"insert");lua_setglobal(L,"tinsert");lua_pop(L,1);
    luaopen_string(L);lua_getfield(L,-1,"len");lua_setglobal(L,"strlen");lua_getfield(L,-1,"format");lua_setglobal(L,"format");lua_pop(L,1);
    lua_pushliteral(L,"");lua_pushnil(L);lua_setmetatable(L,-2);lua_pop(L,1);
    return 0;
}
EXPORT int event_lua_watch_support(event_lua *r,const unsigned char *source,size_t length){
    if(!r||r->active||r->initialized!=1||!source||length>65536)return -1;
    int status=protected_call(r,watch_environment);if(status!=LUA_OK)return status;
    status=luaL_loadbufferx(r->L,(const char *)source,length,"@verified-event-watch-support","t");
    if(status==LUA_OK){r->remaining=r->budget;lua_sethook(r->L,hook,LUA_MASKCOUNT,100);status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);}
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);return status;
}
/* Additional per-call arguments stay on the stack; this protected trampoline
   cannot retain a caller's temporary pointer across a returned native call. */
static int register_watch(lua_State *L){
    lua_getglobal(L,"EventImpl");lua_getfield(L,-1,"watch_event");lua_pushvalue(L,-2);
    lua_pushvalue(L,1);lua_pushvalue(L,2);lua_pushvalue(L,3);lua_newtable(L);
    if(lua_toboolean(L,4)){lua_pushvalue(L,5);lua_rawseti(L,-2,1);}
    lua_call(L,5,1);
    if(lua_type(L,-1)!=LUA_TNUMBER||lua_tointeger(L,-1)!=1)return luaL_error(L,"event_watch_registration_rejected");
    return 0;
}
EXPORT int event_lua_register_watch(event_lua *r,const char *event,const char *file,const char *fn,int has,int parameter){
    if(!r||r->active||r->initialized!=1||!event||!file||!fn||strlen(event)>127||strlen(file)>255||strlen(fn)>127||(has!=0&&has!=1))return -1;
    r->error[0]=0;r->active=1;r->remaining=r->budget;
    lua_pushcfunction(r->L,register_watch);lua_pushstring(r->L,event);lua_pushstring(r->L,file);lua_pushstring(r->L,fn);lua_pushboolean(r->L,has);lua_pushinteger(r->L,parameter);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,5,0,0);lua_sethook(r->L,NULL,0,0);
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);r->active=0;return status;
}
static int inspect_watch(lua_State *L){
    lua_getglobal(L,"EventImpl");lua_getfield(L,-1,"events");lua_pushvalue(L,1);lua_gettable(L,-2);
    lua_getfield(L,-1,"nwatch");lua_Integer count=luaL_checkinteger(L,-1);lua_pop(L,1);
    lua_getfield(L,-1,"handler");luaL_checktype(L,-1,LUA_TTABLE);
    if(lua_rawlen(L,-1)!=1||count!=1)return luaL_error(L,"event_armory_watch_domain");
    lua_rawgeti(L,-1,1);lua_getfield(L,-1,"file");lua_getfield(L,-2,"func");lua_getfield(L,-3,"para");
    luaL_checktype(L,-1,LUA_TTABLE);size_t n=lua_rawlen(L,-1);
    if(n>1)return luaL_error(L,"event_armory_parameter_domain");
    lua_Integer parameter=0;
    if(n){lua_rawgeti(L,-1,1);parameter=luaL_checkinteger(L,-1);lua_pop(L,1);if(parameter<INT32_MIN||parameter>INT32_MAX)return luaL_error(L,"event_armory_parameter_range");}
    lua_pop(L,1); /* file and function strings are the two result prefixes. */
    lua_pushinteger(L,count);lua_pushinteger(L,(lua_Integer)n);lua_pushinteger(L,parameter);return 5;
}
EXPORT int event_lua_inspect_watch(event_lua *r,const char *event,char *file256,char *fn128,int32_t *fields3){
    if(!r||r->active||r->initialized!=1||!event||strlen(event)>127||!file256||!fn128||!fields3)return -1;
    r->error[0]=0;r->active=1;r->remaining=r->budget;
    lua_pushcfunction(r->L,inspect_watch);lua_pushstring(r->L,event);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);
    int status=lua_pcall(r->L,1,5,0);lua_sethook(r->L,NULL,0,0);
    if(status==LUA_OK){
        size_t a=0,b=0;const char *file=lua_tolstring(r->L,1,&a),*fn=lua_tolstring(r->L,2,&b);
        if(!file||!fn||a>255||b>127){status=-1;snprintf(r->error,sizeof r->error,"event_armory_target_domain");}
        else {memset(file256,0,256);memset(fn128,0,128);memcpy(file256,file,a);memcpy(fn128,fn,b);for(int i=0;i<3;i++)fields3[i]=(int32_t)lua_tointeger(r->L,i+3);}
    } else capture(r,status);
    lua_settop(r->L,0);r->active=0;return status;
}
