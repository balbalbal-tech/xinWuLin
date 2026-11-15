/* NEW separate bounded scalar bridge for the finite player-growth module.
   Official Lua 5.5.1 only; never loads or calls the original GS VM. */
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
#define CAP 32768
#define VALUES 16
typedef int (*growth_callback)(void *,const char *,int64_t,const unsigned char *,size_t,unsigned char *,size_t,size_t *);
typedef struct {
    lua_State *L; growth_callback callback; void *context;
    size_t used,limit; int active,loaded,budget,remaining; int64_t player; int32_t new_level; int timer;
    const char *entry; char error[512];
} growth_lua;
static growth_lua *owner(lua_State *L){return *(growth_lua **)lua_getextraspace(L);}
static void *allocate(void *ud,void *ptr,size_t old,size_t size){
    growth_lua *r=ud;if(!ptr)old=0;
    if(!size){free(ptr);r->used-=old;return NULL;}
    if(size>r->limit||r->used-old>r->limit-size)return NULL;
    void *p=realloc(ptr,size);if(p)r->used=r->used-old+size;return p;
}
static void capture(growth_lua *r,int status){const char *s=lua_type(r->L,-1)==LUA_TSTRING?lua_tostring(r->L,-1):"non_string_error";snprintf(r->error,sizeof r->error,"lua_status_%d: %.460s",status,s);}
static void hook(lua_State *L,lua_Debug *ar){(void)ar;growth_lua *r=owner(L);r->remaining-=100;if(r->remaining<=0)luaL_error(L,"growth_instruction_budget");}
static void put32(unsigned char *p,uint32_t n){for(int i=0;i<4;i++)p[i]=(unsigned char)(n>>(8*i));}
static uint32_t get32(const unsigned char *p){uint32_t n=0;for(int i=0;i<4;i++)n|=(uint32_t)p[i]<<(8*i);return n;}
static void put64(unsigned char *p,uint64_t n){for(int i=0;i<8;i++)p[i]=(unsigned char)(n>>(8*i));}
static uint64_t get64(const unsigned char *p){uint64_t n=0;for(int i=0;i<8;i++)n|=(uint64_t)p[i]<<(8*i);return n;}
static void room(lua_State *L,size_t used,size_t n){if(used>CAP||n>CAP-used)luaL_error(L,"growth_frame_limit");}
static void encode(lua_State *L,int i,unsigned char *p,size_t *used){
    room(L,*used,1);int t=lua_type(L,i);unsigned char tag;
    if(t==LUA_TNIL)tag=0;else if(t==LUA_TNUMBER)tag=lua_isinteger(L,i)?1:2;
    else if(t==LUA_TBOOLEAN)tag=3;else if(t==LUA_TSTRING)tag=4;else{luaL_error(L,"growth_scalar_required");return;}
    p[(*used)++]=tag;
    if(tag==1||tag==2){room(L,*used,8);uint64_t bits;if(tag==1)bits=(uint64_t)lua_tointeger(L,i);else{double d=lua_tonumber(L,i);if(!isfinite(d))luaL_error(L,"growth_finite_number_required");memcpy(&bits,&d,8);}put64(p+*used,bits);*used+=8;}
    else if(tag==3){room(L,*used,1);p[(*used)++]=(unsigned char)lua_toboolean(L,i);}
    else if(tag==4){size_t n;const char *s=lua_tolstring(L,i,&n);if(n>4096)luaL_error(L,"growth_string_limit");room(L,*used,4+n);put32(p+*used,(uint32_t)n);*used+=4;memcpy(p+*used,s,n);*used+=n;}
}
static void available(lua_State *L,size_t used,size_t n,size_t length){if(used>length||n>length-used)luaL_error(L,"growth_malformed_reply");}
static void decode(lua_State *L,const unsigned char *p,size_t *used,size_t length){
    available(L,*used,1,length);unsigned char tag=p[(*used)++];
    if(tag==0)lua_pushnil(L);
    else if(tag==1||tag==2){available(L,*used,8,length);uint64_t bits=get64(p+*used);*used+=8;if(tag==1){int64_t n;memcpy(&n,&bits,8);lua_pushinteger(L,n);}else{double d;memcpy(&d,&bits,8);if(!isfinite(d))luaL_error(L,"growth_finite_reply_required");lua_pushnumber(L,d);}}
    else if(tag==3){available(L,*used,1,length);unsigned char b=p[(*used)++];if(b>1)luaL_error(L,"growth_boolean_reply");lua_pushboolean(L,b);}
    else if(tag==4){available(L,*used,4,length);uint32_t n=get32(p+*used);*used+=4;if(n>4096)luaL_error(L,"growth_string_reply_limit");available(L,*used,n,length);lua_pushlstring(L,(const char *)p+*used,n);*used+=n;}
    else luaL_error(L,"growth_reply_tag");
}
/* The host cannot silently return no value for an observation. Numeric
   observations remain binary64. Handles and player identities retain int64. */
static int reply_kind(const char *name){
    if(strcmp(name,"CreateTrigger")==0)return 1;
    if(strcmp(name,"GetSubData")==0)return 3;
    const char *numeric[]={"GetLevel","GetTask","GetPKEnmityState","SetByte","PIdx2NpcIdx","GetNpcBehaveStatus","GetPlayerEquipIndex","GetTime"};
    for(size_t i=0;i<sizeof numeric/sizeof *numeric;i++)if(strcmp(name,numeric[i])==0)return 2;
    return 0;
}
static int host_call(lua_State *L){
    growth_lua *r=owner(L);if(!r->active||r->player<=0)return luaL_error(L,"growth_missing_context");
    lua_getglobal(L,"PlayerIndex");int valid=lua_isinteger(L,-1)&&lua_tointeger(L,-1)==r->player;lua_pop(L,1);
    if(!valid)return luaL_error(L,"growth_context_changed");
    int count=lua_gettop(L);if(count>VALUES)return luaL_error(L,"growth_argument_limit");
    const char *name=lua_tostring(L,lua_upvalueindex(1));unsigned char input[CAP],output[CAP];size_t used=4,length=0;put32(input,(uint32_t)count);
    for(int i=1;i<=count;i++)encode(L,i,input,&used);
    /* No Lua API or longjmp crosses managed callback frames. */
    int status=r->callback(r->context,name,r->player,input,used,output,sizeof output,&length);
    if(status!=0)return luaL_error(L,"growth_host_failed_%d",status);
    if(length<4||length>CAP)return luaL_error(L,"growth_reply_limit");
    uint32_t result=get32(output);int expected=reply_kind(name);
    if(result!=(uint32_t)(expected!=0))return luaL_error(L,"growth_reply_count_%s",name);
    used=4;
    if(result){if(!lua_checkstack(L,1))return luaL_error(L,"growth_result_stack");decode(L,output,&used,length);}
    if(used!=length)return luaL_error(L,"growth_reply_trailing");
    if(expected==1&&(!lua_isinteger(L,-1)||lua_tointeger(L,-1)<=0))return luaL_error(L,"growth_trigger_handle_reply");
    if(expected==2&&(lua_type(L,-1)!=LUA_TNUMBER||lua_isinteger(L,-1)))return luaL_error(L,"growth_number_reply_%s",name);
    return (int)result;
}
static int unknown(lua_State *L){return luaL_error(L,"growth_unknown_global: %s",lua_tostring(L,2));}
static int initialize(lua_State *L){
    const char *names[]={"GetLevel","ForbitLevelUp","CreateTrigger","ContinueTimer","GetTask","CastState","SetByte","SetTask","GetPKEnmityState","Talk","NewWorld","SetFightState","PIdx2NpcIdx","GetNpcBehaveStatus","GetPlayerEquipIndex","GetTime","GetSubData","SetReadSpeed"};
    for(size_t i=0;i<sizeof names/sizeof *names;i++){lua_pushstring(L,names[i]);lua_pushcclosure(L,host_call,1);lua_setglobal(L,names[i]);}
    lua_pushglobaltable(L);lua_newtable(L);lua_pushcfunction(L,unknown);lua_setfield(L,-2,"__index");lua_setmetatable(L,-2);lua_pop(L,1);return 0;
}
EXPORT growth_lua *growth_lua_create(growth_callback callback,void *context,size_t limit,int budget){
    if(!callback||limit<65536||limit>16777216||budget<100||budget>10000000)return NULL;
    growth_lua *r=calloc(1,sizeof *r);if(!r)return NULL;r->callback=callback;r->context=context;r->limit=limit;r->budget=budget;r->L=lua_newstate(allocate,r,0);
    if(!r->L){free(r);return NULL;}*(growth_lua **)lua_getextraspace(r->L)=r;
    lua_pushcfunction(r->L,initialize);if(lua_pcall(r->L,0,0,0)!=LUA_OK){lua_close(r->L);free(r);return NULL;}return r;
}
EXPORT int growth_lua_load(growth_lua *r,const unsigned char *source,size_t length){
    if(!r||r->active||r->loaded||!source||length>262144)return -1;
    r->loaded=-1;r->error[0]=0;
    int status=luaL_loadbufferx(r->L,(const char *)source,length,"@verified-player-growth-module","t");
    if(status==LUA_OK){r->remaining=r->budget;lua_sethook(r->L,hook,LUA_MASKCOUNT,100);status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);}
    if(status!=LUA_OK)capture(r,status);
    lua_settop(r->L,0);r->loaded=status==LUA_OK?1:-1;return status;
}
static int invoke(lua_State *L){
    growth_lua *r=owner(L);lua_pushinteger(L,r->player);lua_setglobal(L,"PlayerIndex");
    lua_getglobal(L,r->entry);if(!lua_isfunction(L,-1))return luaL_error(L,"growth_missing_entry");
    if(!r->timer)lua_pushnumber(L,(lua_Number)r->new_level);
    lua_call(L,r->timer?0:1,0);return 0;
}
static int run_entry(growth_lua *r,int64_t player,int32_t new_level,int timer,int ordinary){
    if(!r||r->active||r->loaded!=1||player<=0||(!timer&&(new_level<2||new_level>99)))return -1;
    r->active=1;r->player=player;r->entry=timer?"OnTimer":"OnLevelUp";r->new_level=ordinary?new_level-1:new_level;r->timer=timer;r->remaining=r->budget;r->error[0]=0;
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(r->L,invoke);int status=lua_pcall(r->L,0,0,0);
    lua_sethook(r->L,NULL,0,0);if(status!=LUA_OK)capture(r,status);lua_settop(r->L,0);
    r->active=0;r->player=0;r->entry=NULL;r->new_level=0;r->timer=0;return status;
}
EXPORT int growth_lua_run_level_up(growth_lua *r,int64_t player,int32_t new_level){return run_entry(r,player,new_level,0,0);}
EXPORT int growth_lua_run_timer(growth_lua *r,int64_t player){return run_entry(r,player,0,1,0);}
/* NEW ordinary entry preserves the source previousLevel argument. Legacy entry stays unchanged. */
EXPORT int growth_lua_run_ordinary_level_up(growth_lua *r,int64_t player,int32_t target_level){
    if(target_level<2||target_level>12)return -1;
    return run_entry(r,player,target_level,0,1);
}
EXPORT int growth_lua_ordinary_api_version(void){return 1;}
/* NEW same-owner extended entry. Original v1 ABI and its bound remain unchanged. */
EXPORT int growth_lua_run_ordinary_extended_level_up(growth_lua *r,int64_t player,int32_t target_level){
    if(target_level<13||target_level>48)return -1;
    return run_entry(r,player,target_level,0,1);
}
EXPORT int growth_lua_ordinary_extended_api_version(void){return 2;}
/* Pure startup probe: no VM, script or host operation. */
EXPORT int growth_lua_api_version(void){return 1;}
EXPORT const char *growth_lua_error(growth_lua *r){return r?r->error:"growth_invalid_runtime";}
EXPORT size_t growth_lua_memory(growth_lua *r){return r?r->used:0;}
EXPORT void growth_lua_close(growth_lua *r){if(r){lua_close(r->L);free(r);}}
