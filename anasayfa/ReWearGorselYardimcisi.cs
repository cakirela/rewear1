using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;
using Font = System.Drawing.Font;

namespace anasayfa
{
    public static class ReWearGorselYardimcisi
    {
        public static byte[] VarsayilanUrunBlobOlustur(string kategori, string renk, string ad)
        {
            using Bitmap bmp = new Bitmap(360, 260);
            using Graphics g = Graphics.FromImage(bmp);

            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.ClearTypeGridFit;

            Color arkaPlan = RenkCoz(renk);
            bool koyuZemin = (arkaPlan.R * 0.299 + arkaPlan.G * 0.587 + arkaPlan.B * 0.114) < 135;

            g.Clear(arkaPlan);

            // Hafif çerçeve ve üst/alt şerit
            using Pen cercevePen = new Pen(Color.FromArgb(45, koyuZemin ? Color.White : Color.Maroon), 2);
            g.DrawRectangle(cercevePen, 10, 10, bmp.Width - 20, bmp.Height - 20);

            Color cizgiRengi = koyuZemin ? Color.FromArgb(230, 242, 232, 224) : Color.FromArgb(180, 128, 0, 0);
            using Pen ikonPen = new Pen(cizgiRengi, 4)
            {
                StartCap = LineCap.Round,
                EndCap = LineCap.Round,
                LineJoin = LineJoin.Round
            };
            using Brush dolguBrush = new SolidBrush(Color.FromArgb(35, cizgiRengi));

            KategoriIkonuCiz(g, ikonPen, dolguBrush, kategori);

            string etiket = string.IsNullOrWhiteSpace(kategori) ? "REWEAR" : kategori.ToUpperInvariant();
            using Font fontKat = new Font("Segoe UI", 10F, FontStyle.Bold);
            using Brush yaziBrush = new SolidBrush(koyuZemin ? Color.WhiteSmoke : Color.Maroon);

            SizeF boyut = g.MeasureString(etiket, fontKat);
            g.DrawString(etiket, fontKat, yaziBrush, (bmp.Width - boyut.Width) / 2f, 206);

            using var ms = new MemoryStream();
            bmp.Save(ms, ImageFormat.Png);
            return ms.ToArray();
        }

        private static void KategoriIkonuCiz(Graphics g, Pen pen, Brush fill, string kategori)
        {
            switch (kategori)
            {
                case "Dış Giyim":
                    Point[] palto =
                    {
                        new Point(145, 58), new Point(215, 58), new Point(252, 92),
                        new Point(236, 122), new Point(220, 112), new Point(220, 190),
                        new Point(140, 190), new Point(140, 112), new Point(124, 122),
                        new Point(108, 92)
                    };
                    g.FillPolygon(fill, palto);
                    g.DrawPolygon(pen, palto);
                    g.DrawLine(pen, 180, 62, 180, 188);
                    break;

                case "Alt Giyim":
                    Point[] pantolon =
                    {
                        new Point(126, 62), new Point(234, 62), new Point(246, 190),
                        new Point(196, 190), new Point(180, 124), new Point(164, 190),
                        new Point(114, 190)
                    };
                    g.FillPolygon(fill, pantolon);
                    g.DrawPolygon(pen, pantolon);
                    break;

                case "Ayakkabı":
                    Point[] bot =
                    {
                        new Point(134, 68), new Point(196, 68), new Point(202, 142),
                        new Point(268, 162), new Point(268, 188), new Point(104, 188),
                        new Point(112, 152), new Point(134, 142)
                    };
                    g.FillPolygon(fill, bot);
                    g.DrawPolygon(pen, bot);
                    break;

                case "Aksesuar":
                    g.FillEllipse(fill, 128, 108, 104, 80);
                    g.DrawEllipse(pen, 128, 108, 104, 80);
                    g.DrawArc(pen, 146, 64, 68, 72, 180, 180);
                    break;

                default: // Üst Giyim
                    Point[] tshirt =
                    {
                        new Point(144, 64), new Point(216, 64), new Point(266, 98),
                        new Point(242, 130), new Point(216, 114), new Point(216, 188),
                        new Point(144, 188), new Point(144, 114), new Point(118, 130),
                        new Point(94, 98)
                    };
                    g.FillPolygon(fill, tshirt);
                    g.DrawPolygon(pen, tshirt);
                    break;
            }
        }

        private static Color RenkCoz(string? renk)
        {
            return (renk ?? "").Trim().ToUpperInvariant() switch
            {
                "BEYAZ" => Color.FromArgb(248, 246, 242),
                "KREM" or "BEJ" => Color.FromArgb(238, 227, 208),
                "SİYAH" => Color.FromArgb(52, 48, 50),
                "MAVİ" => Color.FromArgb(186, 208, 232),
                "LACİVERT" => Color.FromArgb(44, 62, 92),
                "BORDO" => Color.FromArgb(116, 44, 56),
                "KAHVE" => Color.FromArgb(124, 92, 70),
                _ => Color.FromArgb(235, 228, 224)
            };
        }
    }
}
