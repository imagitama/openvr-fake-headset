// Packet format (25 bytes, little-endian):
//   [0]     uint8  device id  (0=HMD, 1=LeftController, 2=RightController)
//   [1..4]  float  x
//   [5..8]  float  y
//   [9..12] float  z
//   [13..16] float yaw   (degrees)
//   [17..20] float pitch (degrees)
//   [21..24] float roll  (degrees)

using System.Net;
using System.Net.Sockets;

public enum DeviceId : byte
{
    Hmd = 0,
    LeftController = 1,
    RightController = 2
}

public static class UdpPoseSender
{
    private const int Port = 47177;
    private const int PacketSize = 25;

    private static readonly UdpClient _client;
    private static readonly IPEndPoint _endpoint;
    private static readonly byte[] _buf = new byte[PacketSize];

    static UdpPoseSender()
    {
        _endpoint = new IPEndPoint(IPAddress.Loopback, Port);
        _client = new UdpClient();
        _client.Connect(_endpoint);
    }

    public static void Send(DeviceId device,
                            float x, float y, float z,
                            float yaw, float pitch, float roll)
    {
        _buf[0] = (byte)device;
        WriteFloat(_buf, 1, x);
        WriteFloat(_buf, 5, y);
        WriteFloat(_buf, 9, z);
        WriteFloat(_buf, 13, yaw);
        WriteFloat(_buf, 17, pitch);
        WriteFloat(_buf, 21, roll);

        try
        {
            Output.Send($"UDP.Send device={device} {x}.{y}.{z} {yaw}.{pitch}.{roll}");
            _client.Send(_buf, PacketSize);
        }
        catch (Exception ex)
        {
            Console.WriteLine($"[UDP] Send error: {ex.Message}");
        }
    }

    private static void WriteFloat(byte[] buf, int offset, float value)
    {
        var bytes = BitConverter.GetBytes(value);
        if (!BitConverter.IsLittleEndian) Array.Reverse(bytes);
        Buffer.BlockCopy(bytes, 0, buf, offset, 4);
    }

    public static void Dispose() => _client.Dispose();
}