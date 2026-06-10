module;
#include <openvr_driver.h>
#include <mutex>
#include <cmath>
#include <cstring>

export module device;
import utils;

using namespace vr;

export struct PoseState
{
    std::mutex  mtx;
    float x{}, y{}, z{};
    float yaw{}, pitch{}, roll{};
    bool  dirty{ true };
};

export PoseState g_poses[3]; // [0]=HMD [1]=LeftCtrl [2]=RightCtrl

export class TrackedDevice : public ITrackedDeviceServerDriver
{
public:
    explicit TrackedDevice(uint8_t poseId) : m_poseId(poseId) {}

    EVRInitError Activate(uint32_t objectId) override
    {
        DriverLog("TrackedDevice.Activate");
        m_objectId = objectId;
        m_propContainer = VRProperties()->TrackedDeviceToPropertyContainer(objectId);
        SetProperties();
        return VRInitError_None;
    }

    void Deactivate() override { m_objectId = k_unTrackedDeviceIndexInvalid; }
    void EnterStandby() override {}
    void* GetComponent(const char*) override { return nullptr; }
    void DebugRequest(const char*, char* out, uint32_t outSize) override
    {
        if (outSize) out[0] = '\0';
    }

    DriverPose_t GetPose() override 
    {
        DriverPose_t pose{};
        pose.poseIsValid          = true;
        pose.result               = TrackingResult_Running_OK;
        pose.deviceIsConnected    = true;

        pose.qWorldFromDriverRotation = HmdQuaternion_t{ 1, 0, 0, 0 };
        pose.qDriverFromHeadRotation  = HmdQuaternion_t{ 1, 0, 0, 0 };

        PoseState& ps = g_poses[m_poseId];
        std::lock_guard<std::mutex> lk(ps.mtx);

        pose.vecPosition[0] = ps.x;
        pose.vecPosition[1] = ps.y;
        pose.vecPosition[2] = ps.z;

        float cy = cosf(ps.yaw   * 0.5f);
        float sy = sinf(ps.yaw   * 0.5f);
        float cp = cosf(ps.pitch * 0.5f);
        float sp = sinf(ps.pitch * 0.5f);
        float cr = cosf(ps.roll  * 0.5f);
        float sr = sinf(ps.roll  * 0.5f);

        // standard Y-X-Z intrinsic (or Z-X-Y extrinsic) layout for OpenVR
        pose.qRotation.w = cy * cp * cr + sy * sp * sr;
        pose.qRotation.x = cy * sp * cr + sy * cp * sr;
        pose.qRotation.y = sy * cp * cr - cy * sp * sr;
        pose.qRotation.z = cy * cp * sr - sy * sp * cr;

        for (int i = 0; i < 3; i++) {
            pose.vecVelocity[i] = 0.0;
            pose.vecAcceleration[i] = 0.0;
            pose.vecAngularVelocity[i] = 0.0;
            pose.vecAngularAcceleration[i] = 0.0;
        }

        return pose;
    }

    void Update()
    {
        if (m_objectId == k_unTrackedDeviceIndexInvalid) return;
        PoseState& ps = g_poses[m_poseId];
        bool dirty = false;
        { std::lock_guard<std::mutex> lk(ps.mtx); dirty = ps.dirty; ps.dirty = false; }
        if (dirty)
            VRServerDriverHost()->TrackedDevicePoseUpdated(m_objectId, GetPose(),
                                                           sizeof(DriverPose_t));
    }

protected:
    virtual void SetProperties() = 0;
    uint8_t             m_poseId;
    uint32_t            m_objectId{ k_unTrackedDeviceIndexInvalid };
    PropertyContainerHandle_t m_propContainer{ k_ulInvalidPropertyContainer };
};
