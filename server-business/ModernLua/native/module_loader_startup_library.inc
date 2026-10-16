/* Original 8A3791: an unregistered library returns zero values and installs
   nothing. The bounded owner supplies the actual default startup registry. */
typedef int (*startup_library_callback)(void*,const char*,size_t,int*);
typedef struct {startup_library_callback callback;void*context;} startup_library_binding;
static int startup_library_call(lua_State*L){
 loader*r=owner(L);startup_library_binding*b=lua_touserdata(L,lua_upvalueindex(1));
 if(!r->active||!b||!b->callback)return luaL_error(L,"startup_library_owner_lifetime");
 if(lua_gettop(L)==0)return 0;
 size_t n=0;const char*name=lua_tolstring(L,1,&n);
 if(!name||!n||!name[0])return 0;
 /* Original std::string(const char*) ends at the first NUL. */
 const char*zero=memchr(name,0,n);if(zero)n=(size_t)(zero-name);
 if(n>255)return luaL_error(L,"startup_library_name_budget");
 int found=0;if(b->callback(b->context,name,n,&found))return luaL_error(L,"startup_library_lookup_failed");
 if(found)return luaL_error(L,"startup_library_registered_entry_unsupported");
 return 0;
}
static int startup_library_install(lua_State*L){
 loader*r=owner(L);startup_library_binding*input=lua_touserdata(L,1);
 lua_getfield(L,LUA_REGISTRYINDEX,"startup_library_binding");if(!lua_isnil(L,-1))return luaL_error(L,"startup_library_already_installed");lua_pop(L,1);
 startup_library_binding*b=lua_newuserdatauv(L,sizeof*b,0);*b=*input;
 lua_pushvalue(L,-1);lua_setfield(L,LUA_REGISTRYINDEX,"startup_library_binding");
 lua_pushcclosure(L,startup_library_call,1);lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
 lua_pushliteral(L,"IncludeLib");lua_pushvalue(L,-3);lua_rawset(L,-3);return 0;
}
API int module_loader_startup_library_version(void){return 1;}
API int module_loader_install_startup_library(loader*r,startup_library_callback callback,void*context){
 if(!r||r->active||r->failed||r->count!=1||!callback)return -1;
 startup_library_binding binding={callback,context};r->active=1;r->remaining=3000000;r->error[0]=0;
 lua_pushcfunction(r->L,startup_library_install);lua_pushlightuserdata(r->L,&binding);
 lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);lua_sethook(r->L,NULL,0,0);
 if(status){fail_text(r,"startup library install");r->failed=1;}lua_settop(r->L,0);r->active=0;return status;
}
