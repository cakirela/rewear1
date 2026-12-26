using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;

namespace anasayfa
{
    partial class dolabım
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
            flpUrunler = new FlowLayoutPanel();
            lblSonucSayisi = new Label();
            panelKategoriler = new Panel();
            btnKatTumu = new Button();
            btnKatUst = new Button();
            btnKatAlt = new Button();
            btnKatDis = new Button();
            btnKatAyakkabi = new Button();
            btnKatAksesuar = new Button();
            panelUst = new Panel();
            lblBaslik = new Label();
            btnKiyafetEkle = new Button();
            panelMenu.SuspendLayout();
            panelAna.SuspendLayout();
            panelKategoriler.SuspendLayout();
            panelUst.SuspendLayout();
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
            lblLogo.Font = new System.Drawing.Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.LightPink;
            lblLogo.Location = new Point(31, 30);
            lblLogo.Name = "lblLogo";
            lblLogo.Size = new Size(156, 40);
            lblLogo.TabIndex = 0;
            lblLogo.Text = "ReWear";
            // 
            // btnMenuProfil
            // 
            btnMenuProfil.BackColor = Color.MistyRose;
            btnMenuProfil.FlatStyle = FlatStyle.Flat;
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
            btnMenuDolabim.BackColor = Color.Maroon;
            btnMenuDolabim.FlatStyle = FlatStyle.Flat;
            btnMenuDolabim.ForeColor = Color.White;
            btnMenuDolabim.Location = new Point(31, 142);
            btnMenuDolabim.Name = "btnMenuDolabim";
            btnMenuDolabim.Size = new Size(224, 71);
            btnMenuDolabim.TabIndex = 1;
            btnMenuDolabim.Text = "Dolabım";
            btnMenuDolabim.UseVisualStyleBackColor = false;
            // 
            // panelAna
            // 
            panelAna.BackColor = Color.OldLace;
            panelAna.Controls.Add(flpUrunler);
            panelAna.Controls.Add(lblSonucSayisi);
            panelAna.Controls.Add(panelKategoriler);
            panelAna.Controls.Add(panelUst);
            panelAna.Location = new Point(363, 1);
            panelAna.Name = "panelAna";
            panelAna.Size = new Size(1079, 783);
            panelAna.TabIndex = 1;
            // 
            // flpUrunler
            // 
            flpUrunler.AutoScroll = true;
            flpUrunler.BackColor = Color.OldLace;
            flpUrunler.Location = new Point(20, 174);
            flpUrunler.Name = "flpUrunler";
            flpUrunler.Padding = new Padding(0, 4, 0, 16);
            flpUrunler.Size = new Size(1038, 590);
            flpUrunler.TabIndex = 2;
            // 
            // lblSonucSayisi
            // 
            lblSonucSayisi.AutoSize = true;
            lblSonucSayisi.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 162);
            lblSonucSayisi.ForeColor = Color.DimGray;
            lblSonucSayisi.Location = new Point(22, 142);
            lblSonucSayisi.Name = "lblSonucSayisi";
            lblSonucSayisi.Size = new Size(166, 25);
            lblSonucSayisi.TabIndex = 3;
            lblSonucSayisi.Text = "0 parça listeleniyor";
            // 
            // panelKategoriler
            // 
            panelKategoriler.BackColor = Color.OldLace;
            panelKategoriler.Controls.Add(btnKatTumu);
            panelKategoriler.Controls.Add(btnKatUst);
            panelKategoriler.Controls.Add(btnKatAlt);
            panelKategoriler.Controls.Add(btnKatDis);
            panelKategoriler.Controls.Add(btnKatAyakkabi);
            panelKategoriler.Controls.Add(btnKatAksesuar);
            panelKategoriler.Location = new Point(20, 82);
            panelKategoriler.Name = "panelKategoriler";
            panelKategoriler.Size = new Size(1030, 52);
            panelKategoriler.TabIndex = 1;
            // 
            // btnKatTumu
            // 
            btnKatTumu.BackColor = Color.Maroon;
            btnKatTumu.FlatStyle = FlatStyle.Flat;
            btnKatTumu.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKatTumu.ForeColor = Color.White;
            btnKatTumu.Location = new Point(0, 6);
            btnKatTumu.Name = "btnKatTumu";
            btnKatTumu.Size = new Size(115, 38);
            btnKatTumu.TabIndex = 0;
            btnKatTumu.Tag = "Tümü";
            btnKatTumu.Text = "Tümü";
            btnKatTumu.UseVisualStyleBackColor = false;
            // 
            // btnKatUst
            // 
            btnKatUst.BackColor = Color.MistyRose;
            btnKatUst.FlatStyle = FlatStyle.Flat;
            btnKatUst.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKatUst.ForeColor = Color.Maroon;
            btnKatUst.Location = new Point(127, 6);
            btnKatUst.Name = "btnKatUst";
            btnKatUst.Size = new Size(135, 38);
            btnKatUst.TabIndex = 1;
            btnKatUst.Tag = "Üst Giyim";
            btnKatUst.Text = "Üst Giyim";
            btnKatUst.UseVisualStyleBackColor = false;
            // 
            // btnKatAlt
            // 
            btnKatAlt.BackColor = Color.MistyRose;
            btnKatAlt.FlatStyle = FlatStyle.Flat;
            btnKatAlt.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKatAlt.ForeColor = Color.Maroon;
            btnKatAlt.Location = new Point(274, 6);
            btnKatAlt.Name = "btnKatAlt";
            btnKatAlt.Size = new Size(135, 38);
            btnKatAlt.TabIndex = 2;
            btnKatAlt.Tag = "Alt Giyim";
            btnKatAlt.Text = "Alt Giyim";
            btnKatAlt.UseVisualStyleBackColor = false;
            // 
            // btnKatDis
            // 
            btnKatDis.BackColor = Color.MistyRose;
            btnKatDis.FlatStyle = FlatStyle.Flat;
            btnKatDis.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKatDis.ForeColor = Color.Maroon;
            btnKatDis.Location = new Point(421, 6);
            btnKatDis.Name = "btnKatDis";
            btnKatDis.Size = new Size(135, 38);
            btnKatDis.TabIndex = 3;
            btnKatDis.Tag = "Dış Giyim";
            btnKatDis.Text = "Dış Giyim";
            btnKatDis.UseVisualStyleBackColor = false;
            // 
            // btnKatAyakkabi
            // 
            btnKatAyakkabi.BackColor = Color.MistyRose;
            btnKatAyakkabi.FlatStyle = FlatStyle.Flat;
            btnKatAyakkabi.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKatAyakkabi.ForeColor = Color.Maroon;
            btnKatAyakkabi.Location = new Point(562, 6);
            btnKatAyakkabi.Name = "btnKatAyakkabi";
            btnKatAyakkabi.Size = new Size(135, 38);
            btnKatAyakkabi.TabIndex = 4;
            btnKatAyakkabi.Tag = "Ayakkabı";
            btnKatAyakkabi.Text = "Ayakkabı";
            btnKatAyakkabi.UseVisualStyleBackColor = false;
            // 
            // btnKatAksesuar
            // 
            btnKatAksesuar.BackColor = Color.MistyRose;
            btnKatAksesuar.FlatStyle = FlatStyle.Flat;
            btnKatAksesuar.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKatAksesuar.ForeColor = Color.Maroon;
            btnKatAksesuar.Location = new Point(715, 6);
            btnKatAksesuar.Name = "btnKatAksesuar";
            btnKatAksesuar.Size = new Size(135, 38);
            btnKatAksesuar.TabIndex = 5;
            btnKatAksesuar.Tag = "Aksesuar";
            btnKatAksesuar.Text = "Aksesuar";
            btnKatAksesuar.UseVisualStyleBackColor = false;
            // 
            // panelUst
            // 
            panelUst.BackColor = Color.OldLace;
            panelUst.Controls.Add(lblBaslik);
            panelUst.Controls.Add(btnKiyafetEkle);
            panelUst.Location = new Point(3, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(1076, 76);
            panelUst.TabIndex = 0;
            // 
            // lblBaslik
            // 
            lblBaslik.AutoSize = true;
            lblBaslik.Font = new System.Drawing.Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Maroon;
            lblBaslik.Location = new Point(20, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Size = new Size(210, 41);
            lblBaslik.TabIndex = 0;
            lblBaslik.Text = "DOLABIM";
            // 
            // btnKiyafetEkle
            // 
            btnKiyafetEkle.BackColor = Color.Maroon;
            btnKiyafetEkle.FlatStyle = FlatStyle.Flat;
            btnKiyafetEkle.Font = new System.Drawing.Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKiyafetEkle.ForeColor = Color.White;
            btnKiyafetEkle.Location = new Point(880, 18);
            btnKiyafetEkle.Name = "btnKiyafetEkle";
            btnKiyafetEkle.Size = new Size(165, 40);
            btnKiyafetEkle.TabIndex = 1;
            btnKiyafetEkle.Text = "+ Kıyafet Ekle";
            btnKiyafetEkle.UseVisualStyleBackColor = false;
            btnKiyafetEkle.Click += BtnKiyafetEkle_Click;
            // 
            // dolabım
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(1446, 783);
            Controls.Add(panelAna);
            Controls.Add(panelMenu);
            Name = "dolabım";
            Text = "ReWear - Dolabım";
            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelAna.ResumeLayout(false);
            panelAna.PerformLayout();
            panelKategoriler.ResumeLayout(false);
            panelUst.ResumeLayout(false);
            panelUst.PerformLayout();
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
        private Button btnKiyafetEkle;
        private Panel panelKategoriler;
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