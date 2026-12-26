using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace anasayfa
{
    partial class uye_ol
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            panelSol = new Panel();
            lblOzellikler = new Label();
            lblSlogan = new Label();
            lblLogo = new Label();
            panelSag = new Panel();
            panelKart = new Panel();
            lblHata = new Label();
            btnGirisYap = new Button();
            btnUyeOl = new Button();
            chkSozlesme = new CheckBox();
            chkSifreGoster = new CheckBox();
            txtSifreTekrar = new TextBox();
            lblSifreTekrar = new Label();
            txtSifre = new TextBox();
            lblSifre = new Label();
            cmbSehir = new ComboBox();
            lblSehir = new Label();
            txtEposta = new TextBox();
            lblEposta = new Label();
            txtKullaniciAdi = new TextBox();
            lblKullaniciAdi = new Label();
            txtAdSoyad = new TextBox();
            lblAdSoyad = new Label();
            lblAltBaslik = new Label();
            lblBaslik = new Label();
            panelSol.SuspendLayout();
            panelSag.SuspendLayout();
            panelKart.SuspendLayout();
            SuspendLayout();
            // 
            // panelSol
            // 
            panelSol.BackColor = Color.MistyRose;
            panelSol.Controls.Add(lblOzellikler);
            panelSol.Controls.Add(lblSlogan);
            panelSol.Controls.Add(lblLogo);
            panelSol.Location = new Point(0, 0);
            panelSol.Name = "panelSol";
            panelSol.Size = new Size(460, 783);
            panelSol.TabIndex = 0;
            // 
            // lblOzellikler
            // 
            lblOzellikler.Font = new Font("Segoe UI", 11F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblOzellikler.ForeColor = Color.Maroon;
            lblOzellikler.Location = new Point(56, 368);
            lblOzellikler.Name = "lblOzellikler";
            lblOzellikler.Size = new Size(340, 170);
            lblOzellikler.TabIndex = 0;
            lblOzellikler.Text = "✓  Kendi dijital dolabını oluştur\r\n\r\n✓  Akıllı kombin önerileri al\r\n\r\n✓  İkinci el satış & güvenli takas yap";
            // 
            // lblSlogan
            // 
            lblSlogan.Font = new Font("Georgia", 16F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSlogan.ForeColor = Color.FromArgb(64, 40, 40);
            lblSlogan.Location = new Point(56, 250);
            lblSlogan.Name = "lblSlogan";
            lblSlogan.Size = new Size(340, 90);
            lblSlogan.TabIndex = 1;
            lblSlogan.Text = "Dolabını keşfet, stilini yenile, sürdürülebilir moda ile tanış.";
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Showcard Gothic", 28F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.Maroon;
            lblLogo.Location = new Point(52, 180);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(264, 68);
            lblLogo.TabIndex = 2;
            lblLogo.Text = "ReWear";
            // 
            // panelSag
            // 
            panelSag.BackColor = Color.OldLace;
            panelSag.Controls.Add(panelKart);
            panelSag.Location = new Point(460, 0);
            panelSag.Name = "panelSag";
            panelSag.Size = new Size(986, 783);
            panelSag.TabIndex = 1;
            // 
            // panelKart
            // 
            panelKart.BackColor = Color.White;
            panelKart.BorderStyle = BorderStyle.FixedSingle;
            panelKart.Controls.Add(lblHata);
            panelKart.Controls.Add(btnGirisYap);
            panelKart.Controls.Add(btnUyeOl);
            panelKart.Controls.Add(chkSozlesme);
            panelKart.Controls.Add(chkSifreGoster);
            panelKart.Controls.Add(txtSifreTekrar);
            panelKart.Controls.Add(lblSifreTekrar);
            panelKart.Controls.Add(txtSifre);
            panelKart.Controls.Add(lblSifre);
            panelKart.Controls.Add(cmbSehir);
            panelKart.Controls.Add(lblSehir);
            panelKart.Controls.Add(txtEposta);
            panelKart.Controls.Add(lblEposta);
            panelKart.Controls.Add(txtKullaniciAdi);
            panelKart.Controls.Add(lblKullaniciAdi);
            panelKart.Controls.Add(txtAdSoyad);
            panelKart.Controls.Add(lblAdSoyad);
            panelKart.Controls.Add(lblAltBaslik);
            panelKart.Controls.Add(lblBaslik);
            panelKart.Location = new Point(128, 72);
            panelKart.Name = "panelKart";
            panelKart.Size = new Size(730, 640);
            panelKart.TabIndex = 0;
            // 
            // lblHata
            // 
            lblHata.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblHata.ForeColor = Color.Maroon;
            lblHata.Location = new Point(50, 434);
            lblHata.Name = "lblHata";
            lblHata.Size = new Size(628, 32);
            lblHata.TabIndex = 0;
            // 
            // btnGirisYap
            // 
            btnGirisYap.BackColor = Color.MistyRose;
            btnGirisYap.FlatStyle = FlatStyle.Flat;
            btnGirisYap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnGirisYap.ForeColor = Color.Maroon;
            btnGirisYap.Location = new Point(50, 544);
            btnGirisYap.Name = "btnGirisYap";
            btnGirisYap.Size = new Size(628, 42);
            btnGirisYap.TabIndex = 1;
            btnGirisYap.Text = "Zaten hesabım var, Giriş Yap";
            btnGirisYap.UseVisualStyleBackColor = false;
            // 
            // btnUyeOl
            // 
            btnUyeOl.BackColor = Color.Maroon;
            btnUyeOl.FlatStyle = FlatStyle.Flat;
            btnUyeOl.Font = new Font("Segoe UI", 10.5F, FontStyle.Bold);
            btnUyeOl.ForeColor = Color.White;
            btnUyeOl.Location = new Point(50, 480);
            btnUyeOl.Name = "btnUyeOl";
            btnUyeOl.Size = new Size(628, 48);
            btnUyeOl.TabIndex = 2;
            btnUyeOl.Text = "Hesabımı Oluştur";
            btnUyeOl.UseVisualStyleBackColor = false;
            // 
            // chkSozlesme
            // 
            chkSozlesme.AutoSize = true;
            chkSozlesme.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            chkSozlesme.ForeColor = Color.FromArgb(64, 40, 40);
            chkSozlesme.Location = new Point(50, 398);
            chkSozlesme.Name = "chkSozlesme";
            chkSozlesme.Size = new Size(487, 29);
            chkSozlesme.TabIndex = 3;
            chkSozlesme.Text = "Kullanım koşullarını ve gizlilik politikasını kabul ediyorum.";
            // 
            // chkSifreGoster
            // 
            chkSifreGoster.AutoSize = true;
            chkSifreGoster.Font = new Font("Segoe UI", 9F);
            chkSifreGoster.ForeColor = Color.DimGray;
            chkSifreGoster.Location = new Point(50, 362);
            chkSifreGoster.Name = "chkSifreGoster";
            chkSifreGoster.Size = new Size(152, 29);
            chkSifreGoster.TabIndex = 4;
            chkSifreGoster.Text = "Şifreleri göster";
            // 
            // txtSifreTekrar
            // 
            txtSifreTekrar.BackColor = Color.WhiteSmoke;
            txtSifreTekrar.BorderStyle = BorderStyle.FixedSingle;
            txtSifreTekrar.Font = new Font("Segoe UI", 10F);
            txtSifreTekrar.Location = new Point(378, 314);
            txtSifreTekrar.Name = "txtSifreTekrar";
            txtSifreTekrar.Size = new Size(300, 34);
            txtSifreTekrar.TabIndex = 5;
            txtSifreTekrar.UseSystemPasswordChar = true;
            // 
            // lblSifreTekrar
            // 
            lblSifreTekrar.AutoSize = true;
            lblSifreTekrar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSifreTekrar.ForeColor = Color.FromArgb(64, 40, 40);
            lblSifreTekrar.Location = new Point(378, 288);
            lblSifreTekrar.Name = "lblSifreTekrar";
            lblSifreTekrar.Size = new Size(114, 25);
            lblSifreTekrar.TabIndex = 6;
            lblSifreTekrar.Text = "Şifre Tekrar";
            // 
            // txtSifre
            // 
            txtSifre.BackColor = Color.WhiteSmoke;
            txtSifre.BorderStyle = BorderStyle.FixedSingle;
            txtSifre.Font = new Font("Segoe UI", 10F);
            txtSifre.Location = new Point(50, 314);
            txtSifre.Name = "txtSifre";
            txtSifre.Size = new Size(300, 34);
            txtSifre.TabIndex = 7;
            txtSifre.UseSystemPasswordChar = true;
            // 
            // lblSifre
            // 
            lblSifre.AutoSize = true;
            lblSifre.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSifre.ForeColor = Color.FromArgb(64, 40, 40);
            lblSifre.Location = new Point(50, 288);
            lblSifre.Name = "lblSifre";
            lblSifre.Size = new Size(53, 25);
            lblSifre.TabIndex = 8;
            lblSifre.Text = "Şifre";
            // 
            // cmbSehir
            // 
            cmbSehir.BackColor = Color.WhiteSmoke;
            cmbSehir.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbSehir.Font = new Font("Segoe UI", 10F);
            cmbSehir.Location = new Point(378, 230);
            cmbSehir.Name = "cmbSehir";
            cmbSehir.Size = new Size(300, 36);
            cmbSehir.TabIndex = 9;
            // 
            // lblSehir
            // 
            lblSehir.AutoSize = true;
            lblSehir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSehir.ForeColor = Color.FromArgb(64, 40, 40);
            lblSehir.Location = new Point(378, 204);
            lblSehir.Name = "lblSehir";
            lblSehir.Size = new Size(57, 25);
            lblSehir.TabIndex = 10;
            lblSehir.Text = "Şehir";
            // 
            // txtEposta
            // 
            txtEposta.BackColor = Color.WhiteSmoke;
            txtEposta.BorderStyle = BorderStyle.FixedSingle;
            txtEposta.Font = new Font("Segoe UI", 10F);
            txtEposta.Location = new Point(50, 230);
            txtEposta.Name = "txtEposta";
            txtEposta.PlaceholderText = "ornek@mail.com";
            txtEposta.Size = new Size(300, 34);
            txtEposta.TabIndex = 11;
            // 
            // lblEposta
            // 
            lblEposta.AutoSize = true;
            lblEposta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblEposta.ForeColor = Color.FromArgb(64, 40, 40);
            lblEposta.Location = new Point(50, 204);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(79, 25);
            lblEposta.TabIndex = 12;
            lblEposta.Text = "E-posta";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.WhiteSmoke;
            txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKullaniciAdi.Font = new Font("Segoe UI", 10F);
            txtKullaniciAdi.Location = new Point(378, 146);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.PlaceholderText = "@kullaniciadi";
            txtKullaniciAdi.Size = new Size(300, 34);
            txtKullaniciAdi.TabIndex = 13;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKullaniciAdi.ForeColor = Color.FromArgb(64, 40, 40);
            lblKullaniciAdi.Location = new Point(378, 120);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(122, 25);
            lblKullaniciAdi.TabIndex = 14;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.BackColor = Color.WhiteSmoke;
            txtAdSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtAdSoyad.Font = new Font("Segoe UI", 10F);
            txtAdSoyad.Location = new Point(50, 146);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.PlaceholderText = "Örn: Elanur Çakır";
            txtAdSoyad.Size = new Size(300, 34);
            txtAdSoyad.TabIndex = 15;
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdSoyad.ForeColor = Color.FromArgb(64, 40, 40);
            lblAdSoyad.Location = new Point(50, 120);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(97, 25);
            lblAdSoyad.TabIndex = 16;
            lblAdSoyad.Text = "Ad Soyad";
            // 
            // lblAltBaslik
            // 
            lblAltBaslik.AutoSize = true;
            lblAltBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 162);
            lblAltBaslik.ForeColor = Color.DimGray;
            lblAltBaslik.Location = new Point(50, 74);
            lblAltBaslik.Name = "lblAltBaslik";
            lblAltBaslik.Size = new Size(470, 25);
            lblAltBaslik.TabIndex = 17;
            lblAltBaslik.Text = "Birkaç adımda ReWear hesabını oluştur ve hemen başla.";
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 20F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Maroon;
            lblBaslik.Location = new Point(48, 34);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(181, 46);
            lblBaslik.TabIndex = 18;
            lblBaslik.Text = "ÜYE OL";
            // 
            // uye_ol
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(1446, 783);
            Controls.Add(panelSag);
            Controls.Add(panelSol);
            Name = "uye_ol";
            Text = "ReWear - Üye Ol";
            panelSol.ResumeLayout(false);
            panelSol.PerformLayout();
            panelSag.ResumeLayout(false);
            panelKart.ResumeLayout(false);
            panelKart.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelSol;
        private Label lblLogo;
        private Label lblSlogan;
        private Label lblOzellikler;
        private Panel panelSag;
        private Panel panelKart;
        private Label lblBaslik;
        private Label lblAltBaslik;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblSehir;
        private ComboBox cmbSehir;
        private Label lblSifre;
        private TextBox txtSifre;
        private Label lblSifreTekrar;
        private TextBox txtSifreTekrar;
        private CheckBox chkSifreGoster;
        private CheckBox chkSozlesme;
        private Label lblHata;
        private Button btnUyeOl;
        private Button btnGirisYap;
    }
}