using System;
using System.Data;
using System.Data.SqlClient;
using System.Windows.Forms;

namespace SistemParkirPerusahaan
{
    public partial class frmKeluar : Form
    {
        public SqlConnection koneksi = new SqlConnection(SistemParkirPerusahaan.Properties.Resources.koneksi.ToString());
        public SqlCommand cmd;
        public SqlDataReader rs;
        public frmKeluar()
        {
            koneksi.Close();
            InitializeComponent();
            tampilkandata();
            kosong();
            nonaktif();
        }

        private void biaya()
        {
            koneksi.Open();
            cmd = new SqlCommand("select * from t_jenis_kendaraan where id_jenis_kendaraan = '" + txtIDJenisKendaraan.Text + "'", koneksi);
            rs = cmd.ExecuteReader();

            DateTime masuk = Convert.ToDateTime(cmbWaktuMasuk.Value.ToUniversalTime());
            DateTime keluar = Convert.ToDateTime(cmbWaktuKeluar.Value.ToUniversalTime());

            TimeSpan ts = keluar.Subtract(masuk);
            double waktu = ts.TotalHours;
            double jam = Math.Floor(waktu);
            double a = jam - 2;

            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    double bt = int.Parse(rs["biaya_tambahan"].ToString());
                    double b = bt * a;
                    String ba = rs["biaya_awal"].ToString();
                    String d = "100000";
                    String kh = "50000";

                    if (cbYa.Checked)
                    {

                        if (jam <= 2)
                        {
                            txtJam.Text = jam.ToString();
                            txtBiayaA.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(ba)));
                            txtBiayaT.Text = "0";
                            txtDenda.Text = "0";
                            txtKarcisHilang.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(kh)));
                        }
                        else if (jam > 2 && jam <= 24)
                        {
                            txtJam.Text = jam.ToString();
                            txtBiayaA.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(ba)));
                            txtBiayaT.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(b)));
                            txtDenda.Text = "0";
                            txtKarcisHilang.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(kh)));

                        }
                        else if (jam > 24)
                        {
                            txtJam.Text = jam.ToString();
                            txtBiayaA.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(ba)));
                            txtBiayaT.Text = string.Format("{0:n0}",double.Parse(Convert.ToString(b)));
                            txtDenda.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(d)));
                            txtKarcisHilang.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(kh)));
                        }
                    }
                    else
                    {
                        if (jam <= 2)
                        {
                            txtJam.Text = jam.ToString();
                            txtBiayaA.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(ba)));
                            txtBiayaT.Text = "0";
                            txtDenda.Text = "0";
                            txtKarcisHilang.Text = "0";
                        }
                        else if (jam > 2 && jam <= 24)
                        {
                            txtJam.Text = jam.ToString();
                            txtBiayaA.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(ba)));
                            txtBiayaT.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(b)));
                            txtDenda.Text = "0";
                            txtKarcisHilang.Text = "0";

                        }
                        else if (jam > 24)
                        {
                            txtJam.Text = jam.ToString();
                            txtBiayaA.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(ba)));
                            txtBiayaT.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(b)));
                            txtDenda.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(d)));
                            txtKarcisHilang.Text = "0";
                        }
                    }
                }

                double q = double.Parse(txtBiayaA.Text.ToString());
                double w = double.Parse(txtBiayaT.Text.ToString());
                double e = double.Parse(txtDenda.Text.ToString());
                double r = double.Parse(txtKarcisHilang.Text.ToString());
                double t = q + w + e + r;

                txtTotalBayar.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(t)));
            }
            rs.Close();
            koneksi.Close();
        }

        private void tampilkandata()
        {
            SqlDataAdapter DA = new SqlDataAdapter("select * from t_transaksi  where waktu_keluar is null", koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void nonaktif()
        {
            cmbId.Enabled = false;
            txtPlatNomor.Enabled = false;
            txtIDJenisKendaraan.Enabled = false;
            txtIDKaryawan.Enabled = false;
            txtJam.Enabled = false;
            cmbWaktuMasuk.Enabled = false;
            cmbWaktuKeluar.Enabled = false;
            txtBiayaA.Enabled = false;
            txtBiayaT.Enabled = false;
            txtDenda.Enabled = false;
            txtKarcisHilang.Enabled = false;
            txtTotalBayar.Enabled = false;
            checkBox1.Enabled = false;
            cmbWaktuKeluar.Enabled = true;
            txtBiayaA.Text = "0";
            txtBiayaT.Text = "0";
            txtDenda.Text = "0";
            txtKarcisHilang.Text = "0";

        }


        private void kosong()
        {
            txtCari.Clear();
            txtPlatNomor.Clear();
            txtBiayaA.Clear();
            txtBiayaT.Clear();
            txtDenda.Clear();
            cmbWaktuKeluar.Value = DateTime.Now.ToUniversalTime();
        }

        private void isidata()
        {

        }

        private void cari()
        {
            String sql;
            if (cmbCari.Text == "ID Transaksi")
            {
                sql = "select * from t_karyawan where id_transaksi like '%" + txtCari.Text + "%'";
            }
            else
            {
                sql = "select * from t_karyawan where plat_nomor like '%" + txtCari.Text + "%'";
            }

            SqlDataAdapter DA = new SqlDataAdapter(sql, koneksi);
            DataSet DS = new DataSet();
            DA.Fill(DS);
            dgvTampil.DataSource = DS.Tables[0];
        }

        private void ambildata()
        {
            int row = dgvTampil.CurrentCell.RowIndex;
            cmbId.Text = dgvTampil.Rows[row].Cells[0].Value.ToString();
            txtIDJenisKendaraan.Text = dgvTampil.Rows[row].Cells[1].Value.ToString();
            txtIDKaryawan.Text = dgvTampil.Rows[row].Cells[2].Value.ToString();
            if (txtIDKaryawan.Text == "")
            {
                checkBox1.Checked = false;
            }
            else
            {
                checkBox1.Checked = true;
            }
            txtPlatNomor.Text = dgvTampil.Rows[row].Cells[3].Value.ToString();
            cmbWaktuMasuk.Text = dgvTampil.Rows[row].Cells[4].Value.ToString();


        }

        private void listid()
        {
            SqlCommand cmd = new SqlCommand("select * from t_transaksi where waktu_keluar is null order by id_transaksi asc", koneksi);
            koneksi.Open();
            SqlDataReader rs = cmd.ExecuteReader();
            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    cmbId.Items.Add(rs["id_transaksi"].ToString());
                }
            }
            rs.Close();
            koneksi.Close();
        }

        String ba, bt, d, kh, t;
        private void simpan()
        {
            String bap = txtBiayaA.Text;
            String baReplace = bap.Replace(",", "");
            ba = baReplace;

            String btp = txtBiayaT.Text;
            String btpr = btp.Replace(",", "");
            bt = btpr;

            String dp = txtDenda.Text;
            String dr = dp.Replace(",", "");
            d = dr;

            String khp = txtKarcisHilang.Text;
            String khpr = khp.Replace(",","");
            kh = khpr;

            String tp = txtTotalBayar.Text;
            String tpr = tp.Replace(",", "");
            t = tpr;

            koneksi.Open();
            if (checkBox1.Checked)
            {
                cmd = new SqlCommand("update t_transaksi set " +
                                 "  id_jenis_transaksi = '" + txtIDJenisKendaraan.Text +
                                 "', id_karyawan = '" + txtIDKaryawan.Text +
                                 "', plat_nomor = '" + txtPlatNomor.Text +
                                 "', waktu_keluar = '" + cmbWaktuKeluar.Value.ToUniversalTime() +
                                 "', byr_biaya_awal = '" + ba +
                                 "', byr_biaya_tambahan = '" + bt +
                                 "', byr_denda = '" + d +
                                 "', byr_karcis_hilang = '" + kh +
                                 "', total_bayar = '" + t +
                                 "' where id_transaksi = '" + cmbId.Text + "'", koneksi);
            }
            else
            {
                cmd = new SqlCommand("update t_transaksi set " +
                                 " id_jenis_transaksi = '" + txtIDJenisKendaraan.Text +
                                 "', plat_nomor = '" + txtPlatNomor.Text +
                                 "', waktu_keluar = '" + cmbWaktuKeluar.Value.ToUniversalTime() +
                                 "', byr_biaya_awal = '" + ba +
                                 "', byr_biaya_tambahan = '" + bt +
                                 "', byr_denda = '" + d +
                                 "', byr_karcis_hilang = '" + kh +
                                 "', total_bayar = '" + t +
                                 "' where id_transaksi = '" + cmbId.Text + "'", koneksi);
            }
            cmd.ExecuteNonQuery();
            koneksi.Close();
            MessageBox.Show("Data berhasil disimpan", "Simpan data", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private void txtBiayaA_TextChanged(object sender, EventArgs e)
        {

        }

        private void label11_Click(object sender, EventArgs e)
        {

        }

        private void cmbWaktuMasuk_ValueChanged(object sender, EventArgs e)
        {
            biaya();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void label10_Click(object sender, EventArgs e)
        {

        }

        private void radioButton2_CheckedChanged(object sender, EventArgs e)
        {

        }



        private void cbYa_CheckedChanged(object sender, EventArgs e)
        {
            String kh = "50000";
            if (cbYa.Checked)
            {
                txtKarcisHilang.Text = string.Format("{0:n0}",double.Parse(kh));
            }
            else
            {
                txtKarcisHilang.Text = "0";
            }

            double q = double.Parse(txtBiayaA.Text.ToString());
            double w = double.Parse(txtBiayaT.Text.ToString());
            double y = double.Parse(txtDenda.Text.ToString());
            double r = double.Parse(txtKarcisHilang.Text.ToString());
            double t = q + w + y + r;
            txtTotalBayar.Text = string.Format("{0:n0}", double.Parse(Convert.ToString(t)));
        }

        private void frmKeluar_Load(object sender, EventArgs e)
        {
            listid();
        }

        private void btnKeluar_Click(object sender, EventArgs e)
        {
            this.Dispose();
        }

        private void cmbId_ValueMemberChanged(object sender, EventArgs e)
        {
            biaya();
        }

        private void dgvTampil_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            
        }

        private void dgvTampil_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            ambildata();
            biaya();
        }

        private void btnBatal_Click(object sender, EventArgs e)
        {
            kosong();
            nonaktif();
            tampilkandata();
        }

        private void btnProses_Click(object sender, EventArgs e)
        {
            if (cmbId.Text != "")
            {
                simpan();
            }
            else
            {
                MessageBox.Show("Silahkan pilih data dari tabel dibawah", "Warning", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            tampilkandata();
        }

        private void cmbId_SelectionChangeCommitted(object sender, EventArgs e)
        {
            SqlCommand cmd = new SqlCommand("select * from t_transaksi where id_transaksi = '" + cmbId.Text.ToString() + "'", koneksi);
            koneksi.Open();
            SqlDataReader rs = cmd.ExecuteReader();
            if (rs.HasRows)
            {
                while (rs.Read())
                {
                    txtIDJenisKendaraan.Text = rs["id_jenis_transaksi"].ToString();
                    txtIDKaryawan.Text = rs["id_karyawan"].ToString();
                    txtPlatNomor.Text = rs["plat_nomor"].ToString();
                }

            }
            rs.Close();
            koneksi.Close();
        }

        private void txtKarcisHilang_TextChanged(object sender, EventArgs e)
        {

        }
    }
}
