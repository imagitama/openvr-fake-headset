module;
#include <openvr_driver.h>
#define WIN32_LEAN_AND_MEAN

export module driver_shim;
import server;

static ServerProvider g_serverProvider;

extern "C" __declspec(dllexport)
void* HmdDriverFactory(const char* interfaceName, int* returnCode)
{
    if (strcmp(interfaceName, vr::IServerTrackedDeviceProvider_Version) == 0)
        return &g_serverProvider;

    if (returnCode)
        *returnCode = vr::VRInitError_Init_InterfaceNotFound;

    return nullptr;
}