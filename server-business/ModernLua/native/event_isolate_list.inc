/* Same EventCenter Lua state. This leaf never initializes modules or fires events. */
static int list_support_call(lua_State *L){
 const char *names[]={"IsolateCenterImpl","_check_date","_dec_order_insert","__owned_sort_isolate_list","__owned_isolate_load_attempt","__owned_isolate_init_return"};
 for(int i=0;i<6;i++){lua_pushglobaltable(L);lua_pushstring(L,names[i]);lua_rawget(L,-2);if(!lua_isnil(L,-1))return luaL_error(L,"isolate_list_definition_already_owned");lua_pop(L,2);}
 size_t n;const char *s=luaL_checklstring(L,1,&n);int status=luaL_loadbufferx(L,s,n,"@verified-isolate-list","t");if(status!=LUA_OK)return lua_error(L);lua_call(L,0,0);return 0;
}
static int list_add_call(lua_State *L){
 lua_getglobal(L,"IsolateCenterImpl");lua_getfield(L,-1,"add_isolate");lua_pushvalue(L,-2);
 for(int i=1;i<=7;i++){lua_pushvalue(L,i);}
 lua_pushinteger(L,0);lua_pushinteger(L,0);lua_call(L,10,1);
 if(!lua_isinteger(L,-1)||lua_tointeger(L,-1)!=0)return luaL_error(L,"isolate_list_registration_result");
 return 0;
}
static int list_sort_call(lua_State *L){lua_getglobal(L,"__owned_sort_isolate_list");lua_call(L,0,0);return 0;}
static int list_check_call(lua_State *L){
 int n=(int)luaL_checkinteger(L,1);const char *path=luaL_checkstring(L,2),*view=luaL_checkstring(L,3);lua_getglobal(L,"IsolateCenterImpl");lua_getfield(L,-1,"list");
 if(lua_rawlen(L,-1)!=4)return luaL_error(L,"isolate_list_count");
 lua_rawgeti(L,-1,n);luaL_checktype(L,-1,LUA_TTABLE);lua_rawgeti(L,-1,1);
 if(luaL_checkinteger(L,-1)!=n)return luaL_error(L,"isolate_list_id");
 lua_pop(L,1);lua_rawgeti(L,-1,8);
 if(strcmp(luaL_checkstring(L,-1),path))return luaL_error(L,"isolate_list_path_order");
 lua_pop(L,1);lua_rawgeti(L,-1,4);if(strcmp(luaL_checkstring(L,-1),view))return luaL_error(L,"isolate_list_view_bytes");
 return 0;
}
static int list_finish(event_lua *r,int nargs){lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,nargs,0,0);lua_sethook(r->L,NULL,0,0);if(status!=LUA_OK)capture(r,status);lua_settop(r->L,0);r->active=0;return status;}
static int list_begin(event_lua *r,lua_CFunction fn){if(!r||r->active||r->initialized!=1)return -1;r->active=1;r->remaining=r->budget;r->error[0]=0;lua_pushcfunction(r->L,fn);return 0;}
EXPORT int event_lua_isolate_list_support(event_lua *r,const unsigned char *source,size_t length){if(!source||length>32768||list_begin(r,list_support_call))return -1;lua_pushlstring(r->L,(const char *)source,length);return list_finish(r,1);}
EXPORT int event_lua_isolate_list_add(event_lua *r,int priority,const char *name,const char *view,int talk,int begin,int end,const char *path){
 if(!name||!view||!path||strlen(name)>255||strlen(view)>255||strlen(path)>255||priority<=0||talk||begin||end||list_begin(r,list_add_call))return -1;
 lua_pushinteger(r->L,priority);lua_pushstring(r->L,name);lua_pushstring(r->L,view);lua_pushinteger(r->L,talk);lua_pushinteger(r->L,begin);lua_pushinteger(r->L,end);lua_pushstring(r->L,path);return list_finish(r,7);
}
EXPORT int event_lua_isolate_list_sort(event_lua *r){if(list_begin(r,list_sort_call))return -1;return list_finish(r,0);}
EXPORT int event_lua_isolate_list_check(event_lua *r,int id,const char *path,const char *view){if(!view||strlen(view)>255||id<1||id>4||!path||strlen(path)>255||list_begin(r,list_check_call))return -1;lua_pushinteger(r->L,id);lua_pushstring(r->L,path);lua_pushstring(r->L,view);return list_finish(r,3);}
/* Exact source count-write leaves; deliberately never writes has_finish_init. */
static int list_stage_call(lua_State *L){
 int op=(int)luaL_checkinteger(L,1);
 if(op){lua_getglobal(L,op==1?"__owned_isolate_load_attempt":"__owned_isolate_init_return");lua_call(L,0,0);}
 lua_getglobal(L,"IsolateCenterImpl");const char *keys[]={"load_cnt","init_cnt","has_finish_init"};
 for(int i=0;i<3;i++){lua_getfield(L,-1-i,keys[i]);lua_Integer v=luaL_checkinteger(L,-1);if(v<0||v>4)return luaL_error(L,"isolate_stage_count_domain");}
 return 3;
}
EXPORT int event_lua_isolate_stage(event_lua *r,int operation,int32_t *values3){
 if(operation<0||operation>2||!values3||list_begin(r,list_stage_call))return -1;
 lua_pushinteger(r->L,operation);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,3,0);lua_sethook(r->L,NULL,0,0);
 if(status==LUA_OK){for(int i=0;i<3;i++)values3[i]=(int32_t)lua_tointeger(r->L,i+1);}else capture(r,status);
 lua_settop(r->L,0);r->active=0;return status;
}
