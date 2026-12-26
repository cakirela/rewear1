using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace anasayfa
{
    public partial class takas_talep : ReWearBaseForm
    {
        private class TakasTalebi
        {
            public bool GelenMi { get; set; }
            public string KarsiKullanici { get; set; } = "";
            public string BenimUrunum { get; set; } = "";
            public string KarsiUrun { get; set; } = "";
            public string Tarih { get; set; } = "";
            public string Not { get; set; } = "";
            public string Durum { get; set; } = "Beklemede";
        }

        private readonly List<TakasTalebi> talepler = new();
        private bool gelenSekmesiAktif = true;

        public takas_talep()
        {
            InitializeComponent();

            btnSekmeGelen.Click += (_, _) => SekmeDegistir(true);
            btnSekmeGiden.Click += (_, _) => SekmeDegistir(false);

            // Sol menü geçişleri
            btnMenuDolabim.Click += (_, _) => SayfayaGit(() => new dolabım());
            btnMenuKombin.Click += (_, _) => SayfayaGit(() => new KombinYaratForm());
            btnMenuMarket.Click += (_, _) => SayfayaGit(() => new reWear_market());
            btnMenuProfil.Click += (_, _) => SayfayaGit(() => new ProfilimForm());

            OrnekVerileriYukle();
            SekmeDegistir(true);
        }

        private void OrnekVerileriYukle()
        {
            talepler.AddRange(new[]
            {
                new TakasTalebi
                {
                    GelenMi = true,
                    KarsiKullanici = "@selin.dolap",
                    BenimUrunum = "Dik Yaka Kaşe (Siyah)",
                    KarsiUrun = "Oversize Bej Trençkot",
                    Tarih = "Bugün, 18:20",
                    Not = "Ürünü sadece 2 kez giydim, tertemiz.",
                    Durum = "Beklemede"
                },
                new TakasTalebi
                {
                    GelenMi = true,
                    KarsiKullanici = "@melis.style",
                    BenimUrunum = "Basic T-shirt (Beyaz)",
                    KarsiUrun = "Krem Örgü Hırka",
                    Tarih = "Dün, 14:05",
                    Not = "İstersen elden de teslim edebilirim.",
                    Durum = "Beklemede"
                },
                new TakasTalebi
                {
                    GelenMi = false,
                    KarsiKullanici = "@deniiz",
                    BenimUrunum = "Deri Chelsea Bot",
                    KarsiUrun = "Vintage Yüksek Bel Jean",
                    Tarih = "2 gün önce",
                    Not = "38 numara bot ile takas düşünür müsün?",
                    Durum = "Beklemede"
                },
                new TakasTalebi
                {
                    GelenMi = false,
                    KarsiKullanici = "@aysu_wear",
                    BenimUrunum = "Minimal Omuz Çantası",
                    KarsiUrun = "Siyah Deri Loafer",
                    Tarih = "5 gün önce",
                    Not = "",
                    Durum = "Kabul Edildi"
                }
            });
        }

        private void SekmeDegistir(bool gelenMi)
        {
            gelenSekmesiAktif = gelenMi;

            btnSekmeGelen.BackColor = gelenMi ? Color.Maroon : Color.MistyRose;
            btnSekmeGelen.ForeColor = gelenMi ? Color.White : Color.Maroon;

            btnSekmeGiden.BackColor = !gelenMi ? Color.Maroon : Color.MistyRose;
            btnSekmeGiden.ForeColor = !gelenMi ? Color.White : Color.Maroon;

            ListeyiCiz();
        }

        private void ListeyiCiz()
        {
            flpTalepler.SuspendLayout();
            flpTalepler.Controls.Clear();

            var gosterilenler = talepler.Where(t => t.GelenMi == gelenSekmesiAktif).ToList();

            int gelenSayi = talepler.Count(t => t.GelenMi && t.Durum == "Beklemede");
            int gidenSayi = talepler.Count(t => !t.GelenMi);
            btnSekmeGelen.Text = $"Gelen Teklifler ({gelenSayi})";
            btnSekmeGiden.Text = $"Gönderdiğim Talepler ({gidenSayi})";

            if (gosterilenler.Count == 0)
            {
                flpTalepler.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10.5F, FontStyle.Italic),
                    ForeColor = Color.DimGray,
                    Margin = new Padding(6, 20, 0, 0),
                    Text = gelenSekmesiAktif
                        ? "Şu an gelen bir takas teklifin bulunmuyor."
                        : "Henüz gönderdiğin bir takas talebi yok."
                });
                flpTalepler.ResumeLayout();
                return;
            }

            foreach (var t in gosterilenler)
                flpTalepler.Controls.Add(TalepKartiOlustur(t));

            flpTalepler.ResumeLayout();
        }

        private Panel TalepKartiOlustur(TakasTalebi t)
        {
            Panel kart = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(1000, 148),
                Margin = new Padding(0, 0, 0, 16)
            };

            Label lblKullanici = new Label
            {
                AutoSize = true,
                Font = new Font("Georgia", 11.5F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(18, 14),
                Text = t.GelenMi
                    ? $"{t.KarsiKullanici} sana takas teklif etti"
                    : $"{t.KarsiKullanici} kullanıcısına takas gönderdin"
            };

            Label lblTarih = new Label
            {
                AutoSize = true,
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DimGray,
                Location = new Point(18, 40),
                Text = t.Tarih
            };

            Panel durumRozeti = new Panel
            {
                BackColor = t.Durum switch
                {
                    "Kabul Edildi" => Color.Honeydew,
                    "Reddedildi" => Color.MistyRose,
                    _ => Color.Cornsilk
                },
                Location = new Point(850, 16),
                Size = new Size(128, 30)
            };

            Label lblDurum = new Label
            {
                Dock = DockStyle.Fill,
                Font = new Font("Segoe UI", 8.5F, FontStyle.Bold),
                ForeColor = t.Durum switch
                {
                    "Kabul Edildi" => Color.DarkGreen,
                    "Reddedildi" => Color.Maroon,
                    _ => Color.SaddleBrown
                },
                Text = t.Durum,
                TextAlign = ContentAlignment.MiddleCenter
            };
            durumRozeti.Controls.Add(lblDurum);

            Label lblTakasDetay = new Label
            {
                AutoSize = true,
                BackColor = Color.OldLace,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 40, 40),
                Location = new Point(18, 70),
                Padding = new Padding(8, 5, 8, 5),
                Text = t.GelenMi
                    ? $"Senin Ürünün: {t.BenimUrunum}   ⇄   Teklif Edilen: {t.KarsiUrun}"
                    : $"Teklif Ettiğin: {t.BenimUrunum}   ⇄   İstediğin Ürün: {t.KarsiUrun}"
            };

            Label lblNot = new Label
            {
                AutoSize = false,
                Font = new Font("Segoe UI", 9F, FontStyle.Italic),
                ForeColor = Color.DimGray,
                Location = new Point(20, 108),
                Size = new Size(660, 26),
                Text = string.IsNullOrWhiteSpace(t.Not) ? "Ek not belirtilmemiş." : $"Not: \"{t.Not}\""
            };

            kart.Controls.Add(lblKullanici);
            kart.Controls.Add(lblTarih);
            kart.Controls.Add(durumRozeti);
            kart.Controls.Add(lblTakasDetay);
            kart.Controls.Add(lblNot);

            if (t.GelenMi && t.Durum == "Beklemede")
            {
                Button btnKabul = new Button
                {
                    BackColor = Color.Maroon,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.White,
                    Location = new Point(732, 92),
                    Size = new Size(118, 38),
                    Text = "Kabul Et"
                };
                btnKabul.Click += (_, _) =>
                {
                    t.Durum = "Kabul Edildi";
                    ListeyiCiz();
                    MessageBox.Show($"{t.KarsiKullanici} ile takas kabul edildi!", "ReWear", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };

                Button btnRed = new Button
                {
                    BackColor = Color.MistyRose,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.Maroon,
                    Location = new Point(860, 92),
                    Size = new Size(118, 38),
                    Text = "Reddet"
                };
                btnRed.Click += (_, _) =>
                {
                    t.Durum = "Reddedildi";
                    ListeyiCiz();
                };

                kart.Controls.Add(btnKabul);
                kart.Controls.Add(btnRed);
            }
            else if (!t.GelenMi && t.Durum == "Beklemede")
            {
                Button btnIptal = new Button
                {
                    BackColor = Color.MistyRose,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 9F, FontStyle.Bold),
                    ForeColor = Color.Maroon,
                    Location = new Point(840, 92),
                    Size = new Size(138, 38),
                    Text = "Talebi İptal Et"
                };
                btnIptal.Click += (_, _) =>
                {
                    talepler.Remove(t);
                    ListeyiCiz();
                };

                kart.Controls.Add(btnIptal);
            }

            return kart;
        }
    }
}