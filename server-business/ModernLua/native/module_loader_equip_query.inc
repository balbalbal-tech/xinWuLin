/* One pure original equip_shop function, using the captured owned reference. */
static int equip_position_entry(lua_State *L){
    int reference=(int)luaL_checkinteger(L,3),has=(int)luaL_checkinteger(L,4);
    validate_function_entry(L);lua_settop(L,5);
    lua_getfield(L,LUA_REGISTRYINDEX,"owned_function_references");lua_rawgeti(L,-1,reference);lua_rawgeti(L,-1,3);
    if(has)lua_pushvalue(L,5);else lua_pushnil(L);
    lua_call(L,1,1);
    if(!lua_isnil(L,-1)){
        lua_Number n=luaL_checknumber(L,-1);
        if(!isfinite(n)||n<INT32_MIN||n>INT32_MAX||floor(n)!=n)return luaL_error(L,"equip_position_result_domain");
    }
    return 1;
}
API int module_loader_equip_position(loader*r,int module_id,int reference,int has,int detail,int*out_has,int*out_value){
    if(!r||r->active||r->failed||!out_has||!out_value||module_id<=0||module_id>=r->count||reference<=0||(has!=0&&has!=1)||r->modules[module_id].status!=1||strcmp(r->modules[module_id].path,"\\script\\equip_shop\\equip_shop.lua"))return -1;
    int old_current=r->current,old_fallback=r->fallback,old_remaining=r->remaining,top=lua_gettop(r->L);
    lua_Hook old_hook=lua_gethook(r->L);int old_mask=lua_gethookmask(r->L),old_count=lua_gethookcount(r->L);
    r->current=module_id;r->fallback=module_id;r->active=1;r->remaining=3000000;r->error[0]=0;
    lua_pushcfunction(r->L,equip_position_entry);lua_pushinteger(r->L,module_id);lua_pushliteral(r->L,"get_equip_pos");lua_pushinteger(r->L,reference);lua_pushinteger(r->L,has);lua_pushinteger(r->L,detail);
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,5,1,0);lua_sethook(r->L,old_hook,old_mask,old_count);
    if(status)fail_text(r,"equip position query");
    else{*out_has=!lua_isnil(r->L,-1);*out_value=*out_has?(int)lua_tointeger(r->L,-1):0;}
    lua_settop(r->L,top);r->current=old_current;r->fallback=old_fallback;r->remaining=old_remaining;r->active=0;return status;
}
