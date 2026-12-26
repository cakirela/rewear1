using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace anasayfa
{
    public partial class reWear_market : ReWearBaseForm
    {
        private sealed class MarketIlanKaydi
        {
            public int Id { get; set; }
            public int? DolapUrunId { get; set; }
            public int SaticiId { get; set; }
            public string Ad { get; set; } = "";
            public string Kategori { get; set; } = "";
            public string Renk { get; set; } = "";
            public string Beden { get; set; } = "M";
            public decimal Fiyat { get; set; }
            public string SaticiKullaniciAdi { get; set; } = "";
            public byte[]? ResimBlob { get; set; }
        }

        private sealed class DolapSecimItem
        {
            public int Id { get; set; }
            public string Ad { get; set; } = "";
            public string Kategori { get; set; } = "";
            public string Renk { get; set; } = "";
            public byte[]? ResimBlob { get; set; }
            public override string ToString() => $"{Ad} ({Kategori})";
        }

        private string _aktifKategori = "Tümü";
        private readonly List<MarketIlanKaydi> _sepet = new();
        private DolapKaydi? _aktifOneri;

        private int AktifKullaniciId => Oturum.AktifKullaniciId > 0 ? Oturum.AktifKullaniciId : 1;
        private string AktifKullaniciEtiketi =>
            string.IsNullOrWhiteSpace(Oturum.AktifKullaniciAdi) ? "@eslem2045" : $"@{Oturum.AktifKullaniciAdi.TrimStart('@')}";

        public reWear_market()
        {
            InitializeComponent();
            Load += ReWear_market_Load;
        }

        private void ReWear_market_Load(object? sender, EventArgs e)
        {
            MenuyuBagla();
            FiltreButonlariniBagla();
            UstButonlariBagla();
            OneriBandiniYukle();
            IlanlariYukle();
        }

        private void MenuyuBagla()
        {
            btnMenuDolabim.Click += (_, _) => SayfayaGit(() => new dolabım());
            btnMenuKombin.Click += (_, _) => SayfayaGit(() => new KombinYaratForm());
            btnMenuMarket.Click += (_, _) => IlanlariYukle();
            btnMenuTakas.Click += (_, _) => SayfayaGit(() => new takas_talep());
            btnMenuProfil.Click += (_, _) => SayfayaGit(() => new ProfilimForm());
        }

        private void FiltreButonlariniBagla()
        {
            Button[] filtreler =
            {
                btnKatTumu,
                btnKatUst,
                btnKatAlt,
                btnKatDis,
                btnKatAyakkabi,
                btnKatAksesuar
            };

            foreach (var btn in filtreler)
            {
                btn.Click += (_, _) =>
                {
                    _aktifKategori = btn.Tag?.ToString() ?? "Tümü";
                    FiltreGorunumunuGuncelle(filtreler);
                    IlanlariYukle();
                };
            }
        }

        private void FiltreGorunumunuGuncelle(Button[] filtreler)
        {
            foreach (var btn in filtreler)
            {
                bool secili = string.Equals(btn.Tag?.ToString(), _aktifKategori, StringComparison.OrdinalIgnoreCase);
                btn.BackColor = secili ? Color.Maroon : Color.MistyRose;
                btn.ForeColor = secili ? Color.White : Color.Maroon;
            }
        }

        private void UstButonlariBagla()
        {
            btnSatisaCikar.Click += (_, _) => SatisaCikarPenceresiAc(null);
            btnHemenSat.Click += (_, _) =>
            {
                if (_aktifOneri != null)
                    SatisaCikarPenceresiAc(_aktifOneri);
            };
            btnSepet.Click += (_, _) => SepetPenceresiAc();
        }

        private static Image? BlobToImage(byte[]? blob)
        {
            if (blob is not { Length: > 0 })
                return null;

            using var ms = new MemoryStream(blob);
            using var tmp = Image.FromStream(ms);
            return new Bitmap(tmp);
        }

        private void OneriBandiniYukle()
        {
            ReWearDb.Baslat();
            var dolap = ReWearDb.DolabiGetir(AktifKullaniciId);
            _aktifOneri = dolap.FirstOrDefault(x => !x.SatistaMi);

            if (_aktifOneri == null)
            {
                lblOneriMetin.Text = "Dolabında satışa çıkarılmamış parça kalmadı.";
                btnHemenSat.Enabled = false;
                return;
            }

            decimal onerilen = _aktifOneri.Kategori switch
            {
                "Dış Giyim" => 520m,
                "Ayakkabı" => 460m,
                "Alt Giyim" => 320m,
                "Aksesuar" => 220m,
                _ => 240m
            };

            btnHemenSat.Enabled = true;
            lblOneriMetin.Text = $"\"{_aktifOneri.Ad}\" parçasını istersen ~{onerilen:0} ₺ fiyatla markette satışa çıkarabilirsin.";
        }

        private List<MarketIlanKaydi> AktifIlanlariGetir()
        {
            var liste = new List<MarketIlanKaydi>();

            using var conn = new SqliteConnection(ReWearDb.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT Id, DolapUrunId, SaticiId, Ad, Kategori, Renk, Beden, Fiyat, SaticiEtiket, ResimBlob
                FROM MarketIlanlari
                WHERE Durum = 'Aktif'
                ORDER BY Id DESC;";

            using var reader = cmd.ExecuteReader();
            while (reader.Read())
            {
                string etiket = reader.IsDBNull(8) ? "rewear" : reader.GetString(8).TrimStart('@');
                liste.Add(new MarketIlanKaydi
                {
                    Id = reader.GetInt32(0),
                    DolapUrunId = reader.IsDBNull(1) ? null : reader.GetInt32(1),
                    SaticiId = reader.GetInt32(2),
                    Ad = reader.IsDBNull(3) ? "" : reader.GetString(3),
                    Kategori = reader.IsDBNull(4) ? "" : reader.GetString(4),
                    Renk = reader.IsDBNull(5) ? "" : reader.GetString(5),
                    Beden = reader.IsDBNull(6) ? "M" : reader.GetString(6),
                    Fiyat = reader.IsDBNull(7) ? 0m : Convert.ToDecimal(reader.GetDouble(7)),
                    SaticiKullaniciAdi = etiket,
                    ResimBlob = reader.IsDBNull(9) ? null : (byte[])reader[9]
                });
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

        private void IlanlariYukle()
        {
            ReWearDb.Baslat();
            int aktifKullaniciId = AktifKullaniciId;

            var ilanlar = AktifIlanlariGetir();
            if (!string.Equals(_aktifKategori, "Tümü", StringComparison.OrdinalIgnoreCase))
            {
                ilanlar = ilanlar
                    .Where(x => string.Equals(x.Kategori, _aktifKategori, StringComparison.OrdinalIgnoreCase))
                    .ToList();
            }

            lblSonucSayisi.Text = $"{_aktifKategori} • {ilanlar.Count} ilan listeleniyor";

            flpUrunler.SuspendLayout();
            KartResimleriniTemizle(flpUrunler);
            flpUrunler.Controls.Clear();

            foreach (var ilan in ilanlar)
                flpUrunler.Controls.Add(IlanKartiOlustur(ilan, aktifKullaniciId));

            flpUrunler.ResumeLayout();
            SepetMetniniGuncelle();
        }

        private Panel IlanKartiOlustur(MarketIlanKaydi ilan, int aktifKullaniciId)
        {
            var kart = new Panel
            {
                Width = 235,
                Height = 320,
                Margin = new Padding(10),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle
            };

            var pb = new PictureBox
            {
                Dock = DockStyle.Top,
                Height = 155,
                SizeMode = PictureBoxSizeMode.Zoom,
                BackColor = Color.FromArgb(248, 243, 238),
                Image = BlobToImage(ilan.ResimBlob)
            };

            if (pb.Image == null)
            {
                byte[] varsayilan = ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(ilan.Kategori, ilan.Renk, ilan.Ad);
                pb.Image = BlobToImage(varsayilan);
            }

            var lblBaslik = new Label
            {
                Text = ilan.Ad,
                Location = new Point(10, 162),
                Size = new Size(212, 24),
                Font = new Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(45, 30, 30)
            };

            var lblMeta = new Label
            {
                Text = $"@{ilan.SaticiKullaniciAdi} • Beden: {ilan.Beden}",
                Location = new Point(10, 186),
                Size = new Size(212, 20),
                Font = new Font("Segoe UI", 8.5F),
                ForeColor = Color.DimGray
            };

            var lblFiyat = new Label
            {
                Text = $"{ilan.Fiyat:0} ₺",
                Location = new Point(10, 210),
                Size = new Size(212, 28),
                Font = new Font("Georgia", 12F, FontStyle.Bold),
                ForeColor = Color.Maroon
            };

            var btnAksiyon = new Button
            {
                Location = new Point(10, 250),
                Size = new Size(213, 46),
                FlatStyle = FlatStyle.Flat,
                Font = new Font("Segoe UI", 9.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false
            };

            if (ilan.SaticiId == aktifKullaniciId)
            {
                btnAksiyon.Text = "Satıştan Kaldır";
                btnAksiyon.BackColor = Color.MistyRose;
                btnAksiyon.ForeColor = Color.Maroon;
                btnAksiyon.Click += (_, _) =>
                {
                    var onay = MessageBox.Show(
                        $"\"{ilan.Ad}\" ilanını satıştan kaldırmak istiyor musun?",
                        "Satıştan Kaldır",
                        MessageBoxButtons.YesNo,
                        MessageBoxIcon.Question);

                    if (onay != DialogResult.Yes) return;

                    using var conn = new SqliteConnection(ReWearDb.ConnectionString);
                    conn.Open();
                    using var tx = conn.BeginTransaction();

                    using (var cmd = conn.CreateCommand())
                    {
                        cmd.Transaction = tx;
                        cmd.CommandText = "UPDATE MarketIlanlari SET Durum = 'Kaldirildi' WHERE Id = $id AND SaticiId = $sid;";
                        cmd.Parameters.AddWithValue("$id", ilan.Id);
                        cmd.Parameters.AddWithValue("$sid", aktifKullaniciId);
                        cmd.ExecuteNonQuery();
                    }

                    if (ilan.DolapUrunId.HasValue)
                    {
                        using var upd = conn.CreateCommand();
                        {
                            upd.Transaction = tx;
                            upd.CommandText = "UPDATE DolapUrunleri SET SatistaMi = 0 WHERE Id = $did AND KullaniciId = $uid;";
                            upd.Parameters.AddWithValue("$did", ilan.DolapUrunId.Value);
                            upd.Parameters.AddWithValue("$uid", aktifKullaniciId);
                            upd.ExecuteNonQuery();
                        }
                    }

                    tx.Commit();

                    _sepet.RemoveAll(x => x.Id == ilan.Id);
                    OneriBandiniYukle();
                    IlanlariYukle();
                };
            }
            else
            {
                btnAksiyon.Text = "Sepete Ekle";
                btnAksiyon.BackColor = Color.Maroon;
                btnAksiyon.ForeColor = Color.White;
                btnAksiyon.Click += (_, _) =>
                {
                    if (_sepet.Any(x => x.Id == ilan.Id))
                    {
                        MessageBox.Show("Bu ürün zaten sepetinde.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }

                    _sepet.Add(ilan);
                    SepetMetniniGuncelle();
                    MessageBox.Show($"\"{ilan.Ad}\" sepete eklendi!", "ReWear Market", MessageBoxButtons.OK, MessageBoxIcon.Information);
                };
            }

            kart.Controls.Add(btnAksiyon);
            kart.Controls.Add(lblFiyat);
            kart.Controls.Add(lblMeta);
            kart.Controls.Add(lblBaslik);
            kart.Controls.Add(pb);

            return kart;
        }

        private void SepetMetniniGuncelle()
        {
            btnSepet.Text = $"Sepetim ({_sepet.Count})";
        }

        private void SepetPenceresiAc()
        {
            using Form sepetForm = new Form
            {
                Text = "ReWear Market - Sepetim",
                Size = new Size(460, 400),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.OldLace
            };

            ListBox lst = new ListBox
            {
                Location = new Point(20, 20),
                Size = new Size(402, 210),
                Font = new Font("Segoe UI", 9.5F),
                BackColor = Color.White
            };

            Label lblToplam = new Label
            {
                AutoSize = true,
                Location = new Point(20, 246),
                Font = new Font("Georgia", 12F, FontStyle.Bold),
                ForeColor = Color.Maroon
            };

            void ListeyiYenile()
            {
                lst.Items.Clear();
                foreach (var item in _sepet)
                    lst.Items.Add($"{item.Ad}  —  {item.Fiyat:0} ₺ (@{item.SaticiKullaniciAdi})");
                lblToplam.Text = $"Toplam: {_sepet.Sum(x => x.Fiyat):0} ₺";
            }

            ListeyiYenile();

            Button btnCikar = new Button
            {
                Text = "Seçiliyi Çıkar",
                Location = new Point(20, 294),
                Size = new Size(140, 40),
                BackColor = Color.MistyRose,
                ForeColor = Color.Maroon,
                FlatStyle = FlatStyle.Flat
            };
            btnCikar.Click += (_, _) =>
            {
                if (lst.SelectedIndex >= 0)
                {
                    _sepet.RemoveAt(lst.SelectedIndex);
                    SepetMetniniGuncelle();
                    ListeyiYenile();
                }
            };

            Button btnSatinAl = new Button
            {
                Text = "Satın Al",
                Location = new Point(272, 294),
                Size = new Size(150, 40),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };
            btnSatinAl.Click += (_, _) =>
            {
                if (_sepet.Count == 0)
                {
                    MessageBox.Show("Sepetin boş.", "Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                decimal tutar = _sepet.Sum(x => x.Fiyat);

                using var conn = new SqliteConnection(ReWearDb.ConnectionString);
                conn.Open();

                foreach (var s in _sepet)
                {
                    using var cmd = conn.CreateCommand();
                    cmd.CommandText = "UPDATE MarketIlanlari SET Durum = 'Satildi' WHERE Id = $id;";
                    cmd.Parameters.AddWithValue("$id", s.Id);
                    cmd.ExecuteNonQuery();
                }

                _sepet.Clear();
                SepetMetniniGuncelle();
                OneriBandiniYukle();
                IlanlariYukle();

                MessageBox.Show($"Siparişin alındı! Toplam: {tutar:0} ₺", "Teşekkürler", MessageBoxButtons.OK, MessageBoxIcon.Information);
                sepetForm.Close();
            };

            sepetForm.Controls.AddRange(new Control[] { lst, lblToplam, btnCikar, btnSatinAl });
            sepetForm.ShowDialog(this);
        }

        private void SatisaCikarPenceresiAc(DolapKaydi? oneri)
        {
            var kullanilmayanlar = ReWearDb.DolabiGetir(AktifKullaniciId)
                .Where(x => !x.SatistaMi)
                .ToList();

            using Form satForm = new Form
            {
                Text = oneri != null ? "Hemen Satışa Çıkar" : "Dolabımdan Satışa Çıkar",
                Size = new Size(460, 440),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.OldLace
            };

            Label lDolap = new Label { Text = "Dolabımdaki Parça", Location = new Point(20, 14), AutoSize = true, ForeColor = Color.Maroon, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            ComboBox cmbDolap = new ComboBox { Location = new Point(20, 38), Size = new Size(404, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbDolap.Items.Add("Manuel Giriş");

            var dolapListesi = kullanilmayanlar.Select(k => new DolapSecimItem
            {
                Id = k.Id,
                Ad = k.Ad,
                Kategori = k.Kategori,
                Renk = k.Renk,
                ResimBlob = k.ResimBlob
            }).ToList();

            foreach (var item in dolapListesi)
                cmbDolap.Items.Add(item);

            Label l1 = new Label { Text = "Parça Adı", Location = new Point(20, 78), AutoSize = true, ForeColor = Color.Maroon, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            TextBox txtAd = new TextBox { Location = new Point(20, 102), Size = new Size(276, 30), Text = oneri?.Ad ?? "" };

            PictureBox picOnizleme = new PictureBox
            {
                Location = new Point(312, 78),
                Size = new Size(112, 112),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            byte[]? seciliBlob = oneri?.ResimBlob;
            Image? onizlemeImg = BlobToImage(seciliBlob);
            picOnizleme.Image = onizlemeImg;

            Label l2 = new Label { Text = "Kategori", Location = new Point(20, 140), AutoSize = true, ForeColor = Color.Maroon, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            ComboBox cmbKat = new ComboBox { Location = new Point(20, 164), Size = new Size(276, 30), DropDownStyle = ComboBoxStyle.DropDownList };
            cmbKat.Items.AddRange(new object[] { "Üst Giyim", "Alt Giyim", "Dış Giyim", "Ayakkabı", "Aksesuar" });
            cmbKat.SelectedItem = oneri?.Kategori ?? "Üst Giyim";

            Label l3 = new Label { Text = "Renk", Location = new Point(20, 204), AutoSize = true, ForeColor = Color.Maroon, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            TextBox txtRenk = new TextBox { Location = new Point(20, 228), Size = new Size(132, 30), Text = oneri?.Renk ?? "SİYAH" };

            decimal varsayilanFiyat = (oneri?.Kategori ?? "Üst Giyim") switch
            {
                "Dış Giyim" => 520m,
                "Ayakkabı" => 460m,
                "Alt Giyim" => 320m,
                "Aksesuar" => 220m,
                _ => 240m
            };

            Label l4 = new Label { Text = "Fiyat (₺)", Location = new Point(164, 204), AutoSize = true, ForeColor = Color.Maroon, Font = new Font("Segoe UI", 9.5F, FontStyle.Bold) };
            NumericUpDown numFiyat = new NumericUpDown
            {
                Location = new Point(164, 228),
                Size = new Size(132, 30),
                Minimum = 10,
                Maximum = 20000,
                Value = varsayilanFiyat
            };

            Button btnFotoSec = new Button
            {
                Text = "Fotoğraf Seç",
                Location = new Point(312, 202),
                Size = new Size(112, 36),
                BackColor = Color.MistyRose,
                ForeColor = Color.Maroon,
                FlatStyle = FlatStyle.Flat
            };
            btnFotoSec.Click += (_, _) =>
            {
                using OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = "İlan Fotoğrafı Seç",
                    Filter = "Görseller|*.jpg;*.jpeg;*.png;*.webp;*.bmp"
                };
                if (ofd.ShowDialog(satForm) != DialogResult.OK) return;

                seciliBlob = File.ReadAllBytes(ofd.FileName);
                onizlemeImg?.Dispose();
                onizlemeImg = BlobToImage(seciliBlob);
                picOnizleme.Image = onizlemeImg;
            };

            int? seciliDolapId = oneri?.Id;

            cmbDolap.SelectedIndexChanged += (_, _) =>
            {
                if (cmbDolap.SelectedItem is DolapSecimItem sec)
                {
                    seciliDolapId = sec.Id;
                    txtAd.Text = sec.Ad;
                    if (cmbKat.Items.Contains(sec.Kategori))
                        cmbKat.SelectedItem = sec.Kategori;
                    txtRenk.Text = sec.Renk;
                    seciliBlob = sec.ResimBlob;
                    onizlemeImg?.Dispose();
                    onizlemeImg = BlobToImage(seciliBlob);
                    picOnizleme.Image = onizlemeImg;
                }
                else
                {
                    seciliDolapId = null;
                }
            };

            if (oneri != null)
            {
                var eslesen = cmbDolap.Items.OfType<DolapSecimItem>().FirstOrDefault(x => x.Id == oneri.Id);
                cmbDolap.SelectedItem = (object?)eslesen ?? 0;
            }
            else
            {
                cmbDolap.SelectedIndex = dolapListesi.Count > 0 ? 1 : 0;
            }

            Button btnYayinla = new Button
            {
                Text = "İlanı Yayınla",
                Location = new Point(284, 336),
                Size = new Size(140, 40),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            btnYayinla.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text))
                {
                    MessageBox.Show("Parça adı boş olamaz.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }

                string ad = txtAd.Text.Trim();
                string kat = cmbKat.SelectedItem?.ToString() ?? "Üst Giyim";
                string renk = string.IsNullOrWhiteSpace(txtRenk.Text) ? "BELİRSİZ" : txtRenk.Text.Trim().ToUpperInvariant();
                byte[] yayinBlob = seciliBlob ?? ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(kat, renk, ad);

                using var conn = new SqliteConnection(ReWearDb.ConnectionString);
                conn.Open();
                using var tx = conn.BeginTransaction();

                using (var cmd = conn.CreateCommand())
                {
                    cmd.Transaction = tx;
                    cmd.CommandText = @"
                        INSERT INTO MarketIlanlari (SaticiId, DolapUrunId, Ad, Kategori, Renk, Beden, Fiyat, SaticiEtiket, ResimBlob, Durum)
                        VALUES ($sid, $did, $ad, $kat, $renk, 'M', $fiyat, $satici, $blob, 'Aktif');";
                    cmd.Parameters.AddWithValue("$sid", AktifKullaniciId);
                    cmd.Parameters.AddWithValue("$did", (object?)seciliDolapId ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("$ad", ad);
                    cmd.Parameters.AddWithValue("$kat", kat);
                    cmd.Parameters.AddWithValue("$renk", renk);
                    cmd.Parameters.AddWithValue("$fiyat", (double)numFiyat.Value);
                    cmd.Parameters.AddWithValue("$satici", AktifKullaniciEtiketi);
                    cmd.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob) { Value = yayinBlob });
                    cmd.ExecuteNonQuery();
                }

                if (seciliDolapId.HasValue)
                {
                    using var upd = conn.CreateCommand();
                    {
                        upd.Transaction = tx;
                        upd.CommandText = "UPDATE DolapUrunleri SET SatistaMi = 1 WHERE Id = $id AND KullaniciId = $uid;";
                        upd.Parameters.AddWithValue("$id", seciliDolapId.Value);
                        upd.Parameters.AddWithValue("$uid", AktifKullaniciId);
                        upd.ExecuteNonQuery();
                    }
                }

                tx.Commit();

                OneriBandiniYukle();
                IlanlariYukle();
                MessageBox.Show($"\"{ad}\" markette satışa çıkarıldı.", "ReWear Market", MessageBoxButtons.OK, MessageBoxIcon.Information);
                satForm.Close();
            };

            satForm.Controls.AddRange(new Control[]
            {
                lDolap, cmbDolap, l1, txtAd, picOnizleme, l2, cmbKat, l3, txtRenk, l4, numFiyat, btnFotoSec, btnYayinla
            });

            satForm.FormClosed += (_, _) => onizlemeImg?.Dispose();
            satForm.ShowDialog(this);
        }
    }
}