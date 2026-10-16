/* Optional fixed-source pre-export module owner. No runtime event execution. */
#include <stdint.h>
#include <stdlib.h>
#include <string.h>
#include <stdio.h>
#include "lua.h"
#include "lauxlib.h"
#include "lualib.h"
#include "owned_script_execution.h"
#if defined(_WIN32)
#define EXPORT __declspec(dllexport)
#else
#define EXPORT __attribute__((visibility("default")))
#endif
typedef int (*isolate_callback)(void *,int,const char *,size_t,const char *,size_t,const char *,size_t,const char *,size_t,int64_t *);
typedef int (*import_callback)(void *,const char *,size_t,const char *,size_t,char *,size_t,size_t *);
typedef int (*phase3_callback)(void *,int,const char *,size_t,const char *,size_t,const char *,size_t,int,int,int,int64_t *);
typedef struct {lua_State *L;isolate_callback callback;void *context;size_t used,limit;int active,loaded,initialized,exported,budget,remaining,id,watches,hashes,executes,step,step_running,imports,import_optional_reads;int oldsys_phase3;int phase3_support,phase3_date_calls,phase3_updates,phase3_logs,phase3_optional_reads;phase3_callback phase3;void *phase3_context;import_callback get_import;void *import_context;int *diagnostic_budget;char path[256],error[512];} isolate_lua;
static isolate_lua *owner(lua_State *L){return *(isolate_lua **)lua_getextraspace(L);}
static void *allocate(void *ud,void *p,size_t old,size_t n){isolate_lua *r=ud;if(!p)old=0;if(!n){free(p);r->used-=old;return NULL;}if(n>r->limit||r->used-old>r->limit-n)return NULL;void *q=realloc(p,n);if(q)r->used=r->used-old+n;return q;}
static void hook(lua_State *L,lua_Debug *ar){(void)ar;isolate_lua *r=owner(L);int *remaining=r->diagnostic_budget?r->diagnostic_budget:&r->remaining;*remaining-=100;if(*remaining<=0)luaL_error(L,"isolate_instruction_budget");}
static void capture(isolate_lua *r,int status){const char *s=lua_type(r->L,-1)==LUA_TSTRING?lua_tostring(r->L,-1):"non_string_error";snprintf(r->error,sizeof r->error,"lua_status_%d: %.460s",status,s);}
static int phase3_watch(lua_State *L);
static int unknown(lua_State *L){const char *s=lua_tostring(L,2);const char *optional[]={"on_init","AcivityBase","t_isolate_task_list","t_isolate_batch_export_gdata","on_export_gdata","on_import_gdata","t_isolate_batch_import_gdata"};if(s)for(int i=0;i<7;i++)if(!strcmp(s,optional[i])){if(!strcmp(s,"on_import_gdata")&&owner(L)->step_running==2)owner(L)->import_optional_reads++;lua_pushnil(L);return 1;}if(s&&owner(L)->phase3_support){const char *extra[]={"on_add_watches","on_init_ok","t_isolate_user_batch_watch_list","on_event_server_start","on_event_player_login","on_event_player_logout","on_event_daily_clear","on_event_weekly_clear","on_event_monthly_clear","on_event_gdata_change"};for(int i=0;i<10;i++)if(!strcmp(s,extra[i])){if(!strcmp(s,"on_init_ok")&&owner(L)->step_running==3)owner(L)->phase3_optional_reads++;lua_pushnil(L);return 1;}}return luaL_error(L,"isolate_unsupported_global: %s",s?s:"nonstring");}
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
    if(op==1&&r->step_running==3)return phase3_watch(L);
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
    /* Same target VM is still inside its qualified GetGdata call. Execute the
       actual center-produced code with the common SendScript2VM execution leaf.
       NEW initialization policy: unlike native Send's log/nil result, a failed
       required import is propagated and the phase cannot be marked complete. */
    status=owned_script_execute_text(L,code,length,"@owned-gdata-step2");if(status!=LUA_OK)return lua_error(L);r->imports++;lua_pushinteger(L,1);return 1;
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
    lua_getfield(L,LUA_REGISTRYINDEX,"watch_refs");for(int i=1;i<=r->watches;i++){
        lua_rawgeti(L,-1,i);lua_rawgeti(L,-1,3);int external=lua_toboolean(L,-1);lua_pop(L,1);
        if(external){if(!r->oldsys_phase3||r->id!=4||i<7||i>15)return luaL_error(L,"isolate_external_reference_domain");lua_rawgeti(L,-1,1);luaL_checktype(L,-1,LUA_TSTRING);lua_pop(L,1);lua_rawgeti(L,-1,2);luaL_checktype(L,-1,LUA_TSTRING);lua_pop(L,2);}
        else{lua_rawgeti(L,-1,1);const char *name=luaL_checkstring(L,-1);lua_getglobal(L,name);lua_rawgeti(L,-3,2);if(!lua_rawequal(L,-1,-2))return luaL_error(L,"isolate_target_reference_changed");lua_pop(L,4);}
    }lua_settop(L,0);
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
    if(!r||r->active||r->initialized!=1||step<1||step>3||r->step!=step-1||(step==1&&(r->exported||(r->id==1&&r->executes!=3)))||(step==2&&!r->get_import)||(step==3&&(!r->phase3_support||!r->phase3||(r->id>3&&!r->oldsys_phase3))))return -1;
    r->step_running=step;int status=protect(r,run_step);r->step_running=0;r->step=status==LUA_OK?step:-1;return status;
}
static int inspect_phase3(lua_State *L);
static int inspect_step(lua_State *L){
    isolate_lua *r=owner(L);if(r->step<1||r->step>3)return luaL_error(L,"isolate_step_unavailable");
    if(r->step==1){lua_pushglobaltable(L);lua_pushliteral(L,"t_isolate_batch_export_gdata");lua_rawget(L,-2);if(!lua_isnil(L,-1))return luaL_error(L,"isolate_export_batch_not_consumed");}
    if(r->step>=2){
        if(r->imports!=1||r->import_optional_reads!=1)return luaL_error(L,"isolate_import_stage_incomplete");
        lua_getglobal(L,"gDebug");luaL_checktype(L,-1,LUA_TTABLE);const char *keys[]={"is_debug","show_msg","show_debug_msg"};
        for(int i=0;i<3;i++){lua_getfield(L,-1,keys[i]);if(!lua_isfunction(L,-1))return luaL_error(L,"isolate_import_function");lua_pop(L,1);}
        lua_getfield(L,-1,"is_debug");lua_pushvalue(L,-2);lua_call(L,1,1);if(luaL_checkinteger(L,-1)!=0)return luaL_error(L,"isolate_import_value");
    }
    if(r->step==3)return inspect_phase3(L);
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

/* Optional phase3 bridge; id4 requires its separate owned capability.
   Integer watch arguments are retained as
   integers and go through the center's actual watch_event, never a fake count. */
static int phase3_watch(lua_State *L){
    isolate_lua *r=owner(L);int n=lua_gettop(L),count=n-3,p[2]={0,0};size_t length[3];const char *s[3];int64_t result=0;
    if(!r->active||r->step_running!=3||!r->phase3||(r->id>3&&!r->oldsys_phase3)||count<0||count>2)return luaL_error(L,"isolate_phase3_watch_domain");
    for(int i=0;i<3;i++){if(lua_type(L,i+1)!=LUA_TSTRING)return luaL_error(L,"isolate_phase3_watch_string");s[i]=lua_tolstring(L,i+1,&length[i]);if(!length[i]||length[i]>255||memchr(s[i],0,length[i]))return luaL_error(L,"isolate_phase3_watch_string");}
    int external=strcmp(s[1],r->path)!=0;
    if(external&&(!r->oldsys_phase3||r->id!=4||r->watches<6||r->watches>=15))return luaL_error(L,"isolate_phase3_watch_target");
    if(!external&&r->oldsys_phase3&&r->watches>=6)return luaL_error(L,"isolate_oldsys_external_order");
    for(int i=0;i<count;i++){if(lua_type(L,i+4)!=LUA_TNUMBER||!lua_isinteger(L,i+4))return luaL_error(L,"isolate_phase3_watch_integer");lua_Integer v=lua_tointeger(L,i+4);if(v<INT32_MIN||v>INT32_MAX)return luaL_error(L,"isolate_phase3_watch_range");p[i]=(int)v;}
    if(!external){lua_getglobal(L,s[2]);if(!lua_isfunction(L,-1))return luaL_error(L,"isolate_phase3_target_function");lua_pop(L,1);}
    if(r->phase3(r->phase3_context,1,s[0],length[0],s[1],length[1],s[2],length[2],count,p[0],p[1],&result)||result!=1)return luaL_error(L,"isolate_phase3_watch_rejected");
    lua_getfield(L,LUA_REGISTRYINDEX,"watch_refs");lua_newtable(L);lua_pushvalue(L,3);lua_rawseti(L,-2,1);
    if(external){lua_pushvalue(L,2);lua_rawseti(L,-2,2);lua_pushboolean(L,1);lua_rawseti(L,-2,3);}
    else{lua_getglobal(L,s[2]);lua_rawseti(L,-2,2);}
    lua_rawseti(L,-2,++r->watches);lua_pop(L,1);lua_pushinteger(L,1);return 1;
}
static int phase3_host(lua_State *L){
    isolate_lua *r=owner(L);int op=(int)lua_tointeger(L,lua_upvalueindex(1)),n=lua_gettop(L),p0=0,p1=0;size_t length=0;const char *text=NULL;int64_t result=0;
    if(!r->active||r->step_running!=3||!r->phase3||(r->id>3&&!r->oldsys_phase3))return luaL_error(L,"isolate_phase3_host_phase");
    if(op==2){if(n!=1||lua_type(L,1)!=LUA_TSTRING||strcmp(luaL_checkstring(L,1),"%Y%m%d"))return luaL_error(L,"isolate_phase3_date_format");text=lua_tolstring(L,1,&length);}
    else if(op==3){if(n!=2||lua_type(L,1)!=LUA_TSTRING||!lua_isinteger(L,2)||lua_tointeger(L,2)!=0)return luaL_error(L,"isolate_phase3_open_time_arguments");text=lua_tolstring(L,1,&length);if(strcmp(text,r->path))return luaL_error(L,"isolate_phase3_open_time_owner");}
    else if(op==4){if(n!=3||!lua_isinteger(L,1)||lua_tointeger(L,1)!=6||lua_type(L,2)!=LUA_TSTRING||!lua_isinteger(L,3)||lua_tointeger(L,3)!=0)return luaL_error(L,"isolate_phase3_log_arguments");text=lua_tolstring(L,2,&length);p0=6;}
    else return luaL_error(L,"isolate_phase3_host_operation");
    if(!text||length>4096||memchr(text,0,length))return luaL_error(L,"isolate_phase3_host_text");
    if(r->phase3(r->phase3_context,op,text,length,NULL,0,NULL,0,0,p0,p1,&result))return luaL_error(L,"isolate_phase3_host_failure");
    if(op==2){if(result<10101||result>99991231)return luaL_error(L,"isolate_phase3_date_range");char date[9];snprintf(date,sizeof date,"%08lld",(long long)result);lua_pushlstring(L,date,8);r->phase3_date_calls++;}
    else{lua_pushinteger(L,(lua_Integer)result);if(op==3)r->phase3_updates++;else r->phase3_logs++;}
    return 1;
}
static int number_fn(lua_State *L){int ok=0;lua_Number value=lua_tonumberx(L,1,&ok);if(ok)lua_pushnumber(L,value);else lua_pushnil(L);return 1;}
static int phase3_environment(lua_State *L){
    luaopen_table(L);lua_pushvalue(L,-1);lua_setglobal(L,"table");lua_getfield(L,-1,"insert");lua_setglobal(L,"tinsert");lua_getfield(L,-1,"unpack");lua_setglobal(L,"unpack");lua_pop(L,1);
    lua_pushcfunction(L,number_fn);lua_setglobal(L,"tonumber");
    const char *names[]={"date","UpdateIsolateOpenTime","WriteGsLog"};for(int i=0;i<3;i++){lua_pushinteger(L,i+2);lua_pushcclosure(L,phase3_host,1);lua_setglobal(L,names[i]);}return 0;
}
EXPORT int isolate_init_phase3_enable(isolate_lua *r){if(!r||r->active||r->loaded||r->phase3_support)return -1;r->phase3_support=1;return protect(r,phase3_environment);}
EXPORT int isolate_init_phase3_callback(isolate_lua *r,phase3_callback cb,void *context){if(!r||r->active||r->step!=2||!r->phase3_support||r->phase3||!cb||r->id>3)return -1;r->phase3=cb;r->phase3_context=context;return 0;}
/* Dedicated id4 capability: retain the actual user batch before the original
   step3 hides its global. The managed owner validates all external VM refs. */
static int prepare_oldsys(lua_State *L){
    lua_getglobal(L,"t_isolate_user_batch_watch_list");luaL_checktype(L,-1,LUA_TTABLE);
    if(lua_rawlen(L,-1)!=2)return luaL_error(L,"oldsys_user_batch_count");
    lua_pushvalue(L,-1);lua_setfield(L,LUA_REGISTRYINDEX,"oldsys_user_batch");
    int rows=lua_gettop(L);lua_newtable(L);int refs=lua_gettop(L);
    for(int i=1;i<=2;i++){lua_rawgeti(L,rows,i);luaL_checktype(L,-1,LUA_TTABLE);lua_rawgeti(L,-1,4);luaL_checktype(L,-1,LUA_TTABLE);lua_rawseti(L,refs,i);lua_pop(L,1);}
    lua_setfield(L,LUA_REGISTRYINDEX,"oldsys_user_data");return 0;
}
EXPORT int isolate_init_oldsys_phase3_callback(isolate_lua *r,phase3_callback cb,void *context){
    if(!r||r->active||r->id!=4||r->step!=2||!r->phase3_support||r->phase3||r->oldsys_phase3||!cb||r->watches!=3)return -1;
    int status=protect(r,prepare_oldsys);if(status)return status;
    r->oldsys_phase3=1;r->phase3=cb;r->phase3_context=context;return 0;
}
static int inspect_oldsys_batches(lua_State *L){
    isolate_lua *r=owner(L);if(!r->oldsys_phase3||r->watches!=15)return luaL_error(L,"oldsys_completion_watch_count");
    lua_getglobal(L,"BatchWatchListMgr");lua_getfield(L,-1,"list");int lists=lua_gettop(L);
    if(lua_rawlen(L,lists)!=2)return luaL_error(L,"oldsys_batch_count");
    for(int batch=1;batch<=2;batch++){
        lua_rawgeti(L,lists,batch);lua_getfield(L,-1,"has_add_watch");if(luaL_checkinteger(L,-1)!=1)return luaL_error(L,"oldsys_batch_registration");lua_pop(L,1);
        lua_getfield(L,-1,"nId");if(luaL_checkinteger(L,-1)!=batch)return luaL_error(L,"oldsys_batch_id");lua_pop(L,1);
        lua_getfield(L,-1,"list");int rows=lua_gettop(L);if(lua_rawlen(L,rows)!=(size_t)batch)return luaL_error(L,"oldsys_batch_rows");
        if(batch==2){lua_getfield(L,LUA_REGISTRYINDEX,"oldsys_user_batch");if(!lua_rawequal(L,-1,rows))return luaL_error(L,"oldsys_user_batch_identity");lua_pop(L,1);}
        for(int i=1;i<=batch;i++){
            lua_rawgeti(L,rows,i);int row=lua_gettop(L);
            lua_rawgeti(L,row,3);lua_getglobal(L,batch==1?"_isolate_sys_batch_watch_list_elem_handler":i==1?"on_enter_ggs_prepare_square":"on_leave_ggs_prepare_square");
            if(!lua_isfunction(L,-1)||!lua_rawequal(L,-1,-2))return luaL_error(L,"oldsys_batch_handler_identity");
            lua_pop(L,2);
            lua_rawgeti(L,row,4);
            if(batch==1){lua_getglobal(L,"on_event_player_login");if(!lua_isfunction(L,-1)||!lua_rawequal(L,-1,-2))return luaL_error(L,"oldsys_login_handler_identity");lua_pop(L,1);}
            else{luaL_checktype(L,-1,LUA_TTABLE);lua_getfield(L,LUA_REGISTRYINDEX,"oldsys_user_data");lua_rawgeti(L,-1,i);if(!lua_rawequal(L,-1,-3))return luaL_error(L,"oldsys_user_data_identity");lua_pop(L,2);lua_pushnil(L);if(lua_next(L,-2))return luaL_error(L,"oldsys_user_data_not_empty");}
            lua_pop(L,1);lua_rawgeti(L,row,2);if(lua_rawlen(L,-1)!=(size_t)batch)return luaL_error(L,"oldsys_batch_parameters");
            for(int j=1;j<=batch;j++){lua_rawgeti(L,-1,j);if(luaL_checkinteger(L,-1)!=(batch==1?1:j==1?8899:i))return luaL_error(L,"oldsys_batch_parameter_value");lua_pop(L,1);}
            lua_pop(L,2);
        }
        lua_settop(L,lists);
    }
    lua_pushglobaltable(L);lua_pushliteral(L,"t_isolate_user_batch_watch_list");lua_rawget(L,-2);if(!lua_isnil(L,-1))return luaL_error(L,"oldsys_user_batch_not_hidden");return 0;
}
static int inspect_phase3(lua_State *L){
    isolate_lua *r=owner(L);if(r->step!=3||r->phase3_date_calls!=1||r->phase3_updates!=1||r->phase3_logs!=1||r->phase3_optional_reads!=1)return luaL_error(L,"isolate_phase3_completion_prefix");
    if(r->id==4)return inspect_oldsys_batches(L);
    lua_getglobal(L,"BatchWatchListMgr");lua_getfield(L,-1,"list");size_t expected=r->id==1?0:1;if(lua_rawlen(L,-1)!=expected)return luaL_error(L,"isolate_phase3_batch_count");
    if(expected){lua_rawgeti(L,-1,1);lua_getfield(L,-1,"has_add_watch");if(luaL_checkinteger(L,-1)!=1)return luaL_error(L,"isolate_phase3_batch_registration");lua_pop(L,1);lua_getfield(L,-1,"list");size_t n=r->id==2?3:1;if(lua_rawlen(L,-1)!=n)return luaL_error(L,"isolate_phase3_batch_rows");for(size_t i=1;i<=n;i++){lua_rawgeti(L,-1,(lua_Integer)i);lua_rawgeti(L,-1,3);if(!lua_isfunction(L,-1))return luaL_error(L,"isolate_phase3_batch_handler");lua_pop(L,1);lua_rawgeti(L,-1,4);if(!lua_isfunction(L,-1))return luaL_error(L,"isolate_phase3_business_reference");lua_pop(L,2);}}
    return 0;
}

#include "isolate_list_configuration.inc"

#include "isolate_diagnostic.inc"

#include "isolate_player_bit.inc"

#include "isolate_original_initialization.inc"

#include "isolate_original_newday.inc"

#include "isolate_player_bit_write.inc"

#include "isolate_npc_talk_module.inc"
