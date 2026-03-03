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
    public partial class frmKendaraan : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemParkirPerusahaan.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmKendaraan()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
            kosong();
            nonaktif();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_jenis_kendaraan", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNama.Enabled = false;
            txtBiayaA.Enabled = false;
            txtBiayaT.Enabled = false;
            txtDenda.Enabled = false;
            txtKarcisHilang.Enabled = false;
            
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
            txtBiayaA.Enabled = true;
            txtBiayaT.Enabled = true;
            txtDenda.Enabled = true;
            txtKarcisHilang.Enabled = true;

            btnTambah.Enabled = false;
            btnSimpan.Enabled = true;
            btnUbah.Enabled = true;
            btnBatal.Enabled = true;
            btnHapus.Enabled = true;
            btnKeluar.Enabled = true;
        }


        private void kosong()
        {
            txtID.Clear();
            txtNama.Clear();
            txtBiayaA.Clear();
            txtBiayaT.Clear();
            txtDenda.Clear();
            txtKarcisHilang.Clear();
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID Kendaraan")
            {
                sql = "select * from t_jenis_kendaraan where id_kendaraan like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from t_jenis_kendaraan where nama_kendaraan like '%" + txtCari.Text + "%'";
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
            txtBiayaA.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            txtBiayaT.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            txtDenda.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();
            txtKarcisHilang.Text = dgvTampil.Rows[row].Cells[5].Value.ToString();
        }

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_jenis_kendaraan order by id_jenis_kendaraan desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();
            if (rs.HasRows)
            {
                String kode = rs["id_jenis_kendaraan"].ToString();
                int valuekode = int.Parse(kode.Substring(2,3));
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtID.Text = "JN00" + kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtID.Text = "JN0" + kodefix;
                }
                else if (kodefix.Length == 3)
                {
                    txtID.Text = "JN" + kodefix;
                }
            }
            else
            {
                txtID.Text = "JN001";
            }
            rs.Close();
            cmd.Dispose();
            txtNama.Focus();
            koneksi.Close();

        }

        private void simpan()
        {


            koneksi.Open();
            cmd = new SqlCommand("insert into t_jenis_kendaraan values ('" + txtID.Text + "','" +
                                      txtNama.Text + "','" + txtBiayaA.Text + "','" +
                                      txtBiayaT.Text + "','" + txtDenda.Text + "','" + txtKarcisHilang.Text + "')", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ubah()
        {
            koneksi.Open();
            cmd = new SqlCommand("update t_jenis_kendaraan set nama_kendaraan = '" + txtNama.Text +
                                 "', biaya_awal = '" + txtBiayaA.Text +
                                 "', biaya_tambahan = '" + txtBiayaT.Text +
                                 "', denda = '" + txtDenda.Text +
                                 "', karcis_hilang = '" + txtKarcisHilang.Text +
                                 "' where id_jenis_kendaraan = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_jenis_kendaraan where id_jenis_kendaraan ='" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }




        private void txtAlamat_TextChanged(object sender, EventArgs e)
        {

        }

        private void txtBiayaA_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(".") > -1))
            {
                e.Handled = true;
            }
        }

        private void txtBiayaT_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(".") > -1))
            {
                e.Handled = true;
            }
        }

        private void txtDenda_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(".") > -1))
            {
                e.Handled = true;
            }
        }

        private void txtKarcisHilang_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;
            }

            if ((e.KeyChar == '.') && ((sender as TextBox).Text.IndexOf(".") > -1))
            {
                e.Handled = true;
            }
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
            if (txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtNama.Text == "")
            {
                MessageBox.Show("Nama Kendaraan mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtBiayaA.Text == "")
            {
                MessageBox.Show("Biaya Awal mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtBiayaT.Text == "")
            {
                MessageBox.Show("Biaya Tambahan mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtDenda.Text == "")
            {
                MessageBox.Show("Denda mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtKarcisHilang.Text == "")
            {
                MessageBox.Show("Karcis Hilang mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult tanya = MessageBox.Show("Yakin data akan disimpan ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
                if (tanya == DialogResult.Yes)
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
            DialogResult tanya = MessageBox.Show("Yakin data akan disimpan ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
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
            DialogResult tanya = MessageBox.Show("Yakin data akan disimpan ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
            if (tanya == DialogResult.Yes)
            {
                hapus();
                kosong();
                nonaktif();
            }
            tampilkandata();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void txtCari_TextChanged(object sender, EventArgs e)
        {
            cari();
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ambildata();
            aktif();
            btnSimpan.Enabled = false;
        }

        private void txtBiayaA_TextChanged(object sender, EventArgs e)
        {
            if(txtBiayaA.Text != null)
            {
                txtBiayaA.Text = string.Format("{0:n0}", double.Parse(txtBiayaA.Text));
            }
            else
            {
                txtBiayaA = null;
            }
        }
    }
}
