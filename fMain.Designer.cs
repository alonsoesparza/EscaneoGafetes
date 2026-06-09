namespace EscaneoGafetesV3
{
    partial class fMain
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
            menuStrip1 = new MenuStrip();
            menuToolStripMenuItem = new ToolStripMenuItem();
            cargarHCToolStripMenuItem = new ToolStripMenuItem();
            reporteDeEscaneoToolStripMenuItem = new ToolStripMenuItem();
            reporteToolStripMenuItem = new ToolStripMenuItem();
            groupBox1 = new GroupBox();
            txtCode = new TextBox();
            groupBox2 = new GroupBox();
            picBx = new PictureBox();
            txtPlant = new TextBox();
            txtShift = new TextBox();
            txtName = new TextBox();
            groupBox3 = new GroupBox();
            txtCurrentScan = new TextBox();
            groupBox4 = new GroupBox();
            lstView = new ListView();
            menuStrip1.SuspendLayout();
            groupBox1.SuspendLayout();
            groupBox2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)picBx).BeginInit();
            groupBox3.SuspendLayout();
            groupBox4.SuspendLayout();
            SuspendLayout();
            // 
            // menuStrip1
            // 
            menuStrip1.Items.AddRange(new ToolStripItem[] { menuToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Size = new Size(1196, 24);
            menuStrip1.TabIndex = 0;
            menuStrip1.Text = "menuStrip1";
            // 
            // menuToolStripMenuItem
            // 
            menuToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { cargarHCToolStripMenuItem, reporteDeEscaneoToolStripMenuItem, reporteToolStripMenuItem });
            menuToolStripMenuItem.Name = "menuToolStripMenuItem";
            menuToolStripMenuItem.Size = new Size(50, 20);
            menuToolStripMenuItem.Text = "Menu";
            // 
            // cargarHCToolStripMenuItem
            // 
            cargarHCToolStripMenuItem.Name = "cargarHCToolStripMenuItem";
            cargarHCToolStripMenuItem.Size = new Size(183, 22);
            cargarHCToolStripMenuItem.Text = "Cargar HC";
            cargarHCToolStripMenuItem.Click += cargarHCToolStripMenuItem_Click;
            // 
            // reporteDeEscaneoToolStripMenuItem
            // 
            reporteDeEscaneoToolStripMenuItem.Name = "reporteDeEscaneoToolStripMenuItem";
            reporteDeEscaneoToolStripMenuItem.Size = new Size(183, 22);
            reporteDeEscaneoToolStripMenuItem.Text = "Reporte de escaneo";
            reporteDeEscaneoToolStripMenuItem.Click += reporteDeEscaneoToolStripMenuItem_Click;
            // 
            // reporteToolStripMenuItem
            // 
            reporteToolStripMenuItem.Name = "reporteToolStripMenuItem";
            reporteToolStripMenuItem.Size = new Size(183, 22);
            reporteToolStripMenuItem.Text = "Reporte HC Cargado";
            reporteToolStripMenuItem.Click += reporteToolStripMenuItem_Click;
            // 
            // groupBox1
            // 
            groupBox1.Controls.Add(txtCode);
            groupBox1.Font = new Font("Segoe UI", 25F);
            groupBox1.Location = new Point(12, 27);
            groupBox1.Name = "groupBox1";
            groupBox1.Size = new Size(350, 121);
            groupBox1.TabIndex = 1;
            groupBox1.TabStop = false;
            groupBox1.Text = "Codigo";
            // 
            // txtCode
            // 
            txtCode.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCode.BorderStyle = BorderStyle.None;
            txtCode.Font = new Font("Segoe UI", 38F, FontStyle.Bold);
            txtCode.ForeColor = Color.Firebrick;
            txtCode.Location = new Point(6, 46);
            txtCode.Name = "txtCode";
            txtCode.Size = new Size(338, 68);
            txtCode.TabIndex = 3;
            txtCode.Text = "52427325";
            txtCode.KeyDown += txtCode_KeyDown;
            // 
            // groupBox2
            // 
            groupBox2.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
            groupBox2.Controls.Add(picBx);
            groupBox2.Controls.Add(txtPlant);
            groupBox2.Controls.Add(txtShift);
            groupBox2.Controls.Add(txtName);
            groupBox2.Font = new Font("Segoe UI", 25F);
            groupBox2.Location = new Point(368, 27);
            groupBox2.Name = "groupBox2";
            groupBox2.Size = new Size(816, 249);
            groupBox2.TabIndex = 2;
            groupBox2.TabStop = false;
            groupBox2.Text = "Info";
            // 
            // picBx
            // 
            picBx.Image = Properties.Resources.icons8_scan_barcode_100;
            picBx.Location = new Point(710, 151);
            picBx.Name = "picBx";
            picBx.Size = new Size(100, 85);
            picBx.TabIndex = 7;
            picBx.TabStop = false;
            picBx.Visible = false;
            // 
            // txtPlant
            // 
            txtPlant.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtPlant.BorderStyle = BorderStyle.None;
            txtPlant.Font = new Font("Segoe UI", 35F, FontStyle.Bold);
            txtPlant.ForeColor = Color.Firebrick;
            txtPlant.Location = new Point(6, 173);
            txtPlant.Name = "txtPlant";
            txtPlant.Size = new Size(679, 63);
            txtPlant.TabIndex = 6;
            txtPlant.Text = "Planta 2";
            // 
            // txtShift
            // 
            txtShift.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtShift.BorderStyle = BorderStyle.None;
            txtShift.Font = new Font("Segoe UI", 35F, FontStyle.Bold);
            txtShift.ForeColor = Color.Firebrick;
            txtShift.Location = new Point(6, 105);
            txtShift.Name = "txtShift";
            txtShift.Size = new Size(679, 63);
            txtShift.TabIndex = 5;
            txtShift.Text = "Turno 1";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtName.BorderStyle = BorderStyle.None;
            txtName.Font = new Font("Segoe UI", 35F, FontStyle.Bold);
            txtName.ForeColor = Color.Firebrick;
            txtName.Location = new Point(6, 37);
            txtName.Name = "txtName";
            txtName.Size = new Size(804, 63);
            txtName.TabIndex = 4;
            txtName.Text = "Sariñana, Ximena";
            // 
            // groupBox3
            // 
            groupBox3.Controls.Add(txtCurrentScan);
            groupBox3.Font = new Font("Segoe UI", 25F);
            groupBox3.Location = new Point(12, 154);
            groupBox3.Name = "groupBox3";
            groupBox3.Size = new Size(350, 122);
            groupBox3.TabIndex = 2;
            groupBox3.TabStop = false;
            groupBox3.Text = "Escaneo Actual";
            // 
            // txtCurrentScan
            // 
            txtCurrentScan.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtCurrentScan.BackColor = Color.LightGreen;
            txtCurrentScan.BorderStyle = BorderStyle.None;
            txtCurrentScan.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
            txtCurrentScan.ForeColor = Color.Gray;
            txtCurrentScan.Location = new Point(6, 46);
            txtCurrentScan.Multiline = true;
            txtCurrentScan.Name = "txtCurrentScan";
            txtCurrentScan.Size = new Size(338, 68);
            txtCurrentScan.TabIndex = 5;
            txtCurrentScan.Text = "Sariñana, Ximena";
            // 
            // groupBox4
            // 
            groupBox4.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            groupBox4.BackColor = Color.Silver;
            groupBox4.Controls.Add(lstView);
            groupBox4.FlatStyle = FlatStyle.Flat;
            groupBox4.Font = new Font("Segoe UI", 25F);
            groupBox4.Location = new Point(12, 282);
            groupBox4.Name = "groupBox4";
            groupBox4.Size = new Size(1172, 454);
            groupBox4.TabIndex = 2;
            groupBox4.TabStop = false;
            groupBox4.Text = "Historial de escaneos";
            // 
            // lstView
            // 
            lstView.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            lstView.BackColor = SystemColors.ScrollBar;
            lstView.Location = new Point(6, 51);
            lstView.Name = "lstView";
            lstView.Size = new Size(1160, 397);
            lstView.TabIndex = 7;
            lstView.UseCompatibleStateImageBehavior = false;
            lstView.View = View.Details;
            // 
            // fMain
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(1196, 748);
            Controls.Add(groupBox3);
            Controls.Add(groupBox4);
            Controls.Add(groupBox2);
            Controls.Add(groupBox1);
            Controls.Add(menuStrip1);
            MainMenuStrip = menuStrip1;
            Name = "fMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "fMain";
            Load += fMain_Load;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            groupBox1.ResumeLayout(false);
            groupBox1.PerformLayout();
            groupBox2.ResumeLayout(false);
            groupBox2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)picBx).EndInit();
            groupBox3.ResumeLayout(false);
            groupBox3.PerformLayout();
            groupBox4.ResumeLayout(false);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private MenuStrip menuStrip1;
        private ToolStripMenuItem menuToolStripMenuItem;
        private ToolStripMenuItem cargarHCToolStripMenuItem;
        private ToolStripMenuItem reporteDeEscaneoToolStripMenuItem;
        private ToolStripMenuItem reporteToolStripMenuItem;
        private GroupBox groupBox1;
        private TextBox txtCode;
        private GroupBox groupBox2;
        private GroupBox groupBox3;
        private GroupBox groupBox4;
        private TextBox txtPlant;
        private TextBox txtShift;
        private TextBox txtName;
        private TextBox txtCurrentScan;
        private PictureBox picBx;
        private ListView lstView;
    }
}