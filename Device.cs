using static SettingsHelper;

public abstract class Device
{
    protected abstract string DeviceName { get; }
    protected abstract DeviceId UdpDeviceId { get; }
    private string Tag => $"[{DeviceName}]";
    protected bool IsInitialised { get; private set; }

    public float X { get; protected set; }
    public float Y { get; protected set; }
    public float Z { get; protected set; }
    public float Yaw { get; protected set; }
    public float Pitch { get; protected set; }
    public float Roll { get; protected set; }

    public void Init(DeviceState? initialState)
    {
        if (IsInitialised) { Log("Cannot init: already initialised"); return; }

        if (initialState != null)
        {
            X = initialState.X;
            Y = initialState.Y;
            Z = initialState.Z;
            Yaw = initialState.Yaw;
            Pitch = initialState.Pitch;
            Roll = initialState.Roll;
        }
        else
        {
            ResetPose();
        }

        IsInitialised = true;

        Log("IsInitialised.");
        PrintPose();
        SendPose();
    }

    public void Shutdown()
    {
        if (!IsInitialised) { Log("Cannot shutdown: not running"); return; }
        IsInitialised = false;
    }

    protected virtual void ResetPose()
    {
        X = Y = Z = 0f;
        Yaw = Pitch = Roll = 0f;
    }

    public void MoveLeft() { Guard(); X -= Settings.MoveHorizontalMeters; OnMoved(); }
    public void MoveRight() { Guard(); X += Settings.MoveHorizontalMeters; OnMoved(); }
    public void MoveUp() { Guard(); Y += Settings.MoveVerticalMeters; OnMoved(); }
    public void MoveDown() { Guard(); Y -= Settings.MoveVerticalMeters; OnMoved(); }
    public void MoveForward() { Guard(); Z -= Settings.MoveHorizontalMeters; OnMoved(); }
    public void MoveBackward() { Guard(); Z += Settings.MoveHorizontalMeters; OnMoved(); }

    public void RotateLeft() { Guard(); Yaw = WrapAngle(Yaw - Settings.LookDegrees); OnRotated(); }

    public void RotateRight() { Guard(); Yaw = WrapAngle(Yaw + Settings.LookDegrees); OnRotated(); }

    public void RotateUp() { Guard(); Pitch = Clamp(Pitch + Settings.LookDegrees, -89f, 89f); OnRotated(); }

    public void RotateDown() { Guard(); Pitch = Clamp(Pitch - Settings.LookDegrees, -89f, 89f); OnRotated(); }

    public void RotateCCW() { Guard(); Roll = WrapAngle(Roll - Settings.LookDegrees); OnRotated(); }

    public void RotateCW() { Guard(); Roll = WrapAngle(Roll + Settings.LookDegrees); OnRotated(); }
    public void Reset() { Guard(); ResetPose(); OnRotated(); }

    protected virtual void OnMoved()
    {
        Log($"Pos => X:{X:F3} Y:{Y:F3} Z:{Z:F3}");
        SendPose();
    }

    protected virtual void OnRotated()
    {
        Log($"Rot => Yaw:{Yaw:F1}° Pitch:{Pitch:F1}° Roll:{Roll:F1}°");
        SendPose();
    }

    protected void SendPose() => UdpPoseSender.Send(UdpDeviceId, X, Y, Z, Yaw, Pitch, Roll);

    protected static void Log(string message) => Output.Send(message);

    protected void PrintPose() =>
        Log($"Pose → X:{X:F3} Y:{Y:F3} Z:{Z:F3}  Yaw:{Yaw:F1}° Pitch:{Pitch:F1}° Roll:{Roll:F1}°");

    private void Guard()
    {
        if (!IsInitialised)
            throw new InvalidOperationException($"{Tag} guarded");
    }

    private static float WrapAngle(float a) => ((a % 360f) + 360f) % 360f;
    private static float Clamp(float v, float lo, float hi) => v < lo ? lo : v > hi ? hi : v;

    public DeviceState ToState()
    {
        return new DeviceState()
        {
            X = X,
            Y = Y,
            Z = Z,
            Yaw = Yaw,
            Pitch = Pitch,
            Roll = Roll
        };
    }
}
