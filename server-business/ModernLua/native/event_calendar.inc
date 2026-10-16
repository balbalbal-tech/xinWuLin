/* Source calendar's null-Player event_server_time; same actual prepared center.
 * NEW finite daytime domain. Existing exact watcher/target routing is retained. */
typedef struct {int hour,minute;} calendar_time_arguments;
static int calendar_time_call(lua_State *L){
    lua_getfield(L,LUA_REGISTRYINDEX,"owned_calendar_time_arguments");
    calendar_time_arguments *a=lua_touserdata(L,-1);lua_pop(L,1);
    if(!a||a->hour<1||a->hour>23||a->minute<0||a->minute>59)return luaL_error(L,"calendar_time_arguments");
    lua_pushinteger(L,0);lua_setglobal(L,"PlayerIndex");
    lua_pushinteger(L,0);lua_setglobal(L,"PlayerId");
    lua_pushinteger(L,-1);lua_setglobal(L,"SubWorld");
    lua_getglobal(L,"fire_event");lua_pushliteral(L,"event_server_time");
    lua_pushinteger(L,a->hour);lua_pushinteger(L,a->minute);lua_call(L,3,0);return 0;
}
EXPORT int event_lua_calendar_version(void){return 1;}
EXPORT int event_lua_calendar_time(event_lua *r,int hour,int minute){
    if(!r||r->active||r->calendar_completed==INT32_MAX||hour<1||hour>23||minute<0||minute>59)return -1;
    diagnostic_state *d=diagnostic(r->L);if(!d||!d->ready||d->fire)return -1;
    calendar_time_arguments args={hour,minute};
    lua_pushlightuserdata(r->L,&args);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_calendar_time_arguments");
    d->fire=1;int status=protected_call(r,calendar_time_call);d->fire=0;
    if(status==LUA_OK)r->calendar_completed++;
    lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_calendar_time_arguments");return status;
}
