namespace SistemParkirPerusahaan
{
    partial class frmLapParkir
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
            this.btnKeluar = new System.Windows.Forms.Button();
            this.btnHapus = new System.Windows.Forms.Button();
            this.btnBatal = new System.Windows.Forms.Button();
            this.label1 = new System.Windows.Forms.Label();
            this.panel1 = new System.Windows.Forms.Panel();
            this.label2 = new System.Windows.Forms.Label();
            this.label3 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.cmbCari = new System.Windows.Forms.ComboBox();
            this.txtCari = new System.Windows.Forms.TextBox();
            this.cmbTglAwalM = new System.Windows.Forms.DateTimePicker();
            this.cmbTglAkhirM = new System.Windows.Forms.DateTimePicker();
            this.cmbTglAkhirk = new System.Windows.Forms.DateTimePicker();
            this.cmbTglAwalK = new System.Windows.Forms.DateTimePicker();
            this.label6 = new System.Windows.Forms.Label();
            this.label7 = new System.Windows.Forms.Label();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.radioButton1 = new System.Windows.Forms.RadioButton();
            this.radioButton2 = new System.Windows.Forms.RadioButton();
            this.label8 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTampil)).BeginInit();
            this.panel1.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.SuspendLayout();
            // 
            // dgvTampil
            // 
            this.dgvTampil.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvTampil.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTampil.EditMode = System.Windows.Forms.DataGridViewEditMode.EditProgrammatically;
            this.dgvTampil.Location = new System.Drawing.Point(-1, 317);
            this.dgvTampil.Name = "dgvTampil";
            this.dgvTampil.RowHeadersWidth = 51;
            this.dgvTampil.RowTemplate.Height = 24;
            this.dgvTampil.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvTampil.Size = new System.Drawing.Size(1360, 296);
            this.dgvTampil.TabIndex = 85;
            // 
            // btnKeluar
            // 
            this.btnKeluar.Location = new System.Drawing.Point(826, 281);
            this.btnKeluar.Name = "btnKeluar";
            this.btnKeluar.Size = new System.Drawing.Size(76, 30);
            this.btnKeluar.TabIndex = 84;
            this.btnKeluar.Text = "Keluar";
            this.btnKeluar.UseVisualStyleBackColor = true;
            this.btnKeluar.Click += new System.EventHandler(this.btnKeluar_Click);
            // 
            // btnHapus
            // 
            this.btnHapus.Location = new System.Drawing.Point(475, 281);
            this.btnHapus.Name = "btnHapus";
            this.btnHapus.Size = new System.Drawing.Size(87, 30);
            this.btnHapus.TabIndex = 83;
            this.btnHapus.Text = "Tampilkan";
            this.btnHapus.UseVisualStyleBackColor = true;
            this.btnHapus.Click += new System.EventHandler(this.btnHapus_Click);
            // 
            // btnBatal
            // 
            this.btnBatal.Location = new System.Drawing.Point(661, 281);
            this.btnBatal.Name = "btnBatal";
            this.btnBatal.Size = new System.Drawing.Size(76, 30);
            this.btnBatal.TabIndex = 82;
            this.btnBatal.Text = "Batal";
            this.btnBatal.UseVisualStyleBackColor = true;
            this.btnBatal.Click += new System.EventHandler(this.btnBatal_Click);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label1.Location = new System.Drawing.Point(388, 17);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(605, 54);
            this.label1.TabIndex = 2;
            this.label1.Text = "FORM LAPORAN DATA PARKIR";
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.SystemColors.Highlight;
            this.panel1.Controls.Add(this.label2);
            this.panel1.Controls.Add(this.label1);
            this.panel1.Location = new System.Drawing.Point(2, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(1362, 117);
            this.panel1.TabIndex = 73;
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ButtonFace;
            this.label2.Location = new System.Drawing.Point(468, 71);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(432, 28);
            this.label2.TabIndex = 3;
            this.label2.Text = "Form untuk melihat dan mencari data parkir";
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(143, 132);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(84, 23);
            this.label3.TabIndex = 86;
            this.label3.Text = "Pencarian";
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(143, 212);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(178, 23);
            this.label4.TabIndex = 87;
            this.label4.Text = "Estimasi Waktu Masuk";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(719, 212);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(31, 23);
            this.label5.TabIndex = 90;
            this.label5.Text = "s.d";
            // 
            // cmbCari
            // 
            this.cmbCari.FormattingEnabled = true;
            this.cmbCari.Items.AddRange(new object[] {
            "ID Transaksi",
            "ID Jenis Kendaraan",
            "ID Karyawan",
            "Plat Nomor",
            "Biaya Awal",
            "Biaya Tambahan",
            "Denda",
            "Karcis Hilang",
            "Total Bayar"});
            this.cmbCari.Location = new System.Drawing.Point(380, 131);
            this.cmbCari.Name = "cmbCari";
            this.cmbCari.Size = new System.Drawing.Size(182, 24);
            this.cmbCari.TabIndex = 91;
            // 
            // txtCari
            // 
            this.txtCari.Location = new System.Drawing.Point(588, 132);
            this.txtCari.Name = "txtCari";
            this.txtCari.Size = new System.Drawing.Size(504, 22);
            this.txtCari.TabIndex = 92;
            // 
            // cmbTglAwalM
            // 
            this.cmbTglAwalM.CustomFormat = "dd/MM/yyyy HH:mm";
            this.cmbTglAwalM.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cmbTglAwalM.Location = new System.Drawing.Point(380, 212);
            this.cmbTglAwalM.Name = "cmbTglAwalM";
            this.cmbTglAwalM.Size = new System.Drawing.Size(294, 22);
            this.cmbTglAwalM.TabIndex = 93;
            // 
            // cmbTglAkhirM
            // 
            this.cmbTglAkhirM.CustomFormat = "dd/MM/yyyy HH:mm";
            this.cmbTglAkhirM.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cmbTglAkhirM.Location = new System.Drawing.Point(798, 213);
            this.cmbTglAkhirM.Name = "cmbTglAkhirM";
            this.cmbTglAkhirM.Size = new System.Drawing.Size(294, 22);
            this.cmbTglAkhirM.TabIndex = 94;
            // 
            // cmbTglAkhirk
            // 
            this.cmbTglAkhirk.CustomFormat = "dd/MM/yyyy HH:mm";
            this.cmbTglAkhirk.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cmbTglAkhirk.Location = new System.Drawing.Point(798, 254);
            this.cmbTglAkhirk.Name = "cmbTglAkhirk";
            this.cmbTglAkhirk.Size = new System.Drawing.Size(294, 22);
            this.cmbTglAkhirk.TabIndex = 98;
            // 
            // cmbTglAwalK
            // 
            this.cmbTglAwalK.CustomFormat = "dd/MM/yyyy HH:mm";
            this.cmbTglAwalK.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.cmbTglAwalK.Location = new System.Drawing.Point(380, 253);
            this.cmbTglAwalK.Name = "cmbTglAwalK";
            this.cmbTglAwalK.Size = new System.Drawing.Size(294, 22);
            this.cmbTglAwalK.TabIndex = 97;
            // 
            // label6
            // 
            this.label6.AutoSize = true;
            this.label6.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label6.Location = new System.Drawing.Point(719, 253);
            this.label6.Name = "label6";
            this.label6.Size = new System.Drawing.Size(31, 23);
            this.label6.TabIndex = 96;
            this.label6.Text = "s.d";
            // 
            // label7
            // 
            this.label7.AutoSize = true;
            this.label7.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label7.Location = new System.Drawing.Point(143, 253);
            this.label7.Name = "label7";
            this.label7.Size = new System.Drawing.Size(177, 23);
            this.label7.TabIndex = 95;
            this.label7.Text = "Estimasi Waktu Keluar";
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.radioButton2);
            this.groupBox1.Controls.Add(this.radioButton1);
            this.groupBox1.Location = new System.Drawing.Point(380, 161);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(712, 31);
            this.groupBox1.TabIndex = 100;
            this.groupBox1.TabStop = false;
            // 
            // radioButton1
            // 
            this.radioButton1.AutoSize = true;
            this.radioButton1.Location = new System.Drawing.Point(7, 10);
            this.radioButton1.Name = "radioButton1";
            this.radioButton1.Size = new System.Drawing.Size(109, 20);
            this.radioButton1.TabIndex = 0;
            this.radioButton1.TabStop = true;
            this.radioButton1.Text = "Waktu Masuk";
            this.radioButton1.UseVisualStyleBackColor = true;
            this.radioButton1.CheckedChanged += new System.EventHandler(this.radioButton1_CheckedChanged);
            this.radioButton1.MouseClick += new System.Windows.Forms.MouseEventHandler(this.radioButton1_MouseClick);
            // 
            // radioButton2
            // 
            this.radioButton2.AutoSize = true;
            this.radioButton2.Location = new System.Drawing.Point(599, 10);
            this.radioButton2.Name = "radioButton2";
            this.radioButton2.Size = new System.Drawing.Size(107, 20);
            this.radioButton2.TabIndex = 1;
            this.radioButton2.TabStop = true;
            this.radioButton2.Text = "Waktu Keluar";
            this.radioButton2.UseVisualStyleBackColor = true;
            this.radioButton2.CheckedChanged += new System.EventHandler(this.radioButton2_CheckedChanged);
            // 
            // label8
            // 
            this.label8.AutoSize = true;
            this.label8.Font = new System.Drawing.Font("Segoe UI", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label8.Location = new System.Drawing.Point(142, 168);
            this.label8.Name = "label8";
            this.label8.Size = new System.Drawing.Size(124, 23);
            this.label8.TabIndex = 101;
            this.label8.Text = "Estimasi Waktu";
            // 
            // frmLapParkir
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1362, 613);
            this.Controls.Add(this.label8);
            this.Controls.Add(this.groupBox1);
            this.Controls.Add(this.cmbTglAkhirk);
            this.Controls.Add(this.cmbTglAwalK);
            this.Controls.Add(this.label6);
            this.Controls.Add(this.label7);
            this.Controls.Add(this.cmbTglAkhirM);
            this.Controls.Add(this.cmbTglAwalM);
            this.Controls.Add(this.txtCari);
            this.Controls.Add(this.cmbCari);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.dgvTampil);
            this.Controls.Add(this.btnKeluar);
            this.Controls.Add(this.btnHapus);
            this.Controls.Add(this.btnBatal);
            this.Controls.Add(this.panel1);
            this.Name = "frmLapParkir";
            this.Text = "frmLapParkir";
            ((System.ComponentModel.ISupportInitialize)(this.dgvTampil)).EndInit();
            this.panel1.ResumeLayout(false);
            this.panel1.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.DataGridView dgvTampil;
        private System.Windows.Forms.Button btnKeluar;
        private System.Windows.Forms.Button btnHapus;
        private System.Windows.Forms.Button btnBatal;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.ComboBox cmbCari;
        private System.Windows.Forms.TextBox txtCari;
        private System.Windows.Forms.DateTimePicker cmbTglAwalM;
        private System.Windows.Forms.DateTimePicker cmbTglAkhirM;
        private System.Windows.Forms.DateTimePicker cmbTglAkhirk;
        private System.Windows.Forms.DateTimePicker cmbTglAwalK;
        private System.Windows.Forms.Label label6;
        private System.Windows.Forms.Label label7;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.RadioButton radioButton2;
        private System.Windows.Forms.RadioButton radioButton1;
        private System.Windows.Forms.Label label8;
    }
}