using System;
using System.Drawing;
using System.IO;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace anasayfa
{
    public partial class ProfilimForm : ReWearBaseForm
    {
        private byte[]? _profilResimBlob;

        private int AktifKullaniciId => Oturum.AktifKullaniciId > 0 ? Oturum.AktifKullaniciId : 1;

        public ProfilimForm()
        {
            InitializeComponent();
            Load += ProfilimForm_Load;
        }

        private void ProfilimForm_Load(object? sender, EventArgs e)
        {
            MenuyuBagla();
            AksiyonlariBagla();
            ProfiliYukle();
        }

        private void MenuyuBagla()
        {
            btnMenuDolabim.Click -= btnMenuDolabim_Click;
            btnMenuDolabim.Click += btnMenuDolabim_Click;

            btnMenuKombin.Click += (_, _) => SayfayaGit(() => new KombinYaratForm());
            btnMenuMarket.Click += (_, _) => SayfayaGit(() => new reWear_market());
            btnMenuTakas.Click += (_, _) => SayfayaGit(() => new takas_talep());
            btnMenuProfil.Click += (_, _) => ProfiliYukle();
        }

        private void AksiyonlariBagla()
        {
            btnKaydet.Click += (_, _) => ProfiliKaydet();
            button1.Click += (_, _) => ProfilFotografiSec();
            btnFotoKaldir.Click += (_, _) => ProfilFotografiKaldir();
        }

        private void ProfiliYukle()
        {
            ReWearDb.Baslat();

            using var conn = new SqliteConnection(ReWearDb.ConnectionString);
            conn.Open();

            ProfilKolonlariniGarantiyeAl(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                SELECT AdSoyad, KullaniciAdi, Eposta, Sehir, Hakkimda, ProfilResimBlob
                FROM Kullanicilar
                WHERE Id = $id
                LIMIT 1;";
            cmd.Parameters.AddWithValue("$id", AktifKullaniciId);

            using var reader = cmd.ExecuteReader();
            if (reader.Read())
            {
                string adSoyad = reader.IsDBNull(0) ? "" : reader.GetString(0);
                string kadi = reader.IsDBNull(1) ? "" : reader.GetString(1);
                string eposta = reader.IsDBNull(2) ? "" : reader.GetString(2);
                string sehir = reader.IsDBNull(3) ? "" : reader.GetString(3);
                string hakkimda = reader.IsDBNull(4) ? "" : reader.GetString(4);

                _profilResimBlob = reader.IsDBNull(5) ? null : (byte[])reader[5];

                txtAdSoyad.Text = adSoyad;
                txtKullaniciAdi.Text = kadi;
                txtEposta.Text = eposta;
                txtSehir.Text = sehir;
                txtBiyografi.Text = hakkimda;

                OnizlemeyiGuncelle(adSoyad, kadi);
                ProfilResminiUygula(_profilResimBlob);
            }
            else
            {
                OnizlemeyiGuncelle(Oturum.AktifAdSoyad, Oturum.AktifKullaniciAdi);
            }

            IstatistikleriYukle(conn);
        }

        private void IstatistikleriYukle(SqliteConnection conn)
        {
            lblStat1Deger.Text = TekSayiOku(conn, "SELECT COUNT(*) FROM DolapUrunleri WHERE KullaniciId = $id;", AktifKullaniciId).ToString();
            lblStat2Deger.Text = TekSayiOku(conn, "SELECT COUNT(*) FROM FavoriKombinler WHERE KullaniciId = $id;", AktifKullaniciId).ToString();
            lblStat3Deger.Text = TekSayiOku(conn, "SELECT COUNT(*) FROM TakasTalepleri WHERE (GonderenId = $id OR AlanId = $id) AND Durum = 'Onaylandi';", AktifKullaniciId).ToString();
        }

        private static long TekSayiOku(SqliteConnection conn, string sql, int id)
        {
            try
            {
                using var cmd = conn.CreateCommand();
                cmd.CommandText = sql;
                cmd.Parameters.AddWithValue("$id", id);
                var val = cmd.ExecuteScalar();
                return val == null || val == DBNull.Value ? 0 : Convert.ToInt64(val);
            }
            catch
            {
                return 0;
            }
        }

        private void ProfiliKaydet()
        {
            string adSoyad = txtAdSoyad.Text.Trim();
            string kadi = txtKullaniciAdi.Text.Trim();
            string eposta = txtEposta.Text.Trim();
            string sehir = txtSehir.Text.Trim();
            string hakkimda = txtBiyografi.Text.Trim();

            if (string.IsNullOrWhiteSpace(adSoyad) || string.IsNullOrWhiteSpace(kadi))
            {
                MessageBox.Show("Ad Soyad ve Kullanıcı Adı boş bırakılamaz.", "Eksik Bilgi",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            ReWearDb.Baslat();

            using var conn = new SqliteConnection(ReWearDb.ConnectionString);
            conn.Open();

            ProfilKolonlariniGarantiyeAl(conn);

            using var cmd = conn.CreateCommand();
            cmd.CommandText = @"
                UPDATE Kullanicilar
                SET AdSoyad = $ad,
                    KullaniciAdi = $kadi,
                    Eposta = $mail,
                    Sehir = $sehir,
                    Hakkimda = $hakkimda,
                    ProfilResimBlob = $blob
                WHERE Id = $id;";
            cmd.Parameters.AddWithValue("$ad", adSoyad);
            cmd.Parameters.AddWithValue("$kadi", kadi);
            cmd.Parameters.AddWithValue("$mail", eposta);
            cmd.Parameters.AddWithValue("$sehir", sehir);
            cmd.Parameters.AddWithValue("$hakkimda", hakkimda);
            cmd.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob)
            {
                Value = (object?)_profilResimBlob ?? DBNull.Value
            });
            cmd.Parameters.AddWithValue("$id", AktifKullaniciId);

            int etkilenen = cmd.ExecuteNonQuery();
            if (etkilenen == 0)
            {
                using var ins = conn.CreateCommand();
                ins.CommandText = @"
                    INSERT INTO Kullanicilar (Id, AdSoyad, KullaniciAdi, Eposta, Sehir, Hakkimda, ProfilResimBlob)
                    VALUES ($id, $ad, $kadi, $mail, $sehir, $hakkimda, $blob);";
                ins.Parameters.AddWithValue("$id", AktifKullaniciId);
                ins.Parameters.AddWithValue("$ad", adSoyad);
                ins.Parameters.AddWithValue("$kadi", kadi);
                ins.Parameters.AddWithValue("$mail", eposta);
                ins.Parameters.AddWithValue("$sehir", sehir);
                ins.Parameters.AddWithValue("$hakkimda", hakkimda);
                ins.Parameters.Add(new SqliteParameter("$blob", SqliteType.Blob)
                {
                    Value = (object?)_profilResimBlob ?? DBNull.Value
                });
                ins.ExecuteNonQuery();
            }

            Oturum.AktifAdSoyad = adSoyad;
            Oturum.AktifKullaniciAdi = kadi;

            OnizlemeyiGuncelle(adSoyad, kadi);
            lblDurum.Text = $"Kaydedildi ({DateTime.Now:HH:mm})";

            MessageBox.Show("Profil bilgileri veritabanına kaydedildi.", "Profilim",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ProfilFotografiSec()
        {
            using var ofd = new OpenFileDialog
            {
                Title = "Profil Fotoğrafı Seç",
                Filter = "Görseller|*.jpg;*.jpeg;*.png;*.webp;*.bmp"
            };

            if (ofd.ShowDialog(this) != DialogResult.OK)
                return;

            _profilResimBlob = File.ReadAllBytes(ofd.FileName);
            ProfilResminiUygula(_profilResimBlob);
            lblDurum.Text = "Fotoğraf seçildi; kaydetmek için Değişiklikleri Kaydet'e bas.";
        }

        private void ProfilFotografiKaldir()
        {
            _profilResimBlob = null;
            var eski = pictureBox1.Image;
            pictureBox1.Image = Properties.Resources.images__1_;
            if (eski != null && !ReferenceEquals(eski, Properties.Resources.images__1_))
                eski.Dispose();

            lblDurum.Text = "Fotoğraf kaldırıldı; kaydetmek için Değişiklikleri Kaydet'e bas.";
        }

        private void ProfilResminiUygula(byte[]? blob)
        {
            if (blob is not { Length: > 0 })
            {
                pictureBox1.Image = Properties.Resources.images__1_;
                return;
            }

            using var ms = new MemoryStream(blob);
            using var tmp = Image.FromStream(ms);
            var eski = pictureBox1.Image;
            pictureBox1.Image = new Bitmap(tmp);
            if (eski != null && !ReferenceEquals(eski, Properties.Resources.images__1_))
                eski.Dispose();
        }

        private void OnizlemeyiGuncelle(string? adSoyad, string? kadi)
        {
            lblAdSoyadOnizleme.Text = string.IsNullOrWhiteSpace(adSoyad) ? "Kullanıcı" : adSoyad;
            lblKullaniciOnizleme.Text = string.IsNullOrWhiteSpace(kadi)
                ? ""
                : (kadi.StartsWith("@") ? kadi : $"@{kadi}");
        }

        private static void ProfilKolonlariniGarantiyeAl(SqliteConnection conn)
        {
            KolonYoksaEkle(conn, "Kullanicilar", "Hakkimda", "TEXT");
            KolonYoksaEkle(conn, "Kullanicilar", "ProfilResimBlob", "BLOB");
        }

        private static void KolonYoksaEkle(SqliteConnection conn, string tablo, string kolon, string tip)
        {
            using var pragma = conn.CreateCommand();
            pragma.CommandText = $"PRAGMA table_info({tablo});";
            using var r = pragma.ExecuteReader();
            while (r.Read())
            {
                if (string.Equals(r.GetString(1), kolon, StringComparison.OrdinalIgnoreCase))
                    return;
            }

            using var alter = conn.CreateCommand();
            alter.CommandText = $"ALTER TABLE {tablo} ADD COLUMN {kolon} {tip};";
            alter.ExecuteNonQuery();
        }

        private void btnMenuDolabim_Click(object sender, EventArgs e)
        {
            SayfayaGit(() => new dolabım());
        }
    }
}