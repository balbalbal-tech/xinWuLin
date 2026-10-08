/* NEW bounded scalar bridge for source-derived wanted-quest modules.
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
typedef int (*wanted_callback)(void *,const char *,int64_t,const unsigned char *,size_t,unsigned char *,size_t,size_t *);
typedef struct {
    lua_State *L; wanted_callback callback; void *context;
    size_t used,limit; int active,loaded,budget,remaining; int64_t player; int32_t dead_npc;
    int warrant_travel; int32_t warrant_map,warrant_x,warrant_y;
    const char *entry; char error[512];
} wanted_lua;
static wanted_lua *owner(lua_State *L){return *(wanted_lua **)lua_getextraspace(L);}
static void *allocate(void *ud,void *ptr,size_t old,size_t size){
    wanted_lua *r=ud;if(!ptr)old=0;
    if(!size){free(ptr);r->used-=old;return NULL;}
    if(size>r->limit||r->used-old>r->limit-size)return NULL;
    void *p=realloc(ptr,size);if(p)r->used=r->used-old+size;return p;
}
static void capture(wanted_lua *r,int status){const char *s=lua_type(r->L,-1)==LUA_TSTRING?lua_tostring(r->L,-1):"non_string_error";snprintf(r->error,sizeof r->error,"lua_status_%d: %.460s",status,s);}
static void hook(lua_State *L,lua_Debug *ar){(void)ar;wanted_lua *r=owner(L);r->remaining-=100;if(r->remaining<=0)luaL_error(L,"wanted_instruction_budget");}
static void put32(unsigned char *p,uint32_t n){for(int i=0;i<4;i++)p[i]=(unsigned char)(n>>(8*i));}
static uint32_t get32(const unsigned char *p){uint32_t n=0;for(int i=0;i<4;i++)n|=(uint32_t)p[i]<<(8*i);return n;}
static void put64(unsigned char *p,uint64_t n){for(int i=0;i<8;i++)p[i]=(unsigned char)(n>>(8*i));}
static uint64_t get64(const unsigned char *p){uint64_t n=0;for(int i=0;i<8;i++)n|=(uint64_t)p[i]<<(8*i);return n;}
static void room(lua_State *L,size_t used,size_t n){if(used>CAP||n>CAP-used)luaL_error(L,"wanted_frame_limit");}
static void encode(lua_State *L,int i,unsigned char *p,size_t *used){
    room(L,*used,1);int t=lua_type(L,i);unsigned char tag;
    if(t==LUA_TNIL)tag=0;else if(t==LUA_TNUMBER)tag=lua_isinteger(L,i)?1:2;
    else if(t==LUA_TBOOLEAN)tag=3;else if(t==LUA_TSTRING)tag=4;else{luaL_error(L,"wanted_scalar_required");return;}
    p[(*used)++]=tag;
    if(tag==1||tag==2){room(L,*used,8);uint64_t bits;if(tag==1)bits=(uint64_t)lua_tointeger(L,i);else{double d=lua_tonumber(L,i);if(!isfinite(d))luaL_error(L,"wanted_finite_number_required");memcpy(&bits,&d,8);}put64(p+*used,bits);*used+=8;}
    else if(tag==3){room(L,*used,1);p[(*used)++]=(unsigned char)lua_toboolean(L,i);}
    else if(tag==4){size_t n;const char *s=lua_tolstring(L,i,&n);if(n>4096)luaL_error(L,"wanted_string_limit");room(L,*used,4+n);put32(p+*used,(uint32_t)n);*used+=4;memcpy(p+*used,s,n);*used+=n;}
}
static void available(lua_State *L,size_t used,size_t n,size_t length){if(used>length||n>length-used)luaL_error(L,"wanted_malformed_reply");}
static void decode(lua_State *L,const unsigned char *p,size_t *used,size_t length){
    available(L,*used,1,length);unsigned char tag=p[(*used)++];
    if(tag==0)lua_pushnil(L);
    else if(tag==1||tag==2){available(L,*used,8,length);uint64_t bits=get64(p+*used);*used+=8;if(tag==1){int64_t n;memcpy(&n,&bits,8);lua_pushinteger(L,n);}else{double d;memcpy(&d,&bits,8);if(!isfinite(d))luaL_error(L,"wanted_finite_reply_required");lua_pushnumber(L,d);}}
    else if(tag==3){available(L,*used,1,length);unsigned char b=p[(*used)++];if(b>1)luaL_error(L,"wanted_boolean_reply");lua_pushboolean(L,b);}
    else if(tag==4){available(L,*used,4,length);uint32_t n=get32(p+*used);*used+=4;if(n>4096)luaL_error(L,"wanted_string_reply_limit");available(L,*used,n,length);lua_pushlstring(L,(const char *)p+*used,n);*used+=n;}
    else luaL_error(L,"wanted_reply_tag");
}
static int host_call(lua_State *L){
    wanted_lua *r=owner(L);if(!r->active||r->player<=0)return luaL_error(L,"wanted_missing_context");
    lua_getglobal(L,"PlayerIndex");int valid=lua_isinteger(L,-1)&&lua_tointeger(L,-1)==r->player;lua_pop(L,1);if(!valid)return luaL_error(L,"wanted_context_changed");
    int count=lua_gettop(L);if(count>VALUES)return luaL_error(L,"wanted_argument_limit");
    const char *name=lua_tostring(L,lua_upvalueindex(1));unsigned char input[CAP],output[CAP];size_t used=4,length=0;put32(input,(uint32_t)count);
    for(int i=1;i<=count;i++)encode(L,i,input,&used);
    /* Managed code receives only framed scalars. No Lua calls or longjmp until return. */
    int status=r->callback(r->context,name,r->player,input,used,output,sizeof output,&length);
    if(status!=0)return luaL_error(L,"wanted_host_failed_%d",status);
    if(length<4||length>CAP)return luaL_error(L,"wanted_reply_limit");
    uint32_t result=get32(output);if(result>VALUES)return luaL_error(L,"wanted_result_limit");
    /* NEW finite death-only creation reply. The managed host returns real count
       and five scalar index slots, nil-padded; a local source adapter builds the
       zero-based table. Single-target creation on ordinary entries is unchanged. */
    if(r->dead_npc>0&&strcmp(name,"CreateNpc")==0&&result!=6)
        return luaL_error(L,"wanted_death_create_reply_count");
    if(!lua_checkstack(L,(int)result))return luaL_error(L,"wanted_result_stack");
    used=4;
    for(uint32_t i=0;i<result;i++)decode(L,output,&used,length);
    if(used!=length)return luaL_error(L,"wanted_reply_trailing");
    /* NEW explicit observation adapter: no-return must never mean known nil.
       Numeric observations use binary64; unknown is a throwing host callback. */
    if(strcmp(name,"GetWantedVerificationBinding")==0&&
       (result!=1||(!lua_isnil(L,-1)&&(lua_type(L,-1)!=LUA_TNUMBER||lua_isinteger(L,-1)))))
        return luaL_error(L,"wanted_verification_binding_reply");
    return (int)result;
}
static int unknown(lua_State *L){return luaL_error(L,"wanted_unknown_global: %s",lua_tostring(L,2));}
static int value_type(lua_State *L){if(lua_gettop(L)!=1)return luaL_error(L,"type_argument_count");lua_pushstring(L,lua_typename(L,lua_type(L,1)));return 1;}
static int to_number(lua_State *L){if(lua_gettop(L)!=1)return luaL_error(L,"tonumber_argument_count");if(lua_type(L,1)==LUA_TNUMBER){lua_pushvalue(L,1);return 1;}int ok=0;double n=lua_tonumberx(L,1,&ok);if(ok&&isfinite(n))lua_pushnumber(L,n);else lua_pushnil(L);return 1;}
static int to_string(lua_State *L){if(lua_gettop(L)!=1)return luaL_error(L,"tostring_argument_count");if(lua_type(L,1)==LUA_TSTRING||lua_type(L,1)==LUA_TNUMBER){lua_pushvalue(L,1);lua_tolstring(L,-1,NULL);}else if(lua_isnil(L,1))lua_pushliteral(L,"nil");else if(lua_isboolean(L,1))lua_pushstring(L,lua_toboolean(L,1)?"true":"false");else return luaL_error(L,"wanted_tostring_scalar");return 1;}
static int floor_number(lua_State *L){if(lua_gettop(L)!=1)return luaL_error(L,"floor_argument_count");double n=luaL_checknumber(L,1);if(!isfinite(n))return luaL_error(L,"floor_finite");lua_pushnumber(L,floor(n));return 1;}
static int mod_number(lua_State *L){if(lua_gettop(L)!=2)return luaL_error(L,"mod_argument_count");double a=luaL_checknumber(L,1),b=luaL_checknumber(L,2);if(!isfinite(a)||!isfinite(b)||b==0)return luaL_error(L,"mod_domain");lua_pushnumber(L,fmod(a,b));return 1;}
static int length_table(lua_State *L){if(lua_gettop(L)!=1||!lua_istable(L,1))return luaL_error(L,"getn_table_required");size_t n=lua_rawlen(L,1);if(n>10000)return luaL_error(L,"getn_table_limit");lua_pushinteger(L,(lua_Integer)n);return 1;}
/* NEW display-only adapter. Source observations stay binary64. At the finite
   coordinate/cooldown concatenation boundaries only, integral values get Lua's
   integer spelling (181, not 181.0). No arithmetic result is rounded. */
static int display_integer(lua_State *L){if(lua_gettop(L)!=1||lua_type(L,1)!=LUA_TNUMBER)return luaL_error(L,"wanted_display_number");double n=lua_tonumber(L,1);if(!isfinite(n)||n!=trunc(n)||n < -9007199254740991.0||n > 9007199254740991.0)return luaL_error(L,"wanted_display_integer");lua_pushinteger(L,(lua_Integer)n);return 1;}
static int source_error(lua_State *L){if(lua_gettop(L)!=1||lua_type(L,1)!=LUA_TSTRING)return luaL_error(L,"wanted_source_error_argument");return lua_error(L);}
/* NEW private item adapter. No table is marshalled to managed code. Accept absent
   options or exactly one dense 1/2-string table; reject even extra nil arguments,
   sparse arrays, hash keys, numeric coercions, metatables and oversized strings. */
static int warrant_option_count(lua_State *L){
    int arguments=lua_gettop(L);
    if(arguments==0){lua_pushinteger(L,0);return 1;}
    if(arguments!=1||!lua_istable(L,1))return luaL_error(L,"wanted_warrant_options_table");
    if(lua_getmetatable(L,1))return luaL_error(L,"wanted_warrant_options_metatable");
    size_t length=lua_rawlen(L,1);
    if(length<1||length>2)return luaL_error(L,"wanted_warrant_options_count");
    int found=0;lua_pushnil(L);
    while(lua_next(L,1)!=0){
        if(!lua_isinteger(L,-2)||lua_tointeger(L,-2)<1||lua_tointeger(L,-2)>(lua_Integer)length||lua_type(L,-1)!=LUA_TSTRING)
            return luaL_error(L,"wanted_warrant_options_shape");
        size_t size;lua_tolstring(L,-1,&size);
        if(size==0||size>4096)return luaL_error(L,"wanted_warrant_options_string");
        found++;lua_pop(L,1);
    }
    if(found!=(int)length)return luaL_error(L,"wanted_warrant_options_shape");
    lua_pushinteger(L,found);return 1;
}
static int initialize(lua_State *L){
    const char *names[]={"GetTask","SetTask","GetLevel","GetWorldPos","GetTime","date","random","GetTargetNpcName","GetTargetNpc","GetPlayerSex","Say","Talk","TaskTip","GetTrigger","RemoveTrigger","CreateTrigger","ContinueTimer","CreateNpc","SetNpcScript","SetNpcLifeTime","ChangeNpcToFight","GetItemCount","AddItem","DelItem","GetReputation","ModifyReputation","Msg2Player","IsSSstemOpen","gf_Judge_Room_Weight","gf_Modify","Earn","ModifyExp","GetName","__WantedTableCell","__WantedTableRows","__WantedTableSelectRow","__WantedDailyGet","__WantedDailyAdd","__WantedGiveClause","GetFreeItemRoom","GetMaxItemWeight","GetCurItemWeight","GetWantedVerificationBinding"};
    for(size_t i=0;i<sizeof names/sizeof *names;i++){lua_pushstring(L,names[i]);lua_pushcclosure(L,host_call,1);lua_setglobal(L,names[i]);}
    lua_pushcfunction(L,to_number);lua_setglobal(L,"tonumber");lua_pushcfunction(L,to_string);lua_setglobal(L,"tostring");lua_pushcfunction(L,floor_number);lua_setglobal(L,"floor");lua_pushcfunction(L,mod_number);lua_setglobal(L,"mod");lua_pushcfunction(L,length_table);lua_setglobal(L,"getn");
    lua_pushcfunction(L,value_type);lua_setglobal(L,"type");
    lua_pushcfunction(L,display_integer);lua_setglobal(L,"__WantedDisplayInteger");
    lua_pushcfunction(L,source_error);lua_setglobal(L,"__WantedSourceError");
    lua_pushcfunction(L,warrant_option_count);lua_setglobal(L,"__WantedWarrantOptionCount");
    lua_pushliteral(L,"NewWorld");lua_pushcclosure(L,host_call,1);lua_setglobal(L,"NewWorld");
    lua_pushliteral(L,"SetFightState");lua_pushcclosure(L,host_call,1);lua_setglobal(L,"SetFightState");
    lua_pushliteral(L,"IsSubSystemOpen");lua_pushcclosure(L,host_call,1);lua_setglobal(L,"IsSubSystemOpen");
    luaopen_string(L);lua_getfield(L,-1,"format");lua_setglobal(L,"format");lua_getfield(L,-1,"gsub");lua_setglobal(L,"gsub");lua_pop(L,1);lua_pushliteral(L,"");lua_pushnil(L);lua_setmetatable(L,-2);lua_pop(L,1);
    luaopen_table(L);lua_getfield(L,-1,"insert");lua_setglobal(L,"tinsert");lua_pop(L,1);
    lua_pushglobaltable(L);lua_newtable(L);lua_pushcfunction(L,unknown);lua_setfield(L,-2,"__index");lua_setmetatable(L,-2);lua_pop(L,1);return 0;
}
EXPORT wanted_lua *wanted_lua_create(wanted_callback callback,void *context,size_t limit,int budget){
    if(!callback||limit<65536||limit>16777216||budget<100||budget>10000000)return NULL;
    wanted_lua *r=calloc(1,sizeof *r);if(!r)return NULL;r->callback=callback;r->context=context;r->limit=limit;r->budget=budget;r->L=lua_newstate(allocate,r,0);
    if(!r->L){free(r);return NULL;}*(wanted_lua **)lua_getextraspace(r->L)=r;lua_pushcfunction(r->L,initialize);if(lua_pcall(r->L,0,0,0)!=LUA_OK){lua_close(r->L);free(r);return NULL;}return r;
}
EXPORT int wanted_lua_load(wanted_lua *r,const unsigned char *source,size_t length){
    if(!r||r->active||r->loaded||!source||length>1048576)return -1;
    r->loaded=-1;r->error[0]=0;
    int status=luaL_loadbufferx(r->L,(const char *)source,length,"@verified-wanted-module","t");
    if(status==LUA_OK){r->remaining=r->budget;lua_sethook(r->L,hook,LUA_MASKCOUNT,100);status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);}if(status!=LUA_OK)capture(r,status);lua_settop(r->L,0);r->loaded=status==LUA_OK?1:-1;return status;
}
static int invoke(lua_State *L){
    wanted_lua *r=owner(L);lua_pushinteger(L,r->player);lua_setglobal(L,"PlayerIndex");
    lua_getglobal(L,r->entry);if(!lua_isfunction(L,-1))return luaL_error(L,"wanted_missing_entry");
    int arguments=0;
    if(r->dead_npc>0){char index[16];snprintf(index,sizeof index,"%d",(int)r->dead_npc);lua_pushstring(L,index);arguments=1;}
    else if(r->warrant_travel){lua_pushnumber(L,(lua_Number)r->warrant_map);lua_pushnumber(L,(lua_Number)r->warrant_x);lua_pushnumber(L,(lua_Number)r->warrant_y);arguments=3;}
    lua_call(L,arguments,0);return 0;
}
static int run_entry(wanted_lua *r,int64_t player,const char *entry,int32_t dead_npc){
    r->active=1;r->player=player;r->entry=entry;r->dead_npc=dead_npc;r->remaining=r->budget;r->error[0]=0;
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(r->L,invoke);int status=lua_pcall(r->L,0,0,0);
    lua_sethook(r->L,NULL,0,0);if(status!=LUA_OK)capture(r,status);lua_settop(r->L,0);
    r->active=0;r->player=0;r->entry=NULL;r->dead_npc=0;
    r->warrant_travel=0;r->warrant_map=0;r->warrant_x=0;r->warrant_y=0;return status;
}
EXPORT int wanted_lua_run(wanted_lua *r,int64_t player,const char *entry){
    const char *allowed[]={"WantedTargetMain","Killer_Fight","Killer_Exit","WantedOfficerMain","Task_Confirm","Task_Finish","Task_Cancel","Task_CancelConfirm","Task_Show","Task_Backdrop","Taks_Exit","Task_Exit","CreateKiller","TimeOut","WantedWarrantOnUse","WantedWarrantNothing"};
    if(!r||r->active||r->loaded!=1||player<=0||!entry)return -1;
    const char *found=NULL;
    for(size_t i=0;i<sizeof allowed/sizeof *allowed;i++)if(strcmp(entry,allowed[i])==0)found=allowed[i];
    if(!found)return -1;
    return run_entry(r,player,found,0);
}
EXPORT int wanted_lua_run_death(wanted_lua *r,int64_t player,int32_t dead_npc){
    if(!r||r->active||r->loaded!=1||player<=0||dead_npc<=0)return -1;
    return run_entry(r,player,"OnDeath",dead_npc);
}
EXPORT int wanted_lua_run_warrant_travel(wanted_lua *r,int64_t player,int32_t map,int32_t x,int32_t y){
    if(!r||r->active||r->loaded!=1||player<=0)return -1;
    r->warrant_travel=1;r->warrant_map=map;r->warrant_x=x;r->warrant_y=y;
    return run_entry(r,player,"go_to_kill_pos",0);
}
/* Independent additive feature probe; death ABI version remains unchanged. */
EXPORT int wanted_lua_warrant_api_version(void){return 1;}
/* NEW fixed world-mode startup probe. No VM, callback, allocation or state change.
   Version 1 includes fixed decimal-string death dispatch and the six-scalar
   death-only CreateNpc reply contract. Ordinary modes need not require it. */
EXPORT int wanted_lua_death_api_version(void){return 1;}
EXPORT const char *wanted_lua_error(wanted_lua *r){return r?r->error:"wanted_invalid_runtime";}
EXPORT size_t wanted_lua_memory(wanted_lua *r){return r?r->used:0;}
EXPORT void wanted_lua_close(wanted_lua *r){if(r){lua_close(r->L);free(r);}}
