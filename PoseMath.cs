using Valve.VR;

/// <summary>
/// Minimal maths for building OpenVR HmdMatrix34_t poses from
/// position + yaw/pitch Euler angles.
/// </summary>
internal static class PoseMath
{
    /// <summary>
    /// Build an HmdMatrix34_t from a position vector and Euler angles
    /// (yaw around Y, pitch around X).  Roll is ignored – you can't roll
    /// your head while walking around a play space in any meaningful way.
    /// </summary>
    public static HmdMatrix34_t BuildPose(
        float posX, float posY, float posZ,
        float yawDeg, float pitchDeg)
    {
        float yaw = yawDeg * MathF.PI / 180f;
        float pitch = pitchDeg * MathF.PI / 180f;

        float cy = MathF.Cos(yaw), sy = MathF.Sin(yaw);
        float cp = MathF.Cos(pitch), sp = MathF.Sin(pitch);

        // Combined rotation: Ry * Rx  (yaw first, then pitch)
        // Row-major 3×4 with translation in the last column.
        //
        //  [ cy      sy*sp   sy*cp   tx ]
        //  [ 0       cp     -sp      ty ]
        //  [ -sy     cy*sp   cy*cp   tz ]

        var m = new HmdMatrix34_t();

        m.m0 = cy; m.m1 = sy * sp; m.m2 = sy * cp; m.m3 = posX;
        m.m4 = 0f; m.m5 = cp; m.m6 = -sp; m.m7 = posY;
        m.m8 = -sy; m.m9 = cy * sp; m.m10 = cy * cp; m.m11 = posZ;

        return m;
    }

    /// <summary>
    /// Decompose a yaw angle from a pose matrix column (forward vector X,Z).
    /// </summary>
    public static float YawFromMatrix(HmdMatrix34_t m) =>
        MathF.Atan2(m.m8, m.m10) * 180f / MathF.PI;  // atan2(-sy, cy)

    public static float Lerp(float a, float b, float t) => a + (b - a) * t;
}
