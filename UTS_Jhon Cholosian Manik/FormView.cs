using System;
using System.Drawing;
using System.Windows.Forms;

namespace UTS_Jhon_Cholosian_Manik
{
    public partial class FormView : Form
    {
        public FormView()
        {
            InitializeComponent();
        }

        public FormView(string nama, string jenis, Image foto) : this()
        {
            lblNama.Text = "Nama: " + (nama ?? "");
            lblJenis.Text = "Jenis Anggota: " + (jenis ?? "");

            rdbBiasaView.Visible = false;
            rdbPremiumView.Visible = false;
            rdbVipView.Visible = false;

            if (jenis == "Biasa")
            {
                rdbBiasaView.Visible = true;
                rdbBiasaView.Checked = true;
            }
            else if (jenis == "Premium")
            {
                rdbPremiumView.Visible = true;
                rdbPremiumView.Checked = true;
            }
            else if (jenis == "VIP")
            {
                rdbVipView.Visible = true;
                rdbVipView.Checked = true;
            }

            if (foto != null)
            {
                picView.Image = foto;
                picView.SizeMode = PictureBoxSizeMode.StretchImage;
            }
            else
            {
                picView.Image = null;
            }
        }

        private void FormView_Load(object sender, EventArgs e)
        {

        }

        private void btnClear_Click(object sender, EventArgs e)
        {
            lblNama.Text = "Nama:";
            lblJenis.Text = "Jenis Anggota:";
            rdbBiasaView.Checked = false;
            rdbPremiumView.Checked = false;
            rdbVipView.Checked = false;

            rdbBiasaView.Visible = true;
            rdbPremiumView.Visible = true;
            rdbVipView.Visible = true;

            picView.Image = null;
        }

        private void btnBack_Click(object sender, EventArgs e)
        {
            FormDaftar daftar = new FormDaftar();
            daftar.Show();
            this.Close();
        }

        private void picView_Click(object sender, EventArgs e)
        {
         
        }
    }
}
