/* Shared protected text execution leaf. The caller retains its exact owned
   lua_State, current stack frame, budget and error policy. No cross-DLL states. */
#ifndef JIANXIA_OWNED_SCRIPT_EXECUTION_H
#define JIANXIA_OWNED_SCRIPT_EXECUTION_H
#include "lua.h"
#include "lauxlib.h"
static int owned_script_execute_text(lua_State *L,const char *source,size_t length,const char *name)
{
    int status=luaL_loadbufferx(L,source,length,name,"t");
    if(status==LUA_OK)status=lua_pcall(L,0,0,0);
    /* Success restores the caller stack height; failure leaves the actual
       Lua error on top. Reached script side effects are not rolled back. */
    return status;
}
#endif
