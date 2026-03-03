using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography.X509Certificates;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemParkirPerusahaan
{
    public partial class frmLogin : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemParkirPerusahaan.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmLogin()
        {

            InitializeComponent();

        }

        private void kosong()
        {
            txtPengguna.Clear();
            txtPaswword.Clear();
        }

        private void button1_Click(object sender, EventArgs e)
        {
            if(txtPaswword.Text == "" && txtPengguna.Text == "")
            {
                MessageBox.Show("Mohon Nama Pengguna / Password diisi terlebih dahulu","Warning",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else
            {
                SqlDataAdapter DA = new SqlDataAdapter("select * from t_satpam where pengguna ='" + txtPengguna.Text + "' and sandi = '" +
                                                       txtPaswword.Text + "'",koneksi);
                DataTable DT = new DataTable();
                DA.Fill(DT);
                
                if(DT.Rows.Count > 0)
                {
                    frmMenu frm = new frmMenu();
                    frm.ShowDialog();
                    this.Hide();
                    koneksi.Close();
                }else
                {
                    MessageBox.Show("Kombinasi Nama Pengguna dan Password salah silahkan coba lagi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                    kosong();
                    txtPengguna.Focus();
                    txtPengguna.Clear();
                    txtPaswword.Clear();
                    txtPengguna.Focus();
                }
                koneksi.Close();
            }
        }

        private void txtPengguna_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = (e.KeyChar == (char)Keys.Space);
        }

        private void button3_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
