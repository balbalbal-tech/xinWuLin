/* Exercises only the NEW wanted scalar ABI and freshly verified official Lua. */
#include <stdint.h>
#include <stddef.h>
#include <stdio.h>
#include <stdlib.h>
#include <string.h>
#include <math.h>

#define CAP 32768u
typedef struct wanted_lua wanted_lua;
typedef int (*wanted_callback)(void *, const char *, int64_t, const unsigned char *, size_t, unsigned char *, size_t, size_t *);
extern wanted_lua *wanted_lua_create(wanted_callback, void *, size_t, int);
extern int wanted_lua_load(wanted_lua *, const unsigned char *, size_t);
extern int wanted_lua_run(wanted_lua *, int64_t, const char *);
extern const char *wanted_lua_error(wanted_lua *);
extern size_t wanted_lua_memory(wanted_lua *);
extern void wanted_lua_close(wanted_lua *);

static unsigned checks, runs, callbacks;
static void require(int condition, const char *message) {
    checks++;
    if (!condition) { fprintf(stderr, "FAIL: %s\n", message); exit(1); }
}
static void put32(unsigned char *p, uint32_t n) { for (unsigned i = 0; i < 4; i++) p[i] = (unsigned char)(n >> (8 * i)); }
static void put64(unsigned char *p, uint64_t n) { for (unsigned i = 0; i < 8; i++) p[i] = (unsigned char)(n >> (8 * i)); }
static void number(unsigned char *p, double d) { uint64_t bits; memcpy(&bits, &d, 8); put64(p, bits); }
static const char basic[] = "function WantedTargetMain() GetTask() end function Task_Show() end";
typedef struct {
    wanted_lua *runtime;
    int mode;
    unsigned stage;
    unsigned char expected[CAP];
    size_t expected_length;
} context;
enum { EMPTY, SCALARS, ZERO_LENGTH, TOO_LONG, TOO_MANY, TRUNCATED_TAG, TRUNCATED_INT, TRUNCATED_DOUBLE,
       TRUNCATED_BOOL, TRUNCATED_STRING_LENGTH, TRUNCATED_STRING, BAD_TAG, BAD_BOOL, NAN_REPLY,
       INF_REPLY, HUGE_STRING, TRAILING, CALLBACK_ERROR, EXACT_CAP, NATIVE_REENTRY, ECHO, LAST_MODE };

static size_t scalar_frame(unsigned char *p) {
    size_t n = 4; put32(p, 11);
    p[n++] = 0;
    p[n++] = 1; put64(p+n, 0); n += 8;
    p[n++] = 1; put64(p+n, UINT64_C(0x8000000000000000)); n += 8;
    p[n++] = 1; put64(p+n, UINT64_C(0x7fffffffffffffff)); n += 8;
    p[n++] = 2; number(p+n, 1.25); n += 8;
    p[n++] = 2; number(p+n, -0.0); n += 8;
    p[n++] = 3; p[n++] = 0;
    p[n++] = 3; p[n++] = 1;
    p[n++] = 4; put32(p+n, 6); n += 4;
    const unsigned char gbk[] = {0xd6, 0xd0, 0xce, 0xc4, 0, 0xff}; memcpy(p+n, gbk, sizeof gbk); n += sizeof gbk;
    p[n++] = 4; put32(p+n, 0); n += 4;
    p[n++] = 0;
    return n;
}
static size_t cap_frame(unsigned char *p) {
    size_t n = 4; put32(p, 8);
    for (unsigned i = 0; i < 8; i++) {
        uint32_t length = i == 7 ? 4052 : 4096;
        p[n++] = 4; put32(p+n, length); n += 4; memset(p+n, (int)(0xa0+i), length); n += length;
    }
    return n;
}
static int callback(void *data, const char *name, int64_t player, const unsigned char *input, size_t length,
                    unsigned char *output, size_t capacity, size_t *output_length) {
    context *ctx = data; callbacks++;
    require(player == INT64_C(1234567890123), "player context retains 64 bits");
    require(input && output && name && output_length && capacity == CAP && length >= 4 && length <= CAP, "bounded callback pointers and lengths");
    memset(output, 0, capacity); *output_length = 4;
    if (strcmp(name, "SetTask") == 0) {
        require(length == ctx->expected_length && memcmp(input, ctx->expected, length) == 0, "bit-exact native scalar reply-to-argument round trip");
        ctx->stage++; return 0;
    }
    require(strcmp(name, "GetTask") == 0, "expected API name");
    switch (ctx->mode) {
    case EMPTY: break;
    case SCALARS: *output_length = scalar_frame(output); ctx->expected_length = *output_length; memcpy(ctx->expected, output, *output_length); break;
    case EXACT_CAP: *output_length = cap_frame(output); require(*output_length == CAP, "exact-cap fixture"); ctx->expected_length = *output_length; memcpy(ctx->expected, output, *output_length); break;
    case ZERO_LENGTH: *output_length = 0; break;
    case TOO_LONG: *output_length = CAP + 1; break;
    case TOO_MANY: put32(output, 17); break;
    case TRUNCATED_TAG: put32(output, 1); break;
    case TRUNCATED_INT: put32(output, 1); output[4] = 1; *output_length = 12; break;
    case TRUNCATED_DOUBLE: put32(output, 1); output[4] = 2; *output_length = 12; break;
    case TRUNCATED_BOOL: put32(output, 1); output[4] = 3; *output_length = 5; break;
    case TRUNCATED_STRING_LENGTH: put32(output, 1); output[4] = 4; *output_length = 8; break;
    case TRUNCATED_STRING: put32(output, 1); output[4] = 4; put32(output+5, 2); *output_length = 10; break;
    case BAD_TAG: put32(output, 1); output[4] = 255; *output_length = 5; break;
    case BAD_BOOL: put32(output, 1); output[4] = 3; output[5] = 2; *output_length = 6; break;
    case NAN_REPLY: case INF_REPLY: put32(output, 1); output[4] = 2; number(output+5, ctx->mode == NAN_REPLY ? NAN : INFINITY); *output_length = 13; break;
    case HUGE_STRING: put32(output, 1); output[4] = 4; put32(output+5, UINT32_MAX); *output_length = 9; break;
    case TRAILING: *output_length = 5; break;
    case CALLBACK_ERROR: return 23;
    case NATIVE_REENTRY:
        require(wanted_lua_run(ctx->runtime, player, "WantedTargetMain") == -1, "native run reentry guard");
        require(wanted_lua_load(ctx->runtime, (const unsigned char *)basic, sizeof basic-1) == -1, "native load reentry guard");
        break;
    case ECHO: memcpy(output, input, length); *output_length = length; break;
    default: require(0, "unknown fixture mode");
    }
    return 0;
}
static wanted_lua *create(context *ctx, size_t limit, int budget) {
    wanted_lua *r = wanted_lua_create(callback, ctx, limit, budget);
    require(r != NULL, "runtime creation"); ctx->runtime = r; return r;
}
static void load(wanted_lua *r, const char *text) {
    int status = wanted_lua_load(r, (const unsigned char *)text, strlen(text));
    if (status) fprintf(stderr, "%s\n", wanted_lua_error(r));
    require(status == 0, "text module loads");
}
static int run(wanted_lua *r, const char *entry) { runs++; return wanted_lua_run(r, INT64_C(1234567890123), entry); }
static void malformed_replies(void) {
    context ctx = {0}; wanted_lua *r = create(&ctx, 2097152, 100000); load(r, basic);
    for (int mode = ZERO_LENGTH; mode <= CALLBACK_ERROR; mode++) {
        ctx.mode = mode; require(run(r, "WantedTargetMain") != 0, "malformed reply or failed callback must reject");
        require(wanted_lua_error(r)[0] != 0, "malformed reply diagnostic");
        ctx.mode = EMPTY; require(run(r, "WantedTargetMain") == 0, "runtime recovers after failed reply");
    }
    ctx.mode = NATIVE_REENTRY; require(run(r, "WantedTargetMain") == 0, "outer call survives rejected reentry");
    wanted_lua_close(r);
}
static void round_trips(void) {
    for (int mode = SCALARS; mode <= EXACT_CAP; mode += EXACT_CAP-SCALARS) {
        context ctx = {0}; ctx.mode = mode; wanted_lua *r = create(&ctx, 2097152, 100000);
        load(r, "function WantedTargetMain() SetTask(GetTask()) end");
        for (unsigned i = 0; i < 1000; i++) require(run(r, "WantedTargetMain") == 0, "native frame round trip");
        require(ctx.stage == 1000, "all round trips reached receiver"); wanted_lua_close(r);
    }
}
static void rejected_arguments(void) {
    const char *sources[] = {
        "function WantedTargetMain() GetTask(nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil) end",
        "function WantedTargetMain() GetTask({}) end", "function WantedTargetMain() GetTask(function() end) end",
        "function WantedTargetMain() GetTask(0/0) end", "function WantedTargetMain() GetTask(1/0) end",
        "function WantedTargetMain() PlayerIndex=0 GetTask() end", "function WantedTargetMain() PlayerIndex=nil GetTask() end"
    };
    for (size_t i = 0; i < sizeof sources/sizeof *sources; i++) {
        context ctx = {0}; wanted_lua *r = create(&ctx, 2097152, 100000); load(r, sources[i]);
        unsigned before = callbacks; require(run(r, "WantedTargetMain") != 0, "invalid argument/context rejection");
        require(before == callbacks, "bad argument rejected before callback"); wanted_lua_close(r);
    }
    context ctx = {0}; wanted_lua *r = create(&ctx, 2097152, 100000);
    load(r, "function WantedTargetMain() GetTask(nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil,nil) end");
    require(run(r, "WantedTargetMain") == 0, "16 native arguments allowed"); wanted_lua_close(r);
}
static void sandbox_and_budgets(void) {
    const char *blocked[] = {"os", "io", "debug", "require", "load", "dofile", "coroutine", "string", "table", "_G", "pcall"};
    char source[256];
    for (size_t i = 0; i < sizeof blocked/sizeof *blocked; i++) {
        context ctx = {0}; wanted_lua *r = create(&ctx, 2097152, 100000);
        snprintf(source, sizeof source, "function WantedTargetMain() local forbidden=%s end", blocked[i]); load(r, source);
        require(run(r, "WantedTargetMain") != 0, "unavailable global rejected"); wanted_lua_close(r);
    }
    context ctx = {0}; wanted_lua *r = create(&ctx, 2097152, 1000);
    load(r, "function WantedTargetMain() while true do end end function Task_Show() end");
    require(run(r, "WantedTargetMain") != 0 && strstr(wanted_lua_error(r), "instruction_budget"), "run instruction budget");
    require(run(r, "Task_Show") == 0, "budget resets after rejection"); wanted_lua_close(r);
    r = create(&ctx, 2097152, 1000);
    require(wanted_lua_load(r, (const unsigned char *)"while true do end", 17) != 0, "load instruction budget"); wanted_lua_close(r);
    r = create(&ctx, 65536, 1000000);
    load(r, "function WantedTargetMain() local t={} for i=1,100000 do t[i]=i end end function Task_Show() end");
    require(run(r, "WantedTargetMain") != 0 && strstr(wanted_lua_error(r), "memory"), "native memory budget");
    require(wanted_lua_memory(r) <= 65536, "memory accounting remains under cap");
    require(run(r, "Task_Show") == 0, "runtime survives memory failure"); wanted_lua_close(r);
    r = create(&ctx, 2097152, 100000);
    const unsigned char bytecode[] = {0x1b, 0x4c, 0x75, 0x61, 0x55, 0, 0x19, 0x93, 13, 10, 26, 10};
    require(wanted_lua_load(r, bytecode, sizeof bytecode) != 0, "bytecode rejected by text-only loader");
    require(wanted_lua_load(r, (const unsigned char *)basic, sizeof basic-1) == -1, "failed load remains one-shot"); wanted_lua_close(r);
    r = create(&ctx, 2097152, 100000); load(r, basic);
    require(run(r, "Unauthorized") == -1 && run(r, "") == -1 && run(r, "wantedtargetmain") == -1, "entry allowlist rejects aliases");
    require(wanted_lua_run(r, 0, "WantedTargetMain") == -1 && wanted_lua_run(r, -1, "WantedTargetMain") == -1, "player validity");
    wanted_lua_close(r);
    require(wanted_lua_create(NULL, NULL, 2097152, 100000) == NULL, "callback required");
    require(wanted_lua_create(callback, &ctx, 65535, 100000) == NULL, "minimum memory");
    require(wanted_lua_create(callback, &ctx, 16777217, 100000) == NULL, "maximum memory");
    require(wanted_lua_create(callback, &ctx, 2097152, 99) == NULL, "minimum instruction budget");
    require(wanted_lua_create(callback, &ctx, 2097152, 10000001) == NULL, "maximum instruction budget");
}
static void repeated_lifetimes(void) {
    for (unsigned i = 0; i < 250; i++) {
        context ctx = {0}; wanted_lua *r = create(&ctx, 2097152, 100000); load(r, basic);
        for (unsigned j = 0; j < 20; j++) { ctx.mode = j % 2 ? EMPTY : BAD_TAG; require((run(r, "WantedTargetMain") == 0) == (ctx.mode == EMPTY), "lifetime alternating protected failures"); }
        wanted_lua_close(r);
    }
}
int main(void) {
    malformed_replies(); round_trips(); rejected_arguments(); sandbox_and_budgets(); repeated_lifetimes();
    printf("{\"suite\":\"WantedLuaBridge native ASan/UBSan\",\"passed\":true,\"checks\":%u,\"protectedRuns\":%u,\"callbacks\":%u,\"repeatedLifetimes\":250}\n", checks, runs, callbacks);
    return 0;
}
