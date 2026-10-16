/* BABD3E -> actual fixed SystemSwitchInitialize, normal +18 word producer.
   No special +1C switches are configured by this finite entry. */
typedef int (*normal_switch_set_fn)(void*,int,int,int*);
typedef int (*normal_switch_print_fn)(void*,const unsigned char*,size_t);
typedef struct {normal_switch_set_fn set;normal_switch_print_fn print;void*context;int module,reference,refs[2];} normal_switch_binding;
static int normal_switch_i32(lua_Number n){return !(n>=(lua_Number)INT32_MIN&&n<(lua_Number)2147483648.0)?INT32_MIN:(int32_t)n;}
static int normal_switch_set(lua_State*L){
    loader*r=owner(L);normal_switch_binding*b=lua_touserdata(L,lua_upvalueindex(1));
    if(!r->active||!b||r->current!=b->module)return luaL_error(L,"normal_switch_setter_scope");
    if(lua_gettop(L)<2)return 0;
    int index=normal_switch_i32(lua_tonumber(L,1)),status=normal_switch_i32(lua_tonumber(L,2)),result=0;
    if(b->set(b->context,index,status,&result))return luaL_error(L,"normal_switch_setter_authority");
    lua_pushnumber(L,(lua_Number)result);return 1;
}
static int normal_switch_print(lua_State*L){
    loader*r=owner(L);normal_switch_binding*b=lua_touserdata(L,lua_upvalueindex(1));
    if(!r->active||!b||r->current!=b->module||lua_gettop(L)!=1||lua_type(L,1)!=LUA_TSTRING)
        return luaL_error(L,"normal_switch_print_scope");
    size_t n=0;const char*text=lua_tolstring(L,1,&n);
    if(n>4096||memchr(text,0,n))return luaL_error(L,"normal_switch_print_domain");
    if(b->print(b->context,(const unsigned char*)text,n))return luaL_error(L,"normal_switch_print_authority");
    return 0;
}
static int normal_switch_initialize_entry(lua_State*L){
    loader*r=owner(L);normal_switch_binding*b=lua_touserdata(L,1);
    lua_pushcfunction(L,validate_function_entry);lua_pushinteger(L,b->module);
    lua_pushliteral(L,"SystemSwitchInitialize");lua_pushinteger(L,b->reference);lua_call(L,3,0);
    lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[b->module].table);int env=lua_gettop(L);
    const char*names[]={"SetSubSystemSwitch","print"};
    for(int i=0;i<2;i++){lua_pushstring(L,names[i]);lua_rawget(L,env);b->refs[i]=luaL_ref(L,LUA_REGISTRYINDEX);}
    lua_pushnumber(L,0);lua_setfield(L,env,"PlayerIndex");
    lua_pushnumber(L,0);lua_setfield(L,env,"PlayerId");
    lua_pushnumber(L,-1);lua_setfield(L,env,"SubWorld");
    lua_pushlightuserdata(L,b);lua_pushcclosure(L,normal_switch_set,1);lua_setfield(L,env,"SetSubSystemSwitch");
    lua_pushlightuserdata(L,b);lua_pushcclosure(L,normal_switch_print,1);lua_setfield(L,env,"print");
    lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");lua_getfield(L,-1,"SystemSwitchInitialize");lua_remove(L,-2);
    lua_call(L,0,1);
    if(!lua_isnumber(L,-1)||lua_tonumber(L,-1)!=1)return luaL_error(L,"normal_switch_initializer_result");
    return 0;
}
API int module_loader_normal_subsystem_initialize(loader*r,int module,int reference,
    normal_switch_set_fn set,normal_switch_print_fn print,void*context){
    if(!r||r->active||r->failed||!set||!print||module<=0||module>=r->count||r->modules[module].status!=1||
       strcmp(r->modules[module].path,"\\script\\system_switch_config.lua"))return -1;
    lua_State*L=r->L;int top=lua_gettop(L),prior=r->current,fallback=r->fallback,remaining=r->remaining;
    lua_Hook priorhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    normal_switch_binding binding={set,print,context,module,reference,{LUA_NOREF,LUA_NOREF}};
    r->active=1;r->current=module;r->fallback=module;r->remaining=3000000;r->error[0]=0;
    lua_sethook(L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(L,normal_switch_initialize_entry);lua_pushlightuserdata(L,&binding);
    int status=lua_pcall(L,1,0,0);if(status){fail_text(r,"normal subsystem initialize");r->failed=1;}
    lua_settop(L,top);lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[module].table);
    const char*names[]={"SetSubSystemSwitch","print"};
    for(int i=0;i<2;i++)if(binding.refs[i]!=LUA_NOREF){
        if(binding.refs[i]==LUA_REFNIL)lua_pushnil(L);else lua_rawgeti(L,LUA_REGISTRYINDEX,binding.refs[i]);
        lua_setfield(L,-2,names[i]);luaL_unref(L,LUA_REGISTRYINDEX,binding.refs[i]);
    }
    lua_settop(L,top);lua_sethook(L,priorhook,mask,count);r->remaining=remaining;r->current=prior;r->fallback=fallback;r->active=0;
    return status;
}
