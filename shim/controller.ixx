module;
#include <openvr_driver.h>
#include <cmath>
#include <cstring>

export module controller;
import device;
import utils;

using namespace vr;

export class ControllerDevice : public TrackedDevice
{
public:
    // poseId: 1=left 2=right
    explicit ControllerDevice(uint8_t poseId) : TrackedDevice(poseId) {}

    EVRInitError Activate(uint32_t objectId) override
    {
        TrackedDevice::Activate(objectId);

        // register a simple input profile so SteamVR doesnt complain
        VRDriverInput()->CreateBooleanComponent(m_propContainer,
            "/input/trigger/click", &m_triggerHandle);

        // vr::VRDriverInput()->CreateBooleanComponent(
        //     m_propContainer, 
        //     "/input/system/click", 
        //     &m_ulSystemButtonHandle
        // );

        return VRInitError_None;
    }

protected:
    void SetProperties() override
    {
        const bool isLeft = (m_poseId == 1);
        VRProperties()->SetStringProperty(m_propContainer,
            Prop_ModelNumber_String,
            isLeft ? "ShimController_Left" : "ShimController_Right");
        VRProperties()->SetStringProperty(m_propContainer,
            Prop_SerialNumber_String,
            isLeft ? "SHIMCTRL-L-0001" : "SHIMCTRL-R-0001");
        VRProperties()->SetStringProperty(m_propContainer,
            Prop_ManufacturerName_String, "ShimDriver");
        VRProperties()->SetStringProperty(m_propContainer,
            Prop_RenderModelName_String,  "generic_controller");
        VRProperties()->SetInt32Property(m_propContainer,
            Prop_ControllerRoleHint_Int32,
            isLeft ? TrackedControllerRole_LeftHand
                   : TrackedControllerRole_RightHand);
        VRProperties()->SetStringProperty(m_propContainer,
            Prop_InputProfilePath_String,
            "{shim}/input/shim_controller_profile.json");
    }

private:
    VRInputComponentHandle_t m_triggerHandle{ k_ulInvalidInputComponentHandle };
    // VRInputComponentHandle_t m_systemClickHandle = 0;
};