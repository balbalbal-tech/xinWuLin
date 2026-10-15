/* NEW isolated, non-Player dispatch owner. Never binds gameplay roots or Host Fire. */
#include "lua.h"
#include "lauxlib.h"
#include "lualib.h"
#include "owned_script_execution.h"
#include <stdint.h>
#include <stdlib.h>
#include <string.h>
#include <stdio.h>
#include <math.h>
#ifdef _WIN32
#define API __declspec(dllexport)
#else
#define API __attribute__((visibility("default")))
#endif
#define TARGETS 8
#define REFS 64
typedef struct owner owner;
typedef struct { lua_State*L; owner*o; size_t bytes; int budget; } vm;
typedef struct {vm v;char path[512];int refs[REFS];char names[REFS][128];int count;int retired;} target;
typedef struct {char name[128];int id,switch_id,count;} registration;
struct owner {registration registrations[512];int registration_count,switch_count,definitions_locked;int64_t initial_time;vm center;target targets[TARGETS];int count,active,errors;char error[1024],target_error[1024];};
static vm*current(lua_State*L){return *(vm**)lua_getextraspace(L);}
static void*allocator(void*u,void*p,size_t old,size_t n){vm*v=u;if(!p)old=0;if(!n){free(p);v->bytes-=old;return NULL;}if(n>16777216||v->bytes-old>16777216-n)return NULL;void*q=realloc(p,n);if(q)v->bytes=v->bytes-old+n;return q;}
static void budget(lua_State*L,lua_Debug*d){(void)d;vm*v=current(L);v->budget-=100;if(v->budget<=0)luaL_error(L,"dispatch_instruction_limit");}
static int geti(lua_State*L,const char*k){lua_getglobal(L,k);double x=lua_tonumber(L,-1);lua_pop(L,1);return isfinite(x)&&x>=-2147483648.0&&x<2147483648.0?(int)x:INT32_MIN;}
static int team(lua_State*L){int p=geti(L,"PlayerIndex");if(p>0&&p<=1799)return luaL_error(L,"positive_player_team_provider_unbound");lua_pushnumber(L,0);return 1;}
static int getn(lua_State*L){luaL_checktype(L,1,LUA_TTABLE);lua_getfield(L,1,"n");if(lua_isnumber(L,-1))return 1;lua_pop(L,1);lua_pushinteger(L,lua_rawlen(L,1));return 1;}
static void alias(lua_State*L,const char*t,const char*f,const char*n){lua_getglobal(L,t);lua_getfield(L,-1,f);lua_setglobal(L,n);lua_pop(L,1);}
static target*find(owner*o,const char*p){for(int i=0;i<o->count;i++)if(!strcmp(p,o->targets[i].path))return &o->targets[i];return NULL;}
static int run(vm*v,const char*b,size_t n,const char*name,char*err){int top=lua_gettop(v->L);v->budget=1000000;lua_sethook(v->L,budget,LUA_MASKCOUNT,100);int s=owned_script_execute_text(v->L,b,n,name);if(s)snprintf(err,1024,"%s",lua_tostring(v->L,-1)?lua_tostring(v->L,-1):"nonstring_error");lua_settop(v->L,top);lua_sethook(v->L,NULL,0,0);return s;}
static int send(lua_State*L){owner*o=current(L)->o;if(current(L)!=&o->center)return luaL_error(L,"nested_target_dispatch_unsupported");if(lua_gettop(L)<2)return 0;const char*p=lua_tostring(L,1),*code=lua_tostring(L,2);target*t=p?find(o,p):NULL;if(!t||t->retired){o->errors++;snprintf(o->target_error,1024,"target_root_missing");return 0;}int player=geti(L,"PlayerIndex");if(player>0)return luaL_error(L,"dispatch_positive_player_unsupported");lua_pushnumber(t->v.L,player);lua_setglobal(t->v.L,"PlayerIndex");lua_pushnumber(t->v.L,geti(L,"SubWorld"));lua_setglobal(t->v.L,"SubWorld");/* Exact source copies only these two globals, and does not restore them. */
 if(!code||strlen(code)>262144||run(&t->v,code,strlen(code),"SendScript2VM",o->target_error)){o->errors++;return 0;}lua_pushnumber(L,1);return 1;}
static int registration_api(lua_State*L){owner*o=current(L)->o;if(current(L)!=&o->center)return luaL_error(L,"target_registration_unsupported");int op=(int)lua_tointeger(L,lua_upvalueindex(1));if(op==4){lua_pushnumber(L,(lua_Number)o->initial_time);return 1;}size_t n;const char*name=luaL_checklstring(L,1,&n);if(!n||n>127||memchr(name,0,n))return luaL_error(L,"event_name_domain");registration*r=NULL;for(int i=0;i<o->registration_count;i++)if(!strcmp(name,o->registrations[i].name))r=&o->registrations[i];if(op==1){if(r||o->definitions_locked||o->registration_count==512)return luaL_error(L,"event_definition_rejected");r=&o->registrations[o->registration_count++];strcpy(r->name,name);r->id=o->registration_count;lua_pushinteger(L,r->id);return 1;}if(!r)return luaL_error(L,"event_definition_missing");if(op==2){if(o->definitions_locked||r->switch_id)return luaL_error(L,"event_switch_rejected");r->switch_id=++o->switch_count;lua_pushinteger(L,r->switch_id);return 1;}int nwatch=(int)luaL_checkinteger(L,2);if(nwatch<0||!o->switch_count)return luaL_error(L,"event_watch_count_domain");o->definitions_locked=1;r->count=nwatch;lua_pushinteger(L,nwatch);return 1;}
static int team_event(lua_State*L){lua_pushliteral(L,"TEAM_");lua_pushvalue(L,1);lua_concat(L,2);return 1;}
static int prepare(lua_State*L){const char*api[]={"DefineEvent","DefPlayerEventSwitch","SetEventWatchCount","GetTime"};for(int i=0;i<4;i++){lua_pushinteger(L,i+1);lua_pushcclosure(L,registration_api,1);lua_setglobal(L,api[i]);}lua_pushcfunction(L,team_event);lua_setglobal(L,"TeamEvent");luaL_requiref(L,"_G",luaopen_base,1);lua_pop(L,1);luaL_requiref(L,"table",luaopen_table,1);lua_pop(L,1);luaL_requiref(L,"string",luaopen_string,1);lua_pop(L,1);luaL_requiref(L,"math",luaopen_math,1);lua_pop(L,1);
 const char*n[]={"strsub","strlen","strfind","format","gsub","strbyte","strchar"},*f[]={"sub","len","find","format","gsub","byte","char"};for(int i=0;i<7;i++)alias(L,"string",f[i],n[i]);alias(L,"table","insert","tinsert");alias(L,"table","remove","tremove");alias(L,"table","sort","sort");alias(L,"table","unpack","unpack");alias(L,"math","floor","floor");alias(L,"math","fmod","mod");alias(L,"math","min","min");alias(L,"math","max","max");lua_pushcfunction(L,getn);lua_setglobal(L,"getn");lua_pushcfunction(L,team);lua_setglobal(L,"GetTeamSize");lua_pushcfunction(L,send);lua_setglobal(L,"SendScript2VM");lua_pushinteger(L,0);lua_setglobal(L,"PlayerIndex");lua_pushinteger(L,-1);lua_setglobal(L,"SubWorld");const char*bad[]={"load","loadfile","dofile","collectgarbage"};for(int i=0;i<4;i++){lua_pushnil(L);lua_setglobal(L,bad[i]);}return 0;}
static int init(vm*v,owner*o){v->o=o;v->L=lua_newstate(allocator,v,0);if(!v->L)return 1;*(vm**)lua_getextraspace(v->L)=v;lua_pushcfunction(v->L,prepare);return lua_pcall(v->L,0,0,0);}
API owner*event_dispatch_create(int64_t initial_time){owner*o=calloc(1,sizeof*o);if(!o)return NULL;o->initial_time=initial_time;if(init(&o->center,o)){if(o->center.L)lua_close(o->center.L);free(o);return NULL;}return o;}
API int event_dispatch_center(owner*o,const char*b,size_t n){if(!o||o->active||!b||n>262144)return -1;o->active=1;int s=run(&o->center,b,n,"center",o->error);o->active=0;return s;}
API int event_dispatch_target(owner*o,const char*p,const char*b,size_t n,int create){if(!o||o->active||!p||!b||strlen(p)>511||n>262144)return -1;target*t=find(o,p);if(create){if(t||o->count==TARGETS)return -1;t=&o->targets[o->count++];strcpy(t->path,p);if(init(&t->v,o)){t->retired=1;return -1;}}if(!t||t->retired)return -1;o->active=1;int s=run(&t->v,b,n,p,o->error);o->active=0;if(s&&create)t->retired=1;return s;}
API int event_dispatch_retire(owner*o,const char*p){if(!o||o->active||!p)return -1;target*t=find(o,p);if(!t)return -1;t->retired=1;return 0;}
API const char*event_dispatch_error(owner*o){return o?o->error:"owner_null";}
API const char*event_dispatch_target_error(owner*o){return o?o->target_error:"owner_null";}
API int event_dispatch_errors(owner*o){return o?o->errors:-1;}
API void event_dispatch_close(owner*o){if(!o||o->active)return;for(int i=0;i<o->count;i++)if(o->targets[i].v.L)lua_close(o->targets[i].v.L);lua_close(o->center.L);free(o);}

static int ref_entry(lua_State*L){target*t=(target*)lua_touserdata(L,1);const char*n=luaL_checkstring(L,2);int check=(int)lua_tointeger(L,3);lua_getglobal(L,n);if(!lua_isfunction(L,-1)||lua_iscfunction(L,-1))return luaL_error(L,"target_lua_function_required");if(check){if(check<1||check>t->count||strcmp(t->names[check-1],n))return luaL_error(L,"target_reference_identity");lua_rawgeti(L,LUA_REGISTRYINDEX,t->refs[check-1]);if(!lua_rawequal(L,-1,-2))return luaL_error(L,"target_reference_changed");return 0;}if(t->count==REFS)return luaL_error(L,"target_reference_capacity");strcpy(t->names[t->count],n);t->refs[t->count]=luaL_ref(L,LUA_REGISTRYINDEX);lua_pushinteger(L,++t->count);return 1;}
API int event_dispatch_reference(owner*o,const char*p,const char*n,int check,int*out){if(!o||o->active||!p||!n||strlen(n)>127||!out)return -1;target*t=find(o,p);if(!t||t->retired)return -1;o->active=1;lua_State*L=t->v.L;lua_pushcfunction(L,ref_entry);lua_pushlightuserdata(L,t);lua_pushstring(L,n);lua_pushinteger(L,check);int s=lua_pcall(L,3,check?0:1,0);if(s)snprintf(o->error,1024,"%s",lua_tostring(L,-1));else if(!check)*out=(int)lua_tointeger(L,-1);lua_settop(L,0);o->active=0;return s;}
