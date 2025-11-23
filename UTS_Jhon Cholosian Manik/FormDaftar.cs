namespace UTS_Jhon_Cholosian_Manik
{
    public partial class FormDaftar : Form
    {
        public FormDaftar()
        {
            InitializeComponent();
        }

        private void btnDaftar_Click(object sender, EventArgs e)
        {
            string nama = txtNama.Text;
    string jenis = "";

    if (rdbBiasa.Checked) jenis = "Biasa";
    else if (rdbPremium.Checked) jenis = "Premium";
    else if (rdbVip.Checked) jenis = "VIP";

    FormView view = new FormView(nama, jenis, picFoto?.Image);
    view.Show();
    this.Hide();

        }

        private void btnPilih_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp";
                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    picFoto.Image = Image.FromFile(ofd.FileName);
                    picFoto.SizeMode = PictureBoxSizeMode.StretchImage;
                }
            }
        }
    }
}
