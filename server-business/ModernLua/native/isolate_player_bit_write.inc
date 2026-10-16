/* Finite actual baseHandler bt_SetBitTask borrow. No retained managed callback. */
typedef int (*bit_write_read_fn)(void*,int32_t,int32_t,int32_t*);
typedef int (*bit_write_set_fn)(void*,int32_t,int32_t,int32_t,int32_t);
typedef struct {bit_write_read_fn read;bit_write_set_fn write;void*context;int32_t player,index,value;} bit_write_scope;
static int32_t bit_write_player(lua_State*L,int explicit_arg){
    if(explicit_arg)return bit_i32(lua_tonumber(L,explicit_arg));
    lua_getglobal(L,"PlayerIndex");int32_t value=lua_isnil(L,-1)?-1:bit_i32(lua_tonumber(L,-1));lua_pop(L,1);return value;
}
static int bit_write_get_task(lua_State*L){
    bit_write_scope*s=lua_touserdata(L,lua_upvalueindex(1));
    if(!owner(L)->active||!s)return luaL_error(L,"bit_write_read_scope");
    int count=lua_gettop(L);if(!count){lua_pushnil(L);return 1;}
    int32_t player=bit_write_player(L,count>=2?2:0);
    if(player!=s->player)return luaL_error(L,"bit_write_foreign_player");
    int32_t key=bit_i32(lua_tonumber(L,1)),value=0;
    if(key!=3123)return luaL_error(L,"bit_write_task_domain");
    if(s->read(s->context,key,player,&value))return luaL_error(L,"bit_write_read_authority");
    lua_pushnumber(L,value);return 1;
}
static int bit_write_set_task(lua_State*L){
    bit_write_scope*s=lua_touserdata(L,lua_upvalueindex(1));
    if(!owner(L)->active||!s)return luaL_error(L,"bit_write_set_scope");
    int count=lua_gettop(L);if(count<2)return 0;
    /* E3B60B converts index first, then key/value/access; needSync is always1. */
    int32_t player=bit_write_player(L,count>=4?4:0);
    int32_t key=bit_i32(lua_tonumber(L,1)),value=bit_i32(lua_tonumber(L,2));
    int32_t access=count>=3?bit_i32(lua_tonumber(L,3)):0;
    if(player!=s->player||key!=3123||access!=11)return luaL_error(L,"bit_write_set_domain");
    if(s->write(s->context,key,value,access,player))return luaL_error(L,"bit_write_set_authority");
    return 0;
}
static int bit_write_capture(lua_State*L){
    lua_pushcfunction(L,player_bit_capture);lua_call(L,0,0);
    lua_getglobal(L,"N_TASK_ACCESS_CODE");if(luaL_checkinteger(L,-1)!=11)return luaL_error(L,"bit_write_access_changed");lua_pop(L,1);
    lua_getglobal(L,"bt_SetBitTask");luaL_checktype(L,-1,LUA_TFUNCTION);
    lua_getfield(L,LUA_REGISTRYINDEX,"player_bit_write_original");
    if(lua_isnil(L,-1)){lua_pop(L,1);lua_pushvalue(L,-1);lua_setfield(L,LUA_REGISTRYINDEX,"player_bit_write_original");}
    else if(!lua_rawequal(L,-1,-2))return luaL_error(L,"bit_write_reference_changed");
    return 0;
}
static int bit_write_entry(lua_State*L){
    bit_write_scope*s=lua_touserdata(L,1);
    lua_pushcfunction(L,bit_write_capture);lua_call(L,0,0);
    lua_getglobal(L,"bt_SetBitTask");lua_pushinteger(L,s->index);lua_pushinteger(L,s->value);lua_call(L,2,LUA_MULTRET);
    if(lua_gettop(L)!=1)return luaL_error(L,"bit_write_original_return_arity");
    return 0;
}
EXPORT int isolate_init_player_bit_write_abi(void){return 1;}
EXPORT int isolate_init_write_player_bit(isolate_lua*r,int player,int index,int value,bit_write_read_fn read,bit_write_set_fn write,void*context){
    if(!r||r->active||r->id!=2||r->step!=3||!read||!write||player<=0||player>=1800||index!=2||(value!=0&&value!=1)||strcmp(r->path,"\\settings\\static_script\\isolate\\base\\event_center\\base_handler\\main.lua"))return -1;
    lua_State*L=r->L;int top=lua_gettop(L),remaining=r->remaining;lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    bit_write_scope scope={read,write,context,player,index,value};r->active=1;r->remaining=r->budget;r->error[0]=0;
    const char*names[]={"PlayerIndex","GetTask","SetTask","SafeSetBit","floor","mod"};
    lua_pushglobaltable(L);int globals=lua_gettop(L);
    for(int i=0;i<6;i++){lua_pushstring(L,names[i]);lua_rawget(L,globals);}
    lua_pushinteger(L,player);lua_setglobal(L,"PlayerIndex");
    lua_pushlightuserdata(L,&scope);lua_pushcclosure(L,bit_write_get_task,1);lua_setglobal(L,"GetTask");
    lua_pushlightuserdata(L,&scope);lua_pushcclosure(L,bit_write_set_task,1);lua_setglobal(L,"SetTask");
    lua_pushcfunction(L,source_safe_set_bit);lua_setglobal(L,"SafeSetBit");
    lua_pushcfunction(L,player_bit_floor);lua_setglobal(L,"floor");lua_pushcfunction(L,player_bit_mod);lua_setglobal(L,"mod");
    lua_sethook(L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(L,bit_write_entry);lua_pushlightuserdata(L,&scope);int status=lua_pcall(L,1,0,0);
    if(status)capture(r,status);
    for(int i=0;i<6;i++){lua_pushstring(L,names[i]);lua_pushvalue(L,globals+i+1);lua_rawset(L,globals);}
    lua_settop(L,top);lua_sethook(L,oldhook,mask,count);r->remaining=remaining;r->active=0;return status;
}
