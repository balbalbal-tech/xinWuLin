/* Exact pinned center _init. Reentry is limited to a synchronous Send lease.
   This never changes the public event entrypoints' active guards. */
typedef int (*original_init_callback)(void*,int,const char*,size_t,const char*,size_t,int*,int64_t*);
typedef struct {original_init_callback callback;void*context;int in_send,nested;char path[256];} original_init_binding;
static original_init_binding *original_binding(lua_State*L){
 event_lua*r=owner(L);original_init_binding*b=r->original_initialization;
 if(!r->active||!b)return (luaL_error(L,"original_init_owner"),(original_init_binding*)NULL);
 return b;
}
static int original_send(lua_State*L){
 event_lua*r=owner(L);if(r->gdata_target)return gdata_send(L);
 original_init_binding*b=original_binding(L);size_t pn,cn;const char*p=luaL_checklstring(L,1,&pn),*c=luaL_checklstring(L,2,&cn);int64_t result=0;
 if(lua_gettop(L)!=2||b->in_send||!pn||pn>255||!cn||cn>8192||memchr(p,0,pn)||memchr(c,0,cn))return luaL_error(L,"original_init_send_domain");
 memcpy(b->path,p,pn);b->path[pn]=0;b->in_send=1;
 int status=b->callback(b->context,1,p,pn,c,cn,&r->remaining,&result);
 b->in_send=0;b->path[0]=0;
 if(status)return luaL_error(L,"original_init_send_provider");
 lua_pushinteger(L,(lua_Integer)result);return 1;
}
static int original_date(lua_State*L){
 original_init_binding*b=original_binding(L);size_t n;const char*f=luaL_checklstring(L,1,&n);int64_t value=0;
 if(lua_gettop(L)!=1||n!=6||memcmp(f,"%Y%m%d",6))return luaL_error(L,"original_init_date_format");
 if(b->callback(b->context,2,f,n,NULL,0,&owner(L)->remaining,&value)||value<10101||value>99991231)return luaL_error(L,"original_init_date_provider");
 char text[9];snprintf(text,sizeof text,"%08lld",(long long)value);lua_pushstring(L,text);return 1;
}
static int original_print(lua_State*L){
 original_init_binding*b=original_binding(L);size_t n;const char*s=luaL_checklstring(L,1,&n);int64_t value=0;
 if(lua_gettop(L)!=1||n>8192||memchr(s,0,n)||b->callback(b->context,3,s,n,NULL,0,&owner(L)->remaining,&value))return luaL_error(L,"original_init_print_provider");
 return 0;
}
static int original_tonumber(lua_State*L){int ok=0;lua_Number n=lua_tonumberx(L,1,&ok);if(ok)lua_pushnumber(L,n);else lua_pushnil(L);return 1;}
static int original_unpack(lua_State*L){luaL_checktype(L,1,LUA_TTABLE);size_t n=lua_rawlen(L,1);if(n>32)return luaL_error(L,"original_init_unpack_limit");
 for(size_t i=1;i<=n;i++){lua_rawgeti(L,1,(lua_Integer)i);}
 return (int)n;}
static int original_support(lua_State*L){
 size_t n;const char*s=luaL_checklstring(L,1,&n);lua_pushglobaltable(L);lua_pushliteral(L,"IsolateCenterImpl");lua_rawget(L,-2);if(!lua_isnil(L,-1))return luaL_error(L,"original_init_center_already_owned");
 lua_pop(L,2);
 luaopen_string(L);lua_getfield(L,-1,"gsub");lua_setglobal(L,"gsub");lua_pop(L,1);
 lua_pushcfunction(L,original_tonumber);lua_setglobal(L,"tonumber");lua_pushcfunction(L,original_unpack);lua_setglobal(L,"unpack");
 lua_pushcfunction(L,original_send);lua_setglobal(L,"SendScript2VM");lua_pushcfunction(L,original_date);lua_setglobal(L,"date");lua_pushcfunction(L,original_print);lua_setglobal(L,"print");
 if(luaL_loadbufferx(L,s,n,"@original-isolate-initialization","t"))return lua_error(L);
 lua_call(L,0,0);return 0;
}
EXPORT int event_lua_original_init_support(event_lua*r,const unsigned char*s,size_t n){
 if(!s||!n||n>65536||list_begin(r,original_support))return -1;
 lua_pushlstring(r->L,(const char*)s,n);return list_finish(r,1);
}
static int original_run(lua_State*L){lua_getglobal(L,"IsolateCenterImpl");lua_getfield(L,-1,"_init");lua_pushvalue(L,-2);lua_call(L,1,0);return 0;}
EXPORT int event_lua_original_init(event_lua*r,original_init_callback callback,void*context,int budget){
 if(!r||r->active||r->initialized!=1||r->original_initialization||!callback||budget<100||budget>r->budget)return -1;
 original_init_binding binding={callback,context,0,0,{0}};r->original_initialization=&binding;
 int prior=r->budget;r->budget=budget;int status=protected_call(r,original_run);r->budget=prior;r->original_initialization=NULL;return status;
}
static int original_nested_begin(event_lua*r,const char*target,lua_CFunction fn){
 if(!r||!r->active||!r->original_initialization||!target)return -1;
 original_init_binding*b=r->original_initialization;if(!b->in_send||b->nested||strcmp(target,b->path))return -1;
 b->nested=1;int top=lua_gettop(r->L);lua_pushcfunction(r->L,fn);return top;
}
static int original_nested_end(event_lua*r,int top,int args,int returns){
 int status=lua_pcall(r->L,args,returns,0);if(status)capture(r,status);
 if(status||!returns)lua_settop(r->L,top);
 ((original_init_binding*)r->original_initialization)->nested=0;return status;
}
EXPORT int event_lua_original_watch(event_lua*r,const char*target,const char*name,const char*file,const char*fn,const char*parameter,int count,int p0,int p1){
 if(!name||!file||!fn||count < -1||count>2)return -1;
 int top=original_nested_begin(r,target,count<0?register_watch:register_integer_watch);if(top<0)return -1;
 lua_pushstring(r->L,name);lua_pushstring(r->L,file);lua_pushstring(r->L,fn);
 if(count<0){lua_pushboolean(r->L,parameter!=NULL);lua_pushstring(r->L,parameter);return original_nested_end(r,top,5,0);}
 lua_pushinteger(r->L,count);lua_pushinteger(r->L,p0);lua_pushinteger(r->L,p1);return original_nested_end(r,top,6,0);
}
EXPORT int event_lua_original_set(event_lua*r,const char*target,int data,const char*name,const char*value,const char*access){
 if(!r||!name||!value||!access||r->gdata_state!=1||(data!=0&&data!=1))return -1;
 int top=original_nested_begin(r,target,set_preexport);if(top<0)return -1;
 r->gdata_state=2;r->gdata_name=name;lua_pushboolean(r->L,data);lua_pushstring(r->L,name);lua_pushstring(r->L,value);lua_pushstring(r->L,access);
 int status=original_nested_end(r,top,4,0);r->gdata_name=NULL;r->gdata_state=status?-1:1;return status;
}
EXPORT int event_lua_original_get(event_lua*r,const char*target,const char*name,char*code,size_t capacity,size_t*length){
 if(!r||!name||!code||!length||capacity<sizeof r->gdata_code||r->gdata_state!=1)return -1;
 int top=original_nested_begin(r,target,get_gdata);if(top<0)return -1;
 r->gdata_name=name;r->gdata_target=target;r->gdata_sends=0;r->gdata_code_length=0;
 int status=original_nested_end(r,top,0,0);*length=0;if(!status){memcpy(code,r->gdata_code,r->gdata_code_length);*length=r->gdata_code_length;}
 r->gdata_name=NULL;r->gdata_target=NULL;memset(r->gdata_code,0,sizeof r->gdata_code);r->gdata_code_length=0;return status;
}
EXPORT int event_lua_original_add(event_lua*r,const char*target,int priority,const char*name,const char*view,int talk,int begin,int end){
 if(!name||!view||priority<=0||talk||begin||end)return -1;
 int top=original_nested_begin(r,target,list_add_call);if(top<0)return -1;
 lua_pushinteger(r->L,priority);lua_pushstring(r->L,name);lua_pushstring(r->L,view);lua_pushinteger(r->L,talk);lua_pushinteger(r->L,begin);lua_pushinteger(r->L,end);lua_pushstring(r->L,target);return original_nested_end(r,top,7,0);
}
static int original_snapshot(lua_State*L){
 lua_getglobal(L,"IsolateCenterImpl");int center=lua_gettop(L);const char*keys[]={"today_date","load_cnt","init_cnt","has_finish_init"};
 for(int i=0;i<4;i++){lua_getfield(L,center,keys[i]);}
 lua_getfield(L,center,"list");int list=lua_gettop(L);
 if(lua_rawlen(L,list)!=4)return luaL_error(L,"original_init_snapshot_count");
 for(int i=1;i<=4;i++){lua_rawgeti(L,list,i);lua_rawgeti(L,-1,11);lua_remove(L,-2);}lua_remove(L,list);return 8;
}
EXPORT int event_lua_original_snapshot(event_lua*r,int32_t*values){
 if(!r||r->active||!values||list_begin(r,original_snapshot))return -1;
 lua_sethook(r->L,hook,LUA_MASKCOUNT,100);int status=lua_pcall(r->L,0,8,0);lua_sethook(r->L,NULL,0,0);
 if(status)capture(r,status);else for(int i=0;i<8;i++){int numeric=0;lua_Number value=lua_tonumberx(r->L,i+1,&numeric);if(!numeric||!isfinite(value)||value<0||value>INT32_MAX||floor(value)!=value){status=-1;snprintf(r->error,sizeof r->error,"original_init_snapshot_numeric_domain");break;}values[i]=(int32_t)value;}
 lua_settop(r->L,0);r->active=0;return status;
}
