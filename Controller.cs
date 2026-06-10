public enum ControllerHand { Left, Right }

public class Controller : Device
{
    public ControllerHand Hand { get; private set; }

    protected override string DeviceName => $"Controller:{(Hand == ControllerHand.Left ? "Left" : "Right")}";

    protected override DeviceId UdpDeviceId =>
        Hand == ControllerHand.Left ? DeviceId.LeftController
                                    : DeviceId.RightController;
    public void Init(ControllerHand hand, DeviceState? state)
    {
        Hand = hand;
        Init(state);
    }

    protected override void ResetPose()
    {
        X = Hand == ControllerHand.Left ? -0.20f : 0.20f;
        Y = 0.30f;
        Z = 0.10f;
        Yaw = Pitch = Roll = 0f;
    }
}
