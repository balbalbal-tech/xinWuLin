/* NEW growth bridge boundary tests; official Lua only, no original GS execution. */
#include <stdint.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <limits.h>
#include <math.h>
typedef struct growth_lua growth_lua;
typedef int (*callback)(void *,const char *,int64_t,const unsigned char *,size_t,unsigned char *,size_t,size_t *);
extern growth_lua *growth_lua_create(callback,void *,size_t,int);
extern int growth_lua_load(growth_lua *,const unsigned char *,size_t);
extern int growth_lua_run_level_up(growth_lua *,int64_t,int32_t);
extern int growth_lua_run_timer(growth_lua *,int64_t);
extern int growth_lua_api_version(void);
extern const char *growth_lua_error(growth_lua *);
extern size_t growth_lua_memory(growth_lua *);
extern void growth_lua_close(growth_lua *);
static unsigned assertions,calls;
static int mode,reenter,expected_level=87;
static growth_lua *current;
static void require(int good,const char *detail){assertions++;if(!good){fprintf(stderr,"FAIL %s\n",detail);exit(1);}}
static uint32_t u32(const unsigned char *p){uint32_t v=0;for(int i=0;i<4;i++)v|=(uint32_t)p[i]<<(8*i);return v;}
static uint64_t u64(const unsigned char *p){uint64_t v=0;for(int i=0;i<8;i++)v|=(uint64_t)p[i]<<(8*i);return v;}
static double num(const unsigned char *p){uint64_t b=u64(p);double n;memcpy(&n,&b,8);return n;}
static int host(void *ctx,const char *name,int64_t player,const unsigned char *input,size_t length,unsigned char *output,size_t capacity,size_t *used){
    (void)ctx;calls++;require(player==INT64_C(9007199254740993),"exact int64 player");require(capacity==32768,"reply capacity");
    if(reenter){require(growth_lua_run_level_up(current,player,87)==-1,"raw level reentry");require(growth_lua_run_timer(current,player)==-1,"raw timer reentry");}
    if(strcmp(name,"SetTask")==0){
        require(length==22&&u32(input)==2&&input[4]==1&&u64(input+5)==2499,"literal task argument");
        require(input[13]==2&&num(input+14)==expected_level,"typed new level binary64");
        memset(output,0,4);*used=4;
    }else{
        require(strcmp(name,"GetSubData")==0,"finite operation");require(length==40&&u32(input)==4,"four scalar args");
        memset(output,0,5);output[0]=1;*used=5;
    }
    if(mode==1)return 7;
    if(mode==2){*used=32769;return 0;}
    if(mode==3){*used=3;return 0;}
    if(mode==4){output[0]=17;*used=4;return 0;}
    if(mode==5){output[0]=1;output[4]=255;*used=5;return 0;}
    if(mode==6){output[0]=1;output[4]=3;output[5]=2;*used=6;return 0;}
    if(mode==7){output[0]=1;output[4]=2;memset(output+5,0,8);output[11]=0xf8;output[12]=0x7f;*used=13;return 0;}
    if(mode==8){output[0]=1;output[4]=4;memset(output+5,0xff,4);*used=9;return 0;}
    if(mode==9){output[0]=1;output[4]=1;*used=5;return 0;}
    if(mode==10){output[0]=1;output[4]=0;output[5]=0;*used=6;return 0;}
    return 0;
}
static growth_lua *load(const char *source,size_t limit,int budget){
    growth_lua *r=growth_lua_create(host,NULL,limit,budget);require(r!=NULL,"create");
    require(growth_lua_load(r,(const unsigned char *)source,strlen(source))==0,"protected load");current=r;return r;
}
int main(void){
    const int64_t player=INT64_C(9007199254740993);
    require(growth_lua_api_version()==1,"pure API version");require(growth_lua_run_level_up(NULL,player,87)==-1,"null level handle");require(growth_lua_run_timer(NULL,player)==-1,"null timer handle");
    require(growth_lua_create(NULL,NULL,2097152,100000)==NULL,"missing callback");require(growth_lua_create(host,NULL,65535,100000)==NULL,"small memory domain");require(growth_lua_create(host,NULL,2097152,99)==NULL,"small budget domain");
    growth_lua *r=growth_lua_create(host,NULL,2097152,100000);require(r!=NULL,"fresh create");require(growth_lua_run_level_up(r,player,87)==-1,"unloaded admission");growth_lua_close(r);
    const char *source="function OnLevelUp(n) SetTask(2499,n) end function OnTimer() GetSubData(1,2,65537,-1) end";
    r=load(source,2097152,100000);
    require(growth_lua_load(r,(const unsigned char *)source,strlen(source))==-1,"load once");
    require(growth_lua_run_timer(r,0)==-1&&growth_lua_run_timer(r,-1)==-1,"invalid player");
    const int32_t bad[]={INT32_MIN,0,1,100,INT32_MAX};for(size_t i=0;i<sizeof bad/sizeof *bad;i++)require(growth_lua_run_level_up(r,player,bad[i])==-1,"level bounds");
    reenter=1;
    for(int repeat=0;repeat<5;repeat++)for(expected_level=2;expected_level<=99;expected_level++){
        calls=0;require(growth_lua_run_level_up(r,player,expected_level)==0&&calls==1,"typed level invocation");
        calls=0;require(growth_lua_run_timer(r,player)==0&&calls==1,"separate timer invocation");
    }
    reenter=0;expected_level=87;
    for(mode=1;mode<=10;mode++){
        calls=0;require(growth_lua_run_timer(r,player)!=0&&calls==1,"malformed reply/host failure protected");
        int saved=mode;mode=0;require(growth_lua_run_level_up(r,player,87)==0,"reuse after reply failure");mode=saved;
    }
    mode=0;require(growth_lua_memory(r)>0&&growth_lua_memory(r)<2097152,"bounded runtime memory");growth_lua_close(r);
    const char *bad_source[]={"SetTask(2499,{})","SetTask(2499,function()end)","Include('other')","PlayerIndex=1 GetSubData(1,2,65537,-1)","local a=0/0 SetTask(2499,a)"};
    for(size_t i=0;i<sizeof bad_source/sizeof *bad_source;i++){
        char chunk[256];snprintf(chunk,sizeof chunk,"function OnLevelUp(n) %s end function OnTimer() end",bad_source[i]);
        r=load(chunk,2097152,100000);calls=0;require(growth_lua_run_level_up(r,player,87)!=0&&calls==0,"invalid scalar/context/global before callback");require(growth_lua_run_timer(r,player)==0,"recover protected source error");growth_lua_close(r);
    }
    r=load("function OnLevelUp(n) while true do end end function OnTimer() end",2097152,1000);
    require(growth_lua_run_level_up(r,player,87)!=0,"instruction exhaustion");require(strstr(growth_lua_error(r),"growth_instruction_budget")!=NULL,"budget error name");require(growth_lua_run_timer(r,player)==0,"reset after budget");growth_lua_close(r);
    r=load("function OnLevelUp(n) local s='abc' while true do s=s..s end end function OnTimer() end",65536,100000);
    require(growth_lua_run_level_up(r,player,87)!=0,"memory exhaustion");require(growth_lua_run_timer(r,player)==0,"reset after memory");growth_lua_close(r);
    r=load("function OnTimer() end",2097152,100000);require(growth_lua_run_level_up(r,player,87)!=0,"missing fixed entry");require(growth_lua_run_timer(r,player)==0,"reset missing entry");growth_lua_close(r);
    r=growth_lua_create(host,NULL,2097152,100000);require(r!=NULL,"load failure create");
    const char *loading="GetSubData(1,2,65537,-1)";calls=0;require(growth_lua_load(r,(const unsigned char *)loading,strlen(loading))!=0&&calls==0,"no host during load");require(growth_lua_run_timer(r,player)==-1,"failed load not runnable");growth_lua_close(r);
    printf("{\"assertions\":%u,\"typedLevelIterations\":490,\"timerIterations\":490,\"passed\":true}\n",assertions);return 0;
}
