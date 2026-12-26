using System.Drawing;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace anasayfa
{
    partial class reWear_market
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
            panelMenu = new Panel();
            lblLogo = new Label();
            btnMenuProfil = new Button();
            btnMenuTakas = new Button();
            btnMenuMarket = new Button();
            btnMenuKombin = new Button();
            btnMenuDolabim = new Button();
            panelAna = new Panel();
            panelUst = new Panel();
            lblBaslik = new Label();
            btnSepet = new Button();
            btnSatisaCikar = new Button();
            panelOneri = new Panel();
            lblOneriBaslik = new Label();
            lblOneriMetin = new Label();
            btnHemenSat = new Button();
            panelFiltre = new Panel();
            btnKatTumu = new Button();
            btnKatUst = new Button();
            btnKatAlt = new Button();
            btnKatDis = new Button();
            btnKatAyakkabi = new Button();
            btnKatAksesuar = new Button();
            lblSonucSayisi = new Label();
            flpUrunler = new FlowLayoutPanel();

            panelMenu.SuspendLayout();
            panelAna.SuspendLayout();
            panelUst.SuspendLayout();
            panelOneri.SuspendLayout();
            panelFiltre.SuspendLayout();
            SuspendLayout();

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

            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.LightPink;
            lblLogo.Location = new Point(31, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(156, 40);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ReWear";

            btnMenuDolabim.BackColor = Color.MistyRose;
            btnMenuDolabim.FlatStyle = FlatStyle.Flat;
            btnMenuDolabim.Location = new Point(31, 130);
            btnMenuDolabim.Name = "btnMenuDolabim";
            btnMenuDolabim.Size = new Size(224, 71);
            btnMenuDolabim.TabIndex = 1;
            btnMenuDolabim.Text = "Dolabım";
            btnMenuDolabim.UseVisualStyleBackColor = false;

            btnMenuKombin.BackColor = Color.MistyRose;
            btnMenuKombin.FlatStyle = FlatStyle.Flat;
            btnMenuKombin.Location = new Point(31, 237);
            btnMenuKombin.Name = "btnMenuKombin";
            btnMenuKombin.Size = new Size(224, 71);
            btnMenuKombin.TabIndex = 2;
            btnMenuKombin.Text = "Kombin Yarat";
            btnMenuKombin.UseVisualStyleBackColor = false;

            btnMenuMarket.BackColor = Color.Maroon;
            btnMenuMarket.FlatStyle = FlatStyle.Flat;
            btnMenuMarket.ForeColor = Color.White;
            btnMenuMarket.Location = new Point(31, 341);
            btnMenuMarket.Name = "btnMenuMarket";
            btnMenuMarket.Size = new Size(224, 71);
            btnMenuMarket.TabIndex = 3;
            btnMenuMarket.Text = "ReWear Market";
            btnMenuMarket.UseVisualStyleBackColor = false;

            btnMenuTakas.BackColor = Color.MistyRose;
            btnMenuTakas.FlatStyle = FlatStyle.Flat;
            btnMenuTakas.Location = new Point(31, 457);
            btnMenuTakas.Name = "btnMenuTakas";
            btnMenuTakas.Size = new Size(224, 71);
            btnMenuTakas.TabIndex = 4;
            btnMenuTakas.Text = "Takas Talepleri";
            btnMenuTakas.UseVisualStyleBackColor = false;

            btnMenuProfil.BackColor = Color.MistyRose;
            btnMenuProfil.FlatStyle = FlatStyle.Flat;
            btnMenuProfil.Location = new Point(31, 551);
            btnMenuProfil.Name = "btnMenuProfil";
            btnMenuProfil.Size = new Size(224, 71);
            btnMenuProfil.TabIndex = 5;
            btnMenuProfil.Text = "Profilim";
            btnMenuProfil.UseVisualStyleBackColor = false;

            panelAna.BackColor = Color.OldLace;
            panelAna.Controls.Add(flpUrunler);
            panelAna.Controls.Add(panelFiltre);
            panelAna.Controls.Add(panelOneri);
            panelAna.Controls.Add(panelUst);
            panelAna.Location = new Point(363, 1);
            panelAna.Name = "panelAna";
            panelAna.Size = new Size(1079, 783);
            panelAna.TabIndex = 1;

            panelUst.BackColor = Color.OldLace;
            panelUst.Controls.Add(lblBaslik);
            panelUst.Controls.Add(btnSepet);
            panelUst.Controls.Add(btnSatisaCikar);
            panelUst.Location = new Point(3, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(1076, 76);
            panelUst.TabIndex = 0;

            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Maroon;
            lblBaslik.Location = new Point(20, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "REWEAR MARKET";

            btnSatisaCikar.BackColor = Color.MistyRose;
            btnSatisaCikar.FlatStyle = FlatStyle.Flat;
            btnSatisaCikar.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSatisaCikar.ForeColor = Color.Maroon;
            btnSatisaCikar.Location = new Point(665, 18);
            btnSatisaCikar.Name = "btnSatisaCikar";
            btnSatisaCikar.Size = new Size(210, 40);
            btnSatisaCikar.TabIndex = 1;
            btnSatisaCikar.Text = "+ Dolabımdan Satışa Çıkar";
            btnSatisaCikar.UseVisualStyleBackColor = false;

            btnSepet.BackColor = Color.Maroon;
            btnSepet.FlatStyle = FlatStyle.Flat;
            btnSepet.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSepet.ForeColor = Color.White;
            btnSepet.Location = new Point(888, 18);
            btnSepet.Name = "btnSepet";
            btnSepet.Size = new Size(168, 40);
            btnSepet.TabIndex = 2;
            btnSepet.Text = "Sepetim (0)";
            btnSepet.UseVisualStyleBackColor = false;

            panelOneri.BackColor = Color.White;
            panelOneri.BorderStyle = BorderStyle.FixedSingle;
            panelOneri.Controls.Add(lblOneriBaslik);
            panelOneri.Controls.Add(lblOneriMetin);
            panelOneri.Controls.Add(btnHemenSat);
            panelOneri.Location = new Point(20, 84);
            panelOneri.Name = "panelOneri";
            panelOneri.Size = new Size(1036, 86);
            panelOneri.TabIndex = 1;

            lblOneriBaslik.AutoSize = true;
            lblOneriBaslik.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            lblOneriBaslik.ForeColor = Color.Maroon;
            lblOneriBaslik.Location = new Point(18, 12);
            lblOneriBaslik.Text = "💡 Dolabındaki Kullanılmayan Parçalar İçin Öneri";

            lblOneriMetin.AutoSize = false;
            lblOneriMetin.Font = new Font("Segoe UI", 9F);
            lblOneriMetin.ForeColor = Color.FromArgb(64, 40, 40);
            lblOneriMetin.Location = new Point(18, 38);
            lblOneriMetin.Size = new Size(805, 34);
            lblOneriMetin.Text = "Dolabında satışa çıkarabileceğin parçalar yükleniyor...";

            btnHemenSat.BackColor = Color.MistyRose;
            btnHemenSat.FlatStyle = FlatStyle.Flat;
            btnHemenSat.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnHemenSat.ForeColor = Color.Maroon;
            btnHemenSat.Location = new Point(840, 22);
            btnHemenSat.Name = "btnHemenSat";
            btnHemenSat.Size = new Size(174, 40);
            btnHemenSat.Text = "Hemen Satışa Çıkar";
            btnHemenSat.UseVisualStyleBackColor = false;

            panelFiltre.BackColor = Color.OldLace;
            panelFiltre.Controls.Add(btnKatTumu);
            panelFiltre.Controls.Add(btnKatUst);
            panelFiltre.Controls.Add(btnKatAlt);
            panelFiltre.Controls.Add(btnKatDis);
            panelFiltre.Controls.Add(btnKatAyakkabi);
            panelFiltre.Controls.Add(btnKatAksesuar);
            panelFiltre.Controls.Add(lblSonucSayisi);
            panelFiltre.Location = new Point(20, 182);
            panelFiltre.Name = "panelFiltre";
            panelFiltre.Size = new Size(1036, 50);
            panelFiltre.TabIndex = 2;

            btnKatTumu.BackColor = Color.Maroon;
            btnKatTumu.FlatStyle = FlatStyle.Flat;
            btnKatTumu.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKatTumu.ForeColor = Color.White;
            btnKatTumu.Location = new Point(0, 6);
            btnKatTumu.Name = "btnKatTumu";
            btnKatTumu.Size = new Size(92, 36);
            btnKatTumu.Tag = "Tümü";
            btnKatTumu.Text = "Tümü";
            btnKatTumu.UseVisualStyleBackColor = false;

            btnKatUst.BackColor = Color.MistyRose;
            btnKatUst.FlatStyle = FlatStyle.Flat;
            btnKatUst.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKatUst.ForeColor = Color.Maroon;
            btnKatUst.Location = new Point(102, 6);
            btnKatUst.Name = "btnKatUst";
            btnKatUst.Size = new Size(112, 36);
            btnKatUst.Tag = "Üst Giyim";
            btnKatUst.Text = "Üst Giyim";
            btnKatUst.UseVisualStyleBackColor = false;

            btnKatAlt.BackColor = Color.MistyRose;
            btnKatAlt.FlatStyle = FlatStyle.Flat;
            btnKatAlt.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKatAlt.ForeColor = Color.Maroon;
            btnKatAlt.Location = new Point(224, 6);
            btnKatAlt.Name = "btnKatAlt";
            btnKatAlt.Size = new Size(112, 36);
            btnKatAlt.Tag = "Alt Giyim";
            btnKatAlt.Text = "Alt Giyim";
            btnKatAlt.UseVisualStyleBackColor = false;

            btnKatDis.BackColor = Color.MistyRose;
            btnKatDis.FlatStyle = FlatStyle.Flat;
            btnKatDis.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKatDis.ForeColor = Color.Maroon;
            btnKatDis.Location = new Point(346, 6);
            btnKatDis.Name = "btnKatDis";
            btnKatDis.Size = new Size(116, 36);
            btnKatDis.Tag = "Dış Giyim";
            btnKatDis.Text = "Dış Giyim";
            btnKatDis.UseVisualStyleBackColor = false;

            btnKatAyakkabi.BackColor = Color.MistyRose;
            btnKatAyakkabi.FlatStyle = FlatStyle.Flat;
            btnKatAyakkabi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKatAyakkabi.ForeColor = Color.Maroon;
            btnKatAyakkabi.Location = new Point(472, 6);
            btnKatAyakkabi.Name = "btnKatAyakkabi";
            btnKatAyakkabi.Size = new Size(116, 36);
            btnKatAyakkabi.Tag = "Ayakkabı";
            btnKatAyakkabi.Text = "Ayakkabı";
            btnKatAyakkabi.UseVisualStyleBackColor = false;

            btnKatAksesuar.BackColor = Color.MistyRose;
            btnKatAksesuar.FlatStyle = FlatStyle.Flat;
            btnKatAksesuar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            btnKatAksesuar.ForeColor = Color.Maroon;
            btnKatAksesuar.Location = new Point(598, 6);
            btnKatAksesuar.Name = "btnKatAksesuar";
            btnKatAksesuar.Size = new Size(118, 36);
            btnKatAksesuar.Tag = "Aksesuar";
            btnKatAksesuar.Text = "Aksesuar";
            btnKatAksesuar.UseVisualStyleBackColor = false;

            lblSonucSayisi.AutoSize = true;
            lblSonucSayisi.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblSonucSayisi.ForeColor = Color.DimGray;
            lblSonucSayisi.Location = new Point(840, 14);
            lblSonucSayisi.Name = "lblSonucSayisi";
            lblSonucSayisi.Text = "Tümü • 0 ilan listeleniyor";

            flpUrunler.AutoScroll = true;
            flpUrunler.BackColor = Color.OldLace;
            flpUrunler.Location = new Point(20, 240);
            flpUrunler.Name = "flpUrunler";
            flpUrunler.Size = new Size(1036, 524);
            flpUrunler.TabIndex = 3;

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(1446, 783);
            Controls.Add(panelAna);
            Controls.Add(panelMenu);
            Name = "reWear_market";
            Text = "ReWear - Market";

            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelAna.ResumeLayout(false);
            panelUst.ResumeLayout(false);
            panelUst.PerformLayout();
            panelOneri.ResumeLayout(false);
            panelOneri.PerformLayout();
            panelFiltre.ResumeLayout(false);
            panelFiltre.PerformLayout();
            ResumeLayout(false);
        }

        #endregion

        private Panel panelMenu;
        private Label lblLogo;
        private Button btnMenuDolabim;
        private Button btnMenuKombin;
        private Button btnMenuMarket;
        private Button btnMenuTakas;
        private Button btnMenuProfil;
        private Panel panelAna;
        private Panel panelUst;
        private Label lblBaslik;
        private Button btnSatisaCikar;
        private Button btnSepet;
        private Panel panelOneri;
        private Label lblOneriBaslik;
        private Label lblOneriMetin;
        private Button btnHemenSat;
        private Panel panelFiltre;
        private Button btnKatTumu;
        private Button btnKatUst;
        private Button btnKatAlt;
        private Button btnKatDis;
        private Button btnKatAyakkabi;
        private Button btnKatAksesuar;
        private Label lblSonucSayisi;
        private FlowLayoutPanel flpUrunler;
    }
}