/* E56A21..E56EA0: optional real shared TabFile cache, raw-byte construction domain. */
typedef int (*tabfile_fn)(void*,int,const char*,size_t,int,int,const char*,size_t,const char*,size_t,int,unsigned char*,size_t,size_t*,int*);
typedef struct {tabfile_fn callback;void*context;} tabfile_binding;
static const char*tabfile_string(lua_State*L,int index,size_t*length){
    const char*s=lua_tolstring(L,index,length);
    if(!s)luaL_error(L,"construction_tabfile_string_domain");
    *length=strlen(s);return s;
}
static int tabfile_call(lua_State*L){
    tabfile_binding*b=lua_touserdata(L,lua_upvalueindex(1));
    int operation=(int)lua_tointeger(L,lua_upvalueindex(2)),count=lua_gettop(L),result=0;
    if(operation<2&&count==0)return 0;
    if(operation>=2&&operation<4&&count==0){lua_pushnumber(L,0);return 1;}
    if(operation==5&&count<3){lua_pushliteral(L,"");return 1;}
    size_t pn=0,cn=0,dn=0,n=0;const char*p=tabfile_string(L,1,&pn),*column=NULL,*fallback="";
    unsigned char output[1024]={0};int row=0,col=0,encoding=0;
    if(operation==5){
        /* Missing-table return precedes all row/column/default conversions. */
        if(b->callback(b->context,4,p,pn,0,0,NULL,0,NULL,0,0,output,sizeof output,&n,&result))return luaL_error(L,"construction_tabfile_callback_failed");
        if(!result){lua_pushliteral(L,"");return 1;}
        row=construction_i32(L,2);
        if(count>=4)fallback=tabfile_string(L,4,&dn);
        if(count>=5)encoding=construction_i32(L,5)==1?1:0;
        if(lua_isnumber(L,3))col=construction_i32(L,3);
        else{column=tabfile_string(L,3,&cn);operation=6;}
    }
    if(b->callback(b->context,operation,p,pn,row,col,column,cn,fallback,dn,encoding,output,sizeof output,&n,&result))return luaL_error(L,"construction_tabfile_callback_failed");
    if(operation>=5){if(n>1023)return luaL_error(L,"construction_tabfile_output_budget");lua_pushlstring(L,(const char*)output,n);}
    else lua_pushnumber(L,(lua_Number)result);
    return 1;
}
static int install_tabfile_entry(lua_State*L){
    loader*r=owner(L);lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
    const char*names[]={"TabFile_Load","TabFile_Unload","TabFile_GetRowCount","TabFile_GetColCount","TabFile_GetData"};
    for(int i=0;i<5;i++){
        lua_pushvalue(L,1);lua_pushinteger(L,i==4?5:i);lua_pushcclosure(L,tabfile_call,2);lua_setfield(L,-2,names[i]);
    }
    return 0;
}
API int module_loader_install_tabfile(loader*r,tabfile_fn callback,void*context){
    if(!r||r->active||r->failed||r->count!=1||!callback)return -1;
    r->active=1;lua_pushcfunction(r->L,install_tabfile_entry);
    tabfile_binding*b=lua_newuserdatauv(r->L,sizeof*b,0);b->callback=callback;b->context=context;
    int status=lua_pcall(r->L,1,0,0);if(status){fail_text(r,"tabfile install");r->failed=1;}
    lua_settop(r->L,0);r->active=0;return status;
}
