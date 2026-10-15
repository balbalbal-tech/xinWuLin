/* Original IniFile wrappers, finite verified shared-cache callback. */
typedef int (*ini_fn)(void*,int,const char*,size_t,const char*,size_t,const char*,size_t,unsigned char*,size_t,size_t*,int*);
typedef struct {ini_fn callback;void*context;} ini_binding;
static const char*ini_string(lua_State*L,int index,size_t*length){const char*s=lua_tolstring(L,index,length);if(!s)luaL_error(L,"construction_ini_string_domain");*length=strlen(s);return s;}
static int ini_call(lua_State*L,int operation){
    ini_binding*b=lua_touserdata(L,lua_upvalueindex(1));int count=lua_gettop(L);
    if(operation<2&&count<=0)return 0;
    if(operation==2&&count<=2){lua_pushliteral(L,"");return 1;}
    size_t pn=0,sn=0,kn=0,n=0;int result=0;unsigned char output[1024];
    const char*p=ini_string(L,1,&pn),*section=NULL,*key=NULL;
    if(operation==2){section=ini_string(L,2,&sn);key=ini_string(L,3,&kn);memset(output,0,sizeof output);p=ini_string(L,1,&pn);}
    if(b->callback(b->context,operation,p,pn,section,sn,key,kn,output,sizeof output,&n,&result))return luaL_error(L,"construction_ini_callback_failed");
    if(operation==2){if(n>1023)return luaL_error(L,"construction_ini_output_budget");lua_pushlstring(L,(const char*)output,n);}else lua_pushnumber(L,(lua_Number)result);
    return 1;
}
static int ini_load_call(lua_State*L){return ini_call(L,0);}
static int ini_unload_call(lua_State*L){return ini_call(L,1);}
static int ini_data_call(lua_State*L){return ini_call(L,2);}
static int install_ini_entry(lua_State*L){
    loader*r=owner(L);lua_rawgeti(L,LUA_REGISTRYINDEX,r->modules[0].table);
    lua_pushvalue(L,1);lua_pushcclosure(L,ini_load_call,1);lua_setfield(L,-2,"IniFile_Load");
    lua_pushvalue(L,1);lua_pushcclosure(L,ini_unload_call,1);lua_setfield(L,-2,"IniFile_Unload");
    lua_pushvalue(L,1);lua_pushcclosure(L,ini_data_call,1);lua_setfield(L,-2,"IniFile_GetData");return 0;
}
API int module_loader_install_ini(loader*r,ini_fn callback,void*context){
    if(!r||r->active||r->failed||r->count!=1||!callback)return -1;
    r->active=1;lua_pushcfunction(r->L,install_ini_entry);ini_binding*b=lua_newuserdatauv(r->L,sizeof* b,0);b->callback=callback;b->context=context;
    int status=lua_pcall(r->L,1,0,0);if(status){fail_text(r,"ini install");r->failed=1;}lua_settop(r->L,0);r->active=0;return status;
}
