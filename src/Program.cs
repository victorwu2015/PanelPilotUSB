using System;
using System.Diagnostics;
using System.IO;
using System.IO.Ports;
using System.Text;
using System.Threading;

namespace PanelPilotUSB
{
    internal static class Program
    {
        static volatile bool stop;
        static readonly Stopwatch Clock = new Stopwatch();
        static int frames, errors, losses;
        static long report;
        static string log;

        static void Log(string message)
        {
            string line = DateTimeOffset.Now.ToString("o") + "  " + message;
            Console.WriteLine(line);
            if (log != null) File.AppendAllText(log, line + Environment.NewLine, Encoding.UTF8);
        }

        static void SendCard(SerialPort port, int angle, int fps, bool portrait)
        {
            var frame = TestCard.Render(angle, portrait);
            var live = D215.Live();
            PanelPort.Send(port, live);
            Thread.Sleep(100);
            Log("Streaming " + (frame.Length - 6) + " JPEG bytes at target " + fps + " fps");
            Clock.Start();
            long check = 0, next = 0, keep = Clock.ElapsedMilliseconds + 1500;
            while (!stop && Clock.Elapsed.TotalMinutes < 15)
            {
                if (!Console.IsInputRedirected && Console.KeyAvailable &&
                    Console.ReadKey(true).Key == ConsoleKey.Q) { stop = true; break; }
                long now = Clock.ElapsedMilliseconds;
                if (now >= check)
                {
                    if (Array.IndexOf(SerialPort.GetPortNames(), port.PortName) < 0)
                        throw new IOException("Serial interface disappeared.");
                    check = now + 100;
                }
                if (now >= report) { Report(); report = now + 30000; }
                // Serialize all writes. Never queue stale frames to catch up.
                if (now >= keep) { PanelPort.Send(port, live); keep = now + 1500; }
                if (now >= next)
                {
                    PanelPort.Send(port, frame);
                    ++frames;
                    next = now + 1000 / fps;
                }
                if (port.BytesToRead > 0) port.DiscardInBuffer();
                Thread.Sleep(12);
            }
            if (port.IsOpen) PanelPort.Send(port, D215.End());
        }

        static void Report()
        {
            Log(string.Format("seconds={0:F1} frames={1} observed_disconnects={2} errors={3}",
                Clock.Elapsed.TotalSeconds, frames, losses, errors));
        }

        static void Run(int fps, int offset, bool probe, bool portrait)
        {
            while (!stop && Clock.Elapsed.TotalMinutes < 15)
            {
                string name = PanelPort.Find();
                if (name == null) throw new IOException("No matching USB serial port found.");
                try
                {
                    using (var port = new SerialPort(name, D215.BaudRate))
                    {
                        port.WriteTimeout = 2000;
                        port.ReadTimeout = 2500;
                        port.DtrEnable = port.RtsEnable = true;
                        port.Open();
                        int angle = PanelPort.Identify(port);
                        Log(name + " " + D215.Model + " firmware=3.2 angle=" + angle);
                        if (probe) return;
                        SendCard(port, (angle + offset) % 360, fps, portrait);
                    }
                    break;
                }
                catch (Exception ex)
                {
                    if (!Clock.IsRunning || ex is InvalidDataException ||
                        !(ex is IOException || ex is TimeoutException || ex is InvalidOperationException)) throw;
                    Log("Transport error: " + ex.Message);
                    if (++errors >= 10) throw;
                    bool missing = false;
                    for (int i = 0; i < 100 && !stop; ++i)
                    {
                        string candidate = PanelPort.Find();
                        if (candidate == null && !missing)
                        {
                            ++losses;
                            missing = true;
                            Log("USB serial port absent");
                        }
                        if (candidate != null && (missing || i >= 12)) break;
                        Thread.Sleep(100);
                    }
                    Thread.Sleep(500);
                }
            }
            Report();
        }

        static int Main(string[] args)
        {
            bool interactive = args.Length == 0 && !Console.IsInputRedirected;
            try
            {
                Console.CancelKeyPress += (sender, e) => { e.Cancel = true; stop = true; };
                if (args.Length > 0 && args[0] == "--help")
                {
                    Console.WriteLine("PanelPilotUSB probe | [2 | 10 | 20] [--portrait] [--flip]");
                    return 0;
                }
                string mode = args.Length > 0 ? args[0] : "2";
                if (interactive)
                {
                    Console.WriteLine("Exit the vendor app first. Enter 2, 10 or 20 fps [2]. Q stops the test.");
                    mode = Console.ReadLine();
                    if (string.IsNullOrEmpty(mode)) mode = "2";
                }
                bool probe = mode == "probe";
                bool portrait = false, flip = false;
                if (interactive)
                {
                    Console.WriteLine("Mount [1] landscape, [2] portrait clockwise, [3] inverted, [4] portrait counterclockwise");
                    string choice = Console.ReadLine();
                    if (!string.IsNullOrEmpty(choice) && !Array.Exists(new[] { "1", "2", "3", "4" }, x => x == choice))
                        throw new ArgumentException("Select 1, 2, 3 or 4.");
                    portrait = choice == "2" || choice == "4";
                    flip = choice == "3" || choice == "4";
                }
                for (int i = 1; i < args.Length; ++i)
                {
                    if (!probe && args[i] == "--portrait" && !portrait) portrait = true;
                    else if (!probe && args[i] == "--flip" && !flip) flip = true;
                    else throw new ArgumentException("See --help for supported options.");
                }
                if (!probe && mode != "2" && mode != "10" && mode != "20")
                    throw new ArgumentException("See --help for supported options.");
                string folder = Path.Combine(Environment.GetFolderPath(
                    Environment.SpecialFolder.LocalApplicationData), "PanelPilotUSB");
                Directory.CreateDirectory(folder);
                log = Path.Combine(folder, DateTime.Now.ToString("yyyyMMdd-HHmmss-fff") + ".log");
                Console.WriteLine("Log: " + log);
                Run(probe ? 2 : int.Parse(mode), flip ? 180 : 0, probe, portrait);
                return errors == 0 ? 0 : 2;
            }
            catch (Exception ex)
            {
                Console.Error.WriteLine(ex.Message);
                return 1;
            }
            finally
            {
                if (interactive) { Console.WriteLine("Press Enter to close."); Console.ReadLine(); }
            }
        }
    }
}
