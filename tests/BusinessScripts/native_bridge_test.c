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
static int calls, fail;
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
    puts("native protected error/recovery 10000 runs; 500 lifetimes; OOM/budget: PASS");return 0;
}
