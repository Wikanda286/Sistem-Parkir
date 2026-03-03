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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.Button;

namespace SistemParkirPerusahaan
{
    public partial class frmSatpam : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemParkirPerusahaan.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmSatpam()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
            nonaktif();
        }

        String Status;

        private void cvStatus()
        {
            if(cmbAkses.Text == "Admin")
            {
                Status = "0";
            }else
            {
                Status = "1";
            }
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_satpam", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
            cmbAkses.Text = "Admin";
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtNama.Enabled = false;
            txtAlamat.Enabled = false;
            txtPengguna.Enabled = false;
            txtSandi.Enabled = false;
            cmbAkses.Enabled = false;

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
            txtAlamat.Enabled = true;
            txtPengguna.Enabled = true;
            txtSandi.Enabled = true;
            cmbAkses.Enabled = true;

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
            txtAlamat.Clear();
            txtPengguna.Clear();
            txtSandi.Clear();
            cmbAkses.Text = "0";
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID Satpam")
            {
                sql = "select * from t_satpam where id_satpam like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Nama Satpam")
            {
                sql = "select * from t_satpam where nama_satpam like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Alamat")
            {
                sql = "select * from t_satpam where Alamat like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Pengguna")
            {
                sql = "select * from t_satpam where pengguna like '%" + txtCari.Text + "%'";
            }
            else if (cmbCari.Text == "Sandi")
            {
                sql = "select * from t_satpam where Sandi like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from t_satpam where akses like '%" + txtCari.Text + "%'";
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
            txtAlamat.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            txtPengguna.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            txtSandi.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();
            if(dgvTampil.Rows[row].Cells[5].Value.ToString() == "0"){
                cmbAkses.Text = "Admin";
            }else
            {
                cmbAkses.Text = "Satpam";
            }
        }

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_satpam order by id_satpam desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();
            if (rs.HasRows)
            {
                String kode = rs["id_satpam"].ToString();
                int valuekode = int.Parse(kode.Substring(2, 3));
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtID.Text = "ST00" + kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtID.Text = "ST0" + kodefix;
                }
                else if (kodefix.Length == 3)
                {
                    txtID.Text = "ST" + kodefix;
                }
            }
            else
            {
                txtID.Text = "ST001";
            }
            rs.Close();
            cmd.Dispose();
            txtNama.Focus();
            koneksi.Close();

        }

        private void simpan()
        {
            cvStatus();
            koneksi.Open();
            cmd = new SqlCommand("insert into t_satpam values ('" + txtID.Text + "','" + txtNama.Text + "','" +
                                 txtAlamat.Text + "','" + txtPengguna.Text + "','" + txtSandi.Text + "','" + Status + "')", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ubah()
        {
            cvStatus();
            koneksi.Open();
            cmd = new SqlCommand("update t_satpam set nama_satpam = '" + txtNama.Text +
                                 "', alamat = '" + txtAlamat.Text +
                                 "', pengguna = '" + txtPengguna.Text +
                                 "', sandi = '" + txtSandi.Text +
                                 "', akses = '" + Status +
                                 "' where id_satpam = '" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_satpam where id_satpam ='" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void btnTambah_Click(object sender, EventArgs e)
        {
            aktif();
            kodeotomatis();
            btnTambah.Enabled = false;
            btnHapus.Enabled = false;
        }

        private void btnSimpan_Click(object sender, EventArgs e)
        {
            if (txtID.Text == "")
            {
                MessageBox.Show("Silahkan klik tombol tambah terlebih dahulu", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtNama.Text == "")
            {
                MessageBox.Show("Nama mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtAlamat.Text == "")
            {
                MessageBox.Show("Alamat mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtPengguna.Text == "")
            {
                MessageBox.Show("Pengguna mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else if (txtSandi.Text == "")
            {
                MessageBox.Show("Sandi mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }
            else
            {
                DialogResult tanya = MessageBox.Show("Apakah anda yakin akan menambahkan data ?", "Tambah data", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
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

        private void txtPengguna_KeyPress(object sender, KeyPressEventArgs e)
        {
            e.Handled = (e.KeyChar == (char)Keys.Space);
        }

        private void dgvTampil_CellBorderStyleChanged(object sender, EventArgs e)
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
