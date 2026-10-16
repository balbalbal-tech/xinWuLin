/* This binding exists only during the real baseHandler new-day invocation. */
typedef int (*original_day_module_callback)(void*,int,const char*,size_t,const char*,size_t,int*,int64_t*);
typedef struct {original_day_module_callback call;void*context;int phase,optional;} original_day_module_binding;
static original_day_module_binding*module_day(lua_State*L){lua_getfield(L,LUA_REGISTRYINDEX,"owned_original_module_day");original_day_module_binding*b=lua_touserdata(L,-1);lua_pop(L,1);return b;}
static int module_day_provider(lua_State*L,int op,const char*a,size_t an,const char*b,size_t bn,int64_t*value){
 isolate_lua*r=owner(L);original_day_module_binding*d=module_day(L);
 if(!r->active||!r->diagnostic_budget||!d||d->call(d->context,op,a,an,b,bn,r->diagnostic_budget,value))return luaL_error(L,"original_module_day_provider");
 return 0;
}
static int module_day_send(lua_State*L){
 original_day_module_binding*d=module_day(L);size_t pn,n;const char*p=luaL_checklstring(L,1,&pn),*c=luaL_checklstring(L,2,&n);int64_t result=0;
 const char*target="\\settings\\static_script\\isolate\\base\\script_data_center.lua";
 if(!d||d->phase!=-1||lua_gettop(L)!=2||pn!=strlen(target)||memcmp(p,target,pn)||n>8192||n<34||memcmp(c,"isolate_center_handle_on_new_day(",33))return luaL_error(L,"original_module_day_send");
 module_day_provider(L,1,p,pn,c,n,&result);lua_pushinteger(L,result);return 1;
}
static int module_day_update(lua_State*L){
 original_day_module_binding*d=module_day(L);size_t pn;const char*p=luaL_checklstring(L,1,&pn);int64_t result=0;
 if(!d||d->phase!=1||lua_gettop(L)!=2||luaL_checkinteger(L,2)!=0||pn!=strlen(owner(L)->path)||memcmp(p,owner(L)->path,pn))return luaL_error(L,"original_module_day_update");
 module_day_provider(L,4,p,pn,NULL,0,&result);lua_pushinteger(L,result);return 1;
}
static int module_day_enable(lua_State*L){
 original_day_module_binding*d=module_day(L);size_t pn;const char*p=luaL_checklstring(L,1,&pn);int64_t result=0;
 if(!d||d->phase!=1||lua_gettop(L)!=2||luaL_checkinteger(L,2)!=-1||pn!=strlen(owner(L)->path)||memcmp(p,owner(L)->path,pn))return luaL_error(L,"original_module_day_enable");
 module_day_provider(L,3,p,pn,NULL,0,&result);lua_pushinteger(L,result);return 1;
}
static int module_day_missing(lua_State*L){
 original_day_module_binding*d=module_day(L);const char*name=lua_tostring(L,2);
 if(d&&d->phase==1&&name&&!strcmp(name,"on_new_day")){
  int64_t result=0;module_day_provider(L,5,name,strlen(name),NULL,0,&result);d->optional++;lua_pushnil(L);return 1;
 }
 lua_pushvalue(L,lua_upvalueindex(1));lua_pushvalue(L,1);lua_pushvalue(L,2);lua_call(L,2,1);return 1;
}
static int module_day_register(lua_State*L){
 /* Same original validation/callback layout; only the retained initialized state differs. */
 original_module_binding*b=lua_touserdata(L,lua_upvalueindex(1));isolate_lua*r=owner(L);size_t nn,vn,pn;int64_t value=0;
 original_day_module_binding*d=module_day(L);
 if(!r->active||!r->diagnostic_budget||!d||d->phase!=0||r->step!=3||lua_gettop(L)!=9)return luaL_error(L,"original_day_registration_phase");
 int priority=(int)luaL_checkinteger(L,1),talk=(int)luaL_checkinteger(L,4),begin=(int)luaL_checkinteger(L,5),end=(int)luaL_checkinteger(L,6);
 const char*name=luaL_checklstring(L,2,&nn),*view=luaL_checklstring(L,3,&vn),*path=luaL_checklstring(L,7,&pn);
 if(priority<=0||talk||begin||end||luaL_checkinteger(L,8)||luaL_checkinteger(L,9)||nn>255||vn>255||pn>255||memchr(name,0,nn)||memchr(view,0,vn)||memchr(path,0,pn))return luaL_error(L,"original_day_registration_configuration");
 if(b->callback(b->context,1,name,nn,view,vn,path,pn,priority,talk,begin,end,&value))return luaL_error(L,"original_day_registration_provider");
 lua_pushinteger(L,value);return 1;
}
EXPORT int isolate_init_original_day_support(isolate_lua*r,const unsigned char*s,size_t n){
 if(!r||r->active||r->step!=3||!s||!n||n>16384)return -1;
 r->active=1;r->remaining=r->budget;int top=lua_gettop(r->L);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);
 int status=luaL_loadbufferx(r->L,(const char*)s,n,"@original-module-day-source","t");if(!status)status=lua_pcall(r->L,0,0,0);
 if(status){capture(r,status);}
 lua_sethook(r->L,NULL,0,0);lua_settop(r->L,top);r->active=0;return status;
}
static int module_day_qualify(lua_State*L){
 isolate_lua*r=owner(L);original_day_module_binding*d=module_day(L);
 if(!d)return luaL_error(L,"original_day_qualify_owner");
 if(d->phase==-1){
  int matches=0;lua_getfield(L,LUA_REGISTRYINDEX,"watch_refs");
  for(int i=1;i<=r->watches;i++){
   lua_rawgeti(L,-1,i);lua_rawgeti(L,-1,1);const char*name=luaL_checkstring(L,-1);
   if(!strcmp(name,"handle_event_new_day")){lua_getglobal(L,name);lua_rawgeti(L,-3,2);if(!lua_isfunction(L,-1)||!lua_rawequal(L,-1,-2))return luaL_error(L,"original_day_changed_reference");lua_pop(L,2);matches++;}
   lua_pop(L,2);
  }
  lua_pop(L,1);if(matches!=1)return luaL_error(L,"original_day_watch_identity");
  lua_pushinteger(L,0);lua_setglobal(L,"PlayerIndex");lua_pushinteger(L,0);lua_setglobal(L,"PlayerId");lua_pushinteger(L,-1);lua_setglobal(L,"SubWorld");
 }
 if(d->phase==1){lua_pushglobaltable(L);lua_pushliteral(L,"on_new_day");lua_rawget(L,-2);if(!lua_isnil(L,-1))return luaL_error(L,"original_day_optional_handler_not_restored");lua_pop(L,2);}
 return 0;
}
EXPORT int isolate_init_original_day_call(isolate_lua*r,int phase,const unsigned char*code,size_t n,int*budget,original_day_module_callback cb,void*ctx,original_module_callback reg){
 if(!r||r->step!=3||!code||!n||n>8192||!budget||*budget<=0||!cb||phase< -1||phase>1||(phase==0&&!reg))return -1;
 original_day_module_binding*outer=module_day(r->L);
 if(r->active&&(!outer||outer->phase!=-1||r->id!=2||phase<0||r->diagnostic_budget!=budget))return -1;
 if(!r->active&&outer)return -1;
 if(phase==-1&&(r->active||r->id!=2||n<21||memcmp(code,"handle_event_new_day(",21)))return -1;
 int top=lua_gettop(r->L),active=r->active;int*prior=r->diagnostic_budget;lua_Hook prior_hook=lua_gethook(r->L);int mask=lua_gethookmask(r->L),count=lua_gethookcount(r->L);
 original_day_module_binding binding={cb,ctx,phase,0};original_module_binding registration={reg,ctx};
 const char*names[]={"SendScript2VM","UpdateIsolateOpenTime","EnableIsolateEventDispatch","date","RegIsolate","PlayerIndex","PlayerId","SubWorld"};int refs[8];
 for(int i=0;i<8;i++){lua_pushglobaltable(r->L);lua_pushstring(r->L,names[i]);lua_rawget(r->L,-2);lua_remove(r->L,-2);refs[i]=luaL_ref(r->L,LUA_REGISTRYINDEX);}
 lua_pushglobaltable(r->L);lua_getmetatable(r->L,-1);lua_getfield(r->L,-1,"__index");int index=luaL_ref(r->L,LUA_REGISTRYINDEX);lua_rawgeti(r->L,LUA_REGISTRYINDEX,index);lua_pushcclosure(r->L,module_day_missing,1);lua_setfield(r->L,-2,"__index");lua_pop(r->L,2);
 lua_pushlightuserdata(r->L,&binding);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_original_module_day");r->active=1;r->diagnostic_budget=budget;
 lua_pushcfunction(r->L,module_day_send);lua_setglobal(r->L,"SendScript2VM");lua_pushcfunction(r->L,module_day_update);lua_setglobal(r->L,"UpdateIsolateOpenTime");lua_pushcfunction(r->L,module_day_enable);lua_setglobal(r->L,"EnableIsolateEventDispatch");
 if(phase==0){lua_pushlightuserdata(r->L,&registration);lua_pushcclosure(r->L,original_module_date,1);lua_setglobal(r->L,"date");lua_pushlightuserdata(r->L,&registration);lua_pushcclosure(r->L,module_day_register,1);lua_setglobal(r->L,"RegIsolate");}
 lua_sethook(r->L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(r->L,module_day_qualify);int status=lua_pcall(r->L,0,0,0);if(!status)status=luaL_loadbufferx(r->L,(const char*)code,n,"@original-module-newday","t");if(!status)status=lua_pcall(r->L,0,0,0);if(status){capture(r,status);}
 
 lua_settop(r->L,top);for(int i=0;i<8;i++){lua_rawgeti(r->L,LUA_REGISTRYINDEX,refs[i]);lua_setglobal(r->L,names[i]);luaL_unref(r->L,LUA_REGISTRYINDEX,refs[i]);}
 lua_pushglobaltable(r->L);lua_getmetatable(r->L,-1);lua_rawgeti(r->L,LUA_REGISTRYINDEX,index);lua_setfield(r->L,-2,"__index");lua_pop(r->L,2);luaL_unref(r->L,LUA_REGISTRYINDEX,index);
 if(outer)lua_pushlightuserdata(r->L,outer);else lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"owned_original_module_day");
 lua_sethook(r->L,prior_hook,mask,count);r->diagnostic_budget=prior;r->active=active;return status;
}
