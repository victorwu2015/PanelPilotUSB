using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Threading;
using Microsoft.Win32;

namespace PanelPilotUSB
{
    internal static class PanelPort
    {
        public static string Find()
        {
            using (var root = Registry.LocalMachine.OpenSubKey(
                @"SYSTEM\CurrentControlSet\Enum\" + D215.Interface))
            {
                if (root == null) return null;
                string found = null;
                foreach (string id in root.GetSubKeyNames())
                using (var item = root.OpenSubKey(id + @"\Device Parameters"))
                {
                    if (item == null) continue;
                    string name = item.GetValue("PortName") as string;
                    if (name == null || Array.IndexOf(SerialPort.GetPortNames(), name) < 0) continue;
                    if (found != null) throw new InvalidOperationException("Connect only one compatible panel.");
                    found = name;
                }
                return found;
            }
        }

        public static void Send(SerialPort port, byte[] bytes)
        {
            port.Write(bytes, 0, bytes.Length);
        }

        public static int Identify(SerialPort port)
        {
            Thread.Sleep(500);
            port.DiscardInBuffer();
            Send(port, D215.Query());
            var timer = Stopwatch.StartNew();
            while (timer.ElapsedMilliseconds < 3500)
            {
                if (port.ReadByte() != 85 || port.ReadByte() != 170) continue;
                int n = port.ReadByte() | (port.ReadByte() << 8);
                if (n < 7 || n > 4096) throw new InvalidDataException("Unexpected response length.");
                var packet = new byte[n];
                packet[0] = 85;
                packet[1] = 170;
                BitConverter.GetBytes((ushort)n).CopyTo(packet, 2);
                for (int i = 4; i < n; ++i)
                {
                    if (timer.ElapsedMilliseconds > 4000) throw new TimeoutException();
                    packet[i] = (byte)port.ReadByte();
                }
                if (packet[4] == 6) return D215.Parse(packet);
            }
            throw new TimeoutException("No device information.");
        }
    }
}
