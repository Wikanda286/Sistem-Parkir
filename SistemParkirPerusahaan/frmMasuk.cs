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
    public partial class frmMasuk : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemParkirPerusahaan.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmMasuk()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
            kosong();
            nonaktif();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from v_masuk", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void nonaktif()
        {
            txtID.Enabled = false;
            txtPlatNomor.Enabled = false;
            cmbIdJenisTransaksi.Enabled = false;
            cmbIDKaryawan.Enabled = false;
            cmbWaktuMasuk.Enabled = false;

            btnTambah.Enabled = true;
            btnSimpan.Enabled = false;
            btnUbah.Enabled = false;
            btnBatal.Enabled = false;
            btnHapus.Enabled = false;
            btnKeluar.Enabled = true;
        }

        private void aktif()
        {
            txtPlatNomor.Enabled = true;
            cmbIdJenisTransaksi.Enabled = true;
            cmbWaktuMasuk.Enabled = true;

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
            txtPlatNomor.Clear();
            txtID.Clear();
            cmbWaktuMasuk.Value = DateTime.Now.ToUniversalTime();
        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID Transaksi")
            {
                sql = "select * from v_masuk where [ID Transaksi] like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from v_masuk where [Plat Nomor] like '%" + txtCari.Text + "%'";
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
            cmbIdJenisTransaksi.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            cmbIDKaryawan.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            if (cmbIDKaryawan.Text == "")
            {
                checkBox1.Checked = false;
            }
            else
            {
                checkBox1.Checked = true;
            }
            txtPlatNomor.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();
            cmbWaktuMasuk.Text = dgvTampil.Rows[row].Cells[5].Value.ToString();
        }

        private void listkaryawan()
        {
            SqlCommand cmd = new SqlCommand("select * from t_karyawan order by id_karyawan asc", koneksi);
            koneksi.Open();
            SqlDataReader rs = cmd.ExecuteReader();
            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbIDKaryawan.Items.Add(rs["id_karyawan"].ToString() + " - " + rs["nama_karyawan"].ToString());
                }
            }
            rs.Close();
            koneksi.Close();
        }

        private void listkendaraan()
        {
            SqlCommand cmd = new SqlCommand("select * from t_jenis_kendaraan order by id_jenis_kendaraan asc", koneksi);
            koneksi.Open();
            SqlDataReader rs = cmd.ExecuteReader();
            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbIdJenisTransaksi.Items.Add(rs["id_jenis_kendaraan"].ToString() + " - " + rs["nama_kendaraan"].ToString());
                }
            }
            rs.Close();
            koneksi.Close();
        }

        private void kodeotomatis()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_transaksi order by id_transaksi desc", koneksi);
            rs = cmd.ExecuteReader();
            rs.Read();
            if (rs.HasRows)
            {
                String kode = rs["id_transaksi"].ToString();
                int valuekode = int.Parse(kode);
                String kodefix = (valuekode + 1).ToString();

                if (kodefix.Length == 1)
                {
                    txtID.Text = "00" + kodefix;
                }
                else if (kodefix.Length == 2)
                {
                    txtID.Text = "0" + kodefix;
                }
                else if (kodefix.Length == 3)
                {
                    txtID.Text = "" + kodefix;
                }
            }
            else
            {
                txtID.Text = "001";
            }
            rs.Close();
            cmd.Dispose();
            txtPlatNomor.Focus();
            koneksi.Close();

        }

        private void simpan()
        {
            koneksi.Open();
            if (checkBox1.Checked)
            {
                cmd = new SqlCommand("insert into t_transaksi(id_transaksi,id_jenis_transaksi,id_karyawan,plat_nomor,waktu_masuk) values ('" + txtID.Text + "','" + cmbIdJenisTransaksi.Text.Substring(0, 5) + "','" +
                                    cmbIDKaryawan.Text.Substring(0, 5) + "','" + txtPlatNomor.Text + "','" +
                                    Convert.ToDateTime(cmbWaktuMasuk.Value.ToShortTimeString()) + "')", koneksi);
            }
            else
            {
                cmd = new SqlCommand("insert into t_transaksi(id_transaksi,id_jenis_transaksi,plat_nomor,waktu_masuk) values ('" + txtID.Text + "','" +
                                         cmbIdJenisTransaksi.Text.Substring(0, 5) + "','" + txtPlatNomor.Text + "','" +
                                         Convert.ToDateTime(cmbWaktuMasuk.Value.ToShortTimeString()) + "')", koneksi);
            }
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void ubah()
        {
            koneksi.Open();
            if (checkBox1.Checked)
            {
                cmd = new SqlCommand("update t_transaksi set id_jenis_transaksi = '" + cmbIdJenisTransaksi.Text.Substring(0, 5) +
                                 "', id_karyawan = '" + cmbIDKaryawan.Text.Substring(0, 5) +
                                 "', plat_nomor = '" + txtPlatNomor.Text +
                                 "', waktu_masuk = '" + Convert.ToDateTime(cmbWaktuMasuk.Value.ToShortTimeString()) +
                                 "' where id_transaksi = '" + txtID.Text + "'", koneksi);
            }
            else
            {
                cmd = new SqlCommand("update t_transaksi set id_jenis_transaksi = '" + cmbIdJenisTransaksi.Text.Substring(0, 5)  +
                                 "', plat_nomor = '" + txtPlatNomor.Text +
                                 "', waktu_masuk = '" + Convert.ToDateTime(cmbWaktuMasuk.Value.ToShortTimeString()) +
                                 "' where id_transaksi = '" + txtID.Text + "'", koneksi);
            }
                
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil diubah", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void hapus()
        {
            koneksi.Open();
            cmd = new SqlCommand("delete t_transaksi where id_transaksi ='" + txtID.Text + "'", koneksi);
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil dihapus", "Informasi", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
                MessageBox.Show("Silahkan klik tombol tambah","Warning",MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            } else if (txtPlatNomor.Text == "")
            {
                MessageBox.Show("Plat nomor mohon diisi", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
            }else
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
            DialogResult tanya = MessageBox.Show("Yakin data akan diubah ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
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
            DialogResult tanya = MessageBox.Show("Yakin data akan dihapus ?", "Warning", MessageBoxButtons.YesNo, MessageBoxIcon.Information);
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

        private void frmMasuk_Load(object sender, EventArgs e)
        {
            listkendaraan();
            listkaryawan();
        }

        private void frmMasuk_Activated(object sender, EventArgs e)
        {
        }

        private void checkBox1_CheckedChanged(object sender, EventArgs e)
        {
            if(checkBox1.Checked)
            {
                cmbIDKaryawan.Enabled = true;
            }
            else
            {
                cmbIDKaryawan.Enabled = false;
            }
        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ambildata();
            aktif();
            tampilkandata();
            btnSimpan.Enabled = false;
        }
    }
}
