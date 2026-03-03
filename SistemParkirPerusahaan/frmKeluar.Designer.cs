namespace SistemParkirPerusahaan
{
    partial class frmKeluar
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.txtPlatNomor = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.dgvTampil = new System.Windows.Forms.DataGridView();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.btnProses = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.cmbCari = new System.Windows.Forms.ComboBox();
            this.cmbWaktuKeluar = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.btnBatal = new System.Windows.Forms.Button();
            this.label5 = new System.Windows.Forms.Label();
            this.label8 = new System.Windows.Forms.Label();
            this.txtDenda = new System.Windows.Forms.TextBox();
            this.label9 = new System.Windows.Forms.Label();
            this.txtBiayaT = new System.Windows.Forms.TextBox();
            this.label10 = new System.Windows.Forms.Label();
            this.txtBiayaA = new System.Windows.Forms.TextBox();
            this.label11 = new System.Windows.Forms.Label();
            this.txtTotalBayar = new System.Windows.Forms.TextBox();
            this.label12 = new System.Windows.Forms.Label();
            this.cmbId = new System.Windows.Forms.ComboBox();
            this.cbYa = new System.Windows.Forms.CheckBox();
            this.txtKarcisHilang = new System.Windows.Forms.TextBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            this.label13 = new System.Windows.Forms.Label();
            this.cmbWaktuMasuk = new System.Windows.Forms.DateTimePicker();
            this.txtIDKaryawan = new System.Windows.Forms.TextBox();
            this.txtIDJenisKendaraan = new System.Windows.Forms.TextBox();
            this.label14 = new System.Windows.Forms.Label();
            this.txtJam = new System.Windows.Forms.TextBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTampil)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // txtPlatNomor
            // 
            this.txtPlatNomor.Location = new System.Drawing.Point(174, 251);
            this.txtPlatNomor.MaxLength = 15;
            this.txtPlatNomor.Name = "txtPlatNomor";
            this.txtPlatNomor.Size = new System.Drawing.Size(389, 22);
            this.txtPlatNomor.TabIndex = 64;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(16, 251);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 23);
            this.label6.TabIndex = 63;
            this.label6.Text = "Plat Nomor";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(355, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(683, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "Form untuk menambah, mengubah, menghapus data kendaraan masuk";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(409, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(558, 54);
            this.label1.TabIndex = 2;
            this.label1.Text = "FORM KENDARAAN KELUAR";
            // 
            // dgvTampil
            // 
            this.dgvTampil.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTampil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTampil.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvTampil.Location = new System.Drawing.Point(-1, 466);
            this.dgvTampil.Name = "dgvTampil";
            this.dgvTampil.RowHeadersWidth = 51;
            this.dgvTampil.RowTemplate.Height = 24;
            this.dgvTampil.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTampil.Size = new System.Drawing.Size(1360, 147);
            this.dgvTampil.TabIndex = 62;
            this.dgvTampil.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTampil_CellClick);
            this.dgvTampil.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTampil_CellContentClick);
            // 
            // btnKeluar
            // 
            this.btnKeluar.Location = new System.Drawing.Point(866, 342);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(76, 30);
            this.btnKeluar.TabIndex = 61;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = true;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // 
            // btnProses
            // 
            this.btnProses.Location = new System.Drawing.Point(444, 342);
            this.btnProses.Name = "btnProses";
            this.btnProses.Size = new System.Drawing.Size(76, 30);
            this.btnProses.TabIndex = 60;
            this.btnProses.Text = "Proses";
            this.btnProses.UseVisualStyleBackColor = true;
            this.btnProses.Click += new System.EventHandler(this.btnProses_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(16, 315);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(111, 23);
            this.label7.TabIndex = 54;
            this.label7.Text = "Waktu Keluar";
            this.label7.Click += new System.EventHandler(this.label7_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 174);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 23);
            this.label4.TabIndex = 51;
            this.label4.Text = "ID Jenis Transaksi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 50;
            this.label3.Text = "ID Transaksi";
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(238, 33);
            this.txtCari.MaxLength = 30;
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(1111, 22);
            this.txtCari.TabIndex = 24;
            // 
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel2.Controls.Add(this.cmbCari);
            this.panel2.Controls.Add(this.txtCari);
            this.panel2.Location = new System.Drawing.Point(2, 378);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1362, 82);
            this.panel2.TabIndex = 49;
            // 
            // cmbCari
            // 
            this.cmbCari.FormattingEnabled = true;
            this.cmbCari.Items.AddRange(new object[] {
            "ID Transaksi",
            "Plat Nomor"});
            this.cmbCari.Location = new System.Drawing.Point(11, 31);
            this.cmbCari.Name = "cmbCari";
            this.cmbCari.Size = new System.Drawing.Size(220, 24);
            this.cmbCari.TabIndex = 25;
            // 
            // cmbWaktuKeluar
            // 
            this.cmbWaktuKeluar.CustomFormat = "dd/MM/yyyy HH:mm";
            this.cmbWaktuKeluar.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cmbWaktuKeluar.Location = new System.Drawing.Point(174, 314);
            this.cmbWaktuKeluar.Name = "cmbWaktuKeluar";
            this.cmbWaktuKeluar.Size = new System.Drawing.Size(389, 22);
            this.cmbWaktuKeluar.TabIndex = 55;
            this.cmbWaktuKeluar.ValueChanged += new System.EventHandler(this.cmbWaktuMasuk_ValueChanged);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(2, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 117);
            this.panel1.TabIndex = 48;
            // 
            // btnBatal
            // 
            this.btnBatal.Location = new System.Drawing.Point(666, 342);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(76, 30);
            this.btnBatal.TabIndex = 59;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = true;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 23);
            this.label5.TabIndex = 53;
            this.label5.Text = "ID Karyawan";
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(742, 275);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(108, 23);
            this.label8.TabIndex = 79;
            this.label8.Text = "Karcis Hilang";
            // 
            // txtDenda
            // 
            this.txtDenda.Location = new System.Drawing.Point(926, 237);
            this.txtDenda.MaxLength = 5;
            this.txtDenda.Name = "txtDenda";
            this.txtDenda.Size = new System.Drawing.Size(389, 22);
            this.txtDenda.TabIndex = 78;
            this.txtDenda.Text = "0";
            // 
            // label9
            // 
            this.label9.AutoSize = true;
            this.label9.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label9.Location = new System.Drawing.Point(742, 237);
            this.label9.Name = "label9";
            this.label9.Size = new System.Drawing.Size(60, 23);
            this.label9.TabIndex = 77;
            this.label9.Text = "Denda";
            // 
            // txtBiayaT
            // 
            this.txtBiayaT.Location = new System.Drawing.Point(926, 198);
            this.txtBiayaT.MaxLength = 5;
            this.txtBiayaT.Name = "txtBiayaT";
            this.txtBiayaT.Size = new System.Drawing.Size(389, 22);
            this.txtBiayaT.TabIndex = 76;
            this.txtBiayaT.Text = "0";
            // 
            // label10
            // 
            this.label10.AutoSize = true;
            this.label10.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label10.Location = new System.Drawing.Point(742, 197);
            this.label10.Name = "label10";
            this.label10.Size = new System.Drawing.Size(134, 23);
            this.label10.TabIndex = 75;
            this.label10.Text = "Biaya Tambahan";
            this.label10.Click += new System.EventHandler(this.label10_Click);
            // 
            // txtBiayaA
            // 
            this.txtBiayaA.Location = new System.Drawing.Point(925, 159);
            this.txtBiayaA.MaxLength = 5;
            this.txtBiayaA.Name = "txtBiayaA";
            this.txtBiayaA.Size = new System.Drawing.Size(389, 22);
            this.txtBiayaA.TabIndex = 74;
            this.txtBiayaA.Text = "0";
            this.txtBiayaA.TextChanged += new System.EventHandler(this.txtBiayaA_TextChanged);
            // 
            // label11
            // 
            this.label11.AutoSize = true;
            this.label11.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label11.Location = new System.Drawing.Point(742, 159);
            this.label11.Name = "label11";
            this.label11.Size = new System.Drawing.Size(91, 23);
            this.label11.TabIndex = 73;
            this.label11.Text = "Biaya Awal";
            this.label11.Click += new System.EventHandler(this.label11_Click);
            // 
            // txtTotalBayar
            // 
            this.txtTotalBayar.Location = new System.Drawing.Point(925, 314);
            this.txtTotalBayar.MaxLength = 5;
            this.txtTotalBayar.Name = "txtTotalBayar";
            this.txtTotalBayar.Size = new System.Drawing.Size(389, 22);
            this.txtTotalBayar.TabIndex = 82;
            this.txtTotalBayar.Text = "0";
            // 
            // label12
            // 
            this.label12.AutoSize = true;
            this.label12.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label12.Location = new System.Drawing.Point(742, 312);
            this.label12.Name = "label12";
            this.label12.Size = new System.Drawing.Size(93, 23);
            this.label12.TabIndex = 81;
            this.label12.Text = "Total Bayar";
            // 
            // cmbId
            // 
            this.cmbId.FormattingEnabled = true;
            this.cmbId.Location = new System.Drawing.Point(174, 134);
            this.cmbId.Name = "cmbId";
            this.cmbId.Size = new System.Drawing.Size(207, 24);
            this.cmbId.TabIndex = 83;
            this.cmbId.SelectionChangeCommitted += new System.EventHandler(this.cmbId_SelectionChangeCommitted);
            this.cmbId.ValueMemberChanged += new System.EventHandler(this.cmbId_ValueMemberChanged);
            // 
            // cbYa
            // 
            this.cbYa.AutoSize = true;
            this.cbYa.Location = new System.Drawing.Point(926, 274);
            this.cbYa.Name = "cbYa";
            this.cbYa.Size = new System.Drawing.Size(46, 20);
            this.cbYa.TabIndex = 84;
            this.cbYa.Text = "Ya";
            this.cbYa.UseVisualStyleBackColor = true;
            this.cbYa.CheckedChanged += new System.EventHandler(this.cbYa_CheckedChanged);
            // 
            // txtKarcisHilang
            // 
            this.txtKarcisHilang.Location = new System.Drawing.Point(978, 274);
            this.txtKarcisHilang.MaxLength = 5;
            this.txtKarcisHilang.Name = "txtKarcisHilang";
            this.txtKarcisHilang.Size = new System.Drawing.Size(336, 22);
            this.txtKarcisHilang.TabIndex = 85;
            this.txtKarcisHilang.Text = "0";
            this.txtKarcisHilang.TextChanged += new System.EventHandler(this.txtKarcisHilang_TextChanged);
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(174, 214);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(46, 20);
            this.checkBox1.TabIndex = 86;
            this.checkBox1.Text = "Ya";
            this.checkBox1.UseVisualStyleBackColor = true;
            // 
            // label13
            // 
            this.label13.AutoSize = true;
            this.label13.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label13.Location = new System.Drawing.Point(16, 284);
            this.label13.Name = "label13";
            this.label13.Size = new System.Drawing.Size(112, 23);
            this.label13.TabIndex = 87;
            this.label13.Text = "Waktu Masuk";
            // 
            // cmbWaktuMasuk
            // 
            this.cmbWaktuMasuk.CustomFormat = "dd/MM/yyyy HH:mm";
            this.cmbWaktuMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cmbWaktuMasuk.Location = new System.Drawing.Point(174, 284);
            this.cmbWaktuMasuk.Name = "cmbWaktuMasuk";
            this.cmbWaktuMasuk.Size = new System.Drawing.Size(389, 22);
            this.cmbWaktuMasuk.TabIndex = 88;
            // 
            // txtIDKaryawan
            // 
            this.txtIDKaryawan.Location = new System.Drawing.Point(226, 213);
            this.txtIDKaryawan.MaxLength = 15;
            this.txtIDKaryawan.Name = "txtIDKaryawan";
            this.txtIDKaryawan.Size = new System.Drawing.Size(337, 22);
            this.txtIDKaryawan.TabIndex = 89;
            // 
            // txtIDJenisKendaraan
            // 
            this.txtIDJenisKendaraan.Location = new System.Drawing.Point(174, 174);
            this.txtIDJenisKendaraan.MaxLength = 15;
            this.txtIDJenisKendaraan.Name = "txtIDJenisKendaraan";
            this.txtIDJenisKendaraan.Size = new System.Drawing.Size(389, 22);
            this.txtIDJenisKendaraan.TabIndex = 90;
            // 
            // label14
            // 
            this.label14.AutoSize = true;
            this.label14.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label14.Location = new System.Drawing.Point(742, 132);
            this.label14.Name = "label14";
            this.label14.Size = new System.Drawing.Size(40, 23);
            this.label14.TabIndex = 91;
            this.label14.Text = "Jam";
            // 
            // txtJam
            // 
            this.txtJam.Location = new System.Drawing.Point(926, 133);
            this.txtJam.MaxLength = 5;
            this.txtJam.Name = "txtJam";
            this.txtJam.Size = new System.Drawing.Size(56, 22);
            this.txtJam.TabIndex = 92;
            this.txtJam.Text = "0";
            // 
            // frmKeluar
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 613);
            this.Controls.Add(this.txtJam);
            this.Controls.Add(this.label14);
            this.Controls.Add(this.txtIDJenisKendaraan);
            this.Controls.Add(this.txtIDKaryawan);
            this.Controls.Add(this.cmbWaktuMasuk);
            this.Controls.Add(this.label13);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.txtKarcisHilang);
            this.Controls.Add(this.cbYa);
            this.Controls.Add(this.cmbId);
            this.Controls.Add(this.txtTotalBayar);
            this.Controls.Add(this.label12);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.txtDenda);
            this.Controls.Add(this.label9);
            this.Controls.Add(this.txtBiayaT);
            this.Controls.Add(this.label10);
            this.Controls.Add(this.txtBiayaA);
            this.Controls.Add(this.label11);
            this.Controls.Add(this.txtPlatNomor);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dgvTampil);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnProses);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.cmbWaktuKeluar);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.label5);
            this.Name = "frmKeluar";
            this.Text = "frmKeluar";
            this.Load += new System.EventHandler(this.frmKeluar_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTampil)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.TextBox txtPlatNomor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DataGridView dgvTampil;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Button btnProses;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.ComboBox cmbCari;
        private System.Windows.Forms.DateTimePicker cmbWaktuKeluar;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Button btnBatal;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.Label label8;
        private System.Windows.Forms.TextBox txtDenda;
        private System.Windows.Forms.Label label9;
        private System.Windows.Forms.TextBox txtBiayaT;
        private System.Windows.Forms.Label label10;
        private System.Windows.Forms.TextBox txtBiayaA;
        private System.Windows.Forms.Label label11;
        private System.Windows.Forms.TextBox txtTotalBayar;
        private System.Windows.Forms.Label label12;
        private System.Windows.Forms.ComboBox cmbId;
        private System.Windows.Forms.CheckBox cbYa;
        private System.Windows.Forms.TextBox txtKarcisHilang;
        private System.Windows.Forms.CheckBox checkBox1;
        private System.Windows.Forms.Label label13;
        private System.Windows.Forms.DateTimePicker cmbWaktuMasuk;
        private System.Windows.Forms.TextBox txtIDKaryawan;
        private System.Windows.Forms.TextBox txtIDJenisKendaraan;
        private System.Windows.Forms.Label label14;
        private System.Windows.Forms.TextBox txtJam;
    }
}