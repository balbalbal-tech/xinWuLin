#include <math.h>
#include <limits.h>
typedef int (*player_bit_read)(void*,int,int*);
typedef struct {player_bit_read read;void*context;int player,index;} player_bit_scope;
static int32_t bit_i32(lua_Number n){return !(n>=(lua_Number)INT32_MIN&&n<(lua_Number)2147483648.0)?INT32_MIN:(int32_t)n;}
/* E33290: first conversion is I64 then low32, second is I32. */
static int source_safe_get_bit(lua_State*L){
    int value=0;
    if(lua_gettop(L)>1){
        lua_Number n=lua_tonumber(L,1);int64_t wide=!(n>=-9223372036854775808.0&&n<9223372036854775808.0)?INT64_MIN:(int64_t)n;
        uint32_t raw=(uint32_t)wide;int32_t bit=bit_i32(lua_tonumber(L,2));
        if(bit>0&&bit<=32)value=(raw&(UINT32_C(1)<<(bit-1)))!=0;
    }
    lua_pushnumber(L,(lua_Number)value);return 1;
}
/* 1E98D70 -> E3345D..E3355B: only converted third argument == 1 sets. */
static int source_safe_set_bit(lua_State*L){
    if(lua_gettop(L)<3){lua_pushnumber(L,0);return 1;}
    lua_Number n=lua_tonumber(L,1);
    int64_t wide=!(n>=-9223372036854775808.0&&n<9223372036854775808.0)?INT64_MIN:(int64_t)n;
    uint32_t raw=(uint32_t)wide;
    int32_t bit=bit_i32(lua_tonumber(L,2)),set=bit_i32(lua_tonumber(L,3));
    if(bit>0&&bit<=32){uint32_t mask=UINT32_C(1)<<(bit-1);raw=set==1?raw|mask:raw&~mask;}
    lua_pushnumber(L,raw<=INT32_MAX?(lua_Number)raw:(lua_Number)raw-4294967296.0);return 1;
}
static int player_bit_task(lua_State*L){
    player_bit_scope*s=lua_touserdata(L,lua_upvalueindex(1));
    if(!owner(L)->active||!s||lua_gettop(L)!=1)return luaL_error(L,"player_bit_task_scope");
    lua_getglobal(L,"PlayerIndex");int index=bit_i32(lua_tonumber(L,-1));lua_pop(L,1);
    if(index!=s->player)return luaL_error(L,"player_bit_scope_changed");
    int key=bit_i32(lua_tonumber(L,1)),value=0;
    if(key!=3123)return luaL_error(L,"player_bit_original_task_key_changed");
    if(s->read(s->context,key,&value))return luaL_error(L,"player_bit_task_authority");
    lua_pushnumber(L,(lua_Number)value);return 1;
}
static int player_bit_floor(lua_State*L){lua_pushnumber(L,floor(luaL_checknumber(L,1)));return 1;}
static int player_bit_mod(lua_State*L){lua_pushnumber(L,fmod(luaL_checknumber(L,1),luaL_checknumber(L,2)));return 1;}
static int player_bit_capture(lua_State*L){
    const char*names[]={"bt_GetBitTask","_get_task_and_bit_index"};
    lua_getfield(L,LUA_REGISTRYINDEX,"player_bit_original_refs");
    if(lua_isnil(L,-1)){
        lua_pop(L,1);lua_newtable(L);
        for(int i=0;i<2;i++){lua_getglobal(L,names[i]);luaL_checktype(L,-1,LUA_TFUNCTION);lua_rawseti(L,-2,i+1);}
        lua_pushvalue(L,-1);lua_setfield(L,LUA_REGISTRYINDEX,"player_bit_original_refs");
    }
    for(int i=0;i<2;i++){lua_getglobal(L,names[i]);lua_rawgeti(L,-2,i+1);if(!lua_rawequal(L,-1,-2))return luaL_error(L,"player_bit_reference_changed");lua_pop(L,2);}
    lua_getglobal(L,"t_task_config");if(lua_rawlen(L,-1)!=1)return luaL_error(L,"player_bit_config_changed");lua_rawgeti(L,-1,1);if(luaL_checkinteger(L,-1)!=3123)return luaL_error(L,"player_bit_config_key_changed");return 0;
}
static int player_bit_entry(lua_State*L){
    player_bit_scope*s=lua_touserdata(L,1);
    lua_pushcfunction(L,player_bit_capture);lua_call(L,0,0);
    lua_getglobal(L,"bt_GetBitTask");lua_pushinteger(L,s->index);lua_call(L,1,1);
    if(!lua_isnumber(L,-1)||(lua_tonumber(L,-1)!=0&&lua_tonumber(L,-1)!=1))return luaL_error(L,"player_bit_result_domain");
    return 1;
}
EXPORT int isolate_init_read_player_bit(isolate_lua*r,int player,int index,player_bit_read read,void*context,int*out){
    if(!r||r->active||r->id!=2||r->step!=3||!read||!out||player<=0||player>=1800||index<1||index>32||strcmp(r->path,"\\settings\\static_script\\isolate\\base\\event_center\\base_handler\\main.lua"))return -1;
    lua_State*L=r->L;int top=lua_gettop(L),remaining=r->remaining;lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    player_bit_scope scope={read,context,player,index};r->active=1;r->remaining=r->budget;r->error[0]=0;
    const char*names[]={"PlayerIndex","GetTask","SafeGetBit","floor","mod","SafeSetBit"};
    lua_pushglobaltable(L);int globals=lua_gettop(L);
    for(int i=0;i<6;i++){lua_pushstring(L,names[i]);lua_rawget(L,globals);}
    lua_pushinteger(L,player);lua_setglobal(L,"PlayerIndex");
    lua_pushlightuserdata(L,&scope);lua_pushcclosure(L,player_bit_task,1);lua_setglobal(L,"GetTask");
    lua_pushcfunction(L,source_safe_get_bit);lua_setglobal(L,"SafeGetBit");
    lua_pushcfunction(L,source_safe_set_bit);lua_setglobal(L,"SafeSetBit");
    lua_pushcfunction(L,player_bit_floor);lua_setglobal(L,"floor");lua_pushcfunction(L,player_bit_mod);lua_setglobal(L,"mod");
    lua_sethook(L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(L,player_bit_entry);lua_pushlightuserdata(L,&scope);int status=lua_pcall(L,1,1,0);
    if(status)capture(r,status);else *out=(int)lua_tonumber(L,-1);
    for(int i=0;i<6;i++){lua_pushstring(L,names[i]);lua_pushvalue(L,globals+i+1);lua_rawset(L,globals);}
    lua_settop(L,top);lua_sethook(L,oldhook,mask,count);r->remaining=remaining;r->active=0;return status;
}

/* Pure calculation in the existing module owner; never invokes bt_SetBitTask/SetTask. */
EXPORT int isolate_init_calculate_set_bit(isolate_lua*r,const double*args,int argc,int*out){
    if(!r||r->active||r->id!=2||r->step!=3||!out||argc<0||argc>3||(argc&&!args)||strcmp(r->path,"\\settings\\static_script\\isolate\\base\\event_center\\base_handler\\main.lua"))return -1;
    lua_State*L=r->L;int top=lua_gettop(L),remaining=r->remaining;lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    r->active=1;r->remaining=r->budget;r->error[0]=0;
    lua_sethook(L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(L,source_safe_set_bit);
    for(int i=0;i<argc;i++)lua_pushnumber(L,args[i]);
    int status=lua_pcall(L,argc,1,0);
    if(status)capture(r,status);else *out=(int)lua_tonumber(L,-1);
    lua_settop(L,top);lua_sethook(L,oldhook,mask,count);r->remaining=remaining;r->active=0;return status;
}
