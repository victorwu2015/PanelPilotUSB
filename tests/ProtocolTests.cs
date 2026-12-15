using System;
using System.Drawing;
using System.IO;
using System.Text;
using PanelPilotUSB;

class ProtocolTests
{
    static int checks;

    static void Check(bool condition, string label)
    {
        if (!condition) throw new Exception(label);
        ++checks;
    }

    static void Reject(byte[] packet)
    {
        try { D215.Parse(packet); }
        catch (InvalidDataException) { ++checks; return; }
        throw new Exception("Unexpected device accepted.");
    }

    static byte[] Reply(string model, string version)
    {
        string json = "{\"cmd\":\"info\",\"data\":{\"width\":1920,\"height\":462,\"angle\":270," +
            "\"model\":\"" + model + "\",\"version\":\"" + version + "\"}}";
        byte[] data = Encoding.UTF8.GetBytes(json);
        byte[] p = new byte[data.Length + 7];
        p[0] = 85;
        p[1] = 170;
        BitConverter.GetBytes((ushort)p.Length).CopyTo(p, 2);
        p[4] = 6;
        data.CopyTo(p, 5);
        return D215.Seal(p);
    }

    static void Main()
    {
        Check(BitConverter.ToString(D215.Query()) == "55-AA-07-00-06-0C-01", "query");
        Check(BitConverter.ToString(D215.Live()) == "55-AA-07-00-11-17-01", "live");
        Check(BitConverter.ToString(D215.End()) == "FF-D9-FF-D9", "end");
        byte[] response = Reply(D215.Model, "3.2");
        Check(D215.Parse(response) == 270, "rotation");
        Reject(Reply("different", "3.2"));
        Reject(Reply(D215.Model, "5.3"));
        Reject(new byte[0]);
        response[6] ^= 1;
        Reject(response);
        response[2]--;
        Reject(D215.Seal(response));

        foreach (bool portrait in new[] { false, true })
        foreach (int angle in new[] { 0, 90, 180, 270 })
        {
            byte[] p = TestCard.Render(angle, portrait);
            Check(BitConverter.ToInt32(p, 0) == p.Length - 6, "length");
            int total = 0;
            for (int i = 0; i < p.Length - 2; ++i) total += p[i];
            Check((total & 65535) == BitConverter.ToUInt16(p, p.Length - 2), "checksum");
            using (var ms = new MemoryStream(p, 4, p.Length - 6))
            using (var img = new Bitmap(ms))
            {
                bool wide = angle % 180 == 0;
                Check(img.Width == (wide ? 1920 : 462) && img.Height == (wide ? 462 : 1920), "size");
                img.RotateFlip((RotateFlipType)(((360 - angle) / 90 + (portrait ? 1 : 0)) % 4));
                Color mark = img.GetPixel(portrait ? 210 : 8, portrait ? 8 : 200);
                Check(mark.G > 170 && mark.R < 150, "mount marker");
            }
        }
        Console.WriteLine("{0} checks passed. No hardware accessed.", checks);
    }
}
