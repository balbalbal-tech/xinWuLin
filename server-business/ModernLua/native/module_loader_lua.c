/* Fixed-source construction adapter, Lua 4 dynamic module lookup on Lua 5.5.
   Finite optional execution adapters are included below and require actual owners. */
#include "lua.h"
#include "lauxlib.h"
#include "lualib.h"
#include <stdint.h>
#include <stdlib.h>
#include <string.h>
#include <stdio.h>
#include <math.h>
#include <limits.h>
#ifdef _WIN32
#define API __declspec(dllexport)
#else
#define API __attribute__((visibility("default")))
#endif
#define MODULES 128
#define VISITED 256
#define SOURCE_LIMIT 524288
/* Source callback: exact allowlisted bytes. Date callback returns real local yyyyMMdd; formatting preserves the requested year width. */
typedef int (*source_fn)(void*,const char*,size_t,unsigned char*,size_t,size_t*);
typedef int (*date_fn)(void*,int64_t*,int32_t*,int32_t*);
typedef int (*global_fn)(void*,int,int32_t,int32_t,int32_t*);
typedef struct {uint32_t hash;char path[512];int table,status,dependencies[MODULES],count;uint32_t seen[VISITED];int nseen;} module;
typedef struct {lua_State *L;module modules[MODULES];int count,current,fallback,active,remaining,failed;size_t bytes,limit;source_fn source;date_fn date;global_fn global;void *context;char error[1024];} loader;
static loader *owner(lua_State *L){return *(loader**)lua_getextraspace(L);}
static uint32_t path_hash(const char *s){uint32_t h=0;for(uint32_t i=0;s[i];i++){unsigned char b=(unsigned char)s[i];if(b>='A'&&b<='Z')b+=32;else if(b=='/')b='\\';uint32_t x=h+(uint32_t)((int32_t)(int8_t)b*(int32_t)(i+1));if(x>=0x8000000bu)x-=0x8000000bu;h=0u-x*17u;}return h^0x12345678u;}
static void *alloc_fn(void *ud,void *p,size_t old,size_t n){loader*r=ud;if(!p)old=0;if(!n){free(p);r->bytes-=old;return NULL;}if(n>r->limit||r->bytes-old>r->limit-n)return NULL;void*q=realloc(p,n);if(q)r->bytes=r->bytes-old+n;return q;}
static void hook(lua_State*L,lua_Debug*a){(void)a;loader*r=owner(L);r->remaining-=100;if(r->remaining<=0)luaL_error(L,"module_instruction_budget");}
static void fail_text(loader*r,const char*stage){const char*s=lua_tostring(r->L,-1);snprintf(r->error,sizeof r->error,"%s: %.950s",stage,s?s:"non-string Lua error");}
static int raw_lookup(lua_State *L,int id,int key){loader*r=owner(L);lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[id].table);lua_pushvalue(L,key);lua_rawget(L,-2);lua_remove(L,-2);return !lua_isnil(L,-1);}
/* F9287C: module, module0 only on first root, then import DFS in insertion order. */
static int find_value(lua_State*L,int id,int key,int first,int depth){loader*r=owner(L);if(depth>MODULES)return luaL_error(L,"module_graph_depth");if(raw_lookup(L,id,key))return id;lua_pop(L,1);if(first&&id!=0){if(raw_lookup(L,0,key))return 0;lua_pop(L,1);}module*m=&r->modules[id];for(int i=0;i<m->count;i++){int found=find_value(L,m->dependencies[i],key,0,depth+1);if(found>=0)return found;}return -1;}
static int environment_get(lua_State*L){loader*r=owner(L);int found=find_value(L,r->current,2,1,0);if(found<0&&r->fallback>0&&r->fallback!=r->current)found=find_value(L,r->fallback,2,1,0);if(found<0){lua_pushnil(L);return 1;}if(found!=0&&found!=r->current){lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[r->current].table);lua_pushvalue(L,2);lua_pushvalue(L,-3);lua_rawset(L,-3);lua_pop(L,1);}return 1;}
static int environment_set(lua_State*L){loader*r=owner(L);lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[r->current].table);lua_pushvalue(L,2);lua_pushvalue(L,3);lua_rawset(L,-3);return 0;}
static int reachable(loader*r,int from,int target,int depth){if(from==target)return 1;if(depth>MODULES)return 1;module*m=&r->modules[from];for(int i=0;i<m->count;i++)if(reachable(r,m->dependencies[i],target,depth+1))return 1;return 0;}
static int execute_source(lua_State*L,const char*path){loader*r=owner(L);unsigned char*b=malloc(SOURCE_LIMIT);if(!b)return luaL_error(L,"module_source_allocation");size_t n=0;int status=r->source(r->context,path,strlen(path),b,SOURCE_LIMIT,&n);if(status||n>SOURCE_LIMIT){free(b);return luaL_error(L,"module_source_unavailable: %s",path);}/* F65258..F65263: real zero-byte source is successful without execution. */if(!n){free(b);return 0;}status=luaL_loadbufferx(L,(const char*)b,n,path,"t");free(b);if(status)return lua_error(L);lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");if(!lua_setupvalue(L,-2,1))return luaL_error(L,"module_environment_missing");lua_call(L,0,0);return 0;}
static int execute_root(lua_State*L){return execute_source(L,owner(L)->modules[owner(L)->current].path);}
static int load_root(lua_State*L,const char*path){loader*r=owner(L);uint32_t h=path_hash(path);for(int i=1;i<r->count;i++)if(r->modules[i].hash==h){if(r->modules[i].status<0)return luaL_error(L,"module_failed_cache_closed");return i;}if(r->count>=MODULES)return luaL_error(L,"module_capacity");int id=r->count++;module*m=&r->modules[id];m->hash=h;snprintf(m->path,sizeof m->path,"%s",path);m->seen[m->nseen++]=h;lua_newtable(L);lua_pushstring(L,path);lua_setfield(L,-2,"CALL_SCRIPT_NAME");m->table=luaL_ref(L,LUA_REGISTRYINDEX);int prior=r->current,prior_fallback=r->fallback;r->current=id;if(r->fallback<0)r->fallback=id;lua_pushcfunction(L,execute_root);int status=lua_pcall(L,0,0,0);r->current=prior;r->fallback=prior_fallback;m->status=status? -1:1;if(status)return lua_error(L);return id;}
static const char*path_arg(lua_State*L,char*copy,int lower){size_t n;const char*s=luaL_checklstring(L,1,&n);if(lua_gettop(L)!=1||!n||memchr(s,0,n))luaL_error(L,"module_path_domain");if(n>511)n=511;memcpy(copy,s,n);copy[n]=0;if(lower)for(size_t i=0;i<n;i++)if(copy[i]>='A'&&copy[i]<='Z')copy[i]+=32;return copy;}
static int include_fn(lua_State*L){
 /* E3B0DE: reject missing/non-string-convertible or C-empty first argument
    with zero results, before parent/hash/seen/source observations. */
 if(lua_gettop(L)<1||!lua_isstring(L,1))return 0;
 const char*input=lua_tolstring(L,1,NULL);if(!input||!input[0])return 0;
 loader*r=owner(L);char path[512];path_arg(L,path,1);module*m=&r->modules[r->current];uint32_t h=path_hash(path);for(int i=0;i<m->nseen;i++)if(m->seen[i]==h)return 0;if(m->nseen>=VISITED)return luaL_error(L,"include_capacity");m->seen[m->nseen++]=h;/* Sticky before source read/execution, including errors. */return execute_source(L,path);}
static int import_fn(lua_State*L){loader*r=owner(L);char path[512];path_arg(L,path,0);int caller=r->current,target=load_root(L,path);if(target==caller||reachable(r,target,caller,0))return luaL_error(L,"import_cycle_rejected");module*m=&r->modules[caller];for(int i=0;i<m->count;i++)if(m->dependencies[i]==target)return 0;if(m->count>=MODULES)return luaL_error(L,"import_capacity");m->dependencies[m->count++]=target;return 0;}
static int date_call(lua_State*L){
 loader*r=owner(L);if(lua_gettop(L)!=1)return luaL_error(L,"construction_date_format_unsupported");
 size_t n=0;const char*format=luaL_checklstring(L,1,&n);int full=n==6&&!memcmp(format,"%Y%m%d",6), seconds=n==2&&!memcmp(format,"%S",2), weekday=n==2&&!memcmp(format,"%w",2), month=n==2&&!memcmp(format,"%m",2), yearmonth=n==4&&!memcmp(format,"%Y%m",4);
 if(!full&&!seconds&&!weekday&&!month&&!yearmonth&&(n!=6||memcmp(format,"%y%m%d",6)))return luaL_error(L,"construction_date_format_unsupported");
 int64_t value=0;int32_t second=0,weekDay=0;if(r->date(r->context,&value,&second,&weekDay)||value<10101||value>99991231||second<0||second>59||weekDay<0||weekDay>6)return luaL_error(L,"construction_date_failed");
 char b[9];int width=weekday?1:(seconds||month)?2:full?8:6;if(month)value=(value/100)%100;else if(yearmonth)value/=100;else if(weekday)value=weekDay;else if(seconds)value=second;else if(!full)value%=1000000;
 snprintf(b,sizeof b,"%0*lld",width,(long long)value);lua_pushlstring(L,b,(size_t)width);return 1;
}
/* cvttsd2si I32 result, including the original indefinite INT_MIN result. */
static int32_t source_i32(lua_State*L,int index){double n=lua_tonumber(L,index);if(!isfinite(n)||n>=2147483648.0||n< -2147483648.0)return INT32_MIN;return (int32_t)n;}
static int get_global_value(lua_State*L){loader*r=owner(L);int32_t key=source_i32(L,1),result=0;if(lua_gettop(L)>0&&key>=1&&key<=5000){if(r->global(r->context,0,key,0,&result))return luaL_error(L,"construction_global_owner_closed");}lua_pushnumber(L,(lua_Number)result);return 1;}
static int set_global_value(lua_State*L){loader*r=owner(L);if(lua_gettop(L)<2)return 0;int32_t key=source_i32(L,1),value=source_i32(L,2),result=0;if(key>=1&&key<=5000&&r->global(r->context,1,key,value,&result))return luaL_error(L,"construction_global_owner_closed");return 0;}
static int getn(lua_State*L){luaL_checktype(L,1,LUA_TTABLE);lua_getfield(L,1,"n");if(lua_isnumber(L,-1))return 1;lua_pop(L,1);lua_pushinteger(L,(lua_Integer)lua_rawlen(L,1));return 1;}
static void alias(lua_State*L,const char*table,const char*field,const char*name){lua_getglobal(L,table);lua_getfield(L,-1,field);lua_setglobal(L,name);lua_pop(L,1);}
static int prepare(lua_State*L){loader*r=owner(L);luaL_requiref(L,"_G",luaopen_base,1);lua_pop(L,1);luaL_requiref(L,"table",luaopen_table,1);lua_pop(L,1);luaL_requiref(L,"string",luaopen_string,1);lua_pop(L,1);luaL_requiref(L,"math",luaopen_math,1);lua_pop(L,1);
 const char*names[]={"strsub","strlen","strfind","format","gsub","strbyte","strchar"},*fields[]={"sub","len","find","format","gsub","byte","char"};for(int i=0;i<7;i++)alias(L,"string",fields[i],names[i]);
 alias(L,"table","insert","tinsert");alias(L,"table","remove","tremove");alias(L,"table","sort","sort");alias(L,"table","unpack","unpack");alias(L,"math","floor","floor");alias(L,"math","fmod","mod");alias(L,"math","ceil","ceil");alias(L,"math","abs","abs");alias(L,"math","sqrt","sqrt");alias(L,"math","min","min");alias(L,"math","max","max");
 lua_pushcfunction(L,getn);lua_setglobal(L,"getn");lua_pushcfunction(L,include_fn);lua_setglobal(L,"Include");lua_pushcfunction(L,import_fn);lua_setglobal(L,"Import");lua_pushcfunction(L,date_call);lua_setglobal(L,"date");
 lua_pushcfunction(L,get_global_value);lua_setglobal(L,"GetGlbValue");lua_pushcfunction(L,set_global_value);lua_setglobal(L,"SetGlbValue");
 /* No filesystem/dynamic-code escape hatches in this finite source loader. */
 const char*blocked[]={"dofile","loadfile","load","collectgarbage"};for(int i=0;i<4;i++){lua_pushnil(L);lua_setglobal(L,blocked[i]);}
 lua_pushglobaltable(L);r->modules[0].table=luaL_ref(L,LUA_REGISTRYINDEX);r->modules[0].status=1;
 lua_newtable(L);lua_newtable(L);lua_pushcfunction(L,environment_get);lua_setfield(L,-2,"__index");lua_pushcfunction(L,environment_set);lua_setfield(L,-2,"__newindex");lua_setmetatable(L,-2);lua_setfield(L,LUA_REGISTRYINDEX,"dynamic_environment");return 0;}
API loader*module_loader_create_local_ymd(source_fn source,date_fn date,global_fn global,void*context){if(!source||!date||!global)return NULL;loader*r=calloc(1,sizeof*r);if(!r)return NULL;r->source=source;r->date=date;r->global=global;r->context=context;r->limit=33554432;r->count=1;r->fallback=-1;r->L=lua_newstate(alloc_fn,r,0);if(!r->L){free(r);return NULL;}*(loader**)lua_getextraspace(r->L)=r;lua_pushcfunction(r->L,prepare);if(lua_pcall(r->L,0,0,0)){lua_close(r->L);free(r);return NULL;}return r;}
static int root_entry(lua_State*L){const char*p=luaL_checkstring(L,1);int id=load_root(L,p);lua_pushinteger(L,id);return 1;}
API int module_loader_load(loader*r,const char*path,int*id){if(!r||r->active||r->failed||!path||!id||!strlen(path)||strlen(path)>511)return -1;r->active=1;r->remaining=3000000;r->error[0]=0;r->fallback=-1;/* root creation installs fallback before actual execution below */lua_pushcfunction(r->L,root_entry);lua_pushstring(r->L,path);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,1,0);lua_sethook(r->L,NULL,0,0);if(status){fail_text(r,"construct");r->failed=1;}else *id=(int)lua_tointeger(r->L,-1);lua_settop(r->L,0);r->active=0;r->fallback=-1;return status;}
API const char*module_loader_error(loader*r){return r?r->error:"module_loader_null";}
API int module_loader_count(loader*r){return r?r->count-1:-1;}
API void module_loader_close(loader*r){if(r&&!r->active){lua_close(r->L);free(r);}}

#include "module_loader_ini.inc"

/* Actual function references for cross-VM registration. These entry points
   perform dynamic-module lookup and identity validation, never call a handler. */
static int capture_function_entry(lua_State *L){
    int module_id=(int)luaL_checkinteger(L,1);const char *name=luaL_checkstring(L,2);
    lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");lua_pushvalue(L,2);lua_gettable(L,-2);lua_remove(L,-2);
    if(!lua_isfunction(L,-1)||lua_iscfunction(L,-1))return luaL_error(L,"module_lua_function_required");
    int fn=lua_gettop(L);lua_getfield(L,LUA_REGISTRYINDEX,"owned_function_references");
    if(lua_isnil(L,-1)){lua_pop(L,1);lua_newtable(L);lua_pushvalue(L,-1);lua_setfield(L,LUA_REGISTRYINDEX,"owned_function_references");}
    int table=lua_gettop(L);size_t count=lua_rawlen(L,table);if(count>=64)return luaL_error(L,"module_function_reference_capacity");
    lua_newtable(L);lua_pushinteger(L,module_id);lua_rawseti(L,-2,1);lua_pushstring(L,name);lua_rawseti(L,-2,2);lua_pushvalue(L,fn);lua_rawseti(L,-2,3);lua_rawseti(L,table,(lua_Integer)count+1);
    lua_pushinteger(L,(lua_Integer)count+1);return 1;
}
static int validate_function_entry(lua_State *L){
    int module_id=(int)luaL_checkinteger(L,1),reference=(int)luaL_checkinteger(L,3);const char *name=luaL_checkstring(L,2);
    lua_getfield(L,LUA_REGISTRYINDEX,"owned_function_references");luaL_checktype(L,-1,LUA_TTABLE);lua_rawgeti(L,-1,reference);luaL_checktype(L,-1,LUA_TTABLE);int record=lua_gettop(L);
    lua_rawgeti(L,record,1);if(luaL_checkinteger(L,-1)!=module_id)return luaL_error(L,"module_function_module_mismatch");lua_pop(L,1);
    lua_rawgeti(L,record,2);if(strcmp(luaL_checkstring(L,-1),name))return luaL_error(L,"module_function_name_mismatch");lua_pop(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");lua_pushvalue(L,2);lua_gettable(L,-2);lua_remove(L,-2);lua_rawgeti(L,record,3);
    if(!lua_isfunction(L,-1)||!lua_rawequal(L,-1,-2))return luaL_error(L,"module_function_reference_changed");
    return 0;
}
static int function_reference_call(loader*r,int module_id,const char*name,int reference,int*capture){
    if(!r||r->active||r->failed||module_id<=0||module_id>=r->count||r->modules[module_id].status!=1||!name||!strlen(name)||strlen(name)>127||(!capture&&reference<=0))return -1;
    int old_current=r->current,old_fallback=r->fallback;r->current=module_id;r->fallback=module_id;r->active=1;r->remaining=3000000;r->error[0]=0;
    lua_pushcfunction(r->L,capture?capture_function_entry:validate_function_entry);lua_pushinteger(r->L,module_id);lua_pushstring(r->L,name);if(!capture)lua_pushinteger(r->L,reference);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,capture?2:3,capture?1:0,0);lua_sethook(r->L,NULL,0,0);
    if(status)fail_text(r,"function reference");else if(capture)*capture=(int)lua_tointeger(r->L,-1);
    lua_settop(r->L,0);r->current=old_current;r->fallback=old_fallback;r->active=0;return status;
}
API int module_loader_capture_function(loader*r,int module_id,const char*name,int*reference){if(!reference)return -1;return function_reference_call(r,module_id,name,0,reference);}
API int module_loader_validate_function(loader*r,int module_id,const char*name,int reference){return function_reference_call(r,module_id,name,reference,NULL);}

/* Construction-only E3B51D / E3B60B no-Player branches. No current account is
   substituted. A live Player index remains unsupported until a real pool and
   runtime context are bound by a separate implementation. */
typedef int (*construction_player_fn)(void*,int);
typedef struct {construction_player_fn callback;void*context;} construction_player_binding;
static int32_t construction_i32(lua_State*L,int argument){
    lua_Number value=lua_tonumber(L,argument);
    /* x86 cvttsd2si normal result and indefinite result, without C cast UB. */
    if(!(value>=(lua_Number)INT32_MIN&&value<(lua_Number)2147483648.0))return INT32_MIN;
    return (int32_t)value;
}
static int32_t construction_player_index(lua_State*L,int explicit_argument){
    if(explicit_argument)return construction_i32(L,explicit_argument);
    /* E3526A uses the actual active-module global, including imports/shadow. */
    lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");
    lua_pushliteral(L,"PlayerIndex");lua_gettable(L,-2);lua_remove(L,-2);
    if(lua_isnil(L,-1)){lua_pop(L,1);return -1;}
    int32_t index=construction_i32(L,-1);lua_pop(L,1);
    if(index<=0||index>=1800)return -1;
    /* A valid index requires the real Player pool and +178/global bound check. */
    return (int32_t)luaL_error(L,"construction_current_player_requires_runtime_provider");
}
static int live_player_task_call(lua_State*L,int operation,int*handled);
static int construction_task_call(lua_State*L){
    int handled=0;int live_result=live_player_task_call(L,(int)lua_tointeger(L,lua_upvalueindex(2)),&handled);
    if(handled)return live_result;
    loader*r=owner(L);
    construction_player_binding*b=lua_touserdata(L,lua_upvalueindex(1));
    int operation=(int)lua_tointeger(L,lua_upvalueindex(2)),count=lua_gettop(L);
    if(!r->active||!b||!b->callback||b->callback(b->context,operation))
        return luaL_error(L,"initialization_without_player_context_closed");
    if(operation==1){
        /* GetTask: zero args -> one nil. Key is not converted before resolving
           a valid Player, so the no-Player branch never reads argument 1. */
        if(count==0){lua_pushnil(L);return 1;}
        int32_t index=construction_player_index(L,count>=2?2:0);
        if(index>0)return luaL_error(L,"construction_explicit_player_requires_runtime_provider");
        lua_pushnil(L);return 1;
    }
    if(operation!=2)return luaL_error(L,"construction_task_operation");
    /* SetTask returns zero Lua results (not a numeric zero). Its conversions
       occur after index parsing and before the index>0/pool check. */
    if(count<2)return 0;
    int32_t index=construction_player_index(L,count>=4?4:0);
    int32_t key=construction_i32(L,1),value=construction_i32(L,2);
    int32_t access=count>=3?construction_i32(L,3):0;
    (void)key;(void)value;(void)access;
    if(index>0)return luaL_error(L,"construction_explicit_player_requires_runtime_provider");
    return 0;
}
/* E5876C: optional explicit index, otherwise the actual module PlayerIndex.
   An absent/nonpositive Player pushes exactly one nil, never a sex value. */
static int construction_get_sex(lua_State*L){
    loader*r=owner(L);
    construction_player_binding*b=lua_touserdata(L,lua_upvalueindex(1));
    if(!r->active||!b||!b->callback||b->callback(b->context,3))
        return luaL_error(L,"initialization_without_player_context_closed");
    int32_t index=construction_player_index(L,lua_gettop(L)>0?1:0);
    if(index>0)return luaL_error(L,"construction_explicit_player_requires_runtime_provider");
    lua_pushnil(L);return 1;
}
static int install_construction_player(lua_State*L){
    loader*r=owner(L);construction_player_binding*input=lua_touserdata(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,"construction_player_binding");
    if(!lua_isnil(L,-1))return luaL_error(L,"construction_player_already_installed");
    lua_pop(L,1);
    construction_player_binding*b=lua_newuserdatauv(L,sizeof*b,0);*b=*input;
    int binding=lua_gettop(L);lua_pushvalue(L,binding);lua_setfield(L,LUA_REGISTRYINDEX,"construction_player_binding");
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
    const char*names[]={"GetTask","SetTask"};
    for(int i=0;i<2;i++){
        lua_pushstring(L,names[i]);lua_pushvalue(L,binding);lua_pushinteger(L,i+1);
        lua_pushcclosure(L,construction_task_call,2);lua_rawset(L,-3);
    }
    lua_pushliteral(L,"GetSex");lua_pushvalue(L,binding);
    lua_pushcclosure(L,construction_get_sex,1);lua_rawset(L,-3);
    return 0;
}
API int module_loader_enable_initialization_without_player(loader*r,construction_player_fn callback,void*context){
    if(!r||r->active||r->failed||r->count!=1||!callback)return -1;
    construction_player_binding binding={callback,context};
    r->active=1;r->remaining=3000000;r->error[0]=0;
    lua_pushcfunction(r->L,install_construction_player);lua_pushlightuserdata(r->L,&binding);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);lua_sethook(r->L,NULL,0,0);
    if(status){fail_text(r,"construction Player context");r->failed=1;}
    lua_settop(r->L,0);r->active=0;return status;
}

#include "module_loader_mktime.inc"

#include "module_loader_tabfile.inc"

#include "module_loader_pack_item.inc"

#include "module_loader_local_seconds.inc"

#include "module_loader_equip_query.inc"

#include "module_loader_player_task.inc"

#include "module_loader_realm_type.inc"

#include "module_loader_event_configuration.inc"

#include "module_loader_startup_library.inc"

#include "module_loader_scheduled_announcement.inc"

#include "module_loader_npc_script.inc"

#include "module_loader_normal_subsystem.inc"
