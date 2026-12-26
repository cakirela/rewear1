using System.Drawing;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace anasayfa
{
    partial class KombinYaratForm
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
            btnSurprizKombin = new Button();
            panelOlustur = new Panel();
            lblOlusturBaslik = new Label();
            lblAnaParca = new Label();
            cmbAnaParca = new ComboBox();
            btnKalaniniOner = new Button();
            lblAyrac = new Label();
            lblUstGiyim = new Label();
            cmbUst = new ComboBox();
            lblAltGiyim = new Label();
            cmbAlt = new ComboBox();
            lblDisGiyim = new Label();
            cmbDis = new ComboBox();
            lblAyakkabi = new Label();
            cmbAyakkabi = new ComboBox();
            lblAksesuar = new Label();
            cmbAksesuar = new ComboBox();
            lblKombinAdi = new Label();
            txtKombinAdi = new TextBox();
            btnFavoriyeEkle = new Button();
            btnTemizle = new Button();
            panelOnizleme = new Panel();
            lblOnizlemeBaslik = new Label();
            lblOnizlemeDurum = new Label();
            flpSeciliParcalar = new FlowLayoutPanel();
            panelFavoriler = new Panel();
            lblFavoriBaslik = new Label();
            flpFavoriler = new FlowLayoutPanel();

            panelMenu.SuspendLayout();
            panelAna.SuspendLayout();
            panelUst.SuspendLayout();
            panelOlustur.SuspendLayout();
            panelOnizleme.SuspendLayout();
            panelFavoriler.SuspendLayout();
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

            btnMenuKombin.BackColor = Color.Maroon;
            btnMenuKombin.FlatStyle = FlatStyle.Flat;
            btnMenuKombin.ForeColor = Color.White;
            btnMenuKombin.Location = new Point(31, 237);
            btnMenuKombin.Name = "btnMenuKombin";
            btnMenuKombin.Size = new Size(224, 71);
            btnMenuKombin.TabIndex = 2;
            btnMenuKombin.Text = "Kombin Yarat";
            btnMenuKombin.UseVisualStyleBackColor = false;

            btnMenuMarket.BackColor = Color.MistyRose;
            btnMenuMarket.FlatStyle = FlatStyle.Flat;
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
            panelAna.Controls.Add(panelFavoriler);
            panelAna.Controls.Add(panelOnizleme);
            panelAna.Controls.Add(panelOlustur);
            panelAna.Controls.Add(panelUst);
            panelAna.Location = new Point(363, 1);
            panelAna.Name = "panelAna";
            panelAna.Size = new Size(1079, 783);
            panelAna.TabIndex = 1;

            panelUst.BackColor = Color.OldLace;
            panelUst.Controls.Add(lblBaslik);
            panelUst.Controls.Add(btnSurprizKombin);
            panelUst.Location = new Point(3, 0);
            panelUst.Name = "panelUst";
            panelUst.Size = new Size(1076, 76);
            panelUst.TabIndex = 0;

            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Maroon;
            lblBaslik.Location = new Point(20, 20);
            lblBaslik.Name = "lblBaslik";
            lblBaslik.Text = "KOMBİN YARAT";

            btnSurprizKombin.BackColor = Color.Maroon;
            btnSurprizKombin.FlatStyle = FlatStyle.Flat;
            btnSurprizKombin.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSurprizKombin.ForeColor = Color.White;
            btnSurprizKombin.Location = new Point(845, 18);
            btnSurprizKombin.Name = "btnSurprizKombin";
            btnSurprizKombin.Size = new Size(210, 40);
            btnSurprizKombin.TabIndex = 1;
            btnSurprizKombin.Text = "✨ Bana Kombin Öner";
            btnSurprizKombin.UseVisualStyleBackColor = false;

            panelOlustur.BackColor = Color.White;
            panelOlustur.BorderStyle = BorderStyle.FixedSingle;
            panelOlustur.Controls.Add(lblOlusturBaslik);
            panelOlustur.Controls.Add(lblAnaParca);
            panelOlustur.Controls.Add(cmbAnaParca);
            panelOlustur.Controls.Add(btnKalaniniOner);
            panelOlustur.Controls.Add(lblAyrac);
            panelOlustur.Controls.Add(lblUstGiyim);
            panelOlustur.Controls.Add(cmbUst);
            panelOlustur.Controls.Add(lblAltGiyim);
            panelOlustur.Controls.Add(cmbAlt);
            panelOlustur.Controls.Add(lblDisGiyim);
            panelOlustur.Controls.Add(cmbDis);
            panelOlustur.Controls.Add(lblAyakkabi);
            panelOlustur.Controls.Add(cmbAyakkabi);
            panelOlustur.Controls.Add(lblAksesuar);
            panelOlustur.Controls.Add(cmbAksesuar);
            panelOlustur.Controls.Add(lblKombinAdi);
            panelOlustur.Controls.Add(txtKombinAdi);
            panelOlustur.Controls.Add(btnFavoriyeEkle);
            panelOlustur.Controls.Add(btnTemizle);
            panelOlustur.Location = new Point(20, 88);
            panelOlustur.Name = "panelOlustur";
            panelOlustur.Size = new Size(365, 672);
            panelOlustur.TabIndex = 1;

            lblOlusturBaslik.AutoSize = true;
            lblOlusturBaslik.Font = new Font("Georgia", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOlusturBaslik.ForeColor = Color.Maroon;
            lblOlusturBaslik.Location = new Point(16, 16);
            lblOlusturBaslik.Text = "Parça Seç & Oluştur";

            lblAnaParca.AutoSize = true;
            lblAnaParca.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblAnaParca.ForeColor = Color.Maroon;
            lblAnaParca.Location = new Point(16, 54);
            lblAnaParca.Text = "Bunu Giymek İstiyorum (Ana Parça)";

            cmbAnaParca.BackColor = Color.MistyRose;
            cmbAnaParca.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAnaParca.Font = new Font("Segoe UI", 9.5F);
            cmbAnaParca.Location = new Point(16, 78);
            cmbAnaParca.Name = "cmbAnaParca";
            cmbAnaParca.Size = new Size(330, 32);

            btnKalaniniOner.BackColor = Color.MistyRose;
            btnKalaniniOner.FlatStyle = FlatStyle.Flat;
            btnKalaniniOner.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnKalaniniOner.ForeColor = Color.Maroon;
            btnKalaniniOner.Location = new Point(16, 118);
            btnKalaniniOner.Name = "btnKalaniniOner";
            btnKalaniniOner.Size = new Size(330, 38);
            btnKalaniniOner.Text = "Kalanını Dolabımdan Öner";
            btnKalaniniOner.UseVisualStyleBackColor = false;

            lblAyrac.BackColor = Color.MistyRose;
            lblAyrac.Location = new Point(16, 170);
            lblAyrac.Size = new Size(330, 2);

            lblUstGiyim.AutoSize = true;
            lblUstGiyim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblUstGiyim.ForeColor = Color.FromArgb(64, 40, 40);
            lblUstGiyim.Location = new Point(16, 186);
            lblUstGiyim.Text = "Üst Giyim";

            cmbUst.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbUst.Font = new Font("Segoe UI", 9.5F);
            cmbUst.Location = new Point(16, 210);
            cmbUst.Size = new Size(330, 32);

            lblAltGiyim.AutoSize = true;
            lblAltGiyim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAltGiyim.ForeColor = Color.FromArgb(64, 40, 40);
            lblAltGiyim.Location = new Point(16, 250);
            lblAltGiyim.Text = "Alt Giyim";

            cmbAlt.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAlt.Font = new Font("Segoe UI", 9.5F);
            cmbAlt.Location = new Point(16, 274);
            cmbAlt.Size = new Size(330, 32);

            lblDisGiyim.AutoSize = true;
            lblDisGiyim.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblDisGiyim.ForeColor = Color.FromArgb(64, 40, 40);
            lblDisGiyim.Location = new Point(16, 314);
            lblDisGiyim.Text = "Dış Giyim";

            cmbDis.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbDis.Font = new Font("Segoe UI", 9.5F);
            cmbDis.Location = new Point(16, 338);
            cmbDis.Size = new Size(330, 32);

            lblAyakkabi.AutoSize = true;
            lblAyakkabi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAyakkabi.ForeColor = Color.FromArgb(64, 40, 40);
            lblAyakkabi.Location = new Point(16, 378);
            lblAyakkabi.Text = "Ayakkabı";

            cmbAyakkabi.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAyakkabi.Font = new Font("Segoe UI", 9.5F);
            cmbAyakkabi.Location = new Point(16, 402);
            cmbAyakkabi.Size = new Size(330, 32);

            lblAksesuar.AutoSize = true;
            lblAksesuar.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblAksesuar.ForeColor = Color.FromArgb(64, 40, 40);
            lblAksesuar.Location = new Point(16, 442);
            lblAksesuar.Text = "Aksesuar";

            cmbAksesuar.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbAksesuar.Font = new Font("Segoe UI", 9.5F);
            cmbAksesuar.Location = new Point(16, 466);
            cmbAksesuar.Size = new Size(330, 32);

            lblKombinAdi.AutoSize = true;
            lblKombinAdi.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
            lblKombinAdi.ForeColor = Color.Maroon;
            lblKombinAdi.Location = new Point(16, 512);
            lblKombinAdi.Text = "Kombin Adı";

            txtKombinAdi.BackColor = Color.WhiteSmoke;
            txtKombinAdi.BorderStyle = BorderStyle.FixedSingle;
            txtKombinAdi.Font = new Font("Segoe UI", 9.5F);
            txtKombinAdi.Location = new Point(16, 536);
            txtKombinAdi.PlaceholderText = "Örn: Kampüs Kahve Kombini";
            txtKombinAdi.Size = new Size(330, 32);

            btnFavoriyeEkle.BackColor = Color.Maroon;
            btnFavoriyeEkle.FlatStyle = FlatStyle.Flat;
            btnFavoriyeEkle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
            btnFavoriyeEkle.ForeColor = Color.White;
            btnFavoriyeEkle.Location = new Point(16, 586);
            btnFavoriyeEkle.Size = new Size(216, 44);
            btnFavoriyeEkle.Text = "♥ Favorilere Ekle";
            btnFavoriyeEkle.UseVisualStyleBackColor = false;

            btnTemizle.BackColor = Color.Cornsilk;
            btnTemizle.FlatStyle = FlatStyle.Flat;
            btnTemizle.Font = new Font("Segoe UI", 9F);
            btnTemizle.ForeColor = Color.Maroon;
            btnTemizle.Location = new Point(242, 586);
            btnTemizle.Size = new Size(104, 44);
            btnTemizle.Text = "Temizle";
            btnTemizle.UseVisualStyleBackColor = false;

            panelOnizleme.BackColor = Color.White;
            panelOnizleme.BorderStyle = BorderStyle.FixedSingle;
            panelOnizleme.Controls.Add(lblOnizlemeBaslik);
            panelOnizleme.Controls.Add(lblOnizlemeDurum);
            panelOnizleme.Controls.Add(flpSeciliParcalar);
            panelOnizleme.Location = new Point(405, 88);
            panelOnizleme.Name = "panelOnizleme";
            panelOnizleme.Size = new Size(650, 326);
            panelOnizleme.TabIndex = 2;

            lblOnizlemeBaslik.AutoSize = true;
            lblOnizlemeBaslik.Font = new Font("Georgia", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblOnizlemeBaslik.ForeColor = Color.Maroon;
            lblOnizlemeBaslik.Location = new Point(18, 16);
            lblOnizlemeBaslik.Text = "Oluşturulan Kombin";

            lblOnizlemeDurum.AutoSize = true;
            lblOnizlemeDurum.Font = new Font("Segoe UI", 9F, FontStyle.Italic);
            lblOnizlemeDurum.ForeColor = Color.DimGray;
            lblOnizlemeDurum.Location = new Point(20, 46);
            lblOnizlemeDurum.Text = "Sol taraftan parça seç veya öneri butonuna tıkla.";

            flpSeciliParcalar.AutoScroll = true;
            flpSeciliParcalar.BackColor = Color.White;
            flpSeciliParcalar.Location = new Point(16, 74);
            flpSeciliParcalar.Size = new Size(616, 236);

            panelFavoriler.BackColor = Color.White;
            panelFavoriler.BorderStyle = BorderStyle.FixedSingle;
            panelFavoriler.Controls.Add(lblFavoriBaslik);
            panelFavoriler.Controls.Add(flpFavoriler);
            panelFavoriler.Location = new Point(405, 434);
            panelFavoriler.Name = "panelFavoriler";
            panelFavoriler.Size = new Size(650, 326);
            panelFavoriler.TabIndex = 3;

            lblFavoriBaslik.AutoSize = true;
            lblFavoriBaslik.Font = new Font("Georgia", 12.5F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblFavoriBaslik.ForeColor = Color.Maroon;
            lblFavoriBaslik.Location = new Point(18, 16);
            lblFavoriBaslik.Text = "♥ Favori Kombinlerim";

            flpFavoriler.AutoScroll = true;
            flpFavoriler.BackColor = Color.White;
            flpFavoriler.Location = new Point(16, 56);
            flpFavoriler.Size = new Size(616, 254);

            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(1446, 783);
            Controls.Add(panelAna);
            Controls.Add(panelMenu);
            Name = "KombinYaratForm";
            Text = "ReWear - Kombin Yarat";

            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelAna.ResumeLayout(false);
            panelUst.ResumeLayout(false);
            panelUst.PerformLayout();
            panelOlustur.ResumeLayout(false);
            panelOlustur.PerformLayout();
            panelOnizleme.ResumeLayout(false);
            panelOnizleme.PerformLayout();
            panelFavoriler.ResumeLayout(false);
            panelFavoriler.PerformLayout();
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
        private Button btnSurprizKombin;
        private Panel panelOlustur;
        private Label lblOlusturBaslik;
        private Label lblAnaParca;
        private ComboBox cmbAnaParca;
        private Button btnKalaniniOner;
        private Label lblAyrac;
        private Label lblUstGiyim;
        private ComboBox cmbUst;
        private Label lblAltGiyim;
        private ComboBox cmbAlt;
        private Label lblDisGiyim;
        private ComboBox cmbDis;
        private Label lblAyakkabi;
        private ComboBox cmbAyakkabi;
        private Label lblAksesuar;
        private ComboBox cmbAksesuar;
        private Label lblKombinAdi;
        private TextBox txtKombinAdi;
        private Button btnFavoriyeEkle;
        private Button btnTemizle;
        private Panel panelOnizleme;
        private Label lblOnizlemeBaslik;
        private Label lblOnizlemeDurum;
        private FlowLayoutPanel flpSeciliParcalar;
        private Panel panelFavoriler;
        private Label lblFavoriBaslik;
        private FlowLayoutPanel flpFavoriler;
    }
}