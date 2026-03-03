using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace SistemParkirPerusahaan
{
    public partial class frmKaryawan : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemParkirPerusahaan.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmKaryawan()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
            kosong();
            nonaktif();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_karyawan",koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNama.Enabled = false;
            txtTelepon.Enabled = false;
            cmbTglLahir.Enabled = false;
            groupBox1.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnBatal.Enabled = false;
            btnHapus.Enabled = false;
            btnKeluar.Enabled = true;
        }

        private void aktif()
        {
            txtNama.Enabled = true;
            txtTelepon.Enabled = true;
            cmbTglLahir.Enabled = true;
            groupBox1.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnBatal.Enabled = true;
            btnHapus.Enabled = true;
            btnKeluar.Enabled = true;
        }


        private void kosong()
        {
            txtCari.Clear();
            txtNama.Clear();
            txtTelepon.Clear();
            cmbTglLahir.Value = DateTime.Today;
            rbL.Checked = false;
            rbP.Checked = false;
        }

        private void cari()
        {
            String sql;
            if(cmbCari.Text == "ID Karyawan")
            {
                sql = "select * from t_karyawan where id_karyawan like '%" + txtCari.Text + "%'";
            }else if (cmbCari.Text == "Nama Karyawan")
            {
                sql = "select * from t_karyawan where nama_karyawan like '%" + txtCari.Text + "%'";
            }else
            {
                sql = "select * from t_karyawan where telepon like '%" + txtCari.Text + "%'";
            }

            SqlDataAdapter DA = new SqlDataAdapter(sql, koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void ambildata()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            txtID.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtNama.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            cmbTglLahir.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            if (dgvTampil.Rows[row].Cells[3].Value.ToString() == "L"){
                rbL.Checked = true;
            } else
            {
                rbP.Checked = true;
            }
            txtTelepon.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();
        }

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_karyawan order by id_karyawan desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();
            if (rs.HasRows)
            {
                String kode = rs["id_karyawan"].ToString();
                int valuekode = int.Parse(kode.Substring(2,3));
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtID.Text = "KR00" + kodefix;
                } else if(kodefix.Length == 2)
                {
                    txtID.Text = "KR0" + kodefix;
                } else if (kodefix.Length == 3)
                {
                    txtID.Text = "KR" + kodefix;
                }   
            }
            else
            {
                txtID.Text = "KR001";
            }
            rs.Close();
            cmd.Dispose();
            txtNama.Focus();
            koneksi.Close();

        }

        private void simpan()
        {
            koneksi.Open();
            String jk;
            if(rbL.Checked)
            {
                jk = "L";
            }else
            {
                jk = "P";
            }
            cmd = new SqlCommand("insert into t_karyawan values ('" + txtID.Text + "','" + txtNama.Text + "','" +
                                 Convert.ToDateTime(cmbTglLahir.Text).ToString("yyyy-MM-dd") + "','" + jk + "','" +
                                 txtTelepon.Text + "')", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan","Informasi",MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ubah()
        {
            koneksi.Open();
            String jk;
            if (rbL.Checked)
            {
                jk = "L";
            }
            else
            {
                jk = "P";
            }
            cmd = new SqlCommand("update t_karyawan set nama_karyawan = '" + txtNama.Text +
                                 "', tgl_lahir = '" + Convert.ToDateTime(cmbTglLahir.Text).ToString("yyyy-MM-dd") +
                                 "', jenis_kelamin = '" + jk +
                                 "', telepon = '" + txtTelepon.Text + 
                                 "' where id_karyawan = '" + txtID.Text + "'",koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_karyawan where id_karyawan ='" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtPengguna_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtPaswword_TextChanged(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void label3_Click(object sender, EventArgs e)
        {

        }

        private void label6_Click(object sender, EventArgs e)
        {

        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            aktif();
            kodeotomatis();
            btnUbah.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if(txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu","Warning",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }else if(txtNama.Text == "")
            {
                MessageBox.Show("Nama mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }else if (txtTelepon.Text == "")
            {
                MessageBox.Show("No Telepon mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult tanya = MessageBox.Show("Apakah anda yakin akan menambahkan data ?", "Tambah data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if(tanya == DialogResult.Yes)
                {
                    simpan();
                    kosong();
                    nonaktif();
                }
                tampilkandata();
            }
        }

        private void btnUbah_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Apakah anda yakin akan mengubah data ?", "Ubah data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (tanya == DialogResult.Yes)
            {
                ubah();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkandata();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            DialogResult tanya = MessageBox.Show("Apakah anda yakin akan menghapus data ?", "Hapus data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (tanya == DialogResult.Yes)
            {
                hapus();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void txtTelepon_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
            }
        }

        private void frmKaryawan_Load(object sender, EventArgs e)
        {
            
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label5_Click(object sender, EventArgs e)
        {

        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void txtTelepon_TextChanged(object sender, EventArgs e)
        {

        }

        private void cmbTglLahir_ValueChanged(object sender, EventArgs e)
        {

        }

        private void rbP_CheckedChanged(object sender, EventArgs e)
        {

        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void cmbCari_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ambildata();
            aktif();
            btnSimpan.Enabled = false;
        }
    }
}
