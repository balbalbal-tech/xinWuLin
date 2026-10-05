#include <assert.h>
#include <stdint.h>
#include <stddef.h>
#include <stdio.h>
#include <string.h>
typedef struct business_lua business_lua;
typedef int (*callback)(void *,int,int64_t,int64_t,int64_t,int64_t,int64_t,const unsigned char *,size_t,int64_t *,int64_t *);
extern business_lua *business_lua_create(callback,void *,size_t,int);
extern int business_lua_load(business_lua *,const unsigned char *,size_t);
extern int business_lua_run(business_lua *,int64_t);
extern const char *business_lua_error(business_lua *);
extern const char *business_lua_version(void);
extern size_t business_lua_memory(business_lua *);
extern void business_lua_close(business_lua *);
typedef int (*dialog_callback)(void *,int,int64_t,int64_t,int64_t,int64_t,int64_t,int64_t,const unsigned char *,size_t,int *,int *,int64_t *,int64_t *,int64_t *,unsigned char *,size_t,size_t *);
extern business_lua *business_lua_create_dialog(dialog_callback,void *,size_t,int);
extern int business_lua_run_dialog(business_lua *,int64_t,const char *);
static int calls, fail;
static int dialog_fail,dialog_zero,dialog_messages;
static int dialog_host(void *ctx,int op,int64_t player,int64_t a,int64_t b,int64_t c,int64_t d,int64_t e,const unsigned char *input,size_t length,int *kind,int *count,int64_t *one,int64_t *two,int64_t *three,unsigned char *output,size_t capacity,size_t *output_length) {
    (void)ctx;assert(player==7);*kind=0;*count=0;*one=*two=*three=0;*output_length=0;
    if(op==16){*kind=1;*count=3;*one=100;*two=1607;*three=2970;}
    else if(op==17){assert(capacity>=4);const unsigned char message[]={97,0,98,255};memcpy(output,message,4);*output_length=4;*kind=2;}
    else if(op==22){assert(a==0&&b==3&&c==1&&d==79&&e==0);if(dialog_fail)return 9;if(dialog_zero){*kind=1;*count=1;*one=0;}}
    else if(op==23){assert(a==2&&length>20&&input[0]>0);}
    else if(op==25){const unsigned char expected[]={4,0,0,0,97,0,98,255};assert(length==sizeof expected&&memcmp(input,expected,length)==0);dialog_messages++;}
    else assert(0);
    return 0;
}
static int host(void *ctx,int op,int64_t player,int64_t a,int64_t b,int64_t c,int64_t d,const unsigned char *s,size_t n,int64_t *one,int64_t *two) {
    (void)ctx;(void)b;(void)c;(void)d;(void)s;(void)n;
    assert(op==1 && player==7 && a==149); calls++; *one=2;*two=0;return fail;
}
static business_lua *load(const char *source,size_t limit,int budget) {
    business_lua *r=business_lua_create(host,NULL,limit,budget);assert(r);
    assert(business_lua_load(r,(const unsigned char *)source,strlen(source))==0);return r;
}
int main(void) {
    assert(strcmp(business_lua_version(),"Lua 5.5.1")==0);
    business_lua *r=load("function OnDeath() GetTask(149) end",65536,10000);
    for(int i=0;i<10000;i++) {fail=i%2;int result=business_lua_run(r,7);assert((result!=0)==fail);assert(business_lua_memory(r)<=65536);}
    assert(calls==10000);business_lua_close(r);
    r=load("function OnDeath() local x='a';while true do x=x..x end end",65536,1000000);
    assert(business_lua_run(r,7)!=0);business_lua_close(r);
    r=load("function OnDeath() while true do end end",65536,1000);
    assert(business_lua_run(r,7)!=0);assert(strstr(business_lua_error(r),"instruction_budget"));business_lua_close(r);
    for(int i=0;i<500;i++) {r=load("function OnDeath() end",65536,1000);assert(business_lua_run(r,7)==0);business_lua_close(r);}
    r=business_lua_create_dialog(dialog_host,NULL,65536,10000);assert(r);
    const char *dialog="function main() local m,x,y=GetWorldPos(); Say(format('map%d:%d:%d',m,x,y),2,{'yes/LearnYes','no/LearnNo'}) end function LearnYes() if LearnLifeSkill(0,3,1,79,0) then Msg2Player(GetTargetNpcName()) end end";
    assert(business_lua_load(r,(const unsigned char *)dialog,strlen(dialog))==0);
    for(int i=0;i<2000;i++){
        dialog_fail=i%3==0;dialog_zero=i%2;assert(business_lua_run_dialog(r,7,"main")==0);
        int before=dialog_messages;assert((business_lua_run_dialog(r,7,"LearnYes")!=0)==dialog_fail);
        assert(dialog_messages-before==(!dialog_fail&&dialog_zero));assert(business_lua_memory(r)<=65536);
    }
    assert(business_lua_run_dialog(r,7,"arbitrary_function")!=0);business_lua_close(r);
    puts("native protected error/recovery 10000 runs; 500 lifetimes; OOM/budget; dialog ABI 4000 entry calls with framed bytes, nil/zero and failures: PASS");return 0;
}
