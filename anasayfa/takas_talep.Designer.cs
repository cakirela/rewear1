using System.Xml.Linq;
using static System.Net.Mime.MediaTypeNames;
using Font = System.Drawing.Font;

namespace anasayfa
{
    partial class takas_talep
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
            btnMenuDolabim = new Button();
            btnMenuKombin = new Button();
            btnMenuMarket = new Button();
            btnMenuTakas = new Button();
            btnMenuProfil = new Button();
            panelAna = new Panel();
            panelUst = new Panel();
            lblBaslik = new Label();
            lblOzet = new Label();
            panelSekmeler = new Panel();
            btnSekmeGelen = new Button();
            btnSekmeGiden = new Button();
            flpTalepler = new FlowLayoutPanel();

            panelMenu.SuspendLayout();
            panelAna.SuspendLayout();
            panelUst.SuspendLayout();
            panelSekmeler.SuspendLayout();
            SuspendLayout();

            // 
            // panelMenu (Sol Menü)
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

            lblLogo.AutoSize = true;
            lblLogo.Font = new Font("Showcard Gothic", 16F, FontStyle.Bold, GraphicsUnit.Point, 0);
            lblLogo.ForeColor = Color.LightPink;
            lblLogo.Location = new Point(31, 30);
            lblLogo.Text = "ReWear";

            btnMenuDolabim.BackColor = Color.MistyRose;
            btnMenuDolabim.FlatStyle = FlatStyle.Flat;
            btnMenuDolabim.Location = new Point(31, 130);
            btnMenuDolabim.Size = new Size(224, 71);
            btnMenuDolabim.Text = "Dolabım";
            btnMenuDolabim.UseVisualStyleBackColor = false;

            btnMenuKombin.BackColor = Color.MistyRose;
            btnMenuKombin.FlatStyle = FlatStyle.Flat;
            btnMenuKombin.Location = new Point(31, 237);
            btnMenuKombin.Size = new Size(224, 71);
            btnMenuKombin.Text = "Kombin Yarat";
            btnMenuKombin.UseVisualStyleBackColor = false;

            btnMenuMarket.BackColor = Color.MistyRose;
            btnMenuMarket.FlatStyle = FlatStyle.Flat;
            btnMenuMarket.Location = new Point(31, 341);
            btnMenuMarket.Size = new Size(224, 71);
            btnMenuMarket.Text = "ReWear Market";
            btnMenuMarket.UseVisualStyleBackColor = false;

            btnMenuTakas.BackColor = Color.Maroon;
            btnMenuTakas.FlatStyle = FlatStyle.Flat;
            btnMenuTakas.ForeColor = Color.White;
            btnMenuTakas.Location = new Point(31, 457);
            btnMenuTakas.Size = new Size(224, 71);
            btnMenuTakas.Text = "Takas Talepleri";
            btnMenuTakas.UseVisualStyleBackColor = false;

            btnMenuProfil.BackColor = Color.MistyRose;
            btnMenuProfil.FlatStyle = FlatStyle.Flat;
            btnMenuProfil.Location = new Point(31, 551);
            btnMenuProfil.Size = new Size(224, 71);
            btnMenuProfil.Text = "Profilim";
            btnMenuProfil.UseVisualStyleBackColor = false;

            // 
            // panelAna
            // 
            panelAna.BackColor = Color.OldLace;
            panelAna.Controls.Add(flpTalepler);
            panelAna.Controls.Add(panelSekmeler);
            panelAna.Controls.Add(panelUst);
            panelAna.Location = new Point(363, 1);
            panelAna.Name = "panelAna";
            panelAna.Size = new Size(1079, 783);
            panelAna.TabIndex = 1;

            // 
            // panelUst
            // 
            panelUst.BackColor = Color.OldLace;
            panelUst.Controls.Add(lblBaslik);
            panelUst.Controls.Add(lblOzet);
            panelUst.Location = new Point(3, 0);
            panelUst.Size = new Size(1076, 84);

            lblBaslik.AutoSize = true;
            lblBaslik.Font = new Font("Georgia", 18F, FontStyle.Bold, GraphicsUnit.Point, 162);
            lblBaslik.ForeColor = Color.Maroon;
            lblBaslik.Location = new Point(22, 18);
            lblBaslik.Text = "TAKAS TALEPLERİ";

            lblOzet.AutoSize = true;
            lblOzet.Font = new Font("Segoe UI", 9.5F, FontStyle.Italic, GraphicsUnit.Point, 162);
            lblOzet.ForeColor = Color.DimGray;
            lblOzet.Location = new Point(24, 54);
            lblOzet.Text = "Gelen teklifleri değerlendir veya gönderdiğin takasların durumunu takip et.";

            // 
            // panelSekmeler
            // 
            panelSekmeler.BackColor = Color.OldLace;
            panelSekmeler.Controls.Add(btnSekmeGelen);
            panelSekmeler.Controls.Add(btnSekmeGiden);
            panelSekmeler.Location = new Point(22, 96);
            panelSekmeler.Size = new Size(1031, 52);

            btnSekmeGelen.BackColor = Color.Maroon;
            btnSekmeGelen.FlatStyle = FlatStyle.Flat;
            btnSekmeGelen.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSekmeGelen.ForeColor = Color.White;
            btnSekmeGelen.Location = new Point(0, 4);
            btnSekmeGelen.Size = new Size(250, 44);
            btnSekmeGelen.Text = "Gelen Teklifler";
            btnSekmeGelen.UseVisualStyleBackColor = false;

            btnSekmeGiden.BackColor = Color.MistyRose;
            btnSekmeGiden.FlatStyle = FlatStyle.Flat;
            btnSekmeGiden.Font = new Font("Segoe UI", 10F, FontStyle.Bold, GraphicsUnit.Point, 162);
            btnSekmeGiden.ForeColor = Color.Maroon;
            btnSekmeGiden.Location = new Point(264, 4);
            btnSekmeGiden.Size = new Size(250, 44);
            btnSekmeGiden.Text = "Gönderdiğim Talepler";
            btnSekmeGiden.UseVisualStyleBackColor = false;

            // 
            // flpTalepler
            // 
            flpTalepler.AutoScroll = true;
            flpTalepler.BackColor = Color.OldLace;
            flpTalepler.Location = new Point(22, 162);
            flpTalepler.Size = new Size(1035, 600);

            // 
            // TakasTalepleriForm
            // 
            AutoScaleDimensions = new SizeF(10F, 25F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.OldLace;
            ClientSize = new Size(1446, 783);
            Controls.Add(panelAna);
            Controls.Add(panelMenu);
            Name = "TakasTalepleriForm";
            Text = "ReWear - Takas Talepleri";

            panelMenu.ResumeLayout(false);
            panelMenu.PerformLayout();
            panelAna.ResumeLayout(false);
            panelUst.ResumeLayout(false);
            panelUst.PerformLayout();
            panelSekmeler.ResumeLayout(false);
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
        private Label lblOzet;
        private Panel panelSekmeler;
        private Button btnSekmeGelen;
        private Button btnSekmeGiden;
        private FlowLayoutPanel flpTalepler;
    }
}