using System;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using Font = System.Drawing.Font;

namespace anasayfa
{
    public class ReWearBaseForm : Form
    {
        private bool menuBaglandi;

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);

            if (DesignMode)
                return;

            AutoScroll = false;
            StartPosition = FormStartPosition.CenterScreen;

            if (!menuBaglandi)
            {
                menuBaglandi = true;
                MenuyuBagla();
            }
        }

        private void MenuyuBagla()
        {
            ButonBagla("btnMenuDolabim", () => new dolabım());
            ButonBagla("btnMenuKombin", () => new KombinYaratForm());
            ButonBagla("btnMenuMarket", () => new reWear_market());
            ButonBagla("btnMenuTakas", () => new takas_talep());
            ButonBagla("btnMenuProfil", () => new ProfilimForm());
        }

        private void ButonBagla(string buttonName, Func<Form> hedefFabrika)
        {
            var btn = Controls.Find(buttonName, true).FirstOrDefault() as Button;
            if (btn == null)
                return;

            btn.Click -= MenuButton_Click;
            btn.Tag = hedefFabrika;
            btn.Click += MenuButton_Click;
        }

        private void MenuButton_Click(object? sender, EventArgs e)
        {
            if (sender is not Button btn || btn.Tag is not Func<Form> hedefFabrika)
                return;

            Form hedef = hedefFabrika();
            if (hedef.GetType() == this.GetType())
            {
                hedef.Dispose();
                return;
            }

            SayfayaGit(() => hedef);
        }

        protected void SayfayaGit(Func<Form> hedefFabrika)
        {
            Form hedef = hedefFabrika();
            hedef.WindowState = FormWindowState.Normal;
            hedef.StartPosition = FormStartPosition.CenterScreen;
            hedef.FormClosed += (_, _) =>
            {
                if (!IsDisposed)
                {
                    WindowState = FormWindowState.Normal;
                    StartPosition = FormStartPosition.CenterScreen;
                    Show();
                }
            };

            Hide();
            hedef.Show();
        }
    }
}