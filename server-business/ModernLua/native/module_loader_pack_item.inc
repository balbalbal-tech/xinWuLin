/* Fixed original PackItemId: registration 1E98AA0 -> E7D987 -> D6F2C2.
   Original decimal arithmetic uses low 32 bits, not masked bit fields. */
static int verified_pack_item_id(lua_State*L){
    uint32_t result=0;
    if(lua_gettop(L)>=3){
        int32_t genre=source_i32(L,1);
        int32_t detail=source_i32(L,2);
        int32_t particular=source_i32(L,3);
        result=(uint32_t)genre*UINT32_C(100000000)
            +(uint32_t)detail*UINT32_C(100000)+(uint32_t)particular;
    }
    double signed_result=result>=UINT32_C(2147483648)?(double)result-4294967296.0:(double)result;
    lua_pushnumber(L,(lua_Number)signed_result);return 1;
}
static int install_verified_item_packing(lua_State*L){
    loader*r=owner(L);
    lua_getfield(L,LUA_REGISTRYINDEX,"verified_item_packing_installed");
    if(!lua_isnil(L,-1))return luaL_error(L,"module_item_packing_already_installed");
    lua_pop(L,1);lua_pushboolean(L,1);lua_setfield(L,LUA_REGISTRYINDEX,"verified_item_packing_installed");
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
    lua_pushliteral(L,"PackItemId");lua_pushcfunction(L,verified_pack_item_id);lua_rawset(L,-3);
    return 0;
}
API int module_loader_install_item_packing(loader*r){
    if(!r||r->active||r->failed||r->count!=1)return -1;
    r->active=1;r->remaining=3000000;r->error[0]=0;
    lua_pushcfunction(r->L,install_verified_item_packing);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);
    if(status){fail_text(r,"item packing install");r->failed=1;}
    lua_settop(r->L,0);r->active=0;return status;
}
