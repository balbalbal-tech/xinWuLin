/* NEW host bridge for official Lua 5.5.1. No original GS VM code. */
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
typedef int (*host_callback)(void *, int, int64_t, int64_t, int64_t,
                             int64_t, int64_t, const unsigned char *, size_t,
                             int64_t *, int64_t *);
typedef int (*dialog_callback)(void *, int, int64_t, int64_t, int64_t, int64_t, int64_t, int64_t,
                               const unsigned char *, size_t, int *, int *, int64_t *, int64_t *, int64_t *,
                               unsigned char *, size_t, size_t *);
typedef struct {
    lua_State *L;
    host_callback host;
    dialog_callback dialog;
    void *context;
    size_t used, limit;
    int budget, remaining, active, loaded;
    int64_t player;
    const char *entry;
    int argument_count;
    int64_t arguments[3];
    char error[512];
} business_lua;

/* Dialog ABI: integer scalars and framed byte strings only. Lua operations are
   strictly outside the managed callback, including validation and result pushes. */
static int dialog_call(lua_State *L);
static int dense_getn(lua_State *L) {
    if (lua_gettop(L) != 1 || lua_type(L,1) != LUA_TTABLE) return luaL_error(L,"getn_dense_table_required");
    for (int i=1; i<=17; i++) {
        lua_rawgeti(L,1,i); int empty=lua_isnil(L,-1); lua_pop(L,1);
        if (empty) { lua_pushinteger(L,i-1); return 1; }
    }
    return luaL_error(L,"getn_dialogue_limit");
}

static void *limited_alloc(void *ud, void *ptr, size_t old, size_t size) {
    business_lua *r = ud;
    if (!ptr) old = 0; /* Lua uses osize as a type tag for fresh allocations. */
    if (!size) { free(ptr); r->used -= old; return NULL; }
    if (size > r->limit || r->used - old > r->limit - size) return NULL;
    void *next = realloc(ptr, size);
    if (next) r->used = r->used - old + size;
    return next;
}
static business_lua *owner(lua_State *L) {
    return *(business_lua **)lua_getextraspace(L);
}
static void capture_error(business_lua *r, int status) {
    const char *message = lua_type(r->L, -1) == LUA_TSTRING ? lua_tostring(r->L, -1) : "non_string_lua_error";
    snprintf(r->error, sizeof r->error, "lua_status_%d: %.460s", status, message);
}
static void count_hook(lua_State *L, lua_Debug *ar) {
    (void)ar;
    business_lua *r = owner(L);
    r->remaining -= 100;
    if (r->remaining <= 0) luaL_error(L, "instruction_budget_exceeded");
}
static int unknown_global(lua_State *L) {
    return luaL_error(L, "unknown_global: %s", lua_tostring(L, 2));
}
static int host_call(lua_State *L) {
    business_lua *r = owner(L);
    int op = (int)lua_tointeger(L, lua_upvalueindex(1));
    int expected = op == 2 ? 2 : op == 3 ? 4 : 1;
    if (lua_gettop(L) != expected) return luaL_error(L, "host_argument_count");
    if (!r->active || r->player <= 0) return luaL_error(L, "missing_player_context");
    lua_getglobal(L, "PlayerIndex");
    int context_ok = lua_isinteger(L, -1) && lua_tointeger(L, -1) == r->player;
    lua_pop(L, 1);
    if (!context_ok) return luaL_error(L, "player_context_changed");
    int64_t args[4] = {0,0,0,0}, one = 0, two = 0;
    const unsigned char *bytes = NULL; size_t length = 0;
    if (op <= 3) {
        for (int i = 0; i < expected; i++) {
            if (!lua_isinteger(L, i+1)) return luaL_error(L, "host_integer_required");
            args[i] = (int64_t)lua_tointeger(L, i+1);
        }
    } else {
        if (lua_type(L, 1) != LUA_TSTRING) return luaL_error(L, "host_string_required");
        bytes = (const unsigned char *)lua_tolstring(L, 1, &length);
        if (length > 4096) return luaL_error(L, "host_message_too_large");
    }
    /* No Lua API is called from inside this managed callback. All errors and
       result pushes happen only AFTER it returns; longjmp cannot cross it. */
    int status = r->host(r->context, op, r->player, args[0], args[1], args[2], args[3], bytes, length, &one, &two);
    if (status != 0) return luaL_error(L, "host_callback_failed_%d", status);
    if (op == 1 || op == 3) lua_pushinteger(L, (lua_Integer)one);
    if (op == 3) lua_pushinteger(L, (lua_Integer)two);
    return op == 3 ? 2 : op == 1 ? 1 : 0;
}
static int initialize(lua_State *L) {
    business_lua *r=owner(L);
    if (r->dialog) {
        const char *names[]={"GetWorldPos","GetTargetNpcName","IsSubSystemOpen","GetLifeSkillLevel","GetLevel","GetLifeSkillsNum","LearnLifeSkill","Say","Talk","Msg2Player",
            "GetLifeSkillMaxLevel","Pay","SetLifeSkillMaxLevel","PlaySound","PIdx2NpcIdx","SetCurrentNpcSFX","GetTask","SetTask","AbandonLifeSkill","Earn",
            "CleanInteractive","LeaveTeam","SetFightState","NewWorld"};
        for(size_t i=0;i<sizeof names/sizeof *names;i++) { lua_pushinteger(L,16+(lua_Integer)i);lua_pushcclosure(L,dialog_call,1);lua_setglobal(L,names[i]); }
        luaopen_string(L);lua_getfield(L,-1,"format");lua_setglobal(L,"format");lua_pop(L,1);
        /* Do not expose the remaining string functions through a string metatable. */
        lua_pushliteral(L,"");lua_pushnil(L);lua_setmetatable(L,-2);lua_pop(L,1);
        luaopen_table(L);lua_getfield(L,-1,"insert");lua_setglobal(L,"tinsert");lua_pop(L,1);
        lua_pushcfunction(L,dense_getn);lua_setglobal(L,"getn");
    } else {
    const char *names[] = {"GetTask","SetTask","AddItem","Msg2Player","TaskTip"};
    /* No libraries: no io, os, package, debug, load, collectgarbage or require. */
    for (int i = 0; i < 5; i++) {
        lua_pushinteger(L, i+1); lua_pushcclosure(L, host_call, 1); lua_setglobal(L, names[i]);
    }
    }
    lua_pushglobaltable(L); lua_newtable(L);
    lua_pushcfunction(L, unknown_global); lua_setfield(L, -2, "__index");
    lua_setmetatable(L, -2); lua_pop(L, 1);
    return 0;
}
static business_lua *create_runtime(host_callback callback,dialog_callback dialog,void *context,size_t limit,int budget) {
    if ((!callback && !dialog) || limit < 65536 || budget < 100 || budget > 10000000) return NULL;
    business_lua *r = calloc(1, sizeof *r);
    if (!r) return NULL;
    r->host = callback; r->dialog=dialog; r->context = context; r->limit = limit; r->budget = budget;
    r->L = lua_newstate(limited_alloc, r, 0);
    if (!r->L) { free(r); return NULL; }
    *(business_lua **)lua_getextraspace(r->L) = r;
    lua_pushcfunction(r->L, initialize);
    if (lua_pcall(r->L, 0, 0, 0) != LUA_OK) { lua_close(r->L); free(r); return NULL; }
    return r;
}
EXPORT business_lua *business_lua_create(host_callback callback, void *context, size_t limit, int budget) {
    return create_runtime(callback,NULL,context,limit,budget);
}
EXPORT business_lua *business_lua_create_dialog(dialog_callback callback,void *context,size_t limit,int budget) {
    return create_runtime(NULL,callback,context,limit,budget);
}
EXPORT int business_lua_load(business_lua *r, const unsigned char *source, size_t length) {
    if (!r || r->active || r->loaded || !source || length > 1048576) return -1;
    r->loaded = -1; /* Failed module initialization is not retried on dirty globals. */
    r->error[0] = 0;
    int status = luaL_loadbufferx(r->L, (const char *)source, length, "@verified-business-entry", "t");
    if (status == LUA_OK) {
        r->remaining = r->budget; lua_sethook(r->L, count_hook, LUA_MASKCOUNT, 100);
        status = lua_pcall(r->L, 0, 0, 0); lua_sethook(r->L, NULL, 0, 0);
    }
    if (status != LUA_OK) capture_error(r, status);
    lua_settop(r->L, 0);
    r->loaded = status == LUA_OK ? 1 : -1;
    return status;
}
static int invoke_entry(lua_State *L) {
    lua_pushinteger(L, (lua_Integer)owner(L)->player); lua_setglobal(L, "PlayerIndex");
    lua_getglobal(L, owner(L)->entry);
    if (lua_type(L, -1) != LUA_TFUNCTION) return luaL_error(L, "missing_business_entry");
    for(int i=0;i<owner(L)->argument_count;i++)lua_pushinteger(L,(lua_Integer)owner(L)->arguments[i]);
    lua_call(L, owner(L)->argument_count, 0);
    return 0;
}
static int run_entry_args(business_lua *r,int64_t player,const char *entry,const int64_t *args,int count) {
    if (!r || r->active || r->loaded != 1 || player <= 0) return -1;
    r->active = 1; r->player = player; r->entry=entry; r->remaining = r->budget; r->error[0] = 0;
    r->argument_count=count;for(int i=0;i<count;i++)r->arguments[i]=args[i];
    lua_sethook(r->L, count_hook, LUA_MASKCOUNT, 100);
    lua_pushcfunction(r->L, invoke_entry);
    int status = lua_pcall(r->L, 0, 0, 0);
    lua_sethook(r->L, NULL, 0, 0);
    if (status != LUA_OK) capture_error(r, status);
    lua_settop(r->L, 0); r->active = 0; r->player = 0; r->entry=NULL; r->argument_count=0;
    return status;
}
static int run_entry(business_lua *r,int64_t player,const char *entry){return run_entry_args(r,player,entry,NULL,0);}
EXPORT int business_lua_run(business_lua *r,int64_t player) { return run_entry(r,player,"OnDeath"); }
EXPORT int business_lua_run_dialog(business_lua *r,int64_t player,const char *entry) {
    const char *allowed[]={"main","luaLearnLifeSkill","LearnYes","LearnNo","Info","lifeskill_Info","exit_dialog",
        "update_max_skill_level","update_max_skill_level_ensure","forget_life_skill","forget_now",
        "GotoWorld_Confirm","GotoWorld_Confirm1","GotoWorld_Confirm2","GotoWorld_Confirm3"};
    if (!r || !r->dialog || !entry) return -1;
    for(size_t i=0;i<sizeof allowed/sizeof *allowed;i++) if(strcmp(entry,allowed[i])==0) return run_entry(r,player,allowed[i]);
    return -1;
}
EXPORT int business_lua_run_transfer(business_lua *r,int64_t player,int64_t map,int64_t x,int64_t y) {
    if(!r||!r->dialog)return -1;
    if(!((map==713&&x==1477&&y==2948)||(map==718&&x==1708&&y==3405)||(map==723&&x==1700&&y==3448)))return -1;
    int64_t args[]={map,x,y};return run_entry_args(r,player,"GotoWorld",args,3);
}
EXPORT const char *business_lua_error(business_lua *r) { return r ? r->error : "invalid_runtime"; }
EXPORT size_t business_lua_memory(business_lua *r) { return r ? r->used : 0; }
EXPORT const char *business_lua_version(void) { return LUA_RELEASE; }
EXPORT void business_lua_close(business_lua *r) {
    if (r) { lua_close(r->L); free(r); }
}

static void put_u32(unsigned char *p,uint32_t value) { for(int i=0;i<4;i++)p[i]=(unsigned char)(value>>(8*i)); }
static void frame_string(lua_State *L,int index,unsigned char *buffer,size_t *used,size_t capacity) {
    if(lua_type(L,index)!=LUA_TSTRING)luaL_error(L,"dialog_string_required");
    size_t length=0;const char *s=lua_tolstring(L,index,&length);
    if(length>4096 || *used>capacity-4 || length>capacity-4-*used)luaL_error(L,"dialog_payload_limit");
    put_u32(buffer+*used,(uint32_t)length);*used+=4;memcpy(buffer+*used,s,length);*used+=length;
}
static int dialog_call(lua_State *L) {
    business_lua *r=owner(L);int op=(int)lua_tointeger(L,lua_upvalueindex(1));
    if(!r->active || r->player<=0)return luaL_error(L,"missing_player_context");
    lua_getglobal(L,"PlayerIndex");int context_ok=lua_isinteger(L,-1)&&lua_tointeger(L,-1)==r->player;lua_pop(L,1);
    if(!context_ok)return luaL_error(L,"player_context_changed");
    int count=lua_gettop(L);int64_t args[5]={0,0,0,0,0},one=0,two=0,three=0;
    unsigned char input[16384],output[4096];size_t length=0,out_length=0;int kind=0,number_count=0;
    if(op<=22 || (op>=26 && op<=39 && op!=29)) {
        int expected;
        switch(op) {
            case 18:case 21:case 27:case 32:case 35:case 38:expected=1;break;
            case 19:case 26:case 33:case 34:expected=2;break;
            case 28:case 39:expected=3;break;
            case 31:expected=4;break;
            case 22:expected=5;break;
            default:expected=0;break;
        }
        if(count!=expected)return luaL_error(L,"dialog_argument_count");
        for(int i=0;i<expected;i++) { if(!lua_isinteger(L,i+1))return luaL_error(L,"dialog_integer_required");args[i]=(int64_t)lua_tointeger(L,i+1); }
    } else if(op==23) { /* Say(title,count,table) or Say(title,count,choice...) */
        if(count<2 || !lua_isinteger(L,2))return luaL_error(L,"dialog_say_arguments");
        lua_Integer n=lua_tointeger(L,2);if(n<0||n>16)return luaL_error(L,"dialog_option_limit");
        frame_string(L,1,input,&length,sizeof input);put_u32(input+length,(uint32_t)n);length+=4;
        if(count==3 && lua_type(L,3)==LUA_TTABLE) {
            for(int i=1;i<=n;i++){lua_rawgeti(L,3,i);frame_string(L,-1,input,&length,sizeof input);lua_pop(L,1);}
        } else {
            if(count!=n+2)return luaL_error(L,"dialog_say_option_count");
            for(int i=0;i<n;i++)frame_string(L,i+3,input,&length,sizeof input);
        }
        args[0]=(int64_t)n;
    } else if(op==24) {
        if(count!=3 || !lua_isinteger(L,1) || lua_tointeger(L,1)!=1 || lua_type(L,2)!=LUA_TSTRING || lua_rawlen(L,2)!=0)
            return luaL_error(L,"dialog_talk_contract");
        frame_string(L,3,input,&length,sizeof input);
    } else if(op==25 || op==29) {
        if(count!=1)return luaL_error(L,"dialog_argument_count");
        frame_string(L,1,input,&length,sizeof input);
    } else return luaL_error(L,"unknown_dialog_operation");
    int status=r->dialog(r->context,op,r->player,args[0],args[1],args[2],args[3],args[4],input,length,
                         &kind,&number_count,&one,&two,&three,output,sizeof output,&out_length);
    if(status!=0)return luaL_error(L,"host_callback_failed_%d",status);
    if(kind==0){lua_pushnil(L);return 1;}
    if(kind==1 && number_count>=1 && number_count<=3) {
        lua_pushinteger(L,(lua_Integer)one);if(number_count>1)lua_pushinteger(L,(lua_Integer)two);if(number_count>2)lua_pushinteger(L,(lua_Integer)three);return number_count;
    }
    if(kind==2 && out_length<=sizeof output){lua_pushlstring(L,(const char *)output,out_length);return 1;}
    return luaL_error(L,"invalid_dialog_host_result");
}
