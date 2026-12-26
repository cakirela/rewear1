using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace anasayfa
{
    public partial class KombinYaratForm : ReWearBaseForm
    {
        private sealed class DolapParcasi
        {
            public int Id { get; set; }
            public string Ad { get; set; } = "";
            public string Kategori { get; set; } = "";
            public string Renk { get; set; } = "";
            public string Sezon { get; set; } = "";
            public byte[]? ResimBlob { get; set; }
            public override string ToString() => $"{Ad} ({Renk})";
        }

        private sealed class FavoriKombin
        {
            public string Ad { get; set; } = "";
            public List<DolapParcasi> Parcalar { get; set; } = new();
        }

        private readonly List<DolapParcasi> dolap = new();
        private readonly List<FavoriKombin> favoriler = new();
        private readonly Random rnd = new();
        private bool guncelleniyor = false;

        private int AktifKullaniciId => Oturum.AktifKullaniciId > 0 ? Oturum.AktifKullaniciId : 1;

        public KombinYaratForm()
        {
            InitializeComponent();
            DolabiYukle();
            SecimKutulariniDoldur();
            MenuyuBagla();
            OlaylariBagla();
            OnizlemeyiGuncelle();
            FavorileriGoster();
        }

        private void MenuyuBagla()
        {
            btnMenuDolabim.Click += (_, _) => SayfayaGit(() => new dolabım());
            btnMenuKombin.Click += (_, _) =>
            {
                DolabiYukle();
                SecimKutulariniDoldur();
                OnizlemeyiGuncelle();
            };
            btnMenuMarket.Click += (_, _) => SayfayaGit(() => new reWear_market());
            btnMenuTakas.Click += (_, _) => SayfayaGit(() => new takas_talep());
            btnMenuProfil.Click += (_, _) => SayfayaGit(() => new ProfilimForm());
        }

        private void DolabiYukle()
        {
            dolap.Clear();
            foreach (var k in ReWearDb.DolabiGetir(AktifKullaniciId))
            {
                dolap.Add(new DolapParcasi
                {
                    Id = k.Id,
                    Ad = k.Ad,
                    Kategori = k.Kategori,
                    Renk = k.Renk,
                    Sezon = k.Sezon,
                    ResimBlob = k.ResimBlob
                });
            }
        }

        private void SecimKutulariniDoldur()
        {
            guncelleniyor = true;

            cmbAnaParca.Items.Clear();
            cmbAnaParca.Items.Add("Seçiniz...");
            foreach (var p in dolap) cmbAnaParca.Items.Add(p);
            cmbAnaParca.SelectedIndex = 0;

            KategoriKutusuDoldur(cmbUst, "Üst Giyim");
            KategoriKutusuDoldur(cmbAlt, "Alt Giyim");
            KategoriKutusuDoldur(cmbDis, "Dış Giyim");
            KategoriKutusuDoldur(cmbAyakkabi, "Ayakkabı");
            KategoriKutusuDoldur(cmbAksesuar, "Aksesuar");

            guncelleniyor = false;
        }

        private void KategoriKutusuDoldur(ComboBox cmb, string kategori)
        {
            cmb.Items.Clear();
            cmb.Items.Add("Seçilmedi");
            foreach (var p in dolap.Where(x => x.Kategori == kategori))
                cmb.Items.Add(p);
            cmb.SelectedIndex = 0;
        }

        private void OlaylariBagla()
        {
            cmbUst.SelectedIndexChanged += (_, _) => { if (!guncelleniyor) OnizlemeyiGuncelle(); };
            cmbAlt.SelectedIndexChanged += (_, _) => { if (!guncelleniyor) OnizlemeyiGuncelle(); };
            cmbDis.SelectedIndexChanged += (_, _) => { if (!guncelleniyor) OnizlemeyiGuncelle(); };
            cmbAyakkabi.SelectedIndexChanged += (_, _) => { if (!guncelleniyor) OnizlemeyiGuncelle(); };
            cmbAksesuar.SelectedIndexChanged += (_, _) => { if (!guncelleniyor) OnizlemeyiGuncelle(); };

            btnSurprizKombin.Click += BtnSurprizKombin_Click;
            btnKalaniniOner.Click += BtnKalaniniOner_Click;
            btnFavoriyeEkle.Click += BtnFavoriyeEkle_Click;
            btnTemizle.Click += (_, _) => SecimleriTemizle();
        }

        private void BtnSurprizKombin_Click(object? sender, EventArgs e)
        {
            guncelleniyor = true;
            RastgeleSec(cmbUst);
            RastgeleSec(cmbAlt);
            RastgeleSec(cmbDis);
            RastgeleSec(cmbAyakkabi);
            RastgeleSec(cmbAksesuar);
            guncelleniyor = false;

            txtKombinAdi.Text = $"ReWear Önerisi #{favoriler.Count + 1}";
            lblOnizlemeDurum.Text = "Dolabındaki parçalardan senin için bir kombin önerildi.";
            OnizlemeyiGuncelle();
        }

        private static Image? BlobToImage(byte[]? blob)
        {
            if (blob is not { Length: > 0 })
                return null;

            using var ms = new MemoryStream(blob);
            using var tmp = Image.FromStream(ms);
            return new Bitmap(tmp);
        }

        private Panel KombinFotoKartiOlustur(DolapParcasi parca)
        {
            var kart = new Panel
            {
                Width = 178,
                Height = 216,
                Margin = new Padding(0, 0, 12, 12),
                BackColor = Color.OldLace,
                BorderStyle = BorderStyle.FixedSingle
            };

            var lblKat = new Label
            {
                Text = parca.Kategori.ToUpperInvariant(),
                Location = new Point(8, 6),
                Size = new Size(160, 20),
                BackColor = Color.MistyRose,
                ForeColor = Color.Maroon,
                Font = new Font("Segoe UI", 7.5F, FontStyle.Bold),
                TextAlign = ContentAlignment.MiddleLeft,
                Padding = new Padding(4, 0, 4, 0)
            };

            var pb = new PictureBox
            {
                Location = new Point(8, 30),
                Size = new Size(160, 118),
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.White,
                Image = BlobToImage(parca.ResimBlob)
            };

            if (pb.Image == null)
            {
                byte[] varsayilan = ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(parca.Kategori, parca.Renk, parca.Ad);
                pb.Image = BlobToImage(varsayilan);
            }

            var lblAd = new Label
            {
                Text = parca.Ad,
                Location = new Point(8, 154),
                Size = new Size(160, 24),
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 40, 40)
            };

            var lblAlt = new Label
            {
                Text = string.Join(" • ", new[] { parca.Renk, parca.Sezon }.Where(s => !string.IsNullOrWhiteSpace(s))),
                Location = new Point(8, 180),
                Size = new Size(160, 26),
                Font = new Font("Segoe UI", 8F),
                ForeColor = Color.DimGray
            };

            kart.Controls.Add(lblKat);
            kart.Controls.Add(pb);
            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblAlt);
            return kart;
        }

        private void BtnKalaniniOner_Click(object? sender, EventArgs e)
        {
            if (cmbAnaParca.SelectedItem is not DolapParcasi ana)
            {
                MessageBox.Show("Lütfen önce 'Bunu Giymek İstiyorum' kutusundan bir parça seç.", "Parça Seçilmedi",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            guncelleniyor = true;

            RastgeleSec(cmbUst);
            RastgeleSec(cmbAlt);
            RastgeleSec(cmbDis);
            RastgeleSec(cmbAyakkabi);
            RastgeleSec(cmbAksesuar);

            ComboBox hedefKutu = ana.Kategori switch
            {
                "Üst Giyim" => cmbUst,
                "Alt Giyim" => cmbAlt,
                "Dış Giyim" => cmbDis,
                "Ayakkabı" => cmbAyakkabi,
                _ => cmbAksesuar
            };
            hedefKutu.SelectedItem = ana;

            guncelleniyor = false;

            txtKombinAdi.Text = $"{ana.Ad} Kombini";
            lblOnizlemeDurum.Text = $"'{ana.Ad}' temel alınarak kalan parçalar dolabından tamamlandı.";
            OnizlemeyiGuncelle();
        }

        private void RastgeleSec(ComboBox cmb)
        {
            if (cmb.Items.Count <= 1) return;
            cmb.SelectedIndex = rnd.Next(1, cmb.Items.Count);
        }

        private void SecimleriTemizle()
        {
            guncelleniyor = true;
            cmbAnaParca.SelectedIndex = 0;
            cmbUst.SelectedIndex = 0;
            cmbAlt.SelectedIndex = 0;
            cmbDis.SelectedIndex = 0;
            cmbAyakkabi.SelectedIndex = 0;
            cmbAksesuar.SelectedIndex = 0;
            txtKombinAdi.Clear();
            guncelleniyor = false;

            lblOnizlemeDurum.Text = "Sol taraftan parça seç veya öneri butonuna tıkla.";
            OnizlemeyiGuncelle();
        }

        private List<DolapParcasi> SeciliParcalariAl()
        {
            List<DolapParcasi> liste = new();
            ComboBox[] kutular = { cmbUst, cmbAlt, cmbDis, cmbAyakkabi, cmbAksesuar };
            foreach (var k in kutular)
            {
                if (k.SelectedItem is DolapParcasi p)
                    liste.Add(p);
            }
            return liste;
        }

        private void KartResimleriniTemizle(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is PictureBox pb && pb.Image != null)
                {
                    var img = pb.Image;
                    pb.Image = null;
                    img.Dispose();
                }
                if (c.HasChildren)
                    KartResimleriniTemizle(c);
            }
        }

        private void OnizlemeyiGuncelle()
        {
            flpSeciliParcalar.SuspendLayout();
            KartResimleriniTemizle(flpSeciliParcalar);
            flpSeciliParcalar.Controls.Clear();

            var secilenler = SeciliParcalariAl();
            foreach (var p in secilenler)
                flpSeciliParcalar.Controls.Add(KombinFotoKartiOlustur(p));

            if (secilenler.Count == 0)
                lblOnizlemeDurum.Text = "Henüz parça seçilmedi. Sol taraftan seçim yapabilir veya öneri alabilirsin.";

            flpSeciliParcalar.ResumeLayout();
        }

        private void BtnFavoriyeEkle_Click(object? sender, EventArgs e)
        {
            var secilenler = SeciliParcalariAl();
            if (secilenler.Count == 0)
            {
                MessageBox.Show("Favoriye eklemek için en az bir parça seçmelisin.", "Boş Kombin",
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            string ad = string.IsNullOrWhiteSpace(txtKombinAdi.Text)
                ? $"Favori Kombin #{favoriler.Count + 1}"
                : txtKombinAdi.Text.Trim();

            favoriler.Insert(0, new FavoriKombin
            {
                Ad = ad,
                Parcalar = secilenler
            });

            FavorileriGoster();
            lblOnizlemeDurum.Text = $"'{ad}' favori kombinlerine eklendi.";
        }

        private void FavorileriGoster()
        {
            flpFavoriler.SuspendLayout();
            flpFavoriler.Controls.Clear();

            if (favoriler.Count == 0)
            {
                flpFavoriler.Controls.Add(new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 9.5F, FontStyle.Italic),
                    ForeColor = Color.DimGray,
                    Margin = new Padding(4, 10, 0, 0),
                    Text = "Henüz favori kombinin yok. Yukarıdan bir kombin oluşturup ♥ Favorilere Ekle'ye bas."
                });
                flpFavoriler.ResumeLayout();
                return;
            }

            foreach (var fav in favoriler)
            {
                Panel kart = new Panel
                {
                    BackColor = Color.MistyRose,
                    BorderStyle = BorderStyle.FixedSingle,
                    Size = new Size(595, 76),
                    Margin = new Padding(0, 0, 0, 10)
                };

                Label lblAd = new Label
                {
                    AutoSize = true,
                    Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                    ForeColor = Color.Maroon,
                    Location = new Point(12, 10),
                    Text = $"♥ {fav.Ad}"
                };

                Label lblIcerik = new Label
                {
                    AutoSize = false,
                    Font = new Font("Segoe UI", 8.5F),
                    ForeColor = Color.FromArgb(64, 40, 40),
                    Location = new Point(12, 36),
                    Size = new Size(495, 30),
                    Text = string.Join("  •  ", fav.Parcalar.Select(p => p.Ad))
                };

                Button btnSil = new Button
                {
                    BackColor = Color.White,
                    FlatStyle = FlatStyle.Flat,
                    Font = new Font("Segoe UI", 8F, FontStyle.Bold),
                    ForeColor = Color.Maroon,
                    Location = new Point(518, 20),
                    Size = new Size(64, 34),
                    Text = "Sil"
                };
                btnSil.Click += (_, _) =>
                {
                    favoriler.Remove(fav);
                    FavorileriGoster();
                };

                kart.Controls.Add(lblAd);
                kart.Controls.Add(lblIcerik);
                kart.Controls.Add(btnSil);
                flpFavoriler.Controls.Add(kart);
            }

            flpFavoriler.ResumeLayout();
        }
    }
}