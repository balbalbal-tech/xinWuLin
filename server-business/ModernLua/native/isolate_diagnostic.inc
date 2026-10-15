typedef int (*isolate_diagnostic_callback)(void *,int);
typedef struct {isolate_diagnostic_callback call;void *context;int sequence;} isolate_diagnostic_state;
static int isolate_diagnostic_show(lua_State *L){
    isolate_lua *r=owner(L);int kind=(int)lua_tointeger(L,lua_upvalueindex(1));
    lua_getfield(L,LUA_REGISTRYINDEX,"diagnostic_invocation");isolate_diagnostic_state *d=lua_touserdata(L,-1);lua_pop(L,1);
    if(!r->active||!r->diagnostic_budget||!d||lua_gettop(L)||kind!=d->sequence+1)return luaL_error(L,"isolate_diagnostic_reentry_domain");
    d->sequence=kind;if(d->call(d->context,kind))return luaL_error(L,"isolate_diagnostic_show_failed");return 0;
}
static int isolate_diagnostic_qualified(lua_State *L){
    isolate_lua *r=owner(L);int matches=0;
    lua_getfield(L,LUA_REGISTRYINDEX,"watch_refs");
    for(int i=1;i<=r->watches;i++){
        lua_rawgeti(L,-1,i);lua_rawgeti(L,-1,1);const char *name=luaL_checkstring(L,-1);
        if(!strcmp(name,"handle_event_5h")){lua_getglobal(L,name);lua_rawgeti(L,-3,2);if(!lua_isfunction(L,-1)||!lua_rawequal(L,-1,-2))return luaL_error(L,"isolate_diagnostic_changed_reference");lua_pop(L,2);matches++;}
        lua_pop(L,2);
    }
    lua_pop(L,1);if(matches!=1)return luaL_error(L,"isolate_diagnostic_watch_identity");
    lua_pushinteger(L,0);lua_setglobal(L,"PlayerIndex");lua_pushinteger(L,-1);lua_setglobal(L,"SubWorld");
    for(int i=1;i<=2;i++){lua_pushinteger(L,i);lua_pushcclosure(L,isolate_diagnostic_show,1);lua_setglobal(L,i==1?"ShowEvent":"ShowIsolate");}return 0;
}
EXPORT int isolate_init_diagnostic_execute(isolate_lua *r,const unsigned char *code,size_t n,isolate_diagnostic_callback cb,void *ctx,int *budget){
    if(!r||r->active||r->id!=2||r->step!=3||!cb||!budget||*budget<=0||!code||n>8192||n<16||memcmp(code,"handle_event_5h(",16)||strcmp(r->path,"\\settings\\static_script\\isolate\\base\\event_center\\base_handler\\main.lua"))return -1;
    int top=lua_gettop(r->L);r->active=1;r->diagnostic_budget=budget;r->error[0]=0;
    isolate_diagnostic_state state={cb,ctx,0};lua_pushlightuserdata(r->L,&state);lua_setfield(r->L,LUA_REGISTRYINDEX,"diagnostic_invocation");
    lua_sethook(r->L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(r->L,isolate_diagnostic_qualified);int status=lua_pcall(r->L,0,0,0);
    if(status==LUA_OK)status=owned_script_execute_text(r->L,(const char *)code,n,"@existing-base-handler-diagnostic");
    if(status!=LUA_OK)capture(r,status);
    lua_sethook(r->L,NULL,0,0);lua_settop(r->L,top);lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"diagnostic_invocation");r->diagnostic_budget=NULL;r->active=0;return status;
}
