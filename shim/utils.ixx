module;
#include <stdarg.h>
#include <openvr_driver.h>
#include <cmath>
#include <cstring>

export module utils;

export void DriverLog(const char* fmt, ...)
{
    va_list args;
    va_start(args, fmt);
    char buf[1024];
    vsnprintf(buf, sizeof(buf), fmt, args);
    va_end(args);

    // writes to Steam/logs/vrserver.txt with prefix "shim: "
    if (vr::VRDriverLog())
    {
        vr::VRDriverLog()->Log(buf);
    }
}