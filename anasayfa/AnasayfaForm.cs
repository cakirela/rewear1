using System;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace anasayfa
{
    public partial class AnasayfaForm : ReWearBaseForm
    {
        private readonly (Panel panel, PictureBox pb, Label renk, Label ad)[] _sonEklenenKartlar;

        public AnasayfaForm()
        {
            InitializeComponent();

            _sonEklenenKartlar = new[]
            {
                (panel6, pictureBox3, label8, label12),
                (panel7, pictureBox4, label9, label13),
                (panel9, pictureBox6, label10, label14),
                (panel8, pictureBox5, label11, label15)
            };

            Load += AnasayfaForm_Load;
        }

        private void AnasayfaForm_Load(object? sender, EventArgs e)
        {
            textBox1.Visible = false;

            button6.Click -= button6_Click;
            button6.Click += button6_Click;

            button7.Click -= button7_Click;
            button7.Click += button7_Click;

            button8.Click -= button8_Click;
            button8.Click += button8_Click;

            button9.Click -= button9_Click;
            button9.Click += button9_Click;

            KartTiklamalariniBagla();
            KarsilamaMetniniGuncelle();
            SonEklenenleriYukle();
        }

        private void KarsilamaMetniniGuncelle()
        {
            string ad = string.IsNullOrWhiteSpace(Oturum.AktifAdSoyad)
                ? Oturum.AktifKullaniciAdi
                : Oturum.AktifAdSoyad;

            if (!string.IsNullOrWhiteSpace(ad))
                label2.Text = $"HOŞGELDİN, {ad.ToUpperInvariant()}!";
        }

        private void SonEklenenleriYukle()
        {
            ReWearDb.Baslat();
            int aktifKullaniciId = Oturum.AktifKullaniciId > 0 ? Oturum.AktifKullaniciId : 1;
            var sonUrunler = ReWearDb.DolabiGetir(aktifKullaniciId)
                .OrderByDescending(x => x.Id)
                .Take(4)
                .ToList();

            for (int i = 0; i < _sonEklenenKartlar.Length; i++)
            {
                var (kart, pb, lblRenk, lblAd) = _sonEklenenKartlar[i];

                if (i >= sonUrunler.Count)
                {
                    kart.Visible = false;
                    continue;
                }

                var urun = sonUrunler[i];
                kart.Visible = true;
                lblRenk.Text = string.IsNullOrWhiteSpace(urun.Renk) ? "GENEL" : urun.Renk.ToUpperInvariant();
                lblAd.Text = urun.Ad;

                if (urun.ResimBlob is { Length: > 0 })
                {
                    using var ms = new MemoryStream(urun.ResimBlob);
                    using var img = Image.FromStream(ms);
                    var eski = pb.Image;
                    pb.Image = new Bitmap(img);
                    eski?.Dispose();
                }
            }
        }

        private void KartTiklamalariniBagla()
        {
            void DolabaGit(object? s, EventArgs e) => SayfayaGit(() => new dolabım());

            foreach (var (kart, pb, lblRenk, lblAd) in _sonEklenenKartlar)
            {
                kart.Click -= DolabaGit;
                pb.Click -= DolabaGit;
                lblRenk.Click -= DolabaGit;
                lblAd.Click -= DolabaGit;

                kart.Click += DolabaGit;
                pb.Click += DolabaGit;
                lblRenk.Click += DolabaGit;
                lblAd.Click += DolabaGit;
            }
        }

        private void button6_Click(object? sender, EventArgs e)
        {
            SayfayaGit(() => new dolabım());
        }

        private void button7_Click(object? sender, EventArgs e)
        {
            SayfayaGit(() => new dolabım());
        }

        private void button8_Click(object? sender, EventArgs e)
        {
            SayfayaGit(() => new KombinYaratForm());
        }

        private void button9_Click(object? sender, EventArgs e)
        {
            SayfayaGit(() => new KombinYaratForm());
        }

        private void Form1_Load(object sender, EventArgs e) { }
        private void panel5_Paint(object sender, PaintEventArgs e) { }
        private void pictureBox2_Click(object sender, EventArgs e) { }
        private void panel2_Paint(object sender, PaintEventArgs e) { }
        private void label15_Click(object sender, EventArgs e) { }

        private void button5_Click(object sender, EventArgs e) => SayfayaGit(() => new ProfilimForm());
        private void button1_Click(object sender, EventArgs e) => SayfayaGit(() => new dolabım());
        private void button2_Click(object sender, EventArgs e) => SayfayaGit(() => new KombinYaratForm());
        private void button3_Click(object sender, EventArgs e) => SayfayaGit(() => new reWear_market());
        private void button4_Click(object sender, EventArgs e) => SayfayaGit(() => new takas_talep());
    }
}