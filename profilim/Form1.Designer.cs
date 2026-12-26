namespace profilim
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            panelMenu = new Panel();
            lblLogo = new Label();
            btnMenuProfil = new Button();
            btnMenuTakas = new Button();
            btnMenuMarket = new Button();
            btnMenuKombin = new Button();
            btnMenuDolabim = new Button();
            panelAna = new Panel();
            panelUst = new Panel();
            lblSayfaBaslik = new Label();
            btnKaydet = new Button();
            panelSolKart = new Panel();
            pictureBox1 = new PictureBox();
            lblAdSoyadOnizleme = new Label();
            lblKullaniciOnizleme = new Label();
            button1 = new Button();
            btnFotoKaldir = new Button();
            panelStat1 = new Panel();
            lblStat1Deger = new Label();
            lblStat1Baslik = new Label();
            panelStat2 = new Panel();
            lblStat2Deger = new Label();
            lblStat2Baslik = new Label();
            panelStat3 = new Panel();
            lblStat3Deger = new Label();
            lblStat3Baslik = new Label();
            panelBilgiKart = new Panel();
            lblKartBaslik = new Label();
            lblAdSoyad = new Label();
            txtAdSoyad = new TextBox();
            lblKullaniciAdi = new Label();
            txtKullaniciAdi = new TextBox();
            lblEposta = new Label();
            txtEposta = new TextBox();
            lblSehir = new Label();
            txtSehir = new TextBox();
            lblBiyografi = new Label();
            txtBiyografi = new TextBox();
            lblDurum = new Label();
            panelMenu.SuspendLayout();
            panelAna.SuspendLayout();
            panelUst.SuspendLayout();
            panelSolKart.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBox1).BeginInit();
            panelStat1.SuspendLayout();
            panelStat2.SuspendLayout();
            panelStat3.SuspendLayout();
            panelBilgiKart.SuspendLayout();
            SuspendLayout();
            // 
            // panelMenu
            // 
            panelMenu.BackColor = Color.White;
            panelMenu.Controls.Add(lblLogo);
            panelMenu.Controls.Add(btnMenuProfil);
            panelMenu.Controls.Add(btnMenuTakas);
            panelMenu.Controls.Add(btnMenuMarket);
            panelMenu.Controls.Add(btnMenuKombin);
            panelMenu.Controls.Add(btnMenuDolabim);
            panelMenu.Location = new Point(1, 1);
            panelMenu.Name = "panelMenu";
            panelMenu.Size = new Size(367, 793);
            panelMenu.TabIndex = 0;
            // 
            // lblLogo
            // 
            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.LightPink;
            lblLogo.Location = new Point(31, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(156, 40);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ReWear";
            // 
            // btnMenuProfil
            // 
            btnMenuProfil.BackColor = Color.Maroon;
            btnMenuProfil.FlatStyle = FlatStyle.Flat;
            btnMenuProfil.ForeColor = Color.White;
            btnMenuProfil.Location = new Point(31, 551);
            btnMenuProfil.Name = "btnMenuProfil";
            btnMenuProfil.Size = new Size(224, 71);
            btnMenuProfil.TabIndex = 5;
            btnMenuProfil.Text = "Profilim";
            btnMenuProfil.UseVisualStyleBackColor = false;
            // 
            // btnMenuTakas
            // 
            btnMenuTakas.BackColor = Color.MistyRose;
            btnMenuTakas.FlatStyle = FlatStyle.Flat;
            btnMenuTakas.Location = new Point(31, 457);
            btnMenuTakas.Name = "btnMenuTakas";
            btnMenuTakas.Size = new Size(224, 71);
            btnMenuTakas.TabIndex = 4;
            btnMenuTakas.Text = "Takas Talepleri";
            btnMenuTakas.UseVisualStyleBackColor = false;
            // 
            // btnMenuMarket
            // 
            btnMenuMarket.BackColor = Color.MistyRose;
            btnMenuMarket.FlatStyle = FlatStyle.Flat;
            btnMenuMarket.Location = new Point(31, 341);
            btnMenuMarket.Name = "btnMenuMarket";
            btnMenuMarket.Size = new Size(224, 71);
            btnMenuMarket.TabIndex = 3;
            btnMenuMarket.Text = "ReWear Market";
            btnMenuMarket.UseVisualStyleBackColor = false;
            // 
            // btnMenuKombin
            // 
            btnMenuKombin.BackColor = Color.MistyRose;
            btnMenuKombin.FlatStyle = FlatStyle.Flat;
            btnMenuKombin.Location = new Point(31, 237);
            btnMenuKombin.Name = "btnMenuKombin";
            btnMenuKombin.Size = new Size(224, 71);
            btnMenuKombin.TabIndex = 2;
            btnMenuKombin.Text = "Kombin Yarat";
            btnMenuKombin.UseVisualStyleBackColor = false;
            // 
            // btnMenuDolabim
            // 
            btnMenuDolabim.BackColor = Color.MistyRose;
            btnMenuDolabim.FlatStyle = FlatStyle.Flat;
            btnMenuDolabim.Location = new Point(31, 130);
            btnMenuDolabim.Name = "btnMenuDolabim";
            btnMenuDolabim.Size = new Size(224, 71);
            btnMenuDolabim.TabIndex = 1;
            btnMenuDolabim.Text = "Dolabım";
            btnMenuDolabim.UseVisualStyleBackColor = false;
            btnMenuDolabim.Click += btnMenuDolabim_Click;
            // 
            // panelAna
            // 
            panelAna.BackColor = Color.OldLace;
            panelAna.Controls.Add(panelUst);
            panelAna.Controls.Add(panelSolKart);
            panelAna.Controls.Add(panelStat1);
            panelAna.Controls.Add(panelStat2);
            panelAna.Controls.Add(panelStat3);
            panelAna.Controls.Add(panelBilgiKart);
            panelAna.Location = new Point(363, 1);
            panelAna.Name = "panelAna";
            panelAna.Size = new Size(1079, 783);
            panelAna.TabIndex = 1;
            // 
            // panelUst
            // 
            panelUst.BackColor = Color.OldLace;
            panelUst.Controls.Add(lblSayfaBaslik);
            panelUst.Controls.Add(btnKaydet);
            panelUst.Location = new Point(3, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(1076, 76);
            panelUst.TabIndex = 0;
            // 
            // lblSayfaBaslik
            // 
            lblSayfaBaslik.AutoSize = true;
            lblSayfaBaslik.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSayfaBaslik.ForeColor = Color.Maroon;
            lblSayfaBaslik.Location = new Point(16, 20);
            lblSayfaBaslik.Name = "lblSayfaBaslik";
            lblSayfaBaslik.Size = new Size(220, 41);
            lblSayfaBaslik.TabIndex = 0;
            lblSayfaBaslik.Text = "PROFİLİM";
            // 
            // btnKaydet
            // 
            btnKaydet.BackColor = Color.Maroon;
            btnKaydet.FlatStyle = FlatStyle.Flat;
            btnKaydet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKaydet.ForeColor = Color.White;
            btnKaydet.Location = new Point(880, 18);
            btnKaydet.Name = "btnKaydet";
            btnKaydet.Size = new Size(170, 40);
            btnKaydet.TabIndex = 1;
            btnKaydet.Text = "Değişiklikleri Kaydet";
            btnKaydet.UseVisualStyleBackColor = false;
            // 
            // panelSolKart
            // 
            panelSolKart.BackColor = Color.White;
            panelSolKart.BorderStyle = BorderStyle.FixedSingle;
            panelSolKart.Controls.Add(pictureBox1);
            panelSolKart.Controls.Add(lblAdSoyadOnizleme);
            panelSolKart.Controls.Add(lblKullaniciOnizleme);
            panelSolKart.Controls.Add(button1);
            panelSolKart.Controls.Add(btnFotoKaldir);
            panelSolKart.Location = new Point(19, 96);
            panelSolKart.Name = "panelSolKart";
            panelSolKart.Size = new Size(320, 645);
            panelSolKart.TabIndex = 1;
            // 
            // pictureBox1
            // 
            pictureBox1.BackColor = Color.WhiteSmoke;
            pictureBox1.BorderStyle = BorderStyle.FixedSingle;
            pictureBox1.Image = Properties.Resources.images__1_;
            pictureBox1.Location = new Point(62, 36);
            pictureBox1.Name = "pictureBox1";
            pictureBox1.Size = new Size(194, 194);
            pictureBox1.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBox1.TabIndex = 0;
            pictureBox1.TabStop = false;
            // 
            // lblAdSoyadOnizleme
            // 
            lblAdSoyadOnizleme.Font = new Font("Georgia", 13.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdSoyadOnizleme.ForeColor = Color.Maroon;
            lblAdSoyadOnizleme.Location = new Point(16, 250);
            lblAdSoyadOnizleme.Name = "lblAdSoyadOnizleme";
            lblAdSoyadOnizleme.Size = new Size(286, 36);
            lblAdSoyadOnizleme.TabIndex = 1;
            lblAdSoyadOnizleme.Text = "Ela Çakır";
            lblAdSoyadOnizleme.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblKullaniciOnizleme
            // 
            lblKullaniciOnizleme.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point, 162);
            lblKullaniciOnizleme.ForeColor = Color.DimGray;
            lblKullaniciOnizleme.Location = new Point(16, 286);
            lblKullaniciOnizleme.Name = "lblKullaniciOnizleme";
            lblKullaniciOnizleme.Size = new Size(286, 26);
            lblKullaniciOnizleme.TabIndex = 2;
            lblKullaniciOnizleme.Text = "@ela.rewear";
            lblKullaniciOnizleme.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // button1
            // 
            button1.BackColor = Color.MistyRose;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            button1.ForeColor = Color.Maroon;
            button1.Location = new Point(36, 342);
            button1.Name = "button1";
            button1.Size = new Size(246, 44);
            button1.TabIndex = 3;
            button1.Text = "Profil fotoğrafı ekle";
            button1.UseVisualStyleBackColor = false;
            // 
            // btnFotoKaldir
            // 
            btnFotoKaldir.BackColor = Color.Cornsilk;
            btnFotoKaldir.FlatStyle = FlatStyle.Flat;
            btnFotoKaldir.Font = new Font("Segoe UI", 9F, FontStyle.Regular, GraphicsUnit.Point, 162);
            btnFotoKaldir.ForeColor = Color.Maroon;
            btnFotoKaldir.Location = new Point(36, 398);
            btnFotoKaldir.Name = "btnFotoKaldir";
            btnFotoKaldir.Size = new Size(246, 38);
            btnFotoKaldir.TabIndex = 4;
            btnFotoKaldir.Text = "Fotoğrafı Kaldır";
            btnFotoKaldir.UseVisualStyleBackColor = false;
            // 
            // panelStat1
            // 
            panelStat1.BackColor = Color.MistyRose;
            panelStat1.BorderStyle = BorderStyle.FixedSingle;
            panelStat1.Controls.Add(lblStat1Deger);
            panelStat1.Controls.Add(lblStat1Baslik);
            panelStat1.Location = new Point(365, 96);
            panelStat1.Name = "panelStat1";
            panelStat1.Size = new Size(216, 108);
            panelStat1.TabIndex = 2;
            // 
            // lblStat1Deger
            // 
            lblStat1Deger.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStat1Deger.ForeColor = Color.Maroon;
            lblStat1Deger.Location = new Point(10, 14);
            lblStat1Deger.Name = "lblStat1Deger";
            lblStat1Deger.Size = new Size(194, 42);
            lblStat1Deger.TabIndex = 0;
            lblStat1Deger.Text = "48";
            lblStat1Deger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStat1Baslik
            // 
            lblStat1Baslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStat1Baslik.ForeColor = Color.FromArgb(64, 40, 40);
            lblStat1Baslik.Location = new Point(10, 62);
            lblStat1Baslik.Name = "lblStat1Baslik";
            lblStat1Baslik.Size = new Size(194, 28);
            lblStat1Baslik.TabIndex = 1;
            lblStat1Baslik.Text = "Dolaptaki Parça";
            lblStat1Baslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelStat2
            // 
            panelStat2.BackColor = Color.MistyRose;
            panelStat2.BorderStyle = BorderStyle.FixedSingle;
            panelStat2.Controls.Add(lblStat2Deger);
            panelStat2.Controls.Add(lblStat2Baslik);
            panelStat2.Location = new Point(600, 96);
            panelStat2.Name = "panelStat2";
            panelStat2.Size = new Size(216, 108);
            panelStat2.TabIndex = 3;
            // 
            // lblStat2Deger
            // 
            lblStat2Deger.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStat2Deger.ForeColor = Color.Maroon;
            lblStat2Deger.Location = new Point(10, 14);
            lblStat2Deger.Name = "lblStat2Deger";
            lblStat2Deger.Size = new Size(194, 42);
            lblStat2Deger.TabIndex = 0;
            lblStat2Deger.Text = "19";
            lblStat2Deger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStat2Baslik
            // 
            lblStat2Baslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStat2Baslik.ForeColor = Color.FromArgb(64, 40, 40);
            lblStat2Baslik.Location = new Point(10, 62);
            lblStat2Baslik.Name = "lblStat2Baslik";
            lblStat2Baslik.Size = new Size(194, 28);
            lblStat2Baslik.TabIndex = 1;
            lblStat2Baslik.Text = "Kayıtlı Kombin";
            lblStat2Baslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelStat3
            // 
            panelStat3.BackColor = Color.MistyRose;
            panelStat3.BorderStyle = BorderStyle.FixedSingle;
            panelStat3.Controls.Add(lblStat3Deger);
            panelStat3.Controls.Add(lblStat3Baslik);
            panelStat3.Location = new Point(834, 96);
            panelStat3.Name = "panelStat3";
            panelStat3.Size = new Size(216, 108);
            panelStat3.TabIndex = 4;
            // 
            // lblStat3Deger
            // 
            lblStat3Deger.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStat3Deger.ForeColor = Color.Maroon;
            lblStat3Deger.Location = new Point(10, 14);
            lblStat3Deger.Name = "lblStat3Deger";
            lblStat3Deger.Size = new Size(194, 42);
            lblStat3Deger.TabIndex = 0;
            lblStat3Deger.Text = "7";
            lblStat3Deger.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // lblStat3Baslik
            // 
            lblStat3Baslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblStat3Baslik.ForeColor = Color.FromArgb(64, 40, 40);
            lblStat3Baslik.Location = new Point(10, 62);
            lblStat3Baslik.Name = "lblStat3Baslik";
            lblStat3Baslik.Size = new Size(194, 28);
            lblStat3Baslik.TabIndex = 1;
            lblStat3Baslik.Text = "Tamamlanan Takas";
            lblStat3Baslik.TextAlign = ContentAlignment.MiddleCenter;
            // 
            // panelBilgiKart
            // 
            panelBilgiKart.BackColor = Color.White;
            panelBilgiKart.BorderStyle = BorderStyle.FixedSingle;
            panelBilgiKart.Controls.Add(lblKartBaslik);
            panelBilgiKart.Controls.Add(lblAdSoyad);
            panelBilgiKart.Controls.Add(txtAdSoyad);
            panelBilgiKart.Controls.Add(lblKullaniciAdi);
            panelBilgiKart.Controls.Add(txtKullaniciAdi);
            panelBilgiKart.Controls.Add(lblEposta);
            panelBilgiKart.Controls.Add(txtEposta);
            panelBilgiKart.Controls.Add(lblSehir);
            panelBilgiKart.Controls.Add(txtSehir);
            panelBilgiKart.Controls.Add(lblBiyografi);
            panelBilgiKart.Controls.Add(txtBiyografi);
            panelBilgiKart.Controls.Add(lblDurum);
            panelBilgiKart.Location = new Point(365, 224);
            panelBilgiKart.Name = "panelBilgiKart";
            panelBilgiKart.Size = new Size(685, 517);
            panelBilgiKart.TabIndex = 5;
            // 
            // lblKartBaslik
            // 
            lblKartBaslik.AutoSize = true;
            lblKartBaslik.Font = new Font("Georgia", 13F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKartBaslik.ForeColor = Color.Maroon;
            lblKartBaslik.Location = new Point(24, 20);
            lblKartBaslik.Name = "lblKartBaslik";
            lblKartBaslik.Size = new Size(209, 30);
            lblKartBaslik.TabIndex = 0;
            lblKartBaslik.Text = "Kişisel Bilgiler";
            // 
            // lblAdSoyad
            // 
            lblAdSoyad.AutoSize = true;
            lblAdSoyad.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAdSoyad.ForeColor = Color.FromArgb(64, 40, 40);
            lblAdSoyad.Location = new Point(24, 68);
            lblAdSoyad.Name = "lblAdSoyad";
            lblAdSoyad.Size = new Size(97, 25);
            lblAdSoyad.TabIndex = 1;
            lblAdSoyad.Text = "Ad Soyad";
            // 
            // txtAdSoyad
            // 
            txtAdSoyad.BackColor = Color.WhiteSmoke;
            txtAdSoyad.BorderStyle = BorderStyle.FixedSingle;
            txtAdSoyad.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtAdSoyad.Location = new Point(24, 94);
            txtAdSoyad.Name = "txtAdSoyad";
            txtAdSoyad.Size = new Size(304, 34);
            txtAdSoyad.TabIndex = 0;
            // 
            // lblKullaniciAdi
            // 
            lblKullaniciAdi.AutoSize = true;
            lblKullaniciAdi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblKullaniciAdi.ForeColor = Color.FromArgb(64, 40, 40);
            lblKullaniciAdi.Location = new Point(354, 68);
            lblKullaniciAdi.Name = "lblKullaniciAdi";
            lblKullaniciAdi.Size = new Size(122, 25);
            lblKullaniciAdi.TabIndex = 2;
            lblKullaniciAdi.Text = "Kullanıcı Adı";
            // 
            // txtKullaniciAdi
            // 
            txtKullaniciAdi.BackColor = Color.WhiteSmoke;
            txtKullaniciAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKullaniciAdi.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtKullaniciAdi.Location = new Point(354, 94);
            txtKullaniciAdi.Name = "txtKullaniciAdi";
            txtKullaniciAdi.Size = new Size(304, 34);
            txtKullaniciAdi.TabIndex = 1;
            // 
            // lblEposta
            // 
            lblEposta.AutoSize = true;
            lblEposta.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblEposta.ForeColor = Color.FromArgb(64, 40, 40);
            lblEposta.Location = new Point(24, 148);
            lblEposta.Name = "lblEposta";
            lblEposta.Size = new Size(79, 25);
            lblEposta.TabIndex = 3;
            lblEposta.Text = "E-posta";
            // 
            // txtEposta
            // 
            txtEposta.BackColor = Color.WhiteSmoke;
            txtEposta.BorderStyle = BorderStyle.FixedSingle;
            txtEposta.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtEposta.Location = new Point(24, 174);
            txtEposta.Name = "txtEposta";
            txtEposta.Size = new Size(304, 34);
            txtEposta.TabIndex = 2;
            // 
            // lblSehir
            // 
            lblSehir.AutoSize = true;
            lblSehir.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblSehir.ForeColor = Color.FromArgb(64, 40, 40);
            lblSehir.Location = new Point(354, 148);
            lblSehir.Name = "lblSehir";
            lblSehir.Size = new Size(57, 25);
            lblSehir.TabIndex = 4;
            lblSehir.Text = "Şehir";
            // 
            // txtSehir
            // 
            txtSehir.BackColor = Color.WhiteSmoke;
            txtSehir.BorderStyle = BorderStyle.FixedSingle;
            txtSehir.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtSehir.Location = new Point(354, 174);
            txtSehir.Name = "txtSehir";
            txtSehir.Size = new Size(304, 34);
            txtSehir.TabIndex = 3;
            // 
            // lblBiyografi
            // 
            lblBiyografi.AutoSize = true;
            lblBiyografi.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBiyografi.ForeColor = Color.FromArgb(64, 40, 40);
            lblBiyografi.Location = new Point(24, 228);
            lblBiyografi.Name = "lblBiyografi";
            lblBiyografi.Size = new Size(200, 25);
            lblBiyografi.TabIndex = 5;
            lblBiyografi.Text = "Hakkımda / Stil Notu";
            // 
            // txtBiyografi
            // 
            txtBiyografi.BackColor = Color.WhiteSmoke;
            txtBiyografi.BorderStyle = BorderStyle.FixedSingle;
            txtBiyografi.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point, 162);
            txtBiyografi.Location = new Point(24, 254);
            txtBiyografi.Multiline = true;
            txtBiyografi.Name = "txtBiyografi";
            txtBiyografi.Size = new Size(634, 170);
            txtBiyografi.TabIndex = 4;
            // 
            // lblDurum
            // 
            lblDurum.AutoSize = true;
            lblDurum.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 162);
            lblDurum.ForeColor = Color.Maroon;
            lblDurum.Location = new Point(24, 452);
            lblDurum.Name = "lblDurum";
            lblDurum.Size = new Size(0, 25);
            lblDurum.TabIndex = 6;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(1446, 783);
            Controls.Add(panelAna);
            Controls.Add(panelMenu);
            Name = "Form1";
            Text = "ReWear - Profilim";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelAna.ResumeLayout(false);
            panelUst.ResumeLayout(false);
            panelUst.PerformLayout();
            panelSolKart.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)pictureBox1).EndInit();
            panelStat1.ResumeLayout(false);
            panelStat2.ResumeLayout(false);
            panelStat3.ResumeLayout(false);
            panelBilgiKart.ResumeLayout(false);
            panelBilgiKart.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private PictureBox pictureBox1;
        private Button button1;
        private Panel panelMenu;
        private Label lblLogo;
        private Button btnMenuDolabim;
        private Button btnMenuKombin;
        private Button btnMenuMarket;
        private Button btnMenuTakas;
        private Button btnMenuProfil;
        private Panel panelAna;
        private Panel panelUst;
        private Label lblSayfaBaslik;
        private Button btnKaydet;
        private Panel panelSolKart;
        private Button btnFotoKaldir;
        private Label lblAdSoyadOnizleme;
        private Label lblKullaniciOnizleme;
        private Panel panelStat1;
        private Label lblStat1Deger;
        private Label lblStat1Baslik;
        private Panel panelStat2;
        private Label lblStat2Deger;
        private Label lblStat2Baslik;
        private Panel panelStat3;
        private Label lblStat3Deger;
        private Label lblStat3Baslik;
        private Panel panelBilgiKart;
        private Label lblKartBaslik;
        private Label lblAdSoyad;
        private TextBox txtAdSoyad;
        private Label lblKullaniciAdi;
        private TextBox txtKullaniciAdi;
        private Label lblEposta;
        private TextBox txtEposta;
        private Label lblSehir;
        private TextBox txtSehir;
        private Label lblBiyografi;
        private TextBox txtBiyografi;
        private Label lblDurum;
    }
}