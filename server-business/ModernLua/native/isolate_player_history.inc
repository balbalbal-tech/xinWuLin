/* E5E4CA / E3526A: current global PlayerIndex, signed Player+310, one result.
   This finite bridge requires the exact live borrowed Player. Unknown history
   is an authority failure, never the original invalid-lookup zero fallback.
   Shared borrow owner defines npc_talk_validate_fn and
   NPC_TALK_PHASE_NEW_DAY_MODULE before including this leaf. */
typedef int (*npc_talk_history_read_fn)(void*,int,int,int*);
typedef struct {
    npc_talk_history_read_fn read;
    void*context;
    npc_talk_validate_fn validate;
    void*borrow_owner;
    void*token;
    int module_id;
    int player;
} npc_talk_history_scope;

static int npc_talk_history_get(lua_State*L){
    npc_talk_history_scope*s=lua_touserdata(L,lua_upvalueindex(1));
    if(!s||!s->read||!s->validate||s->module_id<1||s->module_id>4||
       s->player<=0||s->player>=1800||(void*)owner(L)!=s->borrow_owner||owner(L)->id!=s->module_id||
       s->validate(s->borrow_owner,s->token,s->module_id,s->player,NPC_TALK_PHASE_NEW_DAY_MODULE))
        return luaL_error(L,"npc_talk_history_borrow");
    lua_getglobal(L,"PlayerIndex");
    int exact=lua_isnumber(L,-1)&&lua_tonumber(L,-1)==(lua_Number)s->player;
    lua_pop(L,1);
    if(!exact)return luaL_error(L,"npc_talk_history_player_changed");
    int value=0;
    if(s->read(s->context,s->module_id,s->player,&value))
        return luaL_error(L,"npc_talk_history_authority");
    lua_pushnumber(L,(lua_Number)value);
    return 1;
}

/* Called only inside the enclosing protected module borrow. That owner saves
   and restores GetLastLoginTime even when the original handler throws. */
static void npc_talk_install_history(lua_State*L,npc_talk_history_read_fn read,void*context,
    npc_talk_validate_fn validate,void*borrow_owner,void*token,int module_id,int player){
    if(!read||!validate||!borrow_owner||!token||module_id<1||module_id>4||
       player<=0||player>=1800||(void*)owner(L)!=borrow_owner||owner(L)->id!=module_id||
       validate(borrow_owner,token,module_id,player,NPC_TALK_PHASE_NEW_DAY_MODULE))
        luaL_error(L,"npc_talk_history_install_scope");
    npc_talk_history_scope*s=lua_newuserdatauv(L,sizeof(*s),0);
    *s=(npc_talk_history_scope){read,context,validate,borrow_owner,token,module_id,player};
    lua_pushcclosure(L,npc_talk_history_get,1);
    lua_setglobal(L,"GetLastLoginTime");
}
