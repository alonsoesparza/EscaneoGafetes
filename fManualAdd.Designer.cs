namespace EscaneoGafetesV3
{
    partial class fManualAdd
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
            txtEmpNo = new TextBox();
            txtName = new TextBox();
            label1 = new Label();
            cbShift = new ComboBox();
            cbPlant = new ComboBox();
            label2 = new Label();
            label3 = new Label();
            label4 = new Label();
            btnSave = new Button();
            SuspendLayout();
            // 
            // txtEmpNo
            // 
            txtEmpNo.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtEmpNo.BorderStyle = BorderStyle.FixedSingle;
            txtEmpNo.Font = new Font("Segoe UI", 38F, FontStyle.Bold);
            txtEmpNo.ForeColor = Color.Firebrick;
            txtEmpNo.Location = new Point(165, 12);
            txtEmpNo.Name = "txtEmpNo";
            txtEmpNo.ReadOnly = true;
            txtEmpNo.Size = new Size(658, 75);
            txtEmpNo.TabIndex = 4;
            txtEmpNo.TabStop = false;
            txtEmpNo.Text = "52427325";
            // 
            // txtName
            // 
            txtName.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
            txtName.BorderStyle = BorderStyle.FixedSingle;
            txtName.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
            txtName.ForeColor = Color.Firebrick;
            txtName.Location = new Point(165, 93);
            txtName.Name = "txtName";
            txtName.Size = new Size(658, 61);
            txtName.TabIndex = 0;
            txtName.Text = "Catalina Hernandez Agundez";
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 25F);
            label1.Location = new Point(16, 28);
            label1.Name = "label1";
            label1.Size = new Size(143, 46);
            label1.TabIndex = 6;
            label1.Text = "Numero";
            // 
            // cbShift
            // 
            cbShift.Font = new Font("Segoe UI", 30F);
            cbShift.FormattingEnabled = true;
            cbShift.Items.AddRange(new object[] { "1", "2" });
            cbShift.Location = new Point(165, 160);
            cbShift.Name = "cbShift";
            cbShift.Size = new Size(163, 62);
            cbShift.TabIndex = 1;
            // 
            // cbPlant
            // 
            cbPlant.Font = new Font("Segoe UI", 30F);
            cbPlant.FormattingEnabled = true;
            cbPlant.Items.AddRange(new object[] { "AEM2", "AEM3" });
            cbPlant.Location = new Point(614, 160);
            cbPlant.Name = "cbPlant";
            cbPlant.Size = new Size(209, 62);
            cbPlant.TabIndex = 1;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 25F);
            label2.Location = new Point(16, 101);
            label2.Name = "label2";
            label2.Size = new Size(144, 46);
            label2.TabIndex = 9;
            label2.Text = "Nombre";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 25F);
            label3.Location = new Point(55, 168);
            label3.Name = "label3";
            label3.Size = new Size(108, 46);
            label3.TabIndex = 10;
            label3.Text = "Turno";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 25F);
            label4.Location = new Point(500, 167);
            label4.Name = "label4";
            label4.Size = new Size(112, 46);
            label4.TabIndex = 11;
            label4.Text = "Planta";
            // 
            // btnSave
            // 
            btnSave.BackColor = Color.Red;
            btnSave.Font = new Font("Segoe UI", 12F, FontStyle.Bold);
            btnSave.ForeColor = Color.White;
            btnSave.Location = new Point(12, 268);
            btnSave.Name = "btnSave";
            btnSave.Size = new Size(104, 55);
            btnSave.TabIndex = 3;
            btnSave.Text = "Guardar";
            btnSave.UseVisualStyleBackColor = false;
            btnSave.Click += btnSave_Click;
            // 
            // fManualAdd
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.White;
            ClientSize = new Size(835, 335);
            Controls.Add(btnSave);
            Controls.Add(label4);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(cbPlant);
            Controls.Add(cbShift);
            Controls.Add(label1);
            Controls.Add(txtName);
            Controls.Add(txtEmpNo);
            MaximizeBox = false;
            MinimizeBox = false;
            Name = "fManualAdd";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "fManualAdd";
            Load += fManualAdd_Load;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private TextBox txtEmpNo;
        private TextBox txtName;
        private Label label1;
        private ComboBox cbShift;
        private ComboBox cbPlant;
        private Label label2;
        private Label label3;
        private Label label4;
        private Button btnSave;
    }
}