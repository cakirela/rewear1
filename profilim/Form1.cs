namespace profilim
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnMenuDolabim_Click(object sender, EventArgs e)
        {
            dolabım dolabimFormu = new dolabım();
            dolabimFormu.StartPosition = FormStartPosition.CenterScreen;

            this.Hide();
            dolabimFormu.FormClosed += (_, _) => this.Show();
            dolabimFormu.Show();
        }
    }
}
