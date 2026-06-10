module;
#include <openvr_driver.h>
#include <cmath>
#include <cstring>

export module hmd;
import device;

using namespace vr;

export class HmdDevice : public TrackedDevice, public vr::IVRDisplayComponent
{
public:
    HmdDevice() : TrackedDevice(0) {}

    bool ComputeInverseDistortion(vr::HmdVector2_t *pResult, vr::EVREye eEye, uint32_t unChannel, float fU, float fV) override
    {
        if (pResult)
        {
            pResult->v[0] = fU; // [0] horizontal X
            pResult->v[1] = fV; // [1] vertical Y
            return true;
        }
        return false;
    }

    // DisplayRedirectDevice* m_pRedirect = nullptr;

    void* GetComponent(const char* pchComponentNameAndVersion) override
    {
        if (strcmp(pchComponentNameAndVersion, vr::IVRDisplayComponent_Version) == 0)
            return static_cast<vr::IVRDisplayComponent*>(this);

        return TrackedDevice::GetComponent(pchComponentNameAndVersion);
    }

    void GetWindowBounds(int32_t* pnX, int32_t* pnY, uint32_t* pnWidth, uint32_t* pnHeight) override 
    {
        *pnX = 0; *pnY = 0; *pnWidth = 1920; *pnHeight = 1080;
    }

    void GetRecommendedRenderTargetSize(uint32_t* pnWidth, uint32_t* pnHeight) override 
    {
        *pnWidth = 1920; *pnHeight = 1080;
    }

    void GetEyeOutputViewport(vr::EVREye eEye, uint32_t* pnX, uint32_t* pnY, uint32_t* pnWidth, uint32_t* pnHeight) override 
    {
        *pnY = 0;
        *pnWidth = 1920 / 2;
        *pnHeight = 1080;
        *pnX = (eEye == Eye_Left) ? 0 : 1920 / 2;
    }

    void GetProjectionRaw(vr::EVREye eEye, float* pfLeft, float* pfRight, float* pfTop, float* pfBottom) override 
    {
        *pfLeft   = -1.0f; 
        *pfRight  =  1.0f; 
        *pfTop    =  1.0f;
        *pfBottom = -1.0f;
    }

    vr::DistortionCoordinates_t ComputeDistortion(vr::EVREye eEye, float fU, float fV) override 
    {
        vr::DistortionCoordinates_t coords;
        
        float correctedV = 1.0f - fV;

        coords.rfRed[0]   = fU; coords.rfRed[1]   = correctedV;
        coords.rfGreen[0] = fU; coords.rfGreen[1] = correctedV;
        coords.rfBlue[0]  = fU; coords.rfBlue[1]  = correctedV;
        
        return coords;
    }

bool IsDisplayRealDisplay() override { return false; }  // not a real physical display
bool IsDisplayOnDesktop()   override { return true;  }  // render into a desktop window

protected:
    void SetProperties() override
    {
        VRProperties()->SetStringProperty(m_propContainer, Prop_ModelNumber_String,              "ShimHMD");
        VRProperties()->SetStringProperty(m_propContainer, Prop_SerialNumber_String,             "SHIMHMD-0001");
        VRProperties()->SetStringProperty(m_propContainer, Prop_ManufacturerName_String,         "ShimDriver");
        VRProperties()->SetStringProperty(m_propContainer, Prop_RenderModelName_String,          "generic_hmd");
        VRProperties()->SetFloatProperty(m_propContainer,  Prop_UserIpdMeters_Float,             0.063f);
        VRProperties()->SetFloatProperty(m_propContainer,  Prop_UserHeadToEyeDepthMeters_Float,  0.f);
        VRProperties()->SetFloatProperty(m_propContainer,  Prop_DisplayFrequency_Float,          90.f);
        VRProperties()->SetFloatProperty(m_propContainer,  Prop_SecondsFromVsyncToPhotons_Float, 0.011f);
        VRProperties()->SetBoolProperty(m_propContainer,   Prop_NeverTracked_Bool,               false);
        VRProperties()->SetBoolProperty(m_propContainer,   Prop_HasDisplayComponent_Bool,        true);
        VRProperties()->SetBoolProperty(m_propContainer,   Prop_HasVirtualDisplayComponent_Bool, true);
        VRProperties()->SetBoolProperty(m_propContainer,   Prop_IsOnDesktop_Bool,                true); // stop trying to go fullscreen
        VRProperties()->SetInt32Property(m_propContainer,  Prop_DisplayMCImageWidth_Int32,       1920);
        VRProperties()->SetInt32Property(m_propContainer,  Prop_DisplayMCImageHeight_Int32,      1080);
        VRProperties()->SetBoolProperty(m_propContainer,   Prop_DisplayDebugMode_Bool,           true); // show a preview window
        VRProperties()->SetBoolProperty(m_propContainer,   Prop_ReportsTimeSinceVSync_Bool,      true);
    }
};
