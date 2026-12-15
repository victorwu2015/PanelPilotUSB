using System;
using System.IO;
using System.Text;
using System.Web.Script.Serialization;

namespace PanelPilotUSB
{
    // Only the info query, live stream and end marker are exposed.
    internal static class D215
    {
        public const string Model = "D215-NOR-FL7707N-9.16inch-hor";
        public const string Interface = @"USB\VID_33C3&PID_7792&MI_00";
        public const int BaudRate = 2000000;

        static ushort Sum(byte[] packet)
        {
            int sum = 0;
            for (int i = 0; i < packet.Length - 2; ++i) sum += packet[i];
            return unchecked((ushort)sum);
        }

        internal static byte[] Seal(byte[] packet)
        {
            BitConverter.GetBytes(Sum(packet)).CopyTo(packet, packet.Length - 2);
            return packet;
        }

        public static byte[] Query() { return Seal(new byte[] { 85, 170, 7, 0, 6, 0, 0 }); }
        public static byte[] Live() { return Seal(new byte[] { 85, 170, 7, 0, 17, 0, 0 }); }
        public static byte[] End() { return new byte[] { 255, 217, 255, 217 }; }

        public static byte[] Frame(byte[] jpeg)
        {
            if (jpeg.Length < 4 || jpeg.Length > 50000 || jpeg[0] != 255 || jpeg[1] != 216 ||
                jpeg[jpeg.Length - 2] != 255 || jpeg[jpeg.Length - 1] != 217)
                throw new InvalidDataException("Invalid JPEG or frame exceeds 50,000 bytes.");
            var packet = new byte[jpeg.Length + 6];
            BitConverter.GetBytes(jpeg.Length).CopyTo(packet, 0);
            jpeg.CopyTo(packet, 4);
            return Seal(packet);
        }

        public sealed class Reply
        {
            public string cmd { get; set; }
            public Details data { get; set; }
        }

        public sealed class Details
        {
            public string model { get; set; }
            public string version { get; set; }
            public int width { get; set; }
            public int height { get; set; }
            public int angle { get; set; }
        }

        public static int Parse(byte[] packet)
        {
            int n = packet.Length;
            if (n < 7 || n > 4096 || packet[0] != 85 || packet[1] != 170 ||
                BitConverter.ToUInt16(packet, 2) != n || packet[4] != 6 ||
                BitConverter.ToUInt16(packet, n - 2) != Sum(packet))
                throw new InvalidDataException("Invalid device information packet.");
            string json = Encoding.UTF8.GetString(packet, 5, n - 7);
            var reply = new JavaScriptSerializer().Deserialize<Reply>(json);
            var d = reply == null ? null : reply.data;
            if (d == null || reply.cmd != "info" || d.model != Model || d.version != "3.2" ||
                d.width != 1920 || d.height != 462 || d.angle < 0 || d.angle >= 360 || d.angle % 90 != 0)
                throw new InvalidDataException("Unsupported model, firmware, dimensions or orientation.");
            return d.angle;
        }
    }
}
