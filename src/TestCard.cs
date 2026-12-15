using System;
using System.IO;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;

namespace PanelPilotUSB
{
    internal static class TestCard
    {
        public static byte[] Render(int angle){
            using(var b=new Bitmap(1920,462,PixelFormat.Format24bppRgb)){
                using(var g=Graphics.FromImage(b)){
                    g.SmoothingMode=SmoothingMode.AntiAlias;
                    g.TextRenderingHint=System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
                    g.Clear(Color.FromArgb(11,24,42));
                    using(var aqua=new SolidBrush(Color.FromArgb(89,230,202)))
                    using(var h=new Font("Segoe UI",120,FontStyle.Bold,GraphicsUnit.Pixel))
                    using(var s=new Font("Segoe UI",38,FontStyle.Regular,GraphicsUnit.Pixel)){
                        g.DrawString("DISPLAY   /   01",s,aqua,96,58);
                        g.DrawString("Signal test",h,Brushes.White,85,126);
                        g.DrawString("1920  x  462       /       STATIC JPEG",s,Brushes.LightSteelBlue,96,335);
                        Color[] colors={Color.White,Color.Gold,Color.Cyan,Color.LimeGreen,Color.DeepPink,Color.OrangeRed,Color.RoyalBlue};
                        for(int i=0;i<7;i++)using(var bar=new SolidBrush(colors[i]))g.FillRectangle(bar,1050+110*i,76,94,308);
                        g.FillRectangle(aqua,0,0,20,462);
                    }
                }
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
