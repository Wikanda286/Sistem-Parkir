namespace SistemParkirPerusahaan
{
    partial class frmMasuk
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
            this.dgvTampil = new System.Windows.Forms.DataGridView();
            this.cmbCari = new System.Windows.Forms.ComboBox();
            this.panel2 = new System.Windows.Forms.Panel();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.btnKeluar = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnBatal = new System.Windows.Forms.Button();
            this.btnUbah = new System.Windows.Forms.Button();
            this.btnSimpan = new System.Windows.Forms.Button();
            this.btnTambah = new System.Windows.Forms.Button();
            this.label7 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtID = new System.Windows.Forms.TextBox();
            this.label4 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.cmbWaktuMasuk = new System.Windows.Forms.DateTimePicker();
            this.panel1 = new System.Windows.Forms.Panel();
            this.txtPlatNomor = new System.Windows.Forms.TextBox();
            this.label6 = new System.Windows.Forms.Label();
            this.cmbIDKaryawan = new System.Windows.Forms.ComboBox();
            this.cmbIdJenisTransaksi = new System.Windows.Forms.ComboBox();
            this.checkBox1 = new System.Windows.Forms.CheckBox();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTampil)).BeginInit();
            this.panel2.SuspendLayout();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTampil
            // 
            this.dgvTampil.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTampil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTampil.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvTampil.Location = new System.Drawing.Point(-1, 405);
            this.dgvTampil.Name = "dgvTampil";
            this.dgvTampil.RowHeadersWidth = 51;
            this.dgvTampil.RowTemplate.Height = 24;
            this.dgvTampil.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTampil.Size = new System.Drawing.Size(1360, 208);
            this.dgvTampil.TabIndex = 43;
            this.dgvTampil.CellClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTampil_CellClick);
            this.dgvTampil.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvTampil_CellContentClick);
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
            // panel2
            // 
            this.panel2.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel2.Controls.Add(this.cmbCari);
            this.panel2.Controls.Add(this.txtCari);
            this.panel2.Location = new System.Drawing.Point(2, 317);
            this.panel2.Name = "panel2";
            this.panel2.Size = new System.Drawing.Size(1362, 82);
            this.panel2.TabIndex = 26;
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(238, 33);
            this.txtCari.MaxLength = 30;
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(1111, 22);
            this.txtCari.TabIndex = 24;
            this.txtCari.TextChanged += new System.EventHandler(this.txtCari_TextChanged);
            // 
            // btnKeluar
            // 
            this.btnKeluar.Location = new System.Drawing.Point(1080, 281);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(76, 30);
            this.btnKeluar.TabIndex = 42;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = true;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(919, 281);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(76, 30);
            this.btnHapus.TabIndex = 41;
            this.btnHapus.Text = "Hapus";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnBatal
            // 
            this.btnBatal.Location = new System.Drawing.Point(760, 281);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(76, 30);
            this.btnBatal.TabIndex = 40;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = true;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // btnUbah
            // 
            this.btnUbah.Location = new System.Drawing.Point(575, 281);
            this.btnUbah.Name = "btnUbah";
            this.btnUbah.Size = new System.Drawing.Size(76, 30);
            this.btnUbah.TabIndex = 39;
            this.btnUbah.Text = "Ubah";
            this.btnUbah.UseVisualStyleBackColor = true;
            this.btnUbah.Click += new System.EventHandler(this.btnUbah_Click);
            // 
            // btnSimpan
            // 
            this.btnSimpan.Location = new System.Drawing.Point(405, 281);
            this.btnSimpan.Name = "btnSimpan";
            this.btnSimpan.Size = new System.Drawing.Size(76, 30);
            this.btnSimpan.TabIndex = 38;
            this.btnSimpan.Text = "Simpan";
            this.btnSimpan.UseVisualStyleBackColor = true;
            this.btnSimpan.Click += new System.EventHandler(this.btnSimpan_Click);
            // 
            // btnTambah
            // 
            this.btnTambah.Location = new System.Drawing.Point(240, 281);
            this.btnTambah.Name = "btnTambah";
            this.btnTambah.Size = new System.Drawing.Size(76, 30);
            this.btnTambah.TabIndex = 37;
            this.btnTambah.Text = "Tambah";
            this.btnTambah.UseVisualStyleBackColor = true;
            this.btnTambah.Click += new System.EventHandler(this.btnTambah_Click);
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(802, 175);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(112, 23);
            this.label7.TabIndex = 33;
            this.label7.Text = "Waktu Masuk";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(16, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(105, 23);
            this.label5.TabIndex = 31;
            this.label5.Text = "ID Karyawan";
            // 
            // txtID
            // 
            this.txtID.Location = new System.Drawing.Point(174, 135);
            this.txtID.MaxLength = 5;
            this.txtID.Name = "txtID";
            this.txtID.Size = new System.Drawing.Size(307, 22);
            this.txtID.TabIndex = 29;
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(16, 174);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(141, 23);
            this.label4.TabIndex = 28;
            this.label4.Text = "ID Jenis Transaksi";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(16, 133);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(100, 23);
            this.label3.TabIndex = 27;
            this.label3.Text = "ID Transaksi";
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
            this.label1.Size = new System.Drawing.Size(553, 54);
            this.label1.TabIndex = 2;
            this.label1.Text = "FORM KENDARAAN MASUK";
            // 
            // cmbWaktuMasuk
            // 
            this.cmbWaktuMasuk.CustomFormat = "dd/MM/yyyy HH:mm";
            this.cmbWaktuMasuk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cmbWaktuMasuk.Location = new System.Drawing.Point(922, 175);
            this.cmbWaktuMasuk.Name = "cmbWaktuMasuk";
            this.cmbWaktuMasuk.Size = new System.Drawing.Size(409, 22);
            this.cmbWaktuMasuk.TabIndex = 35;
            this.cmbWaktuMasuk.Value = new System.DateTime(2024, 1, 23, 18, 9, 45, 0);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(2, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 117);
            this.panel1.TabIndex = 25;
            // 
            // txtPlatNomor
            // 
            this.txtPlatNomor.Location = new System.Drawing.Point(922, 134);
            this.txtPlatNomor.MaxLength = 10;
            this.txtPlatNomor.Name = "txtPlatNomor";
            this.txtPlatNomor.Size = new System.Drawing.Size(409, 22);
            this.txtPlatNomor.TabIndex = 45;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(802, 133);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(98, 23);
            this.label6.TabIndex = 44;
            this.label6.Text = "Plat Nomor";
            // 
            // cmbIDKaryawan
            // 
            this.cmbIDKaryawan.FormattingEnabled = true;
            this.cmbIDKaryawan.Location = new System.Drawing.Point(240, 214);
            this.cmbIDKaryawan.Name = "cmbIDKaryawan";
            this.cmbIDKaryawan.Size = new System.Drawing.Size(241, 24);
            this.cmbIDKaryawan.TabIndex = 46;
            // 
            // cmbIdJenisTransaksi
            // 
            this.cmbIdJenisTransaksi.FormattingEnabled = true;
            this.cmbIdJenisTransaksi.Location = new System.Drawing.Point(174, 173);
            this.cmbIdJenisTransaksi.Name = "cmbIdJenisTransaksi";
            this.cmbIdJenisTransaksi.Size = new System.Drawing.Size(307, 24);
            this.cmbIdJenisTransaksi.TabIndex = 47;
            // 
            // checkBox1
            // 
            this.checkBox1.AutoSize = true;
            this.checkBox1.Location = new System.Drawing.Point(174, 218);
            this.checkBox1.Name = "checkBox1";
            this.checkBox1.Size = new System.Drawing.Size(46, 20);
            this.checkBox1.TabIndex = 48;
            this.checkBox1.Text = "Ya";
            this.checkBox1.UseVisualStyleBackColor = true;
            this.checkBox1.CheckedChanged += new System.EventHandler(this.checkBox1_CheckedChanged);
            // 
            // frmMasuk
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 613);
            this.Controls.Add(this.checkBox1);
            this.Controls.Add(this.cmbIdJenisTransaksi);
            this.Controls.Add(this.cmbIDKaryawan);
            this.Controls.Add(this.txtPlatNomor);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.dgvTampil);
            this.Controls.Add(this.panel2);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.btnUbah);
            this.Controls.Add(this.btnSimpan);
            this.Controls.Add(this.btnTambah);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtID);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cmbWaktuMasuk);
            this.Controls.Add(this.panel1);
            this.Name = "frmMasuk";
            this.Text = "frmMasuk";
            this.Activated += new System.EventHandler(this.frmMasuk_Activated);
            this.Load += new System.EventHandler(this.frmMasuk_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTampil)).EndInit();
            this.panel2.ResumeLayout(false);
            this.panel2.PerformLayout();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvTampil;
        private System.Windows.Forms.ComboBox cmbCari;
        private System.Windows.Forms.Panel panel2;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnBatal;
        private System.Windows.Forms.Button btnUbah;
        private System.Windows.Forms.Button btnSimpan;
        private System.Windows.Forms.Button btnTambah;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtID;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.DateTimePicker cmbWaktuMasuk;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.TextBox txtPlatNomor;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.ComboBox cmbIDKaryawan;
        private System.Windows.Forms.ComboBox cmbIdJenisTransaksi;
        private System.Windows.Forms.CheckBox checkBox1;
    }
}