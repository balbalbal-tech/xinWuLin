/* NEW protected ABI tests against official Lua only. No original GS execution. */
#include <stdint.h>
#include <stdlib.h>
#include <string.h>
#include <stdio.h>
#include <limits.h>
#include <math.h>
typedef struct wanted_lua wanted_lua;
typedef int (*callback)(void *,const char *,int64_t,const unsigned char *,size_t,unsigned char *,size_t,size_t *);
extern wanted_lua *wanted_lua_create(callback,void *,size_t,int);
extern int wanted_lua_load(wanted_lua *,const unsigned char *,size_t);
extern int wanted_lua_run(wanted_lua *,int64_t,const char *);
extern int wanted_lua_run_warrant_travel(wanted_lua *,int64_t,int32_t,int32_t,int32_t);
extern int wanted_lua_warrant_api_version(void);
extern int wanted_lua_death_api_version(void);
extern const char *wanted_lua_error(wanted_lua *);
extern void wanted_lua_close(wanted_lua *);
static unsigned assertions,calls;
static int fail_at,reenter,malformed;
static int32_t expected_map,expected_x,expected_y;
static wanted_lua *current;
static void require(int good,const char *detail){assertions++;if(!good){fprintf(stderr,"FAIL %s\n",detail);exit(1);}}
static uint32_t u32(const unsigned char *p){uint32_t v=0;for(int i=0;i<4;i++)v|=(uint32_t)p[i]<<(8*i);return v;}
static double num(const unsigned char *p){uint64_t b=0;for(int i=0;i<8;i++)b|=(uint64_t)p[i]<<(8*i);double n;memcpy(&n,&b,8);return n;}
static int host(void *ctx,const char *name,int64_t player,const unsigned char *input,size_t length,unsigned char *output,size_t capacity,size_t *used){
    (void)ctx;calls++;require(player==INT64_C(1234567890123),"64-bit player context");require(capacity==32768,"output cap");
    if(reenter){require(wanted_lua_run_warrant_travel(current,player,1,2,3)==-1,"raw specialized reentry");require(wanted_lua_run(current,player,"WantedWarrantNothing")==-1,"raw ordinary reentry");}
    if(strcmp(name,"NewWorld")==0){
        require(length==31&&u32(input)==3,"three-number frame");
        require(input[4]==2&&input[13]==2&&input[22]==2,"binary64 tags");
        require(num(input+5)==(double)expected_map,"map int32 exact");
        require(num(input+14)==(double)expected_x+3.0,"x source offset");
        require(num(input+23)==(double)expected_y+3.0,"y source offset");
    }else{
        require(strcmp(name,"SetFightState")==0,"fixed source host names");
        require(length==13&&u32(input)==1&&input[4]==1&&input[5]==1,"fight1 integer literal");
    }
    if(fail_at==(int)calls)return 7;
    memset(output,0,4);*used=4;
    if(malformed){output[0]=1;output[4]=255;*used=5;}
    return 0;
}
static wanted_lua *load(const char *source,int budget){
    wanted_lua *r=wanted_lua_create(host,NULL,2097152,budget);require(r!=NULL,"create");
    require(wanted_lua_load(r,(const unsigned char *)source,strlen(source))==0,"protected load");current=r;return r;
}
static int run(wanted_lua *r,int32_t map,int32_t x,int32_t y){
    expected_map=map;expected_x=x;expected_y=y;calls=0;return wanted_lua_run_warrant_travel(r,INT64_C(1234567890123),map,x,y);
}
int main(void){
    const char *source="function go_to_kill_pos(m,x,y) local i=3 NewWorld(m,x+i,y+i) SetFightState(1) end\nfunction WantedWarrantNothing() end";
    require(wanted_lua_warrant_api_version()==1,"warrant capability");require(wanted_lua_death_api_version()==1,"death capability retained");
    require(wanted_lua_run_warrant_travel(NULL,1,2,3,4)==-1,"null handle");
    wanted_lua *r=wanted_lua_create(host,NULL,2097152,100000);require(r!=NULL,"unloaded create");
    require(wanted_lua_run_warrant_travel(r,1,2,3,4)==-1,"unloaded rejects");wanted_lua_close(r);
    r=load(source,100000);
    require(wanted_lua_run_warrant_travel(r,0,2,3,4)==-1,"zero owner");require(wanted_lua_run_warrant_travel(r,-1,2,3,4)==-1,"negative owner");
    require(wanted_lua_run(r,1,"go_to_kill_pos")==-1,"generic travel name rejected");
    require(wanted_lua_run(r,1,"go_to_kill_pos(1,2,3)")==-1,"expression dispatch rejected");
    const int32_t coordinates[][3]={{204,1453,3468},{INT32_MIN,INT32_MIN,INT32_MAX},{INT32_MAX,INT32_MAX,INT32_MIN},{0,0,0}};
    reenter=1;
    for(int repeat=0;repeat<100;repeat++)for(size_t i=0;i<sizeof coordinates/sizeof *coordinates;i++){
        require(run(r,coordinates[i][0],coordinates[i][1],coordinates[i][2])==0,"exact typed travel");require(calls==2,"two effects");
    }
    reenter=0;
    for(int stop=1;stop<=2;stop++){
        fail_at=stop;require(run(r,204,1453,3468)!=0,"host error protected");require(calls==(unsigned)stop,"stopped prefix");
        require(strstr(wanted_lua_error(r),"wanted_host_failed_7")!=NULL,"error captured");
        fail_at=0;require(wanted_lua_run(r,1,"WantedWarrantNothing")==0,"close after error");require(run(r,204,1453,3468)==0,"reuse after error");
    }
    malformed=1;require(run(r,204,1453,3468)!=0&&calls==1,"malformed reply stops before fight");malformed=0;
    require(run(r,204,1453,3468)==0,"reuse after malformed reply");wanted_lua_close(r);
    const char *bad[]={"{}","{[2]='a'}","{'a','b','c'}","{'a',extra='x'}","{true}","{1}","{function()end}","{'a'},nil","nil","{'a'..'b',[0]='x'}"};
    for(size_t i=0;i<sizeof bad/sizeof *bad;i++){
        char chunk[512];snprintf(chunk,sizeof chunk,"function WantedWarrantOnUse() __WantedWarrantOptionCount(%s) end\nfunction WantedWarrantNothing() end",bad[i]);
        r=load(chunk,100000);calls=0;require(wanted_lua_run(r,1,"WantedWarrantOnUse")!=0,"bad option shape protected");require(calls==0,"no table host callback");
        require(wanted_lua_run(r,1,"WantedWarrantNothing")==0,"reuse after option error");wanted_lua_close(r);
    }
    r=load("function WantedWarrantOnUse() if __WantedWarrantOptionCount()~=0 or __WantedWarrantOptionCount({'a'})~=1 or __WantedWarrantOptionCount({'a','b'})~=2 then __WantedSourceError('wrong option count') end end",100000);
    require(wanted_lua_run(r,1,"WantedWarrantOnUse")==0,"bounded options count");wanted_lua_close(r);
    r=load("function go_to_kill_pos(m,x,y) while true do end end\nfunction WantedWarrantNothing() end",1000);
    require(run(r,1,2,3)!=0,"specialized instruction budget");require(strstr(wanted_lua_error(r),"instruction_budget")!=NULL,"budget provenance");
    require(wanted_lua_run(r,1,"WantedWarrantNothing")==0,"reset specialized context after budget");wanted_lua_close(r);
    r=load("function WantedWarrantNothing() end",100000);require(run(r,1,2,3)!=0,"missing fixed entry protected");
    require(wanted_lua_run(r,1,"WantedWarrantNothing")==0,"reset after missing function");wanted_lua_close(r);
    printf("{\"assertions\":%u,\"typedTravelIterations\":400,\"passed\":true}\n",assertions);return 0;
}
