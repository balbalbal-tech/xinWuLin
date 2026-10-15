/* Read the actual loaded module configuration before initialization. */
static int list_configuration(lua_State *L){
 lua_getglobal(L,"t_isolate_base_cfg");luaL_checktype(L,-1,LUA_TTABLE);int t=lua_gettop(L);
 const char *numbers[]={"nPriority","nTalkBeginDate","nBeginDate","nEndDate"};
 for(int i=0;i<4;i++){lua_getfield(L,t,numbers[i]);lua_Integer v=luaL_checkinteger(L,-1);if(v<INT32_MIN||v>INT32_MAX)return luaL_error(L,"isolate_configuration_range");}
 lua_getfield(L,t,"szEngName");lua_getfield(L,t,"szViewName");
 for(int i=0;i<2;i++){size_t n;const char *s=luaL_checklstring(L,t+5+i,&n);if(n>255||memchr(s,0,n))return luaL_error(L,"isolate_configuration_text");}
 return 6;
}
EXPORT int isolate_init_list_configuration(isolate_lua *r,int32_t *values4,char *name256,char *view256){
 if(!r||r->active||r->loaded!=1||r->initialized||!values4||!name256||!view256)return -1;
 r->active=1;r->remaining=r->budget;r->error[0]=0;lua_pushcfunction(r->L,list_configuration);lua_sethook(r->L,hook,LUA_MASKCOUNT,100);
 int status=lua_pcall(r->L,0,6,0);lua_sethook(r->L,NULL,0,0);
 if(status==LUA_OK){for(int i=0;i<4;i++)values4[i]=(int32_t)lua_tointeger(r->L,i+1);strcpy(name256,lua_tostring(r->L,5));strcpy(view256,lua_tostring(r->L,6));}else capture(r,status);
 lua_settop(r->L,0);r->active=0;return status;
}
