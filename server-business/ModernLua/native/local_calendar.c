/* NEW optional scalar ABI. Native tm never crosses the managed boundary. */
#include <stdint.h>
#include <string.h>
#include <time.h>
#if defined(_WIN32)
#define CALENDAR_EXPORT __declspec(dllexport)
#else
#define CALENDAR_EXPORT __attribute__((visibility("default")))
#endif
_Static_assert(sizeof(int) == 4, "requires native 32-bit tm integer fields");
#if !defined(_WIN32)
_Static_assert(sizeof(time_t) == 8, "requires signed 64-bit host time_t");
_Static_assert((time_t)-1 < 0, "requires signed host time_t");
#endif
CALENDAR_EXPORT int local_calendar_api_version(void) { return 1; }
/* Fields already converted to original signed I32 tm units by the caller. */
CALENDAR_EXPORT int64_t local_calendar_mktime(int32_t year_since_1900,
    int32_t month_zero_based, int32_t day, int32_t hour, int32_t minute, int32_t second)
{
    struct tm value;
    memset(&value, 0, sizeof value);
    value.tm_year = year_since_1900;
    value.tm_mon = month_zero_based;
    value.tm_mday = day;
    value.tm_hour = hour;
    value.tm_min = minute;
    value.tm_sec = second;
    /* Original E5CDBB zeroes tm_isdst: standard-time input, not autodetection. */
#if defined(_WIN32)
    return (int64_t)_mktime64(&value);
#else
    return (int64_t)mktime(&value);
#endif
}
