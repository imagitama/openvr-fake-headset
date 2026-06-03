using Valve.VR;

class FakeHeadset
{
    private CVRSystem? _vrApp;

    private float MoveAmount = SettingsHelper.GetSettings().MoveAmount;
    private float LookAmount = SettingsHelper.GetSettings().LookAmount;

    private float _x, _y, _z;
    private float _yaw; // radians, rotation around Y axis
    private float _pitch; // radians, rotation around X axis
    private bool _disposed;
    private bool _isRunning = true; // prevent OpenVR errors as we shutdown

    private readonly System.Collections.Concurrent.ConcurrentQueue<Action> _pendingActions = new();

    string GetStringForHmdError(EVRInitError err)
    {
        return err switch
        {
            EVRInitError.Init_NoServerForBackgroundApp => "SteamVR is not running (NoServerForBackgroundApp)",
            _ => OpenVR.GetStringForHmdError(err),
        };
    }

    public bool Init()
    {
        var initError = EVRInitError.None;

        _vrApp = OpenVR.Init(ref initError, EVRApplicationType.VRApplication_Background);

        if (initError != EVRInitError.None)
            throw new Exception($"Failed to init with OpenVR: {GetStringForHmdError(initError)}");

        var state = StateHelper.Read();
        _x = state.X;
        _y = state.Y;
        _z = state.Z;
        _yaw = state.Yaw;
        _pitch = state.Pitch;

        return true;
    }

    public void Stop()
    {
        _isRunning = false;
    }

    public void Start()
    {
        while (true)
        {
            while (_pendingActions.TryDequeue(out var action))
                action();
            Update();
            Thread.Sleep(16);
        }
    }

    public void Enqueue(Action action) => _pendingActions.Enqueue(action);

    public void Update()
    {
        if (!_isRunning || OpenVR.System == null) return;

        var vrEvent = new VREvent_t();
        while (_vrApp!.PollNextEvent(ref vrEvent, (uint)System.Runtime.InteropServices.Marshal.SizeOf(vrEvent)))
        {
            if (vrEvent.eventType == (uint)EVREventType.VREvent_Quit)
            {
                Console.WriteLine("OpenVR requested quit");
                _vrApp.AcknowledgeQuit_Exiting();
                Dispose();
                Environment.Exit(0);
            }
        }
    }

    private HmdMatrix34_t BuildPose()
    {
        float cy = MathF.Cos(_yaw), sy = MathF.Sin(_yaw);
        float cp = MathF.Cos(_pitch), sp = MathF.Sin(_pitch);

        // Console.WriteLine($"{_x},{_y},{_z} p={_pitch} y={_yaw}");

        return new HmdMatrix34_t
        {
            // row 0 — right
            m0 = cy,
            m1 = sy * sp,
            m2 = sy * cp,
            m3 = _x,
            // row 1 — up
            m4 = 0f,
            m5 = cp,
            m6 = -sp,
            m7 = _y,
            // row 2 — back (-forward in OpenVR)
            m8 = -sy,
            m9 = cy * sp,
            m10 = cy * cp,
            m11 = _z,
        };
    }

    private void SubmitPose(HmdMatrix34_t pose)
    {
        StateHelper.Write(new State()
        {
            X = _x,
            Y = _y,
            Z = _z,
            Yaw = _yaw,
            Pitch = _pitch
        });

        var chaperone = OpenVR.ChaperoneSetup;
        if (chaperone is null) return;
        chaperone.SetWorkingStandingZeroPoseToRawTrackingPose(ref pose);
        chaperone.CommitWorkingCopy(EChaperoneConfigFile.Live);
        chaperone.CommitWorkingCopy(EChaperoneConfigFile.Temp);
    }

    private void CommitPose() => SubmitPose(BuildPose());

    public void MoveForward() { _x += MoveAmount * MathF.Sin(_yaw); _z += MoveAmount * MathF.Cos(_yaw); CommitPose(); }
    public void MoveBackward() { _x -= MoveAmount * MathF.Sin(_yaw); _z -= MoveAmount * MathF.Cos(_yaw); CommitPose(); }
    public void MoveLeft() { _x += MoveAmount * MathF.Cos(_yaw); _z -= MoveAmount * MathF.Sin(_yaw); CommitPose(); }
    public void MoveRight() { _x -= MoveAmount * MathF.Cos(_yaw); _z += MoveAmount * MathF.Sin(_yaw); CommitPose(); }
    public void MoveUp() { _y -= MoveAmount; CommitPose(); }
    public void MoveDown() { _y += MoveAmount; CommitPose(); }
    public void LookLeft() { _yaw -= LookAmount; CommitPose(); }
    public void LookRight() { _yaw += LookAmount; CommitPose(); }
    public void LookUp() { _pitch -= LookAmount; CommitPose(); }
    public void LookDown() { _pitch += LookAmount; CommitPose(); }
    public void Reset()
    {
        _x = 0;
        _y = 0;
        _z = 0;
        _yaw = 0;
        _pitch = 0;
        CommitPose();
    }

    public void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        OpenVR.Shutdown();
    }
}