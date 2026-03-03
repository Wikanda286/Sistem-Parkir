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
    public partial class frmLapParkir : Form
    {

        public SqlConnection koneksi = new SqlConnection(SistemParkirPerusahaan.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;

        public frmLapParkir()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_transaksi",koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void kosong()
        {
            cmbCari.Text = string.Empty;
            txtCari.Clear();
            cmbTglAwalM.Value = DateTime.Now;
            cmbTglAkhirM.Value = DateTime.Now;
        }

        private void cari()
        {
            koneksi.Open();
            String sql;
            if(radioButton1.Checked)
            {
                if (cmbCari.Text == "ID Transaksi")
                {
                    sql = "select * from t_transaksi where id_transaksi like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "ID Jenis Kendaraan")
                {
                    sql = "select * from t_transaksi where id_jenis_transaksi like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "ID Karyawan")
                {
                    sql = "select * from t_transaksi where id_karyawan like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Plat Nomor")
                {
                    sql = "select * from t_transaksi where plat_nomor like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Biaya Awal")
                {
                    sql = "select * from t_transaksi where byr_biaya_awal like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Biaya Tambahan")
                {
                    sql = "select * from t_transaksi where byr_biaya_tambahan like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Denda")
                {
                    sql = "select * from t_transaksi where byr_denda like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
                else
                {
                    sql = "select * from t_transaksi where total_bayar like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirM.Value.ToUniversalTime() + "'";
                }
            } else
            {
                if (cmbCari.Text == "ID Transaksi")
                {
                    sql = "select * from t_transaksi where id_transaksi like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalK.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "ID Jenis Kendaraan")
                {
                    sql = "select * from t_transaksi where id_jenis_transaksi like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalK.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "ID Karyawan")
                {
                    sql = "select * from t_transaksi where id_karyawan like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalK.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Plat Nomor")
                {
                    sql = "select * from t_transaksi where plat_nomor like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalK.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Biaya Awal")
                {
                    sql = "select * from t_transaksi where byr_biaya_awal like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalM.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Biaya Tambahan")
                {
                    sql = "select * from t_transaksi where byr_biaya_tambahan like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalK.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
                else if (cmbCari.Text == "Denda")
                {
                    sql = "select * from t_transaksi where byr_denda like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalK.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
                else
                {
                    sql = "select * from t_transaksi where total_bayar like '%" + txtCari.Text + "%' and waktu_keluar between '" + cmbTglAwalK.Value.ToUniversalTime() +
                          "' and '" + cmbTglAkhirk.Value.ToUniversalTime() + "'";
                }
            }

            SqlDataAdapter DA = new SqlDataAdapter(sql,koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
            koneksi.Close();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            kosong();
        }

        private void btnHapus_Click(object sender, EventArgs e)
        {
            cari();
        }

        private void radioButton1_MouseClick(object sender, MouseEventArgs e)
        {
            
        }

        private void radioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if(radioButton1.Checked)
            {
                cmbTglAkhirM.Enabled = true;
                cmbTglAwalM.Enabled = true;
                cmbTglAkhirk.Enabled = false;
                cmbTglAwalK.Enabled = false;
            }
        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {
            cmbTglAkhirk.Enabled = true;
            cmbTglAwalK.Enabled = true;
            cmbTglAkhirM.Enabled = false;
            cmbTglAwalM.Enabled = false;
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }
    }
}
