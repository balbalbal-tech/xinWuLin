/* NEW exact Host scope, intentionally not the original global 1800-player pool. */
typedef int (*player_task_read_fn)(void*,int32_t,int32_t*);
typedef struct {player_task_read_fn read;void*context;int32_t index,key;int operation;} player_task_scope;
static int live_player_task_call(lua_State*L,int operation,int*handled){
    lua_getfield(L,LUA_REGISTRYINDEX,"live_player_task_scope");
    player_task_scope*s=lua_touserdata(L,-1);lua_pop(L,1);
    if(!s){*handled=0;return 0;}*handled=1;
    if(operation!=1)return luaL_error(L,"live_player_set_task_unsupported");
    if(s->operation!=1)return luaL_error(L,"live_player_task_capability_missing");
    int count=lua_gettop(L);if(!count){lua_pushnil(L);return 1;}
    int32_t index;
    if(count>=2)index=construction_i32(L,2);
    else{
        lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");lua_getfield(L,-1,"PlayerIndex");
        index=construction_i32(L,-1);lua_pop(L,2);
    }
    if(index!=s->index)return luaL_error(L,"live_player_task_cross_player_unsupported");
    int32_t key=construction_i32(L,1),value=0;
    if(key<0||key>65535)return luaL_error(L,"live_player_task_key_domain");
    if(s->read(s->context,key,&value))return luaL_error(L,"live_player_task_authority_failed");
    lua_pushnumber(L,(lua_Number)value);return 1;
}
static int live_player_team_call(lua_State*L){
    lua_getfield(L,LUA_REGISTRYINDEX,"live_player_task_scope");
    player_task_scope*s=lua_touserdata(L,-1);lua_pop(L,1);
    if(!s||s->operation!=2)return luaL_error(L,"live_player_team_scope_missing");
    lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");lua_getfield(L,-1,"PlayerIndex");
    int32_t index=construction_i32(L,-1);lua_pop(L,2);
    if(index!=s->index)return luaL_error(L,"live_player_team_player_changed");
    int32_t value=0;
    if(s->read(s->context,0,&value))return luaL_error(L,"live_player_team_authority_failed");
    lua_pushnumber(L,(lua_Number)value);return 1;
}
static int player_task_query_entry(lua_State*L){
    player_task_scope*s=lua_touserdata(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");lua_getfield(L,-1,s->operation==1?"GetTask":"GetTeamSize");
    if(!lua_iscfunction(L,-1)||lua_tocfunction(L,-1)!=(s->operation==1?construction_task_call:live_player_team_call))
        return luaL_error(L,"live_player_get_task_binding_changed");
    if(s->operation==1)lua_pushinteger(L,s->key);
    lua_call(L,s->operation==1?1:0,1);
    if(!lua_isnumber(L,-1))return luaL_error(L,"live_player_task_result_unavailable");
    return 1;
}
static int read_player_value(loader*r,int module_id,int index,int key,player_task_read_fn read,void*context,int32_t*out,int operation){
    if(!r||r->active||r->failed||!read||!out||module_id<=0||module_id>=r->count||r->modules[module_id].status!=1||index<=0||index>=1800||key<0||key>65535)return -1;
    lua_State*L=r->L;int top=lua_gettop(L),current=r->current,fallback=r->fallback,remaining=r->remaining;
    lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    player_task_scope scope={read,context,index,key,operation};
    r->current=module_id;r->fallback=module_id;r->active=1;r->remaining=3000000;r->error[0]=0;
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[module_id].table);int table=lua_gettop(L);
    lua_getfield(L,table,"PlayerIndex");int previous=lua_gettop(L);
    lua_pushinteger(L,index);lua_setfield(L,table,"PlayerIndex");
    lua_getfield(L,table,"GetTeamSize");int previous_team=lua_gettop(L);
    if(operation==2&&lua_isnil(L,previous_team)){lua_pushcfunction(L,live_player_team_call);lua_setfield(L,table,"GetTeamSize");}
    lua_pushlightuserdata(L,&scope);lua_setfield(L,LUA_REGISTRYINDEX,"live_player_task_scope");
    lua_pushcfunction(L,player_task_query_entry);lua_pushlightuserdata(L,&scope);
    lua_sethook(L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(L,1,1,0);
    if(status)fail_text(r,"live Player GetTask");else *out=construction_i32(L,-1);
    lua_pushnil(L);lua_setfield(L,LUA_REGISTRYINDEX,"live_player_task_scope");
    lua_pushvalue(L,previous);lua_setfield(L,table,"PlayerIndex");
    lua_pushvalue(L,previous_team);lua_setfield(L,table,"GetTeamSize");
    lua_settop(L,top);lua_sethook(L,oldhook,mask,count);
    r->current=current;r->fallback=fallback;r->remaining=remaining;r->active=0;return status;
}

API int module_loader_read_player_task(loader*r,int module_id,int index,int key,player_task_read_fn read,void*context,int32_t*out){
    return read_player_value(r,module_id,index,key,read,context,out,1);
}
API int module_loader_read_player_team(loader*r,int module_id,int index,player_task_read_fn read,void*context,int32_t*out){
    return read_player_value(r,module_id,index,0,read,context,out,2);
}
