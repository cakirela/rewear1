using System;
using System.Windows.Forms;
using Microsoft.Data.Sqlite;

namespace anasayfa
{
    public partial class uye_ol : Form
    {
        public uye_ol()
        {
            InitializeComponent();

            cmbSehir.Items.AddRange(new object[]
            {
                "İstanbul", "Ankara", "İzmir", "Muğla", "Antalya",
                "Denizli", "Bursa", "Eskişehir", "Aydın", "Diğer"
            });
            cmbSehir.SelectedIndex = 0;

            chkSifreGoster.CheckedChanged += (_, _) =>
            {
                bool gizle = !chkSifreGoster.Checked;
                txtSifre.UseSystemPasswordChar = gizle;
                txtSifreTekrar.UseSystemPasswordChar = gizle;
            };

            btnUyeOl.Click += BtnUyeOl_Click;
            btnGirisYap.Click += (_, _) => this.Close();
        }

        private void BtnUyeOl_Click(object? sender, EventArgs e)
        {
            lblHata.Text = "";

            string adSoyad = txtAdSoyad.Text.Trim();
            string kullaniciAdi = txtKullaniciAdi.Text.Trim().TrimStart('@').ToLowerInvariant();
            string eposta = txtEposta.Text.Trim().ToLowerInvariant();
            string sehir = cmbSehir.SelectedItem?.ToString() ?? "";
            string sifre = txtSifre.Text;
            string sifreTekrar = txtSifreTekrar.Text;

            if (string.IsNullOrWhiteSpace(adSoyad) ||
                string.IsNullOrWhiteSpace(kullaniciAdi) ||
                string.IsNullOrWhiteSpace(eposta) ||
                string.IsNullOrWhiteSpace(sifre))
            {
                lblHata.Text = "Lütfen tüm alanları doldurun.";
                return;
            }

            if (!eposta.Contains("@") || !eposta.Contains("."))
            {
                lblHata.Text = "Lütfen geçerli bir e-posta adresi girin.";
                return;
            }

            if (sifre.Length < 6)
            {
                lblHata.Text = "Şifre en az 6 karakter olmalıdır.";
                return;
            }

            if (sifre != sifreTekrar)
            {
                lblHata.Text = "Girilen şifreler birbiriyle eşleşmiyor.";
                return;
            }

            if (!chkSozlesme.Checked)
            {
                lblHata.Text = "Devam etmek için kullanım koşullarını onaylamalısın.";
                return;
            }

            try
            {
                ReWearDb.Baslat();

                using var conn = new SqliteConnection(ReWearDb.ConnectionString);
                conn.Open();

                using var cmd = conn.CreateCommand();
                cmd.CommandText = @"
                    INSERT INTO Kullanicilar (AdSoyad, KullaniciAdi, Eposta, Sehir, SifreHash, OlusturmaTarihi)
                    VALUES ($ad, $kadi, $mail, $sehir, $hash, $tarih);
                    SELECT last_insert_rowid();";

                cmd.Parameters.AddWithValue("$ad", adSoyad);
                cmd.Parameters.AddWithValue("$kadi", kullaniciAdi);
                cmd.Parameters.AddWithValue("$mail", eposta);
                cmd.Parameters.AddWithValue("$sehir", sehir);
                cmd.Parameters.AddWithValue("$hash", ReWearDb.SifreHashle(sifre));
                cmd.Parameters.AddWithValue("$tarih", DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss"));

                long yeniId = Convert.ToInt64(cmd.ExecuteScalar());

                Oturum.AktifKullaniciId = (int)yeniId;
                Oturum.AktifKullaniciAdi = kullaniciAdi;
                Oturum.AktifAdSoyad = adSoyad;

                MessageBox.Show(
                    $"Hoş geldin {adSoyad}! ReWear hesabın başarıyla oluşturuldu.",
                    "Kayıt Başarılı",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information);

                this.DialogResult = DialogResult.OK;
                this.Close();
            }
            catch (SqliteException ex) when (ex.SqliteErrorCode == 19) // SQLITE_CONSTRAINT
            {
                lblHata.Text = "Bu kullanıcı adı veya e-posta zaten kayıtlı.";
            }
            catch (Exception ex)
            {
                lblHata.Text = $"Kayıt sırasında hata oluştu: {ex.Message}";
            }
        }
    }
}