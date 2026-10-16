/* NEW finite borrowed execution of the already registered four module watches.
   The enclosing same-center executor supplies the live token and shared budget. */
typedef int (*npc_talk_validate_fn)(void*,void*,int,int,int);
#define NPC_TALK_PHASE_NEW_DAY_MODULE 3
#include "isolate_player_history.inc"
typedef int (*npc_talk_open_time_fn)(void*,int,int,const unsigned char*,size_t,uint32_t*);

static const char*npc_task_watch="__event_on_player_new_day_check_tsk_mgr__";
static const char*npc_task_refs="owned_npc_task_module_refs";
static const char*npc_task_state="owned_npc_task_module_prepared";
static const char*npc_task_globals[]={"GetLastLoginTime","GetIsolateOpenTime"};

static void npc_task_check_watch(lua_State*L){
    isolate_lua*r=owner(L);int matches=0;
    lua_getfield(L,LUA_REGISTRYINDEX,"watch_refs");
    luaL_checktype(L,-1,LUA_TTABLE);
    for(int i=1;i<=r->watches;i++){
        lua_rawgeti(L,-1,i);lua_rawgeti(L,-1,1);
        const char*name=luaL_checkstring(L,-1);lua_pop(L,1);
        if(!strcmp(name,npc_task_watch)){
            lua_rawgeti(L,-1,2);lua_getglobal(L,npc_task_watch);
            if(!lua_isfunction(L,-1)||!lua_rawequal(L,-1,-2))luaL_error(L,"npc_task_watch_identity");
            lua_pop(L,2);matches++;
        }
        lua_pop(L,1);
    }
    lua_pop(L,1);
    if(matches!=1)luaL_error(L,"npc_task_watch_count");
}

/* Push all actual functions, without reinitializing any module table. */
static void npc_task_push_functions(lua_State*L){
    lua_getglobal(L,npc_task_watch);
    lua_getglobal(L,"__check_and_clear__");
    lua_getglobal(L,"_isolate_taskmanager_clear");
    lua_getglobal(L,"IsolateTaskManager");lua_getfield(L,-1,"clear");lua_remove(L,-2);
    lua_getglobal(L,"tHandleTaskList");lua_getfield(L,-1,"set_task");lua_remove(L,-2);
    lua_getglobal(L,"_get_task_cfg");
    lua_getglobal(L,"isolate_view_name");
    for(int i=0;i<7;i++)luaL_checktype(L,-1-i,LUA_TFUNCTION);
}

typedef struct {const unsigned char*support;size_t length;} npc_task_prepare_args;
static int npc_task_prepare_entry(lua_State*L){
    npc_task_prepare_args*a=lua_touserdata(L,1);
    lua_getfield(L,LUA_REGISTRYINDEX,npc_task_state);
    if(!lua_isnil(L,-1))return luaL_error(L,"npc_task_prepare_once");
    lua_pop(L,1);lua_pushinteger(L,-1);lua_setfield(L,LUA_REGISTRYINDEX,npc_task_state);
    npc_task_check_watch(L);
    if(luaL_loadbufferx(L,(const char*)a->support,a->length,"@verified-npc-task-methods","t"))return lua_error(L);
    lua_call(L,0,0);
    npc_task_check_watch(L);
    lua_newtable(L);int refs=lua_gettop(L);npc_task_push_functions(L);
    for(int i=7;i>=1;i--)lua_rawseti(L,refs,i);
    lua_setfield(L,LUA_REGISTRYINDEX,npc_task_refs);
    lua_pushinteger(L,1);lua_setfield(L,LUA_REGISTRYINDEX,npc_task_state);
    return 0;
}

EXPORT int isolate_npc_talk_module_prepare(isolate_lua*r,const unsigned char*support,size_t length){
    if(!r||r->active||r->step!=3||r->id<1||r->id>4||!support||!length||length>8192)return -1;
    lua_State*L=r->L;int top=lua_gettop(L),remaining=r->remaining;int*prior=r->diagnostic_budget;
    lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    npc_task_prepare_args a={support,length};r->active=1;r->remaining=r->budget;r->diagnostic_budget=NULL;r->error[0]=0;
    lua_sethook(L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(L,npc_task_prepare_entry);lua_pushlightuserdata(L,&a);
    int status=lua_pcall(L,1,0,0);if(status)capture(r,status);
    lua_settop(L,top);lua_sethook(L,oldhook,mask,count);r->diagnostic_budget=prior;r->remaining=remaining;r->active=0;
    return status;
}

typedef struct {
    isolate_lua*r;int module,player,world;const unsigned char*code;size_t length;
    void*token;npc_talk_validate_fn validate;npc_talk_history_read_fn history;
    npc_talk_open_time_fn open_time;void*context;int refs[2];
} npc_task_call_args;

static int npc_task_open_time(lua_State*L){
    npc_task_call_args*a=lua_touserdata(L,lua_upvalueindex(1));
    if(!a||owner(L)!=a->r||!a->r->active||lua_gettop(L)!=1||
       a->validate(a->r,a->token,a->module,a->player,NPC_TALK_PHASE_NEW_DAY_MODULE))
        return luaL_error(L,"npc_task_open_time_borrow");
    lua_getglobal(L,"PlayerIndex");
    int exact=lua_isnumber(L,-1)&&lua_tonumber(L,-1)==(lua_Number)a->player;lua_pop(L,1);
    if(!exact)return luaL_error(L,"npc_task_open_time_player_changed");
    size_t n=0;const char*path=luaL_checklstring(L,1,&n);
    const char*base="\\settings\\static_script\\isolate\\base\\event_center\\base_handler\\main.lua";
    if(memchr(path,0,n)||!((n==strlen(a->r->path)&&!memcmp(path,a->r->path,n))||
       (n==strlen(base)&&!memcmp(path,base,n))))return luaL_error(L,"npc_task_open_time_path");
    uint32_t value=0;
    if(a->open_time(a->context,a->module,a->player,(const unsigned char*)path,n,&value))
        return luaL_error(L,"npc_task_open_time_authority");
    lua_pushnumber(L,(lua_Number)value);return 1;
}

static int npc_task_call_entry(lua_State*L){
    npc_task_call_args*a=lua_touserdata(L,1);
    if(a->validate(a->r,a->token,a->module,a->player,NPC_TALK_PHASE_NEW_DAY_MODULE))
        return luaL_error(L,"npc_task_module_borrow");
    lua_getfield(L,LUA_REGISTRYINDEX,npc_task_state);
    if(!lua_isinteger(L,-1)||lua_tointeger(L,-1)!=1)return luaL_error(L,"npc_task_module_unprepared");
    lua_pop(L,1);npc_task_check_watch(L);
    lua_getfield(L,LUA_REGISTRYINDEX,npc_task_refs);int originals=lua_gettop(L);
    npc_task_push_functions(L);
    for(int i=1;i<=7;i++){
        lua_rawgeti(L,originals,i);
        if(!lua_rawequal(L,-1,originals+i))return luaL_error(L,"npc_task_module_function_changed");
        lua_pop(L,1);
    }
    lua_settop(L,originals-1);
    for(int i=0;i<2;i++){
        lua_pushglobaltable(L);lua_pushstring(L,npc_task_globals[i]);lua_rawget(L,-2);lua_remove(L,-2);
        a->refs[i]=luaL_ref(L,LUA_REGISTRYINDEX);
    }
    /* Original SendScript2VM copies these two globals and leaves them in the
       destination. PlayerId and script-menu current ID are not written here. */
    lua_pushinteger(L,a->player);lua_setglobal(L,"PlayerIndex");
    lua_pushinteger(L,a->world);lua_setglobal(L,"SubWorld");
    npc_talk_install_history(L,a->history,a->context,a->validate,a->r,a->token,a->module,a->player);
    lua_pushlightuserdata(L,a);lua_pushcclosure(L,npc_task_open_time,1);lua_setglobal(L,"GetIsolateOpenTime");
    int status=owned_script_execute_text(L,(const char*)a->code,a->length,"@same-center-npc-task-check");
    if(status)return lua_error(L);
    return 0;
}

EXPORT int isolate_npc_talk_module_call(isolate_lua*r,int module,int player,int world,
    const unsigned char*code,size_t length,void*token,int*remaining,npc_talk_validate_fn validator,
    npc_talk_history_read_fn history,npc_talk_open_time_fn open_time,void*context){
    size_t prefix=strlen(npc_task_watch);
    if(!r||r->active||r->step!=3||module!=r->id||module<1||module>4||player<=0||player>=1800||
       !code||length<=prefix||length>8192||memcmp(code,npc_task_watch,prefix)||code[prefix]!='('||
       memchr(code,0,length)||!token||!remaining||*remaining<=0||!validator||!history||!open_time)return -1;
    lua_State*L=r->L;int top=lua_gettop(L),fallback=r->remaining;int*prior=r->diagnostic_budget;
    lua_Hook oldhook=lua_gethook(L);int mask=lua_gethookmask(L),count=lua_gethookcount(L);
    npc_task_call_args a={r,module,player,world,code,length,token,validator,history,open_time,context,{LUA_NOREF,LUA_NOREF}};
    r->active=1;r->diagnostic_budget=remaining;r->error[0]=0;
    lua_sethook(L,hook,LUA_MASKCOUNT,100);lua_pushcfunction(L,npc_task_call_entry);lua_pushlightuserdata(L,&a);
    int status=lua_pcall(L,1,0,0);if(status)capture(r,status);
    lua_settop(L,top);
    for(int i=0;i<2;i++)if(a.refs[i]!=LUA_NOREF){
        if(a.refs[i]==LUA_REFNIL)lua_pushnil(L);else lua_rawgeti(L,LUA_REGISTRYINDEX,a.refs[i]);
        lua_setglobal(L,npc_task_globals[i]);luaL_unref(L,LUA_REGISTRYINDEX,a.refs[i]);
    }
    lua_sethook(L,oldhook,mask,count);r->diagnostic_budget=prior;r->remaining=fallback;r->active=0;
    return status;
}
