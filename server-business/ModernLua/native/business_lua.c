/* NEW host bridge for official Lua 5.5.1. No original GS VM code. */
#include <stdint.h>
#include <stdlib.h>
#include <string.h>
#include <stdio.h>
#include "lua.h"
#include "lauxlib.h"

#define EXPORT __attribute__((visibility("default")))
typedef int (*host_callback)(void *, int, int64_t, int64_t, int64_t,
                             int64_t, int64_t, const unsigned char *, size_t,
                             int64_t *, int64_t *);
typedef struct {
    lua_State *L;
    host_callback host;
    void *context;
    size_t used, limit;
    int budget, remaining, active, loaded;
    int64_t player;
    char error[512];
} business_lua;

static void *limited_alloc(void *ud, void *ptr, size_t old, size_t size) {
    business_lua *r = ud;
    if (!ptr) old = 0; /* Lua uses osize as a type tag for fresh allocations. */
    if (!size) { free(ptr); r->used -= old; return NULL; }
    if (size > r->limit || r->used - old > r->limit - size) return NULL;
    void *next = realloc(ptr, size);
    if (next) r->used = r->used - old + size;
    return next;
}
static business_lua *owner(lua_State *L) {
    return *(business_lua **)lua_getextraspace(L);
}
static void capture_error(business_lua *r, int status) {
    const char *message = lua_type(r->L, -1) == LUA_TSTRING ? lua_tostring(r->L, -1) : "non_string_lua_error";
    snprintf(r->error, sizeof r->error, "lua_status_%d: %.460s", status, message);
}
static void count_hook(lua_State *L, lua_Debug *ar) {
    (void)ar;
    business_lua *r = owner(L);
    r->remaining -= 100;
    if (r->remaining <= 0) luaL_error(L, "instruction_budget_exceeded");
}
static int unknown_global(lua_State *L) {
    return luaL_error(L, "unknown_global: %s", lua_tostring(L, 2));
}
static int host_call(lua_State *L) {
    business_lua *r = owner(L);
    int op = (int)lua_tointeger(L, lua_upvalueindex(1));
    int expected = op == 2 ? 2 : op == 3 ? 4 : 1;
    if (lua_gettop(L) != expected) return luaL_error(L, "host_argument_count");
    if (!r->active || r->player <= 0) return luaL_error(L, "missing_player_context");
    lua_getglobal(L, "PlayerIndex");
    int context_ok = lua_isinteger(L, -1) && lua_tointeger(L, -1) == r->player;
    lua_pop(L, 1);
    if (!context_ok) return luaL_error(L, "player_context_changed");
    int64_t args[4] = {0,0,0,0}, one = 0, two = 0;
    const unsigned char *bytes = NULL; size_t length = 0;
    if (op <= 3) {
        for (int i = 0; i < expected; i++) {
            if (!lua_isinteger(L, i+1)) return luaL_error(L, "host_integer_required");
            args[i] = (int64_t)lua_tointeger(L, i+1);
        }
    } else {
        if (lua_type(L, 1) != LUA_TSTRING) return luaL_error(L, "host_string_required");
        bytes = (const unsigned char *)lua_tolstring(L, 1, &length);
        if (length > 4096) return luaL_error(L, "host_message_too_large");
    }
    /* No Lua API is called from inside this managed callback. All errors and
       result pushes happen only AFTER it returns; longjmp cannot cross it. */
    int status = r->host(r->context, op, r->player, args[0], args[1], args[2], args[3], bytes, length, &one, &two);
    if (status != 0) return luaL_error(L, "host_callback_failed_%d", status);
    if (op == 1 || op == 3) lua_pushinteger(L, (lua_Integer)one);
    if (op == 3) lua_pushinteger(L, (lua_Integer)two);
    return op == 3 ? 2 : op == 1 ? 1 : 0;
}
static int initialize(lua_State *L) {
    const char *names[] = {"GetTask","SetTask","AddItem","Msg2Player","TaskTip"};
    /* No libraries: no io, os, package, debug, load, collectgarbage or require. */
    for (int i = 0; i < 5; i++) {
        lua_pushinteger(L, i+1); lua_pushcclosure(L, host_call, 1); lua_setglobal(L, names[i]);
    }
    lua_pushglobaltable(L); lua_newtable(L);
    lua_pushcfunction(L, unknown_global); lua_setfield(L, -2, "__index");
    lua_setmetatable(L, -2); lua_pop(L, 1);
    return 0;
}
EXPORT business_lua *business_lua_create(host_callback callback, void *context, size_t limit, int budget) {
    if (!callback || limit < 65536 || budget < 100 || budget > 10000000) return NULL;
    business_lua *r = calloc(1, sizeof *r);
    if (!r) return NULL;
    r->host = callback; r->context = context; r->limit = limit; r->budget = budget;
    r->L = lua_newstate(limited_alloc, r, 0);
    if (!r->L) { free(r); return NULL; }
    *(business_lua **)lua_getextraspace(r->L) = r;
    lua_pushcfunction(r->L, initialize);
    if (lua_pcall(r->L, 0, 0, 0) != LUA_OK) { lua_close(r->L); free(r); return NULL; }
    return r;
}
EXPORT int business_lua_load(business_lua *r, const unsigned char *source, size_t length) {
    if (!r || r->active || r->loaded || !source || length > 1048576) return -1;
    r->loaded = -1; /* Failed module initialization is not retried on dirty globals. */
    r->error[0] = 0;
    int status = luaL_loadbufferx(r->L, (const char *)source, length, "@verified-business-entry", "t");
    if (status == LUA_OK) {
        r->remaining = r->budget; lua_sethook(r->L, count_hook, LUA_MASKCOUNT, 100);
        status = lua_pcall(r->L, 0, 0, 0); lua_sethook(r->L, NULL, 0, 0);
    }
    if (status != LUA_OK) capture_error(r, status);
    lua_settop(r->L, 0);
    r->loaded = status == LUA_OK ? 1 : -1;
    return status;
}
static int invoke_entry(lua_State *L) {
    lua_pushinteger(L, (lua_Integer)owner(L)->player); lua_setglobal(L, "PlayerIndex");
    lua_getglobal(L, "OnDeath");
    if (lua_type(L, -1) != LUA_TFUNCTION) return luaL_error(L, "missing_OnDeath_entry");
    lua_call(L, 0, 0);
    return 0;
}
EXPORT int business_lua_run(business_lua *r, int64_t player) {
    if (!r || r->active || r->loaded != 1 || player <= 0) return -1;
    r->active = 1; r->player = player; r->remaining = r->budget; r->error[0] = 0;
    lua_sethook(r->L, count_hook, LUA_MASKCOUNT, 100);
    lua_pushcfunction(r->L, invoke_entry);
    int status = lua_pcall(r->L, 0, 0, 0);
    lua_sethook(r->L, NULL, 0, 0);
    if (status != LUA_OK) capture_error(r, status);
    lua_settop(r->L, 0); r->active = 0; r->player = 0;
    return status;
}
EXPORT const char *business_lua_error(business_lua *r) { return r ? r->error : "invalid_runtime"; }
EXPORT size_t business_lua_memory(business_lua *r) { return r ? r->used : 0; }
EXPORT const char *business_lua_version(void) { return LUA_RELEASE; }
EXPORT void business_lua_close(business_lua *r) {
    if (r) { lua_close(r->L); free(r); }
}
