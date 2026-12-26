using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace anasayfa
{
    public partial class dolabım : ReWearBaseForm
    {
        private class Kiyafet
        {
            public int Id { get; set; }
            public string Ad { get; set; } = "";
            public string Kategori { get; set; } = "";
            public string Renk { get; set; } = "";
            public string Sezon { get; set; } = "";
            public Image? Resim { get; set; }
        }

        private readonly List<Kiyafet> tumKiyafetler = new();
        private readonly Button[] kategoriButonlari;
        private string aktifKategori = "Tümü";

        private int AktifKullaniciId => Oturum.AktifKullaniciId > 0 ? Oturum.AktifKullaniciId : 1;

        public dolabım()
        {
            InitializeComponent();

            kategoriButonlari = new[]
            {
                btnKatTumu, btnKatUst, btnKatAlt,
                btnKatDis, btnKatAyakkabi, btnKatAksesuar
            };

            foreach (var btn in kategoriButonlari)
                btn.Click += KategoriButonu_Click;

            btnKiyafetEkle.Click += BtnKiyafetEkle_Click;

            DolabiVeritabanindanYukle();
            KiyafetleriGoster("Tümü");
        }

        private static Image? BlobToImage(byte[]? blob)
        {
            if (blob == null || blob.Length == 0)
                return null;

            using var ms = new MemoryStream(blob);
            using var tmp = Image.FromStream(ms);
            return new Bitmap(tmp);
        }

        private void DolabiVeritabanindanYukle()
        {
            foreach (var k in tumKiyafetler)
                k.Resim?.Dispose();
            tumKiyafetler.Clear();

            foreach (var kayit in ReWearDb.DolabiGetir(AktifKullaniciId))
            {
                tumKiyafetler.Add(new Kiyafet
                {
                    Id = kayit.Id,
                    Ad = kayit.Ad,
                    Kategori = kayit.Kategori,
                    Renk = kayit.Renk,
                    Sezon = kayit.Sezon,
                    Resim = BlobToImage(kayit.ResimBlob)
                });
            }
        }

        private int KiyafetiVeritabaninaKaydet(string ad, string kategori, string renk, string sezon, byte[] resimBlob)
        {
            ReWearDb.Baslat();

            using var conn = new SqliteConnection(ReWearDb.ConnectionString);
            conn.Open();

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                INSERT INTO DolapUrunleri (KullaniciId, Ad, Kategori, Renk, Sezon, Beden, ResimBlob, SonGiyilmeTarihi, SatistaMi)
                VALUES ($uid, $ad, $kat, $renk, $sezon, 'M', $blob, $tarih, 0);
                SELECT last_insert_rowid();";

            cmd.Parameters.AddWithValue("$uid", AktifKullaniciId);
            cmd.Parameters.AddWithValue("$ad", ad);
            cmd.Parameters.AddWithValue("$kat", kategori);
            cmd.Parameters.AddWithValue("$renk", renk);
            cmd.Parameters.AddWithValue("$sezon", sezon);
            cmd.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob) { Value = resimBlob });
            cmd.Parameters.AddWithValue("$tarih", DateTime.Today.ToString("yyyy-MM-dd"));

            return Convert.ToInt32(cmd.ExecuteScalar());
        }

        private void KategoriButonu_Click(object? sender, EventArgs e)
        {
            if (sender is not Button secilen || secilen.Tag is not string kategori)
                return;

            aktifKategori = kategori;

            foreach (var btn in kategoriButonlari)
            {
                bool aktifMi = btn == secilen;
                btn.BackColor = aktifMi ? Color.Maroon : Color.MistyRose;
                btn.ForeColor = aktifMi ? Color.White : Color.Maroon;
            }

            KiyafetleriGoster(kategori);
        }

        private void KiyafetleriGoster(string kategori)
        {
            flpUrunler.SuspendLayout();
            flpUrunler.Controls.Clear();

            var filtrelenen = kategori == "Tümü"
                ? tumKiyafetler
                : tumKiyafetler.Where(k => k.Kategori == kategori).ToList();

            foreach (var item in filtrelenen)
                flpUrunler.Controls.Add(UrunKartiOlustur(item));

            lblSonucSayisi.Text = $"{kategori} • {filtrelenen.Count} parça listeleniyor";
            flpUrunler.ResumeLayout();
        }

        private Panel UrunKartiOlustur(Kiyafet item)
        {
            Panel kart = new Panel
            {
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                Size = new Size(218, 270),
                Margin = new Padding(0, 0, 26, 26),
                Cursor = Cursors.Hand
            };

            PictureBox pic = new PictureBox
            {
                BackColor = Color.WhiteSmoke,
                Location = new Point(10, 10),
                Size = new Size(196, 165),
                SizeMode = PictureBoxSizeMode.Zoom,
                Image = item.Resim
            };

            Label lblRenk = new Label
            {
                AutoSize = true,
                BackColor = Color.MistyRose,
                Font = new System.Drawing.Font("Segoe UI", 7.5F, FontStyle.Bold),
                ForeColor = Color.Maroon,
                Location = new Point(10, 185),
                Padding = new Padding(4, 2, 4, 2),
                Text = item.Renk
            };

            Label lblAd = new Label
            {
                AutoSize = false,
                Size = new Size(196, 24),
                Font = new System.Drawing.Font("Segoe UI", 10F, FontStyle.Bold),
                ForeColor = Color.FromArgb(64, 40, 40),
                Location = new Point(10, 213),
                Text = item.Ad
            };

            Label lblAltBilgi = new Label
            {
                AutoSize = true,
                Font = new System.Drawing.Font("Segoe UI", 8.5F, FontStyle.Regular),
                ForeColor = Color.DimGray,
                Location = new Point(10, 238),
                Text = $"{item.Kategori} • {item.Sezon}"
            };

            var btnSil = new Button
            {
                Text = "Sil",
                BackColor = Color.MistyRose,
                ForeColor = Color.Maroon,
                FlatStyle = FlatStyle.Flat,
                Font = new System.Drawing.Font("Segoe UI", 8.5F, FontStyle.Bold),
                UseVisualStyleBackColor = false,
                Size = new Size(64, 28),
                Location = new Point(kart.Width - 76, 14)
            };

            btnSil.Click += (_, _) => DolapUrunuSil(item.Id, item.Ad);

            kart.Controls.Add(pic);
            kart.Controls.Add(lblRenk);
            kart.Controls.Add(lblAd);
            kart.Controls.Add(lblAltBilgi);
            kart.Controls.Add(btnSil);
            btnSil.BringToFront();

            EventHandler detayGoster = (_, _) =>
                MessageBox.Show(
                    $"Ürün: {item.Ad}\nKategori: {item.Kategori}\nRenk: {item.Renk}\nSezon: {item.Sezon}",
                    "ReWear - Kıyafet Detayı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

            kart.Click += detayGoster;
            pic.Click += detayGoster;
            lblAd.Click += detayGoster;

            return kart;
        }
        private void DolapUrunuSil(int urunId, string urunAdi)
        {
            var onay = MessageBox.Show(
                $"\"{urunAdi}\" ürününü dolabından kalıcı olarak silmek istiyor musun?",
                "Ürünü Sil",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning);

            if (onay != DialogResult.Yes)
                return;

            int aktifKullaniciId = Oturum.AktifKullaniciId > 0 ? Oturum.AktifKullaniciId : 1;

            ReWearDb.Baslat();

            using var conn = new Microsoft.Data.Sqlite.SqliteConnection(ReWearDb.ConnectionString);
            conn.Open();
            using var tx = conn.BeginTransaction();

            // Bağlı aktif market ilanı varsa önce kaldır
            using (var ilanCmd = conn.CreateCommand())
            {
                ilanCmd.Transaction = tx;
                ilanCmd.CommandText = @"
            UPDATE MarketIlanlari
            SET Durum = 'Kaldirildi'
            WHERE DolapUrunId = $uid AND SaticiId = $kid AND Durum = 'Aktif';";
                ilanCmd.Parameters.AddWithValue("$uid", urunId);
                ilanCmd.Parameters.AddWithValue("$kid", aktifKullaniciId);
                ilanCmd.ExecuteNonQuery();
            }

            // Dolap ürününü sil
            using (var silCmd = conn.CreateCommand())
            {
                silCmd.Transaction = tx;
                silCmd.CommandText = @"
            DELETE FROM DolapUrunleri
            WHERE Id = $uid AND KullaniciId = $kid;";
                silCmd.Parameters.AddWithValue("$uid", urunId);
                silCmd.Parameters.AddWithValue("$kid", aktifKullaniciId);
                silCmd.ExecuteNonQuery();
            }

            tx.Commit();

            DolabiVeritabanindanYukle(); // Kendi listeleme metodunun adı farklıysa onunla değiştir
            MessageBox.Show($"\"{urunAdi}\" dolabından silindi.", "Dolabım",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void BtnKiyafetEkle_Click(object? sender, EventArgs e)
        {
            using Form ekleForm = new Form
            {
                Text = "Yeni Kıyafet Ekle",
                Size = new Size(420, 420),
                StartPosition = FormStartPosition.CenterParent,
                FormBorderStyle = FormBorderStyle.FixedDialog,
                MaximizeBox = false,
                MinimizeBox = false,
                BackColor = Color.OldLace
            };

            Label lblAd = new Label { Text = "Kıyafet Adı", Location = new Point(20, 18), AutoSize = true, ForeColor = Color.Maroon, Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold) };
            TextBox txtAd = new TextBox { Location = new Point(20, 42), Size = new Size(360, 30), BackColor = Color.White };

            Label lblKat = new Label { Text = "Kategori", Location = new Point(20, 82), AutoSize = true, ForeColor = Color.Maroon, Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold) };
            ComboBox cmbKat = new ComboBox
            {
                Location = new Point(20, 106),
                Size = new Size(360, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };
            cmbKat.Items.AddRange(new object[] { "Üst Giyim", "Alt Giyim", "Dış Giyim", "Ayakkabı", "Aksesuar" });
            cmbKat.SelectedItem = aktifKategori != "Tümü" ? aktifKategori : "Üst Giyim";

            Label lblRenk = new Label { Text = "Renk", Location = new Point(20, 146), AutoSize = true, ForeColor = Color.Maroon, Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold) };
            ComboBox cmbRenk = new ComboBox
            {
                Location = new Point(20, 170),
                Size = new Size(170, 30),
                DropDownStyle = ComboBoxStyle.DropDown,
                BackColor = Color.White
            };
            cmbRenk.Items.AddRange(new object[] { "BEYAZ", "SİYAH", "MAVİ", "KREM", "BORDO", "KAHVE" });
            cmbRenk.Text = "BEYAZ";

            Label lblSezon = new Label { Text = "Sezon", Location = new Point(210, 146), AutoSize = true, ForeColor = Color.Maroon, Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold) };
            ComboBox cmbSezon = new ComboBox
            {
                Location = new Point(210, 170),
                Size = new Size(170, 30),
                DropDownStyle = ComboBoxStyle.DropDownList,
                BackColor = Color.White
            };
            cmbSezon.Items.AddRange(new object[] { "4 Mevsim", "Yazlık", "Bahar", "Sonbahar", "Kışlık" });
            cmbSezon.SelectedIndex = 0;

            Image? seciliResim = null;
            byte[]? seciliResimBlob = null;
            PictureBox picOnizleme = new PictureBox
            {
                Location = new Point(20, 216),
                Size = new Size(92, 92),
                BackColor = Color.White,
                BorderStyle = BorderStyle.FixedSingle,
                SizeMode = PictureBoxSizeMode.Zoom
            };

            Button btnFoto = new Button
            {
                Text = "Fotoğraf Seç",
                Location = new Point(126, 245),
                Size = new Size(140, 36),
                BackColor = Color.MistyRose,
                ForeColor = Color.Maroon,
                FlatStyle = FlatStyle.Flat
            };
            btnFoto.Click += (_, _) =>
            {
                using OpenFileDialog ofd = new OpenFileDialog
                {
                    Title = "Kıyafet Fotoğrafı Seç",
                    Filter = "Görseller|*.jpg;*.jpeg;*.png;*.webp;*.bmp"
                };
                if (ofd.ShowDialog(ekleForm) != DialogResult.OK) return;

                seciliResimBlob = File.ReadAllBytes(ofd.FileName);
                seciliResim?.Dispose();
                seciliResim = BlobToImage(seciliResimBlob);
                picOnizleme.Image = seciliResim;
            };

            Button btnKaydet = new Button
            {
                Text = "Kaydet",
                Location = new Point(275, 330),
                Size = new Size(105, 38),
                BackColor = Color.Maroon,
                ForeColor = Color.White,
                FlatStyle = FlatStyle.Flat
            };

            Button btnIptal = new Button
            {
                Text = "İptal",
                Location = new Point(162, 330),
                Size = new Size(105, 38),
                BackColor = Color.MistyRose,
                ForeColor = Color.Maroon,
                FlatStyle = FlatStyle.Flat,
                DialogResult = DialogResult.Cancel
            };

            btnKaydet.Click += (_, _) =>
            {
                if (string.IsNullOrWhiteSpace(txtAd.Text))
                {
                    MessageBox.Show("Lütfen kıyafet adı gir.", "Eksik Bilgi", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                }
                ekleForm.DialogResult = DialogResult.OK;
                ekleForm.Close();
            };

            ekleForm.Controls.AddRange(new Control[]
            {
                lblAd, txtAd, lblKat, cmbKat, lblRenk, cmbRenk, lblSezon, cmbSezon,
                picOnizleme, btnFoto, btnIptal, btnKaydet
            });
            ekleForm.AcceptButton = btnKaydet;
            ekleForm.CancelButton = btnIptal;

            if (ekleForm.ShowDialog(this) != DialogResult.OK)
            {
                seciliResim?.Dispose();
                return;
            }

            string yeniAd = txtAd.Text.Trim();
            string yeniKategori = cmbKat.SelectedItem?.ToString() ?? "Üst Giyim";
            string yeniRenk = string.IsNullOrWhiteSpace(cmbRenk.Text) ? "BELİRSİZ" : cmbRenk.Text.Trim().ToUpperInvariant();
            string yeniSezon = cmbSezon.SelectedItem?.ToString() ?? "4 Mevsim";

            byte[] kaydedilecekBlob = seciliResimBlob ?? ReWearGorselYardimcisi.VarsayilanUrunBlobOlustur(yeniKategori, yeniRenk, yeniAd);

            int yeniId;
            try
            {
                yeniId = KiyafetiVeritabaninaKaydet(yeniAd, yeniKategori, yeniRenk, yeniSezon, kaydedilecekBlob);
            }
            catch (Exception ex)
            {
                seciliResim?.Dispose();
                MessageBox.Show($"Veritabanına kaydedilemedi: {ex.Message}", "Hata", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            Kiyafet yeniKiyafet = new Kiyafet
            {
                Id = yeniId,
                Ad = yeniAd,
                Kategori = yeniKategori,
                Renk = yeniRenk,
                Sezon = yeniSezon,
                Resim = seciliResim ?? BlobToImage(kaydedilecekBlob)
            };

            tumKiyafetler.Insert(0, yeniKiyafet);

            if (aktifKategori != "Tümü" && aktifKategori != yeniKategori)
            {
                Button? hedefButon = kategoriButonlari.FirstOrDefault(b => (b.Tag as string) == yeniKategori);
                if (hedefButon != null)
                {
                    KategoriButonu_Click(hedefButon, EventArgs.Empty);
                    return;
                }
            }

            KiyafetleriGoster(aktifKategori);
        }
    }
}