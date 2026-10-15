/* Optional fixed-source pre-export module owner. No runtime event execution. */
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
typedef int (*isolate_callback)(void *,int,const char *,size_t,const char *,size_t,const char *,size_t,const char *,size_t,int64_t *);
typedef int (*import_callback)(void *,const char *,size_t,const char *,size_t,char *,size_t,size_t *);
typedef struct {lua_State *L;isolate_callback callback;void *context;size_t used,limit;int active,loaded,initialized,exported,budget,remaining,id,watches,hashes,executes,step,step_running,imports,import_optional_reads;import_callback get_import;void *import_context;char path[256],error[512];} isolate_lua;
static isolate_lua *owner(lua_State *L){return *(isolate_lua **)lua_getextraspace(L);}
static void *allocate(void *ud,void *p,size_t old,size_t n){isolate_lua *r=ud;if(!p)old=0;if(!n){free(p);r->used-=old;return NULL;}if(n>r->limit||r->used-old>r->limit-n)return NULL;void *q=realloc(p,n);if(q)r->used=r->used-old+n;return q;}
static void hook(lua_State *L,lua_Debug *ar){(void)ar;isolate_lua *r=owner(L);r->remaining-=100;if(r->remaining<=0)luaL_error(L,"isolate_instruction_budget");}
static void capture(isolate_lua *r,int status){const char *s=lua_type(r->L,-1)==LUA_TSTRING?lua_tostring(r->L,-1):"non_string_error";snprintf(r->error,sizeof r->error,"lua_status_%d: %.460s",status,s);}
static int unknown(lua_State *L){const char *s=lua_tostring(L,2);const char *optional[]={"on_init","AcivityBase","t_isolate_task_list","t_isolate_batch_export_gdata","on_export_gdata","on_import_gdata","t_isolate_batch_import_gdata"};if(s)for(int i=0;i<7;i++)if(!strcmp(s,optional[i])){if(!strcmp(s,"on_import_gdata")&&owner(L)->step_running==2)owner(L)->import_optional_reads++;lua_pushnil(L);return 1;}return luaL_error(L,"isolate_unsupported_global: %s",s?s:"nonstring");}
static int next_pair(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_settop(L,2);return lua_next(L,1)?2:0;}
static int pairs_fn(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_pushcfunction(L,next_pair);lua_pushvalue(L,1);lua_pushnil(L);return 3;}
static int type_fn(lua_State *L){luaL_checkany(L,1);lua_pushstring(L,luaL_typename(L,1));return 1;}
static int text_fn(lua_State *L){luaL_tolstring(L,1,NULL);return 1;}
static int length_fn(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);lua_pushinteger(L,(lua_Integer)lua_rawlen(L,1));return 1;}
static int error_fn(lua_State *L){return luaL_error(L,"isolate_source_error: %s",luaL_checkstring(L,1));}
static int assert_fn(lua_State *L){if(!lua_toboolean(L,1))return luaL_error(L,"isolate_source_assert");return lua_gettop(L);}
static int host_fn(lua_State *L){
    isolate_lua *r=owner(L);int op=(int)lua_tointeger(L,lua_upvalueindex(1)),n=lua_gettop(L);size_t len[4]={0};const char *s[4]={NULL};int64_t result=0;
    if(!r->active)return luaL_error(L,"isolate_host_phase");
    if((op==1&&(r->initialized||n<3||n>4))||(op==2&&(r->initialized||n!=1))||(op==3&&(r->initialized!=1||n!=3))||(op==4&&(r->initialized!=1||n!=4)))return luaL_error(L,"isolate_host_arguments");
    int strings=op==4?3:n;
    for(int i=0;i<strings;i++){s[i]=luaL_checklstring(L,i+1,&len[i]);if(len[i]>65536||memchr(s[i],0,len[i]))return luaL_error(L,"isolate_host_string");}
    if(op==4&&luaL_checkinteger(L,4)!=1)return luaL_error(L,"isolate_sync_argument");
    if(op==1){lua_getglobal(L,s[2]);if(!lua_isfunction(L,-1))return luaL_error(L,"isolate_watch_function_missing");lua_pop(L,1);}
    int status=r->callback(r->context,op,s[0],len[0],s[1],len[1],s[2],len[2],s[3],len[3],&result);
    if(status)return luaL_error(L,"isolate_host_failed_%d",status);
    if(op==1){
        if(result!=1)return luaL_error(L,"isolate_watch_rejected");
        lua_getfield(L,LUA_REGISTRYINDEX,"watch_refs");lua_newtable(L);lua_pushvalue(L,3);lua_rawseti(L,-2,1);lua_getglobal(L,s[2]);lua_rawseti(L,-2,2);lua_rawseti(L,-2,++r->watches);lua_pop(L,1);
    }
    if(op==2)r->hashes++;
    lua_pushinteger(L,(lua_Integer)result);return 1;
}
static int execute_fn(lua_State *L){
    isolate_lua *r=owner(L);size_t n;const char *s=luaL_checklstring(L,1,&n);
    if(lua_gettop(L)!=1||!r->active||r->initialized||r->executes>=3||n>65536||memchr(s,0,n))return luaL_error(L,"isolate_local_compile_phase");
    const char *prefix=r->executes==0?"gVal2String=":r->executes==1?"gDebug=":"gInherit=";if(n<strlen(prefix)||memcmp(s,prefix,strlen(prefix)))return luaL_error(L,"isolate_local_compile_key");
    int status=luaL_loadbufferx(L,s,n,"@verified-export-local","t");if(status!=LUA_OK)return lua_error(L);lua_call(L,0,0);r->executes++;lua_pushinteger(L,1);return 1;
}
static int meta_fn(lua_State *L){luaL_checktype(L,1,LUA_TTABLE);luaL_checktype(L,2,LUA_TTABLE);lua_settop(L,2);lua_setmetatable(L,1);return 1;}
static int get_import_fn(lua_State *L){
    isolate_lua *r=owner(L);size_t n,t,length=0;const char *name=luaL_checklstring(L,1,&n),*target=luaL_checklstring(L,2,&t);char code[8192];
    if(lua_gettop(L)!=2||!r->active||r->step_running!=2||!r->get_import||r->imports||n!=6||memcmp(name,"gDebug",6)||t!=strlen(r->path)||memcmp(target,r->path,t))return luaL_error(L,"isolate_import_route");
    int status=r->get_import(r->import_context,name,n,target,t,code,sizeof code,&length);
    if(status||length<9||length>sizeof code||memcmp(code,"gDebug = ",9)||memchr(code,0,length))return luaL_error(L,"isolate_import_response");
    status=luaL_loadbufferx(L,code,length,"@owned-gdata-step2","t");if(status!=LUA_OK)return lua_error(L);lua_call(L,0,0);r->imports++;lua_pushinteger(L,1);return 1;
}
static int environment(lua_State *L){
    const char *names[]={"pairs","type","tostring","getn","error","assert","ExecuteScript"};lua_CFunction fns[]={pairs_fn,type_fn,text_fn,length_fn,error_fn,assert_fn,execute_fn};
    for(int i=0;i<7;i++){lua_pushcfunction(L,fns[i]);lua_setglobal(L,names[i]);}
    const char *host[]={"WatchEvent","String2Hash","SetGdataAccessCode","SetGdata"};for(int i=0;i<4;i++){lua_pushinteger(L,i+1);lua_pushcclosure(L,host_fn,1);lua_setglobal(L,host[i]);}
    luaopen_string(L);const char *source[]={"format","sub","gsub"},*dest[]={"format","strsub","gsub"};for(int i=0;i<3;i++){lua_getfield(L,-1,source[i]);lua_setglobal(L,dest[i]);}lua_pop(L,1);
    lua_pushcfunction(L,meta_fn);lua_setglobal(L,"setmetatable");lua_pushcfunction(L,get_import_fn);lua_setglobal(L,"GetGdata");
    lua_pushliteral(L,"");lua_pushnil(L);lua_setmetatable(L,-2);lua_pop(L,1);lua_newtable(L);lua_setfield(L,LUA_REGISTRYINDEX,"watch_refs");
    lua_pushglobaltable(L);lua_newtable(L);lua_pushcfunction(L,unknown);lua_setfield(L,-2,"__index");lua_setmetatable(L,-2);lua_pop(L,1);return 0;
}
static int protect(isolate_lua *r,lua_CFunction fn){r->active=1;r->remaining=r->budget;r->error[0]=0;lua_pushcfunction(r->L,fn);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);if(status!=LUA_OK)capture(r,status);lua_settop(r->L,0);r->active=0;return status;}
EXPORT int isolate_init_api_version(void){return 1;}
EXPORT isolate_lua *isolate_init_create(isolate_callback cb,void *ctx,size_t limit,int budget){if(!cb||limit<65536||limit>16777216||budget<100||budget>10000000)return NULL;isolate_lua *r=calloc(1,sizeof *r);if(!r)return NULL;r->callback=cb;r->context=ctx;r->limit=limit;r->budget=budget;r->L=lua_newstate(allocate,r,0);if(!r->L){free(r);return NULL;}*(isolate_lua **)lua_getextraspace(r->L)=r;lua_pushcfunction(r->L,environment);if(lua_pcall(r->L,0,0,0)!=LUA_OK){lua_close(r->L);free(r);return NULL;}return r;}
EXPORT int isolate_init_load(isolate_lua *r,const unsigned char *source,size_t length){
    if(!r||r->active||r->loaded||!source||length>262144)return -1;
    r->loaded=-1;r->active=1;r->remaining=r->budget;
    int status=luaL_loadbufferx(r->L,(const char *)source,length,"@verified-isolate-preinit","t");lua_sethook(r->L,hook,LUA_MASKCOUNT,100);if(status==LUA_OK)status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);if(status!=LUA_OK)capture(r,status);lua_settop(r->L,0);r->active=0;if(status==LUA_OK)r->loaded=1;return status;
}
static int initialize(lua_State *L){isolate_lua *r=owner(L);lua_getglobal(L,"IsolateBase");lua_getfield(L,-1,"__on_isolate_init");lua_pushvalue(L,-2);lua_pushinteger(L,r->id);lua_getglobal(L,"t_isolate_base_cfg");int cfg=lua_gettop(L);const char *keys[]={"szEngName","szViewName","nTalkBeginDate","nBeginDate","nEndDate"};for(int i=0;i<5;i++)lua_getfield(L,cfg,keys[i]);lua_remove(L,cfg);lua_pushstring(L,r->path);lua_call(L,8,0);return 0;}
EXPORT int isolate_init_initialize(isolate_lua *r,int id,const char *path){if(!r||r->active||r->loaded!=1||r->initialized||id<1||id>4||!path||!strlen(path)||strlen(path)>255)return -1;r->id=id;strcpy(r->path,path);int status=protect(r,initialize);r->initialized=status==LUA_OK?1:-1;return status;}
static int inspect(lua_State *L){
    isolate_lua *r=owner(L);if(r->hashes!=1)return luaL_error(L,"isolate_identity_hash_count");
    lua_getglobal(L,"IsolateBase");lua_getfield(L,-1,"nId");if(lua_tointeger(L,-1)!=r->id)return luaL_error(L,"isolate_id_changed");lua_pop(L,1);lua_getfield(L,-1,"main_script_file");if(strcmp(luaL_checkstring(L,-1),r->path))return luaL_error(L,"isolate_path_changed");lua_settop(L,0);
    lua_getfield(L,LUA_REGISTRYINDEX,"watch_refs");for(int i=1;i<=r->watches;i++){lua_rawgeti(L,-1,i);lua_rawgeti(L,-1,1);const char *name=luaL_checkstring(L,-1);lua_getglobal(L,name);lua_rawgeti(L,-3,2);if(!lua_rawequal(L,-1,-2))return luaL_error(L,"isolate_target_reference_changed");lua_pop(L,4);}lua_settop(L,0);
    lua_getglobal(L,"IsolateTaskManager");lua_getfield(L,-1,"container");
    if(r->id!=4){if(!lua_isnil(L,-1))return luaL_error(L,"isolate_unexpected_task_container");}
    else{
        lua_getglobal(L,"tHandleTaskList");if(!lua_rawequal(L,-1,-2))return luaL_error(L,"isolate_task_owner");lua_getfield(L,-1,"list");if(lua_rawlen(L,-1)!=2)return luaL_error(L,"isolate_task_count");
        const char *names[]={"id_jdyy_mission_join_cnt","id_daily_pulish_jungong_limit"};int ids[]={3465,771};int list=lua_gettop(L);lua_getfield(L,-2,"name_map");int map=lua_gettop(L);
        for(int i=0;i<2;i++){lua_rawgeti(L,list,i+1);lua_getfield(L,map,names[i]);if(!lua_rawequal(L,-1,-2))return luaL_error(L,"isolate_task_name_map_identity");lua_pop(L,1);lua_getfield(L,-1,"id");lua_rawgeti(L,-1,2);if(lua_tointeger(L,-1)!=ids[i])return luaL_error(L,"isolate_task_id");lua_pop(L,3);}
    }
    return 0;
}
EXPORT int isolate_init_inspect(isolate_lua *r,int *watches,int *executes){if(!r||r->active||r->initialized!=1||!watches||!executes)return -1;int status=protect(r,inspect);if(status==LUA_OK){*watches=r->watches;*executes=r->executes;}return status;}
static int export_debug(lua_State *L){lua_getglobal(L,"__export_verified_gdebug");lua_call(L,0,0);return 0;}
EXPORT int isolate_init_export_gdebug(isolate_lua *r){if(!r||r->active||r->initialized!=1||r->id!=1||r->exported||r->executes!=2)return -1;r->exported=-1;int status=protect(r,export_debug);if(status==LUA_OK)r->exported=1;return status;}
EXPORT const char *isolate_init_error(isolate_lua *r){return r?r->error:"invalid_isolate_vm";}
EXPORT void isolate_init_close(isolate_lua *r){if(r){lua_close(r->L);free(r);}}

EXPORT int isolate_init_import_callback(isolate_lua *r,import_callback cb,void *context){
    if(!r||r->active||r->initialized!=1||r->step!=1||r->get_import||!cb)return -1;
    r->get_import=cb;r->import_context=context;return 0;
}
static int run_step(lua_State *L){
    isolate_lua *r=owner(L);lua_getglobal(L,"IsolateBase");lua_getfield(L,-1,"__on_isolate_step_init");lua_pushvalue(L,-2);lua_pushinteger(L,r->step_running);lua_pushinteger(L,3);lua_call(L,3,0);return 0;
}
EXPORT int isolate_init_step(isolate_lua *r,int step){
    if(!r||r->active||r->initialized!=1||step<1||step>2||r->step!=step-1||(step==1&&(r->exported||(r->id==1&&r->executes!=3)))||(step==2&&!r->get_import))return -1;
    r->step_running=step;int status=protect(r,run_step);r->step_running=0;r->step=status==LUA_OK?step:-1;return status;
}
static int inspect_step(lua_State *L){
    isolate_lua *r=owner(L);if(r->step<1||r->step>2)return luaL_error(L,"isolate_step_unavailable");
    if(r->step==1){lua_pushglobaltable(L);lua_pushliteral(L,"t_isolate_batch_export_gdata");lua_rawget(L,-2);if(!lua_isnil(L,-1))return luaL_error(L,"isolate_export_batch_not_consumed");}
    if(r->step==2){
        if(r->imports!=1||r->import_optional_reads!=1)return luaL_error(L,"isolate_import_stage_incomplete");
        lua_getglobal(L,"gDebug");luaL_checktype(L,-1,LUA_TTABLE);const char *keys[]={"is_debug","show_msg","show_debug_msg"};
        for(int i=0;i<3;i++){lua_getfield(L,-1,keys[i]);if(!lua_isfunction(L,-1))return luaL_error(L,"isolate_import_function");lua_pop(L,1);}
        lua_getfield(L,-1,"is_debug");lua_pushvalue(L,-2);lua_call(L,1,1);if(luaL_checkinteger(L,-1)!=0)return luaL_error(L,"isolate_import_value");
    }
    return 0;
}
EXPORT int isolate_init_step_inspect(isolate_lua *r,int *step,int *imports){
    if(!r||r->active||r->initialized!=1||!step||!imports)return -1;
    int status=protect(r,inspect_step);if(status==LUA_OK){*step=r->step;*imports=r->imports;}return status;
}
static int inspect_inherit(lua_State *L){
    lua_getglobal(L,"gInherit");lua_newtable(L);int base=lua_gettop(L);lua_pushinteger(L,7);lua_setfield(L,base,"scalar");lua_newtable(L);lua_pushinteger(L,11);lua_setfield(L,-2,"inner");lua_setfield(L,base,"nested");
    lua_pushvalue(L,-2);lua_pushvalue(L,base);lua_call(L,1,1);int derived=lua_gettop(L);if(!lua_istable(L,derived)||lua_rawequal(L,base,derived))return luaL_error(L,"inherit_root_identity");
    lua_getfield(L,base,"nested");lua_getfield(L,derived,"nested");if(!lua_istable(L,-1)||lua_rawequal(L,-1,-2))return luaL_error(L,"inherit_nested_identity");lua_pop(L,2);
    lua_pushinteger(L,9);lua_setfield(L,base,"scalar");lua_getfield(L,derived,"scalar");if(luaL_checkinteger(L,-1)!=9)return luaL_error(L,"inherit_closure_fallback");lua_pop(L,1);
    lua_getfield(L,derived,"nested");lua_getfield(L,-1,"inner");if(luaL_checkinteger(L,-1)!=11)return luaL_error(L,"inherit_nested_value");return 0;
}
EXPORT int isolate_init_inspect_inherit(isolate_lua *r){if(!r||r->active||r->initialized!=1||r->id!=1||r->executes!=3)return -1;return protect(r,inspect_inherit);}
