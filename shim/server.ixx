// UDP packet format (all little-endian):
//   [1 byte]  device id   0=HMD  1=LeftController  2=RightController
//   [4 bytes] float x
//   [4 bytes] float y
//   [4 bytes] float z
//   [4 bytes] float yaw   (degrees)
//   [4 bytes] float pitch (degrees)
//   [4 bytes] float roll  (degrees)
//   Total: 25 bytes per packet

module;
#include <openvr_driver.h>
#include <atomic>
#include <thread>
#include <mutex>
#include <winsock2.h> // sockets
#include <ws2tcpip.h> // TCP/IP extras
#include <windows.h> // last
#include <cmath>
#include <cstring>

#pragma comment(lib, "ws2_32.lib")

export module server;
import hmd;
import controller;
import utils;
import device;

using namespace vr;

constexpr uint16_t UDP_PORT      = 47177;
constexpr uint32_t PACKET_SIZE   = 25;   // 1 + 6*4
std::atomic<bool>  g_udpRunning  { false };
SOCKET             g_sock        = INVALID_SOCKET;

void UdpListenerThread()
{
    DriverLog("UDP: Start");

    WSADATA wsa{};
    if (WSAStartup(MAKEWORD(2, 2), &wsa) != 0) return;

    g_sock = socket(AF_INET, SOCK_DGRAM, IPPROTO_UDP);
    if (g_sock == INVALID_SOCKET) { WSACleanup(); return; }

    // non-blocking with short timeout so thread can exit cleanly
    DWORD timeout = 200; // ms
    setsockopt(g_sock, SOL_SOCKET, SO_RCVTIMEO,
               reinterpret_cast<const char*>(&timeout), sizeof(timeout));

    sockaddr_in addr{};
    addr.sin_family      = AF_INET;
    addr.sin_addr.s_addr = htonl(INADDR_LOOPBACK);
    addr.sin_port        = htons(UDP_PORT);

    if (bind(g_sock, reinterpret_cast<sockaddr*>(&addr), sizeof(addr)) == SOCKET_ERROR)
    {
        DriverLog("UDP: Closing socket");
        closesocket(g_sock);
        WSACleanup();
        return;
    }

    uint8_t buf[PACKET_SIZE];

    bool hasReceivedMessage = false;
    
    DriverLog("UDP: Listen for messages");

    while (g_udpRunning.load())
    {
        DriverLog("UDP: loop iteration");

        int n = recv(g_sock, reinterpret_cast<char*>(buf), sizeof(buf), 0);
        if (n != static_cast<int>(PACKET_SIZE)) continue;

        const uint8_t id = buf[0];
        if (id > 2) continue;

        if (!hasReceivedMessage) {
            DriverLog("UDP: Received first message");
            hasReceivedMessage = true;
        }

        // unpack 6 little-endian floats
        float vals[6];
        for (int i = 0; i < 6; ++i)
            memcpy(&vals[i], buf + 1 + i * 4, 4);

        PoseState& ps = g_poses[id];
        std::lock_guard<std::mutex> lk(ps.mtx);
        ps.x = vals[0];
        ps.y = vals[1];
        ps.z = vals[2];

        constexpr float DEG_TO_RAD = 3.1415926535f / 180.0f;

        ps.yaw   = vals[3] * DEG_TO_RAD; 
        ps.pitch = vals[4] * DEG_TO_RAD; 
        ps.roll  = vals[5] * DEG_TO_RAD;

        ps.dirty = true;
    }

    DriverLog("UDP: Shutting down");

    closesocket(g_sock);
    WSACleanup();
}

export class ServerProvider : public IServerTrackedDeviceProvider
{
public:
    EVRInitError Init(IVRDriverContext* ctx) override
    {
        VR_INIT_SERVER_DRIVER_CONTEXT(ctx); // must be called before we try logging

        DriverLog("ServerProvider: Init");

        m_hmd = new HmdDevice();
        // m_pDisplayRedirect = new DisplayRedirectDevice();
        // m_hmd->m_pRedirect = m_pDisplayRedirect;

        DriverLog("ServerProvider: Start UDP thread");

        g_udpRunning = true;
        m_udpThread  = std::thread(UdpListenerThread);

        // TODO: allow way to configure these via UDP or config file

        VRServerDriverHost()->TrackedDeviceAdded(
            "SHIMHMD-0001", TrackedDeviceClass_HMD, m_hmd);

        // VRServerDriverHost()->TrackedDeviceAdded(
        //     "SHIMHMD-0001-redirect", TrackedDeviceClass_DisplayRedirect, m_pDisplayRedirect);

        VRServerDriverHost()->TrackedDeviceAdded(
            "SHIMCTRL-L-0001", TrackedDeviceClass_Controller, &m_leftCtrl);

        VRServerDriverHost()->TrackedDeviceAdded(
            "SHIMCTRL-R-0001", TrackedDeviceClass_Controller, &m_rightCtrl);

        DriverLog("ServerProvider: Init done");

        return VRInitError_None;
    }

    void Cleanup() override
    {
        DriverLog("ServerProvider: Cleanup");
        g_udpRunning = false;
        if (m_udpThread.joinable()) m_udpThread.join();
        VR_CLEANUP_SERVER_DRIVER_CONTEXT();
    }

    const char* const* GetInterfaceVersions() override
    {
        return k_InterfaceVersions;
    }

    void RunFrame() override
    {
        m_hmd->Update();
        m_leftCtrl.Update();
        m_rightCtrl.Update();
    }

    bool ShouldBlockStandbyMode() override { return false; }
    void EnterStandby() override {}
    void LeaveStandby() override {}

private:
    HmdDevice*       m_hmd = nullptr;
    // DisplayRedirectDevice* m_pDisplayRedirect = nullptr;
    ControllerDevice m_leftCtrl { 1 };
    ControllerDevice m_rightCtrl{ 2 };
    std::thread      m_udpThread;
};
