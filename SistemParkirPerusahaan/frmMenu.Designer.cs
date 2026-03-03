namespace SistemParkirPerusahaan
{
    partial class frmMenu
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
            this.components = new System.ComponentModel.Container();
            this.menuStrip = new System.Windows.Forms.MenuStrip();
            this.mASTERToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataKaryawanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataSatpamToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.dataJenisKendaraanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.tRANSAKSIToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kendaraanMasukToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kendaraanKeluarToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.lAPORANToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.laporanMutasiKendaraanToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.kELUARToolStripMenuItem = new System.Windows.Forms.ToolStripMenuItem();
            this.statusStrip = new System.Windows.Forms.StatusStrip();
            this.toolStripStatusLabel = new System.Windows.Forms.ToolStripStatusLabel();
            this.toolTip = new System.Windows.Forms.ToolTip(this.components);
            this.menuStrip.SuspendLayout();
            this.statusStrip.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip
            // 
            this.menuStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mASTERToolStripMenuItem,
            this.tRANSAKSIToolStripMenuItem,
            this.lAPORANToolStripMenuItem,
            this.kELUARToolStripMenuItem});
            this.menuStrip.Location = new System.Drawing.Point(0, 0);
            this.menuStrip.Name = "menuStrip";
            this.menuStrip.Size = new System.Drawing.Size(843, 28);
            this.menuStrip.TabIndex = 0;
            this.menuStrip.Text = "MenuStrip";
            // 
            // mASTERToolStripMenuItem
            // 
            this.mASTERToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.dataKaryawanToolStripMenuItem,
            this.dataSatpamToolStripMenuItem,
            this.dataJenisKendaraanToolStripMenuItem});
            this.mASTERToolStripMenuItem.Name = "mASTERToolStripMenuItem";
            this.mASTERToolStripMenuItem.Size = new System.Drawing.Size(79, 24);
            this.mASTERToolStripMenuItem.Text = "MASTER";
            // 
            // dataKaryawanToolStripMenuItem
            // 
            this.dataKaryawanToolStripMenuItem.Name = "dataKaryawanToolStripMenuItem";
            this.dataKaryawanToolStripMenuItem.Size = new System.Drawing.Size(234, 26);
            this.dataKaryawanToolStripMenuItem.Text = "Data Karyawan";
            this.dataKaryawanToolStripMenuItem.Click += new System.EventHandler(this.dataKaryawanToolStripMenuItem_Click);
            // 
            // dataSatpamToolStripMenuItem
            // 
            this.dataSatpamToolStripMenuItem.Name = "dataSatpamToolStripMenuItem";
            this.dataSatpamToolStripMenuItem.Size = new System.Drawing.Size(234, 26);
            this.dataSatpamToolStripMenuItem.Text = "Data Satpam";
            this.dataSatpamToolStripMenuItem.Click += new System.EventHandler(this.dataSatpamToolStripMenuItem_Click);
            // 
            // dataJenisKendaraanToolStripMenuItem
            // 
            this.dataJenisKendaraanToolStripMenuItem.Name = "dataJenisKendaraanToolStripMenuItem";
            this.dataJenisKendaraanToolStripMenuItem.Size = new System.Drawing.Size(234, 26);
            this.dataJenisKendaraanToolStripMenuItem.Text = "Data Jenis Kendaraan";
            this.dataJenisKendaraanToolStripMenuItem.Click += new System.EventHandler(this.dataJenisKendaraanToolStripMenuItem_Click);
            // 
            // tRANSAKSIToolStripMenuItem
            // 
            this.tRANSAKSIToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.kendaraanMasukToolStripMenuItem,
            this.kendaraanKeluarToolStripMenuItem});
            this.tRANSAKSIToolStripMenuItem.Name = "tRANSAKSIToolStripMenuItem";
            this.tRANSAKSIToolStripMenuItem.Size = new System.Drawing.Size(100, 24);
            this.tRANSAKSIToolStripMenuItem.Text = "TRANSAKSI";
            // 
            // kendaraanMasukToolStripMenuItem
            // 
            this.kendaraanMasukToolStripMenuItem.Name = "kendaraanMasukToolStripMenuItem";
            this.kendaraanMasukToolStripMenuItem.Size = new System.Drawing.Size(209, 26);
            this.kendaraanMasukToolStripMenuItem.Text = "Kendaraan Masuk";
            this.kendaraanMasukToolStripMenuItem.Click += new System.EventHandler(this.kendaraanMasukToolStripMenuItem_Click);
            // 
            // kendaraanKeluarToolStripMenuItem
            // 
            this.kendaraanKeluarToolStripMenuItem.Name = "kendaraanKeluarToolStripMenuItem";
            this.kendaraanKeluarToolStripMenuItem.Size = new System.Drawing.Size(209, 26);
            this.kendaraanKeluarToolStripMenuItem.Text = "Kendaraan Keluar";
            this.kendaraanKeluarToolStripMenuItem.Click += new System.EventHandler(this.kendaraanKeluarToolStripMenuItem_Click);
            // 
            // lAPORANToolStripMenuItem
            // 
            this.lAPORANToolStripMenuItem.DropDownItems.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.laporanMutasiKendaraanToolStripMenuItem});
            this.lAPORANToolStripMenuItem.Name = "lAPORANToolStripMenuItem";
            this.lAPORANToolStripMenuItem.Size = new System.Drawing.Size(89, 24);
            this.lAPORANToolStripMenuItem.Text = "LAPORAN";
            // 
            // laporanMutasiKendaraanToolStripMenuItem
            // 
            this.laporanMutasiKendaraanToolStripMenuItem.Name = "laporanMutasiKendaraanToolStripMenuItem";
            this.laporanMutasiKendaraanToolStripMenuItem.Size = new System.Drawing.Size(269, 26);
            this.laporanMutasiKendaraanToolStripMenuItem.Text = "Laporan Mutasi Kendaraan";
            this.laporanMutasiKendaraanToolStripMenuItem.Click += new System.EventHandler(this.laporanMutasiKendaraanToolStripMenuItem_Click);
            // 
            // kELUARToolStripMenuItem
            // 
            this.kELUARToolStripMenuItem.ForeColor = System.Drawing.Color.Red;
            this.kELUARToolStripMenuItem.Name = "kELUARToolStripMenuItem";
            this.kELUARToolStripMenuItem.Size = new System.Drawing.Size(76, 24);
            this.kELUARToolStripMenuItem.Text = "KELUAR";
            this.kELUARToolStripMenuItem.Click += new System.EventHandler(this.kELUARToolStripMenuItem_Click);
            // 
            // statusStrip
            // 
            this.statusStrip.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStrip.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.toolStripStatusLabel});
            this.statusStrip.Location = new System.Drawing.Point(0, 532);
            this.statusStrip.Name = "statusStrip";
            this.statusStrip.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStrip.Size = new System.Drawing.Size(843, 26);
            this.statusStrip.TabIndex = 2;
            this.statusStrip.Text = "StatusStrip";
            // 
            // toolStripStatusLabel
            // 
            this.toolStripStatusLabel.Name = "toolStripStatusLabel";
            this.toolStripStatusLabel.Size = new System.Drawing.Size(49, 20);
            this.toolStripStatusLabel.Text = "Status";
            // 
            // frmMenu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(843, 558);
            this.Controls.Add(this.statusStrip);
            this.Controls.Add(this.menuStrip);
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip;
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmMenu";
            this.Text = "frmMenu";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.menuStrip.ResumeLayout(false);
            this.menuStrip.PerformLayout();
            this.statusStrip.ResumeLayout(false);
            this.statusStrip.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        #endregion


        private System.Windows.Forms.MenuStrip menuStrip;
        private System.Windows.Forms.StatusStrip statusStrip;
        private System.Windows.Forms.ToolStripStatusLabel toolStripStatusLabel;
        private System.Windows.Forms.ToolTip toolTip;
        private System.Windows.Forms.ToolStripMenuItem mASTERToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem tRANSAKSIToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem lAPORANToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kELUARToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataKaryawanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataSatpamToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem dataJenisKendaraanToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kendaraanMasukToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem kendaraanKeluarToolStripMenuItem;
        private System.Windows.Forms.ToolStripMenuItem laporanMutasiKendaraanToolStripMenuItem;
    }
}



