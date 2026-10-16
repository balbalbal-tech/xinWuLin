/* Exact target of the typed original talk SendScript2VM. No fresh budget. */
typedef int (*npc_script_validate_fn)(void*,void*,int,int,int);
typedef int (*npc_script_reader_fn)(void*,int,int,int,int*,int*,int*,unsigned char*,size_t,size_t*,int*);
typedef int (*npc_script_reader_v3_fn)(void*,int,int,int,int,int*,int*,int*,unsigned char*,size_t,size_t*,int*);
typedef int (*npc_script_say_fn)(void*,int,const unsigned char*,size_t,int,const unsigned char*const*,const size_t*);
typedef int (*npc_script_talk_fn)(void*,int,int,const unsigned char*,size_t,const unsigned char*,size_t);
typedef struct {loader*r;void*token;int*remaining;npc_script_validate_fn validate;int module,reference,player,world,entered,unsupported;npc_script_reader_fn reader;void*reader_context;npc_script_reader_v3_fn reader_v3;npc_script_say_fn say;void*say_context;int phase;npc_script_talk_fn talk;void*talk_context;} npc_script_call;
static npc_script_call*npc_script_current(lua_State*L){
 lua_getfield(L,LUA_REGISTRYINDEX,"npc_script_borrow");npc_script_call*b=lua_touserdata(L,-1);lua_pop(L,1);
 if(!b||b->r!=owner(L)||!b->r->active||b->r->current!=b->module||b->r->fallback!=b->module||b->validate(b->r,b->token,b->module,b->player,b->phase)){
  luaL_error(L,"npc_script_borrow_closed");
 }
 return b;
}
static void npc_script_hook(lua_State*L,lua_Debug*a){(void)a;npc_script_call*b=npc_script_current(L);*b->remaining-=100;if(*b->remaining<=0)luaL_error(L,"npc_script_shared_budget");}
static int npc_script_read(lua_State*L){
 npc_script_call*b=npc_script_current(L);int op=(int)lua_tointeger(L,lua_upvalueindex(1));
 if(op!=1&&op!=2&&op!=3&&op!=4&&op!=5){b->unsupported=1;return luaL_error(L,"npc_script_reader_operation");}
 /* E477C9/E56464 ignore arguments. E53530 returns no results without
    arg1, otherwise truncates lua_tonumber to signed32 and ignores extras. */
 int argument=0,argument2=0;
 if(op==5){
  if(lua_gettop(L)>1){lua_pushnil(L);return 1;}
  argument=b->player;
  if(lua_gettop(L)==1){lua_Number a=lua_tonumber(L,1);argument=!(a>=-2147483648.0&&a<2147483648.0)?INT32_MIN:(int32_t)a;}
  if(argument!=b->player){b->unsupported=1;return luaL_error(L,"npc_script_GetLevel_foreign_player");}
 }
 if(op==4){if(lua_gettop(L)!=2){lua_pushnil(L);return 1;}lua_Number a=lua_tonumber(L,1),b2=lua_tonumber(L,2);argument=!(a>=-2147483648.0&&a<2147483648.0)?INT32_MIN:(int32_t)a;argument2=!(b2>=-2147483648.0&&b2<2147483648.0)?INT32_MIN:(int32_t)b2;}
 if(op==3){if(lua_gettop(L)==0)return 0;lua_Number n=lua_tonumber(L,1);argument=!(n>=-2147483648.0&&n<2147483648.0)?INT32_MIN:(int32_t)n;}
 if(!b->reader&&!b->reader_v3){b->unsupported=1;return luaL_error(L,"npc_script_GetWorldPos_provider_unavailable");}
 int map=0,x=0,y=0,has=0;unsigned char bytes[8192];size_t n=0;
 /* The managed callback returns completely before any Lua error is raised. */
 int status=b->reader_v3?b->reader_v3(b->reader_context,op,b->player,argument,argument2,&map,&x,&y,bytes,sizeof bytes,&n,&has):b->reader(b->reader_context,op,b->player,argument,&map,&x,&y,bytes,sizeof bytes,&n,&has);
 if(status||!b->r->active||b->r->current!=b->module||b->r->fallback!=b->module||
    b->validate(b->r,b->token,b->module,b->player,b->phase)||n>sizeof bytes||
    (has!=0&&has!=1)||((op==1||op==3||op==4||op==5)&&(has!=1||n!=0))||(op==2&&(n>31||(!has&&n)||memchr(bytes,0,n)))){
  b->unsupported=1;return luaL_error(L,"npc_script_reader_provider_failed");
 }
 if(op==1){lua_pushnumber(L,map);lua_pushnumber(L,x);lua_pushnumber(L,y);return 3;}
 if(op==5){lua_pushnumber(L,map);return 1;}
 if(op==4){lua_pushnumber(L,map==-1?0:map);return 1;}
 if(op==3){lua_pushnumber(L,map);return 1;}
 if(op==2){if(has)lua_pushlstring(L,(const char*)bytes,n);else lua_pushnil(L);return 1;}
 b->unsupported=1;return luaL_error(L,"npc_script_reader_operation");
}
static int npc_script_say(lua_State*L){
 npc_script_call*b=npc_script_current(L);size_t title_n=0;const unsigned char*options[50];size_t lengths[50];
 if(!b->say||lua_gettop(L)<2||lua_type(L,1)!=LUA_TSTRING||lua_isnumber(L,1)||!lua_isnumber(L,2)){
  b->unsupported=1;return luaL_error(L,"npc_script_say_string_table_domain");
 }
 lua_Number raw=lua_tonumber(L,2);int count=!(raw>=0&&raw<51)?-1:(int)raw;
 const unsigned char*title=(const unsigned char*)lua_tolstring(L,1,&title_n);
 if(count<0||title_n>2047||memchr(title,0,title_n)||(count>0&&!lua_istable(L,3))||!lua_checkstack(L,58)){
  b->unsupported=1;return luaL_error(L,"npc_script_say_input_domain");
 }
 for(int i=0;i<count;i++){
  lua_pushnumber(L,i+1);lua_gettable(L,3);
  if(lua_type(L,-1)!=LUA_TSTRING){b->unsupported=1;return luaL_error(L,"npc_script_say_option_type");}
  options[i]=(const unsigned char*)lua_tolstring(L,-1,&lengths[i]);
  if(lengths[i]>255||memchr(options[i],0,lengths[i])){b->unsupported=1;return luaL_error(L,"npc_script_say_option_domain");}
  /* Keep every original option rooted until the one synchronous Issue call. */
 }
 int status=b->say(b->say_context,b->player,title,title_n,count,options,lengths);
 if(status||!b->r->active||b->r->current!=b->module||b->r->fallback!=b->module||b->validate(b->r,b->token,b->module,b->player,b->phase)){
  b->unsupported=1;return luaL_error(L,"npc_script_say_provider_failed");
 }
 return 0;
}
static int npc_script_main(lua_State*L){
 npc_script_call*b=npc_script_current(L);loader*r=b->r;
 lua_pushcfunction(L,validate_function_entry);lua_pushinteger(L,b->module);lua_pushliteral(L,"main");lua_pushinteger(L,b->reference);lua_call(L,3,0);
 lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[b->module].table);int env=lua_gettop(L);
 /* E75F5C copies only these two globals; no PlayerId assignment/restoration. */
 lua_pushnumber(L,b->player);lua_setfield(L,env,"PlayerIndex");lua_pushnumber(L,b->world);lua_setfield(L,env,"SubWorld");
 lua_pushinteger(L,1);lua_pushcclosure(L,npc_script_read,1);lua_setfield(L,env,"GetWorldPos");
 if(b->reader||b->reader_v3){lua_pushinteger(L,2);lua_pushcclosure(L,npc_script_read,1);lua_setfield(L,env,"GetTargetNpcName");lua_pushinteger(L,3);lua_pushcclosure(L,npc_script_read,1);lua_setfield(L,env,"IsSubSystemOpen");}
 if(b->reader_v3){lua_pushinteger(L,4);lua_pushcclosure(L,npc_script_read,1);lua_setfield(L,env,"GetLifeSkillLevel");}
 if(b->say){lua_pushcfunction(L,npc_script_say);lua_setfield(L,env,"Say");}
 if(luaL_loadbufferx(L,"main()",6,"SendScript2VM","t"))return lua_error(L);
 lua_getfield(L,LUA_REGISTRYINDEX,"dynamic_environment");if(!lua_setupvalue(L,-2,1))return luaL_error(L,"npc_script_environment_missing");
 b->entered=1;lua_call(L,0,0);return 0;
}
static int npc_script_execute(loader*r,int module,uint32_t hash,int reference,int player,int world,void*token,int*remaining,npc_script_validate_fn validate,npc_script_reader_fn reader,void*reader_context,npc_script_reader_v3_fn reader_v3,npc_script_say_fn say,void*say_context,int*result,int*entered,int*unsupported){
 if(!r||r->active||r->failed||module<=0||module>=r->count||r->modules[module].status!=1||r->modules[module].hash!=hash||player<=0||player>=1800||!token||!remaining||*remaining<=0||!validate||!result||!entered||!unsupported)return -1;
 if(validate(r,token,module,player,6))return -1;
 int top=lua_gettop(r->L),prior=r->current,fallback=r->fallback;lua_Hook prior_hook=lua_gethook(r->L);int prior_mask=lua_gethookmask(r->L),prior_count=lua_gethookcount(r->L);
 npc_script_call binding={r,token,remaining,validate,module,reference,player,world,0,0,reader,reader_context,reader_v3,say,say_context,6,NULL,NULL};
 r->active=1;r->current=module;r->fallback=module;r->error[0]=0;
 lua_pushlightuserdata(r->L,&binding);lua_setfield(r->L,LUA_REGISTRYINDEX,"npc_script_borrow");
 lua_pushcfunction(r->L,npc_script_main);lua_sethook(r->L,npc_script_hook,LUA_MASKCOUNT,100);
 int status=lua_pcall(r->L,0,0,0);if(status)fail_text(r,"NPC main");
 lua_sethook(r->L,prior_hook,prior_mask,prior_count);
 *result=status?0:1;*entered=binding.entered;*unsupported=binding.unsupported;
 lua_rawgeti(r->L,LUA_REGISTRYINDEX,r->modules[module].table);lua_pushnil(r->L);lua_setfield(r->L,-2,"GetWorldPos");
 if(reader||reader_v3){lua_pushnil(r->L);lua_setfield(r->L,-2,"GetTargetNpcName");lua_pushnil(r->L);lua_setfield(r->L,-2,"IsSubSystemOpen");}
 if(reader_v3){lua_pushnil(r->L);lua_setfield(r->L,-2,"GetLifeSkillLevel");}
 if(say){lua_pushnil(r->L);lua_setfield(r->L,-2,"Say");}
 lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"npc_script_borrow");
 lua_settop(r->L,top);r->current=prior;r->fallback=fallback;r->active=0;return 0;
}

/* Old export keeps its original finite unsupported-provider behavior. */
API int module_loader_npc_main(loader*r,int module,uint32_t hash,int reference,int player,int world,void*token,int*remaining,npc_script_validate_fn validate,int*result,int*entered,int*unsupported){
 return npc_script_execute(r,module,hash,reference,player,world,token,remaining,validate,NULL,NULL,NULL,NULL,NULL,result,entered,unsupported);
}
API int module_loader_npc_reader_abi(void){return 1;}
API int module_loader_npc_main_v2(loader*r,int module,uint32_t hash,int reference,int player,int world,void*token,int*remaining,npc_script_validate_fn validate,npc_script_reader_fn reader,void*reader_context,int*result,int*entered,int*unsupported){
 if(!reader)return -1;
 return npc_script_execute(r,module,hash,reference,player,world,token,remaining,validate,reader,reader_context,NULL,NULL,NULL,result,entered,unsupported);
}

API int module_loader_npc_reader_v3_abi(void){return 1;}
API int module_loader_npc_main_v3(loader*r,int module,uint32_t hash,int reference,int player,int world,void*token,int*remaining,npc_script_validate_fn validate,npc_script_reader_v3_fn reader,void*reader_context,int*result,int*entered,int*unsupported){
 if(!reader)return -1;
 return npc_script_execute(r,module,hash,reference,player,world,token,remaining,validate,NULL,reader_context,reader,NULL,NULL,result,entered,unsupported);
}

API int module_loader_npc_say_abi(void){return 1;}
API int module_loader_npc_main_v4(loader*r,int module,uint32_t hash,int reference,int player,int world,void*token,int*remaining,npc_script_validate_fn validate,npc_script_reader_v3_fn reader,void*reader_context,npc_script_say_fn say,void*say_context,int*result,int*entered,int*unsupported){
 if(!reader||!say)return -1;
 return npc_script_execute(r,module,hash,reference,player,world,token,remaining,validate,NULL,reader_context,reader,say,say_context,result,entered,unsupported);
}

/* A new issued-choice continuation, never a retained center talk token. */
typedef struct {loader*r;int module,reference,player,player_id,world,entered;void*token;int*remaining;npc_script_validate_fn validate;} npc_exit_call;
static npc_exit_call*npc_exit_current(lua_State*L){
 lua_getfield(L,LUA_REGISTRYINDEX,"npc_exit_borrow");npc_exit_call*b=lua_touserdata(L,-1);lua_pop(L,1);
 if(!b||b->r!=owner(L)||!b->r->active||b->r->current!=b->module||b->r->fallback!=b->module||b->validate(b->r,b->token,b->module,b->player,7))luaL_error(L,"npc_exit_borrow_closed");
 return b;
}
static void npc_exit_hook(lua_State*L,lua_Debug*a){(void)a;npc_exit_call*b=npc_exit_current(L);*b->remaining-=100;if(*b->remaining<=0)luaL_error(L,"npc_exit_budget");}
static int npc_exit_entry(lua_State*L){
 npc_exit_call*b=npc_exit_current(L);loader*r=b->r;
 lua_pushcfunction(L,validate_function_entry);lua_pushinteger(L,b->module);lua_pushliteral(L,"exit_dialog");lua_pushinteger(L,b->reference);lua_call(L,3,0);
 lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[b->module].table);int env=lua_gettop(L);
 /* 4B170C copies three globals and does not restore them on ordinary return. */
 lua_pushnumber(L,b->player);lua_setfield(L,env,"PlayerIndex");lua_pushnumber(L,b->player_id);lua_setfield(L,env,"PlayerId");lua_pushnumber(L,b->world);lua_setfield(L,env,"SubWorld");
 lua_getfield(L,LUA_REGISTRYINDEX,"owned_function_references");lua_rawgeti(L,-1,b->reference);lua_rawgeti(L,-1,3);
 b->entered=1;lua_call(L,0,0);return 0;
}
static int npc_exit_protected_entry(lua_State*L){
 npc_exit_call*b=lua_touserdata(L,1);if(!b)return luaL_error(L,"npc_exit_binding_missing");
 lua_pushlightuserdata(L,b);lua_setfield(L,LUA_REGISTRYINDEX,"npc_exit_borrow");
 lua_settop(L,0);return npc_exit_entry(L);
}
API int module_loader_npc_exit_v4(loader*r,int module,uint32_t hash,int reference,int player,int player_id,int world,void*token,int*remaining,npc_script_validate_fn validate,int*result,int*entered,int*lua_status){
 if(!r||r->active||r->failed||module<=0||module>=r->count||r->modules[module].status!=1||r->modules[module].hash!=hash||reference<=0||player<=0||player>=1800||world<0||!token||!remaining||*remaining<=0||!validate||!result||!entered||!lua_status)return -1;
 if(validate(r,token,module,player,7))return -1;
 int top=lua_gettop(r->L),prior=r->current,fallback=r->fallback;lua_Hook hook_prior=lua_gethook(r->L);int mask=lua_gethookmask(r->L),count=lua_gethookcount(r->L);
 npc_exit_call binding={r,module,reference,player,player_id,world,0,token,remaining,validate};
 r->active=1;r->current=module;r->fallback=module;r->error[0]=0;
 lua_pushcfunction(r->L,npc_exit_protected_entry);lua_pushlightuserdata(r->L,&binding);
 lua_sethook(r->L,npc_exit_hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);
 if(status)fail_text(r,"NPC exit_dialog");
 lua_sethook(r->L,hook_prior,mask,count);lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"npc_exit_borrow");
 lua_settop(r->L,top);r->current=prior;r->fallback=fallback;r->active=0;
 *result=status?0:1;*entered=binding.entered;*lua_status=status;return 0;
}

static int npc_script_talk(lua_State*L){
 npc_script_call*b=npc_script_current(L);size_t callback_n=0,text_n=0;
 if(!b->talk||lua_gettop(L)!=3||!lua_isnumber(L,1)||lua_tonumber(L,1)!=1||lua_type(L,2)!=LUA_TSTRING||lua_type(L,3)!=LUA_TSTRING||lua_isnumber(L,3)){
  b->unsupported=1;return luaL_error(L,"npc_script_Talk_finite_domain");
 }
 const unsigned char*callback=(const unsigned char*)lua_tolstring(L,2,&callback_n);
 const unsigned char*text=(const unsigned char*)lua_tolstring(L,3,&text_n);
 if(callback_n||text_n>2046||memchr(text,0,text_n)){b->unsupported=1;return luaL_error(L,"npc_script_Talk_text_domain");}
 int status=b->talk(b->talk_context,b->player,1,callback,callback_n,text,text_n);
 if(status||!b->r->active||b->r->current!=b->module||b->r->fallback!=b->module||b->validate(b->r,b->token,b->module,b->player,b->phase)){
  b->unsupported=1;return luaL_error(L,"npc_script_Talk_provider_failed");
 }
 return 0;
}

/* Original 4B170C zero-argument named calls from a fresh issued-choice borrow. */
typedef struct {npc_script_call call;int callback_id,player_id;} npc_named_call;
static const char*npc_named_name(int id){
 switch(id){case 1:return "exit_dialog";case 2:return "Info";case 3:return "lifeskill_Info";case 4:return "LearnNo";case 5:return "luaLearnLifeSkill";default:return NULL;}
}
static int npc_named_entry(lua_State*L){
 npc_named_call*b=lua_touserdata(L,1);if(!b)return luaL_error(L,"npc_named_binding_missing");
 npc_script_call*c=&b->call;loader*r=c->r;
 lua_pushlightuserdata(L,c);lua_setfield(L,LUA_REGISTRYINDEX,"npc_script_borrow");lua_settop(L,0);
 (void)npc_script_current(L);
 lua_pushcfunction(L,validate_function_entry);lua_pushinteger(L,c->module);lua_pushstring(L,npc_named_name(b->callback_id));lua_pushinteger(L,c->reference);lua_call(L,3,0);
 lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[c->module].table);int env=lua_gettop(L);
 lua_pushnumber(L,c->player);lua_setfield(L,env,"PlayerIndex");lua_pushnumber(L,b->player_id);lua_setfield(L,env,"PlayerId");lua_pushnumber(L,c->world);lua_setfield(L,env,"SubWorld");
 lua_pushcfunction(L,npc_script_say);lua_setfield(L,env,"Say");
 lua_pushinteger(L,5);lua_pushcclosure(L,npc_script_read,1);lua_setfield(L,env,"GetLevel");
 lua_pushcfunction(L,npc_script_talk);lua_setfield(L,env,"Talk");
 lua_getfield(L,LUA_REGISTRYINDEX,"owned_function_references");lua_rawgeti(L,-1,c->reference);lua_rawgeti(L,-1,3);
 c->entered=1;lua_call(L,0,0);return 0;
}
API int module_loader_npc_named_abi(void){return 1;}
API int module_loader_npc_named_v5(loader*r,int module,uint32_t hash,int reference,int callback_id,int player,int player_id,int world,void*token,int*remaining,npc_script_validate_fn validate,npc_script_reader_v3_fn reader,void*reader_context,npc_script_say_fn say,void*say_context,npc_script_talk_fn talk,void*talk_context,int*result,int*entered,int*lua_status,int*unsupported){
 if(!r||r->active||r->failed||module<=0||module>=r->count||r->modules[module].status!=1||r->modules[module].hash!=hash||reference<=0||!npc_named_name(callback_id)||player<=0||player>=1800||world<0||!token||!remaining||*remaining<=0||!validate||!reader||!say||!talk||!result||!entered||!lua_status||!unsupported)return -1;
 if(validate(r,token,module,player,7))return -1;
 int top=lua_gettop(r->L),prior=r->current,fallback=r->fallback;lua_Hook hook_prior=lua_gethook(r->L);int mask=lua_gethookmask(r->L),count=lua_gethookcount(r->L);
 npc_named_call binding={{r,token,remaining,validate,module,reference,player,world,0,0,NULL,reader_context,reader,say,say_context,7,talk,talk_context},callback_id,player_id};
 r->active=1;r->current=module;r->fallback=module;r->error[0]=0;
 lua_pushcfunction(r->L,npc_named_entry);lua_pushlightuserdata(r->L,&binding);
 lua_sethook(r->L,npc_script_hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,1,0,0);
 if(status)fail_text(r,"NPC named callback");
 lua_sethook(r->L,hook_prior,mask,count);
 lua_rawgeti(r->L,LUA_REGISTRYINDEX,r->modules[module].table);lua_pushnil(r->L);lua_setfield(r->L,-2,"Say");lua_pushnil(r->L);lua_setfield(r->L,-2,"GetLevel");lua_pushnil(r->L);lua_setfield(r->L,-2,"Talk");
 lua_pushnil(r->L);lua_setfield(r->L,LUA_REGISTRYINDEX,"npc_script_borrow");
 lua_settop(r->L,top);r->current=prior;r->fallback=fallback;r->active=0;
 *result=status?0:1;*entered=binding.call.entered;*lua_status=status;*unsupported=binding.call.unsupported;return 0;
}
