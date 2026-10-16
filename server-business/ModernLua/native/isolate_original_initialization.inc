/* Synchronous borrowed lifecycle budget, never retained after return. */
typedef int (*original_module_callback)(void*,int,const char*,size_t,const char*,size_t,const char*,size_t,int,int,int,int,int64_t*);
typedef struct {original_module_callback callback;void*context;} original_module_binding;
static int original_module_register(lua_State*L){
 original_module_binding*b=lua_touserdata(L,lua_upvalueindex(1));isolate_lua*r=owner(L);size_t nn,vn,pn;int64_t value=0;
 if(!r->active||!r->diagnostic_budget||r->initialized||lua_gettop(L)!=9)return luaL_error(L,"original_registration_phase");
 int priority=(int)luaL_checkinteger(L,1),talk=(int)luaL_checkinteger(L,4),begin=(int)luaL_checkinteger(L,5),end=(int)luaL_checkinteger(L,6);
 const char*name=luaL_checklstring(L,2,&nn),*view=luaL_checklstring(L,3,&vn),*path=luaL_checklstring(L,7,&pn);
 if(priority<=0||talk||begin||end||luaL_checkinteger(L,8)||luaL_checkinteger(L,9)||nn>255||vn>255||pn>255||memchr(name,0,nn)||memchr(view,0,vn)||memchr(path,0,pn))return luaL_error(L,"original_registration_configuration");
 if(b->callback(b->context,1,name,nn,view,vn,path,pn,priority,talk,begin,end,&value))return luaL_error(L,"original_registration_provider");
 lua_pushinteger(L,(lua_Integer)value);return 1;
}
static int original_module_date(lua_State*L){
 original_module_binding*b=lua_touserdata(L,lua_upvalueindex(1));size_t n;const char*f=luaL_checklstring(L,1,&n);int64_t value=0;
 if(!owner(L)->active||lua_gettop(L)!=1||n!=6||memcmp(f,"%Y%m%d",6)||b->callback(b->context,2,f,n,NULL,0,NULL,0,0,0,0,0,&value)||value<10101||value>99991231)return luaL_error(L,"original_registration_date");
 char text[9];snprintf(text,sizeof text,"%08lld",(long long)value);lua_pushstring(L,text);return 1;
}
static int original_module_number(lua_State*L){int ok;lua_Number n=lua_tonumberx(L,1,&ok);if(ok)lua_pushnumber(L,n);else lua_pushnil(L);return 1;}
EXPORT int isolate_init_original_support(isolate_lua*r,const unsigned char*s,size_t n){
 if(!r||r->active||r->loaded!=1||r->initialized||!s||!n||n>32768)return -1;
 r->active=1;r->remaining=r->budget;lua_pushcfunction(r->L,original_module_number);lua_setglobal(r->L,"tonumber");
 int status=luaL_loadbufferx(r->L,(const char*)s,n,"@original-isolate-registration","t");lua_sethook(r->L,hook,LUA_MASKCOUNT,100);if(!status)status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);if(status)capture(r,status);lua_settop(r->L,0);r->active=0;return status;
}
EXPORT int isolate_init_original_call(isolate_lua*r,int id,const char*path,int phase,const unsigned char*code,size_t n,int*budget,original_module_callback callback,void*context){
 if(!r||r->active||r->loaded!=1||!path||strlen(path)>255||id<1||id>4||!code||!n||n>8192||!budget||*budget<=0||!callback||r->diagnostic_budget||phase<0||phase>4)return -1;
 if((phase<=1&&r->initialized)||(phase>=2&&(r->initialized!=1||r->step!=phase-2)))return -1;
 if(phase>=2&&((phase==3&&!r->get_import)||(phase==4&&(!r->phase3||(id==4&&!r->oldsys_phase3)))))return -1;
 original_module_binding binding={callback,context};int*prior=r->diagnostic_budget;int old_date=LUA_NOREF;
 r->diagnostic_budget=budget;r->active=1;r->error[0]=0;r->id=id;strcpy(r->path,path);r->step_running=phase>=2?phase-1:0;
 lua_pushstring(r->L,path);lua_setglobal(r->L,"CALL_SCRIPT_NAME");
 if(phase==0){
  lua_getglobal(r->L,"date");old_date=luaL_ref(r->L,LUA_REGISTRYINDEX);
  lua_pushlightuserdata(r->L,&binding);lua_pushcclosure(r->L,original_module_date,1);lua_setglobal(r->L,"date");
  lua_pushlightuserdata(r->L,&binding);lua_pushcclosure(r->L,original_module_register,1);lua_setglobal(r->L,"RegIsolate");
 }
 int status=luaL_loadbufferx(r->L,(const char*)code,n,"@original-center-send","t");lua_sethook(r->L,hook,LUA_MASKCOUNT,100);if(!status)status=lua_pcall(r->L,0,0,0);lua_sethook(r->L,NULL,0,0);if(status)capture(r,status);
 if(phase==0){lua_rawgeti(r->L,LUA_REGISTRYINDEX,old_date);lua_setglobal(r->L,"date");luaL_unref(r->L,LUA_REGISTRYINDEX,old_date);lua_pushnil(r->L);lua_setglobal(r->L,"RegIsolate");}
 lua_settop(r->L,0);r->active=0;r->diagnostic_budget=prior;r->step_running=0;
 if(phase==1)r->initialized=status?-1:1;else if(phase>=2)r->step=status?-1:phase-1;return status;
}
