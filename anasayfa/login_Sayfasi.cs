using ReWear.ClassLibrary;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Windows.Forms;

namespace anasayfa
{
    public partial class login_Sayfasi : Form
    {
        private readonly List<kullanici> kullanicilar = new();

        public login_Sayfasi()
        {
            InitializeComponent();
            textBox2.PasswordChar = '*';
            DenemeKullanicilariEkle();
        }

        private void DenemeKullanicilariEkle()
        {
            kullanicilar.Add(new kullanici { kullanici_adi = "elanur", sifre = "1234" });
            kullanicilar.Add(new kullanici { kullanici_adi = "eslem", sifre = "2045" });
            kullanicilar.Add(new kullanici { kullanici_adi = "inci", sifre = "251601" });
        }

        private void button2_Click(object sender, EventArgs e)
        {
            textBox2.PasswordChar = textBox2.PasswordChar == '*' ? '\0' : '*';
        }

        private void button1_Click(object sender, EventArgs e)
        {
            string girilenKullaniciAdi = textBox1.Text.Trim();
            string girilenSifre = textBox2.Text;

            if (string.IsNullOrWhiteSpace(girilenKullaniciAdi) || string.IsNullOrEmpty(girilenSifre))
            {
                MessageBox.Show("Kullanıcı adı ve şifre gir.");
                return;
            }

            anasayfa.ReWearDb.Baslat();

            // 1) Önce SQLite Kullanicilar tablosunda ara
            var dbKullanici = anasayfa.ReWearDb.GirisYap(girilenKullaniciAdi, girilenSifre);

            // 2) Yoksa deneme listesindekilerle eşleşiyorsa Kullanicilar tablosuna seed et
            if (dbKullanici == null)
            {
                var demo = kullanicilar.FirstOrDefault(x =>
                    string.Equals(x.kullanici_adi, girilenKullaniciAdi, StringComparison.OrdinalIgnoreCase) &&
                    x.sifre == girilenSifre);

                if (demo != null)
                {
                    dbKullanici = anasayfa.ReWearDb.KullaniciKaydetVeyaGetir(
                        adSoyad: demo.kullanici_adi,
                        kullaniciAdi: demo.kullanici_adi,
                        eposta: $"{demo.kullanici_adi}@rewear.local",
                        sehir: "Muğla",
                        sifre: demo.sifre);
                }
            }

            if (dbKullanici == null)
            {
                MessageBox.Show("giris basarısız");
                return;
            }

            anasayfa.Oturum.AktifKullaniciId = dbKullanici.Id;
            anasayfa.Oturum.AktifKullaniciAdi = dbKullanici.KullaniciAdi;
            anasayfa.Oturum.AktifAdSoyad = dbKullanici.AdSoyad;

            anasayfa.AnasayfaForm anaForm = new anasayfa.AnasayfaForm();
            anaForm.Show();
            this.Hide();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            anasayfa.uye_ol uyelik = new anasayfa.uye_ol();
            uyelik.StartPosition = FormStartPosition.CenterScreen;
            uyelik.FormClosed += (_, _) => this.Show();
            uyelik.Show();
            this.Hide();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }
    }
}