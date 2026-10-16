/* Same-center lifecycle below a live original event/baseHandler stack. */
typedef struct {original_init_binding original;int lifecycle;int day;} original_day_binding;
static original_day_binding *day_binding(event_lua*r){
 lua_getfield(r->L,LUA_REGISTRYINDEX,"owned_original_day");original_day_binding*b=lua_touserdata(r->L,-1);lua_pop(r->L,1);return b;
}
static int day_send(lua_State*L){
 event_lua*r=owner(L);original_day_binding*b=day_binding(r);
 if(!b||!r->active)return luaL_error(L,"original_day_send_owner");
 if(b->lifecycle)return original_send(L);
 diagnostic_state*d=diagnostic(L);size_t pn,n;const char*p=luaL_checklstring(L,1,&pn),*code=luaL_checklstring(L,2,&n);
 const char*target="\\settings\\static_script\\isolate\\base\\event_center\\base_handler\\main.lua";
 if(lua_gettop(L)!=2||!d||!d->fire||d->send||d->show||pn!=strlen(target)||memcmp(p,target,pn)||n<21||n>8192||memcmp(code,"handle_event_new_day(",21))return luaL_error(L,"original_day_target");
 d->send=1;int64_t result=0;int failed=d->call(d->context,1,code,n,0,&r->remaining,&result);d->send=0;
 if(failed)return luaL_error(L,"original_day_target_provider");
 if(result){lua_pushinteger(L,1);return 1;}return 0;
}
static int day_fire(lua_State*L){
 original_day_binding*b=day_binding(owner(L));if(!b)return luaL_error(L,"original_day_binding");
 lua_pushinteger(L,0);lua_setglobal(L,"PlayerIndex");lua_pushinteger(L,0);lua_setglobal(L,"PlayerId");lua_pushinteger(L,-1);lua_setglobal(L,"SubWorld");
 lua_getglobal(L,"fire_event");lua_pushliteral(L,"event_server_new_day");lua_pushinteger(L,b->day);lua_call(L,2,0);return 0;
}
EXPORT int event_lua_original_day_prepare(event_lua*r,const unsigned char*s,size_t n){
 if(!r||r->active||!s||!n||n>16384)return -1;
 r->active=1;r->remaining=r->budget;int top=lua_gettop(r->L);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);
 int status=luaL_loadbufferx(r->L,(const char*)s,n,"@original-day-source","t");if(!status)status=lua_pcall(r->L,0,0,0);
 if(status){capture(r,status);}
 lua_sethook(r->L,NULL,0,0);lua_settop(r->L,top);r->active=0;return status;
}
EXPORT int event_lua_original_day_fire(event_lua*r,int day,original_init_callback callback,void*context){
 if(!r||r->active||r->original_initialization||!callback||day<10101||day>99991231||r->calendar_completed==INT32_MAX)return -1;
 diagnostic_state*d=diagnostic(r->L);if(!d||!d->ready||d->fire)return -1;
 original_day_binding b={{callback,context,0,0,{0}},0,day};
 int saved[3];const char*names[]={"SendScript2VM","date","print"};
 for(int i=0;i<3;i++){lua_getglobal(r->L,names[i]);saved[i]=luaL_ref(r->L,LUA_REGISTRYINDEX);}
 lua_pushcfunction(r->L,day_send);lua_setglobal(r->L,"SendScript2VM");
 lua_pushcfunction(r->L,original_date);lua_setglobal(r->L,"date");
 lua_pushlightuserdata(r->L,&b);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_original_day");r->original_initialization=&b.original;
 d->fire=1;int status=protected_call(r,day_fire);d->fire=0;r->original_initialization=NULL;
 for(int i=0;i<3;i++){lua_rawgeti(r->L,LUA_REGISTRYINDEX,saved[i]);lua_setglobal(r->L,names[i]);luaL_unref(r->L,LUA_REGISTRYINDEX,saved[i]);}
 lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_original_day");if(!status){r->calendar_completed++;}
 return status;
}
EXPORT int event_lua_original_day_enter(event_lua*r,const unsigned char*code,size_t n){
 if(!r||!r->active||!code||!n||n>8192)return -1;
 original_day_binding*b=day_binding(r);diagnostic_state*d=diagnostic(r->L);
 if(!b||b->lifecycle||!d||!d->fire||!d->send||b->original.in_send||b->original.nested)return -1;
 int top=lua_gettop(r->L);b->lifecycle=1;
 lua_getglobal(r->L,"print");int print=luaL_ref(r->L,LUA_REGISTRYINDEX);lua_pushcfunction(r->L,original_print);lua_setglobal(r->L,"print");
 int status=luaL_loadbufferx(r->L,(const char*)code,n,"@original-base-newday-send","t");if(!status)status=lua_pcall(r->L,0,0,0);
 if(status){capture(r,status);}
 lua_settop(r->L,top);lua_rawgeti(r->L,LUA_REGISTRYINDEX,print);lua_setglobal(r->L,"print");luaL_unref(r->L,LUA_REGISTRYINDEX,print);b->lifecycle=0;return status;
}
static int day_enable(lua_State*L){
 const char*path=luaL_checkstring(L,1);lua_getglobal(L,"enable_isolate_event_dispatch");lua_pushstring(L,path);lua_pushinteger(L,-1);lua_pushinteger(L,1);lua_call(L,3,0);return 0;
}
EXPORT int event_lua_original_day_enable(event_lua*r,const char*path){
 if(!r||!path)return -1;
 original_day_binding*b=day_binding(r);if(!b||!b->lifecycle)return -1;
 int top=original_nested_begin(r,path,day_enable);if(top<0)return -1;lua_pushstring(r->L,path);return original_nested_end(r,top,1,0);
}
static int day_notify(lua_State*L){lua_getglobal(L,"__event_center_on_new_day__");lua_pushvalue(L,1);lua_call(L,1,0);return 0;}
EXPORT int event_lua_original_day_notify(event_lua*r,const char*path,int day){
 if(!r||!path||day<10101||day>99991231)return -1;
 original_day_binding*b=day_binding(r);if(!b||!b->lifecycle)return -1;
 int top=original_nested_begin(r,path,day_notify);if(top<0)return -1;lua_pushinteger(r->L,day);return original_nested_end(r,top,1,0);
}
EXPORT int event_lua_original_day_event_date(event_lua*r,int*out){
 if(!r||r->active||!out)return -1;
 int top=lua_gettop(r->L);lua_getglobal(r->L,"EventImpl");lua_getfield(r->L,-1,"today_date");int ok=0;lua_Integer value=lua_tointegerx(r->L,-1,&ok);lua_settop(r->L,top);if(!ok||value<0||value>99991231)return -1;*out=(int)value;return 0;
}
static int original_time_call(lua_State*L){
 lua_getfield(L,LUA_REGISTRYINDEX,"owned_calendar_time_arguments");calendar_time_arguments*a=lua_touserdata(L,-1);lua_pop(L,1);
 if(!a||a->hour<0||a->hour>23||a->minute<0||a->minute>59)return luaL_error(L,"original_time_arguments");
 lua_pushinteger(L,0);lua_setglobal(L,"PlayerIndex");lua_pushinteger(L,0);lua_setglobal(L,"PlayerId");lua_pushinteger(L,-1);lua_setglobal(L,"SubWorld");
 lua_getglobal(L,"fire_event");lua_pushliteral(L,"event_server_time");lua_pushinteger(L,a->hour);lua_pushinteger(L,a->minute);lua_call(L,3,0);return 0;
}
EXPORT int event_lua_original_calendar_time(event_lua*r,int hour,int minute){
 if(!r||r->active||r->calendar_completed==INT32_MAX||hour<0||hour>23||minute<0||minute>59)return -1;
 diagnostic_state*d=diagnostic(r->L);if(!d||!d->ready||d->fire)return -1;calendar_time_arguments a={hour,minute};
 lua_pushlightuserdata(r->L,&a);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_calendar_time_arguments");d->fire=1;int status=protected_call(r,original_time_call);d->fire=0;
 if(!status){r->calendar_completed++;}
 lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_calendar_time_arguments");return status;
}
