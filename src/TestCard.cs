using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PanelPilotUSB
{
    internal static class TestCard
    {
        public static byte[] Render(int angle, bool portrait = false)
        {
            using (var b = new Bitmap(portrait ? 462 : 1920, portrait ? 1920 : 462, PixelFormat.Format24bppRgb))
            {
                using(var g=Graphics.FromImage(b)){
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    g.Clear(Color.FromArgb(11,24,42));
                    using (var aqua = new SolidBrush(Color.FromArgb(89, 230, 202)))
                    using (var h = new Font("Segoe UI", portrait ? 92 : 120, FontStyle.Bold, GraphicsUnit.Pixel))
                    using (var s = new Font("Segoe UI", 38, FontStyle.Regular, GraphicsUnit.Pixel))
                    {
                        if (portrait)
                        {
                            g.FillRectangle(aqua, 0, 0, 462, 20);
                            g.DrawString("PORTRAIT", s, aqua, 38, 78);
                            g.DrawString("Signal\ntest", h, Brushes.White, 31, 164);
                            g.DrawString("462  x  1920", s, Brushes.LightSteelBlue, 38, 454);
                        }
                        else
                        {
                            g.FillRectangle(aqua, 0, 0, 20, 462);
                            g.DrawString("LANDSCAPE", s, aqua, 96, 58);
                            g.DrawString("Signal test", h, Brushes.White, 85, 126);
                            g.DrawString("1920  x  462", s, Brushes.LightSteelBlue, 96, 335);
                        }
                        Color[] colors = { Color.White, Color.Gold, Color.Cyan, Color.LimeGreen,
                            Color.DeepPink, Color.OrangeRed, Color.RoyalBlue };
                        for (int i = 0; i < colors.Length; i++)
                        using (var bar = new SolidBrush(colors[i]))
                        {
                            if (portrait) g.FillRectangle(bar, 46, 610 + 177 * i, 370, 154);
                            else g.FillRectangle(bar, 1050 + 110 * i, 76, 94, 308);
                        }
                    }
                }
                // A clockwise physical mount requires a counterclockwise image transform.
                if (portrait) angle = (angle + 270) % 360;
                if(angle==270)b.RotateFlip(RotateFlipType.Rotate270FlipNone);
                if(angle==90)b.RotateFlip(RotateFlipType.Rotate90FlipNone);
                if(angle==180)b.RotateFlip(RotateFlipType.Rotate180FlipNone);
                using(var ms=new MemoryStream()){
                    using(var enc=new EncoderParameters(1)){
                        enc.Param[0]=new EncoderParameter(System.Drawing.Imaging.Encoder.Quality,48L);
                        b.Save(ms,Array.Find(ImageCodecInfo.GetImageEncoders(),x=>x.MimeType=="image/jpeg"),enc);
                    }
                    if(ms.Length>50000)throw new Exception("图片过大");
                    return D215.Frame(ms.ToArray());
                }
            }
        }
    }
}
