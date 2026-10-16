/* Typed actual-center talk borrow. All provider failures return across managed
   frames before Lua raises. No retained pointer to the stack invocation token. */
typedef int (*npc_talk_callback)(void*,void*,int*,void*,int,int,int,int,const unsigned char*,size_t,const unsigned char*,size_t,const unsigned char*,size_t,unsigned char*,size_t,size_t*,int64_t*);
typedef int (*npc_talk_validate_fn)(void*,void*,int,int,int);
typedef struct npc_talk_token npc_talk_token;
typedef struct {int ready,refs[10];npc_talk_token *current;} npc_talk_state;
struct npc_talk_token {event_lua *owner;npc_talk_state *state;npc_talk_callback call;void *context;int player,player_id,world,npc,phase,module,pending_send,pending_day;void *module_owner;};
static npc_talk_state *npc_talk_get(lua_State *L){lua_getfield(L,LUA_REGISTRYINDEX,"owned_npc_talk");npc_talk_state*s=lua_touserdata(L,-1);lua_pop(L,1);return s;}
static int npc_talk_validate(void *module_owner,void *opaque,int module,int player,int phase){
    npc_talk_token*t=opaque;
    return !t||!t->owner||!t->owner->active||!t->state||t->state->current!=t||!t->pending_send||
      t->phase!=phase||(phase!=3&&phase!=6)||t->module!=module||module<1||(phase==3&&module>4)||
      t->module_owner!=module_owner||!module_owner||t->player!=player;
}
static npc_talk_token *npc_talk_current(lua_State *L){npc_talk_state*s=npc_talk_get(L);if(!s||!s->current||!owner(L)->active)luaL_error(L,"npc_talk_not_active");return s->current;}
static int npc_talk_call(npc_talk_token*t,int op,int a,int b,int c,const unsigned char*p,size_t pn,const unsigned char*q,size_t qn,const unsigned char*z,size_t zn,unsigned char*out,size_t cap,size_t*outn,int64_t*v){
    return t->call(t->context,t,&t->owner->remaining,(void*)(npc_talk_validate_fn)npc_talk_validate,op,a,b,c,p,pn,q,qn,z,zn,out,cap,outn,v);
}
static int npc_talk_phase(npc_talk_token*t,int phase,int module){int64_t v[3]={0};size_t n=0;t->phase=phase;t->module=module;return npc_talk_call(t,0,phase,module,0,NULL,0,NULL,0,NULL,0,NULL,0,&n,v);}
static int32_t npc_talk_i32(lua_Number n){return !(n>=-2147483648.0&&n<2147483648.0)?INT32_MIN:(int32_t)n;}
static void npc_talk_check_result(lua_State*L,int status){if(status)luaL_error(L,"npc_talk_provider_failed");}
static int npc_talk_provider(lua_State*L){
    npc_talk_token*t=npc_talk_current(L);int op=(int)lua_tointeger(L,lua_upvalueindex(1));
    int argc=lua_gettop(L),a=0,b=0,c=0;int64_t v[3]={0};unsigned char output[8192];size_t outn=0,pn=0,qn=0,zn=0;const unsigned char*p=NULL,*q=NULL,*z=NULL;
    if(op==1||op==2||op==3||op==4||op==9){
        if(op==2&&argc==0)return 0;
        a=npc_talk_i32(lua_tonumber(L,1));
    }else if(op==5){
        if(argc<1){lua_pushnil(L);return 1;}a=npc_talk_i32(lua_tonumber(L,1));
        if(argc>=2)b=npc_talk_i32(lua_tonumber(L,2));else{lua_getglobal(L,"PlayerIndex");b=npc_talk_i32(lua_tonumber(L,-1));lua_pop(L,1);}
    }else if(op==6){
        if(argc<2)return 0;
        a=npc_talk_i32(lua_tonumber(L,1));b=npc_talk_i32(lua_tonumber(L,2));c=argc>=3?npc_talk_i32(lua_tonumber(L,3)):0;
        int player=t->player;if(argc>=4)player=npc_talk_i32(lua_tonumber(L,4));
        if(t->phase!=4||player!=t->player||a!=3123||c!=11)return luaL_error(L,"npc_talk_set_task_domain");
    }else if(op==7){if(argc)return luaL_error(L,"npc_talk_team_arguments");}
    else if(op==8){
        if(argc!=4||t->phase!=5)return luaL_error(L,"npc_talk_mission_phase");
        p=(const unsigned char*)luaL_checklstring(L,1,&pn);q=(const unsigned char*)luaL_checklstring(L,2,&qn);a=npc_talk_i32(lua_tonumber(L,3));z=(const unsigned char*)luaL_checklstring(L,4,&zn);
    }else if(op==10){
        if(argc!=1)return luaL_error(L,"npc_talk_select_arguments");
        p=(const unsigned char*)luaL_checklstring(L,1,&pn);
        npc_talk_check_result(L,npc_talk_phase(t,6,0));
    }else if(op==11){
        if(argc!=2||t->pending_send)return luaL_error(L,"npc_talk_send_phase");
        p=(const unsigned char*)luaL_checklstring(L,1,&pn);q=(const unsigned char*)luaL_checklstring(L,2,&qn);
        if(t->phase!=2&&t->phase!=6)return luaL_error(L,"npc_talk_send_domain");
    }else if(op==12){
        if(argc!=3||t->phase!=2||t->pending_day)return luaL_error(L,"npc_talk_fire_phase");
        p=(const unsigned char*)luaL_checklstring(L,1,&pn);
        if(pn!=26||memcmp(p,"event_player_new_day_check",26))return luaL_error(L,"npc_talk_fire_event");
        a=npc_talk_i32(lua_tonumber(L,2));b=npc_talk_i32(lua_tonumber(L,3));
    }else return luaL_error(L,"npc_talk_operation");
    if((op==1||op==2||op==9||op==8)&&a!=t->npc)return luaL_error(L,"npc_talk_target_identity");
    if(op==11)t->pending_send=1;
    if(op==12)t->pending_day=1;
    int status=npc_talk_call(t,op,a,b,c,p,pn,q,qn,z,zn,output,sizeof output,&outn,v);
    if(op==11)t->pending_send=0;
    if(op==12)t->pending_day=0;
    npc_talk_check_result(L,status);if(outn>sizeof output)return luaL_error(L,"npc_talk_output_length");
    if(op==1){lua_pushlstring(L,(const char*)output,outn);return 1;}
    if(op==2){for(int i=0;i<3;i++)lua_pushnumber(L,(lua_Number)v[i]);return 3;}
    if(op==9){if(v[0])lua_pushlstring(L,(const char*)output,outn);else lua_pushnil(L);return 1;}
    if(op==6||op==10)return 0;
    if(op==11){if(v[0]==0)return 0;lua_pushnumber(L,1);return 1;}
    lua_pushnumber(L,(lua_Number)v[0]);return 1;
}
static int npc_talk_safe_set(lua_State*L){
    if(lua_gettop(L)<3){lua_pushnumber(L,0);return 1;}lua_Number n=lua_tonumber(L,1);
    int64_t wide=!(n>=-9223372036854775808.0&&n<9223372036854775808.0)?INT64_MIN:(int64_t)n;
    uint32_t raw=(uint32_t)wide;int32_t bit=npc_talk_i32(lua_tonumber(L,2)),set=npc_talk_i32(lua_tonumber(L,3));
    if(bit>0&&bit<=32){uint32_t mask=UINT32_C(1)<<(bit-1);raw=set==1?raw|mask:raw&~mask;}
    lua_pushnumber(L,raw<=INT32_MAX?(lua_Number)raw:(lua_Number)raw-4294967296.0);return 1;
}
static int npc_talk_wrap(lua_State*L){
    npc_talk_token*t=npc_talk_current(L);int which=(int)lua_tointeger(L,lua_upvalueindex(1));
    int old=t->phase,phase=which==0?2:which==1?5:4,n=lua_gettop(L);
    if(which==2&&(n!=2||npc_talk_i32(lua_tonumber(L,1))!=2||npc_talk_i32(lua_tonumber(L,2))!=1))return luaL_error(L,"npc_talk_bit_domain");
    npc_talk_check_result(L,npc_talk_phase(t,phase,0));
    lua_rawgeti(L,LUA_REGISTRYINDEX,t->state->refs[which]);lua_insert(L,1);lua_call(L,n,LUA_MULTRET);
    int results=lua_gettop(L);npc_talk_check_result(L,npc_talk_phase(t,old,0));return results;
}
static const char *npc_talk_globals[]={"PlayerIndex","PlayerId","SubWorld","GetNpcName","GetNpcWorldPos","SubWorldID2Idx","GetMapTemplate","GetTask","SetTask","GetTeamSize","TriggerMisEvent","GetNpcScript","SetPlayerScript","SendScript2VM","FireEvent","SafeSetBit","_check_new_date","_npc_talk_main","bt_SetBitTask"};
#define NPC_TALK_GLOBALS 19
static int npc_talk_entry(lua_State*L){
    npc_talk_token*t=npc_talk_current(L);
    const char*refs[]={"_check_new_date","_npc_talk_main","bt_SetBitTask","fire_event","_trigger_npc_talk_event","data_convert_func_npc","_get_obj_script","_trigger_by_hash"};
    for(int i=0;i<8;i++){lua_getglobal(L,refs[i]);lua_rawgeti(L,LUA_REGISTRYINDEX,t->state->refs[i]);int same=lua_rawequal(L,-1,-2);lua_pop(L,2);if(!same)return luaL_error(L,"npc_talk_function_identity");}
    lua_getglobal(L,"_EventHandlerMgr");const char*methods[]={"trigger","_trigger"};
    for(int i=0;i<2;i++){lua_getfield(L,-1,methods[i]);lua_rawgeti(L,LUA_REGISTRYINDEX,t->state->refs[8+i]);int same=lua_rawequal(L,-1,-2);lua_pop(L,2);if(!same)return luaL_error(L,"npc_talk_trigger_identity");}lua_pop(L,1);
    lua_getglobal(L,"EventImpl");lua_getfield(L,-1,"events");lua_getfield(L,-1,"event_npc_talk");lua_getfield(L,-1,"data_convert_func");lua_rawgeti(L,LUA_REGISTRYINDEX,t->state->refs[5]);int converter=lua_rawequal(L,-1,-2);lua_pop(L,5);if(!converter)return luaL_error(L,"npc_talk_converter_identity");
    lua_pushinteger(L,t->player);lua_setglobal(L,"PlayerIndex");lua_pushinteger(L,t->player_id);lua_setglobal(L,"PlayerId");lua_pushinteger(L,t->world);lua_setglobal(L,"SubWorld");
    for(int i=1;i<=12;i++){lua_pushinteger(L,i);lua_pushcclosure(L,npc_talk_provider,1);lua_setglobal(L,npc_talk_globals[i+2]);}
    lua_pushcfunction(L,npc_talk_safe_set);lua_setglobal(L,"SafeSetBit");
    for(int i=0;i<3;i++){lua_pushinteger(L,i);lua_pushcclosure(L,npc_talk_wrap,1);lua_setglobal(L,npc_talk_globals[i+16]);}
    npc_talk_check_result(L,npc_talk_phase(t,1,0));
    lua_rawgeti(L,LUA_REGISTRYINDEX,t->state->refs[3]);lua_pushliteral(L,"event_npc_talk");lua_pushinteger(L,t->npc);lua_call(L,2,0);return 0;
}
EXPORT int event_lua_npc_talk_abi(void){return 1;}
static int npc_talk_prepare_entry(lua_State*L){
    const unsigned char*source=lua_touserdata(L,1);size_t length=(size_t)lua_tointeger(L,2);
    int status=luaL_loadbufferx(L,(const char*)source,length,"@original-npc-talk","t");
    if(status)return lua_error(L);
    lua_call(L,0,0);
    npc_talk_state*s=lua_newuserdatauv(L,sizeof*s,0);memset(s,0,sizeof*s);lua_setfield(L,LUA_REGISTRYINDEX,"owned_npc_talk");
    const char*names[]={"_check_new_date","_npc_talk_main","bt_SetBitTask","fire_event","_trigger_npc_talk_event","data_convert_func_npc","_get_obj_script","_trigger_by_hash"};
    for(int i=0;i<8;i++){lua_getglobal(L,names[i]);if(!lua_isfunction(L,-1))return luaL_error(L,"npc_talk_prepare_function: %s",names[i]);s->refs[i]=luaL_ref(L,LUA_REGISTRYINDEX);}
    lua_getglobal(L,"_EventHandlerMgr");if(!lua_istable(L,-1))return luaL_error(L,"npc_talk_prepare_handler_table");const char*methods[]={"trigger","_trigger"};
    for(int i=0;i<2;i++){lua_getfield(L,-1,methods[i]);if(!lua_isfunction(L,-1))return luaL_error(L,"npc_talk_prepare_method: %s",methods[i]);s->refs[8+i]=luaL_ref(L,LUA_REGISTRYINDEX);}
    s->ready=1;return 0;
}
EXPORT int event_lua_npc_talk_prepare(event_lua*r,const unsigned char*source,size_t length){
    if(!r||r->active||!source||length>16384||r->initialized!=1||npc_talk_get(r->L))return -1;
    lua_State*L=r->L;int top=lua_gettop(L),remaining=r->remaining;
    lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    r->active=1;r->remaining=r->budget;r->error[0]=0;lua_sethook(L,hook,LUA_MASKCOUNT,100);
    lua_pushcfunction(L,npc_talk_prepare_entry);lua_pushlightuserdata(L,(void*)source);lua_pushinteger(L,(lua_Integer)length);
    int status=lua_pcall(L,2,0,0);if(status)capture(r,status);
    lua_settop(L,top);lua_sethook(L,oldhook,mask,count);r->remaining=remaining;r->active=0;return status;
}
EXPORT int event_lua_npc_talk_execute(event_lua*r,int player,int player_id,int world,int npc,npc_talk_callback callback,void*context){
    if(!r||r->active||r->npc_talk_completed==INT32_MAX||!callback||player<=0||player>=1800||world<0||npc<=0)return -1;
    lua_State*L=r->L;npc_talk_state*s=npc_talk_get(L);if(!s||!s->ready||s->current)return -1;
    int top=lua_gettop(L),remaining=r->remaining;lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    npc_talk_token token={r,s,callback,context,player,player_id,world,npc,0,0,0,0,NULL};s->current=&token;
    lua_pushglobaltable(L);int globals=lua_gettop(L);for(int i=0;i<NPC_TALK_GLOBALS;i++){lua_pushstring(L,npc_talk_globals[i]);lua_rawget(L,globals);}
    r->active=1;r->remaining=r->budget;r->error[0]=0;lua_sethook(L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(L,npc_talk_entry);int status=lua_pcall(L,0,0,0);
    if(status)capture(r,status);
    for(int i=0;i<NPC_TALK_GLOBALS;i++){lua_pushstring(L,npc_talk_globals[i]);lua_pushvalue(L,globals+i+1);lua_rawset(L,globals);}
    lua_settop(L,top);lua_sethook(L,oldhook,mask,count);r->remaining=remaining;r->active=0;s->current=NULL;if(!status)r->npc_talk_completed++;return status;
}
static npc_talk_token *npc_talk_export_token(event_lua*r,void*token){if(!r||!r->active)return NULL;npc_talk_state*s=npc_talk_get(r->L);return s&&s->current==token?s->current:NULL;}
EXPORT int event_lua_npc_talk_module(event_lua*r,void*opaque,int module,void*module_owner){
    npc_talk_token*t=npc_talk_export_token(r,opaque);if(!t||!t->pending_send)return -1;
    if(module==0){if(t->phase!=3||!t->module_owner)return -1;t->module_owner=NULL;return npc_talk_phase(t,2,0);}
    if(t->phase!=2||t->module_owner||module<1||module>4||!module_owner)return -1;
    t->module_owner=module_owner;return npc_talk_phase(t,3,module);
}
EXPORT int event_lua_npc_talk_new_day(event_lua*r,void*opaque,int today,int old_date){
    npc_talk_token*t=npc_talk_export_token(r,opaque);if(!t||!t->pending_day||t->phase!=2||t->module_owner||r->npc_talk_newday_completed==INT32_MAX)return -1;
    lua_State*L=r->L;int top=lua_gettop(L);lua_rawgeti(L,LUA_REGISTRYINDEX,t->state->refs[3]);lua_pushliteral(L,"event_player_new_day_check");lua_pushinteger(L,today);lua_pushinteger(L,old_date);int status=lua_pcall(L,3,0,0);if(status)capture(r,status);else r->npc_talk_newday_completed++;lua_settop(L,top);return status;
}
static int npc_talk_count_entry(lua_State*L){
    lua_getglobal(L,"EventImpl");lua_getfield(L,-1,"events");lua_getfield(L,-1,"event_player_taskvalue_change");lua_getfield(L,-1,"nid");lua_getfield(L,-2,"_watch_vcount");lua_pushvalue(L,-3);lua_call(L,1,1);return 2;
}
EXPORT int event_lua_npc_talk_task_count(event_lua*r,void*opaque,int*id,int*out){
    npc_talk_token*t=npc_talk_export_token(r,opaque);if(!t||!id||!out||t->phase!=4||t->module_owner)return -1;
    lua_State*L=r->L;int top=lua_gettop(L);lua_pushcfunction(L,npc_talk_count_entry);int status=lua_pcall(L,0,2,0);if(status)capture(r,status);else{*id=npc_talk_i32(lua_tonumber(L,-2));*out=npc_talk_i32(lua_tonumber(L,-1));}lua_settop(L,top);return status;
}

EXPORT int event_lua_npc_talk_target(event_lua*r,void*opaque,int module,void*module_owner){
    npc_talk_token*t=npc_talk_export_token(r,opaque);if(!t||!t->pending_send||t->phase!=6)return -1;
    if(module==0){if(!t->module_owner)return -1;t->module_owner=NULL;t->module=0;return 0;}
    if(t->module_owner||module<1||!module_owner)return -1;
    t->module_owner=module_owner;t->module=module;return 0;
}

static int npc_talk_newday_gate_entry(lua_State*L){
    lua_getglobal(L,"EventImpl");lua_getfield(L,-1,"events");lua_getfield(L,-1,"event_player_new_day_check");
    if(!lua_istable(L,-1))return luaL_error(L,"npc_talk_newday_definition");
    int definition=lua_gettop(L);const char*fields[]={"nid","nkey","nwatch","player_event_switch_type"};
    for(int i=0;i<4;i++)lua_getfield(L,definition,fields[i]);
    lua_getfield(L,definition,"_watch_vcount");lua_pushvalue(L,definition);lua_call(L,1,1);return 5;
}
EXPORT int event_lua_npc_talk_newday_gate(event_lua*r,void*opaque,int*out5){
    npc_talk_token*t=npc_talk_export_token(r,opaque);if(!t||!out5||!t->pending_day||t->phase!=2||t->module_owner)return -1;
    lua_State*L=r->L;int top=lua_gettop(L);lua_pushcfunction(L,npc_talk_newday_gate_entry);int status=lua_pcall(L,0,5,0);
    if(status)capture(r,status);else for(int i=0;i<5;i++){lua_Number v=lua_tonumber(L,top+i+1);if(!lua_isnumber(L,top+i+1)||!isfinite(v)||floor(v)!=v||v<INT32_MIN||v>INT32_MAX){status=-1;break;}out5[i]=(int)v;}
    lua_settop(L,top);return status;
}
