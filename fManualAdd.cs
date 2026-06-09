using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace EscaneoGafetesV3
{
    public partial class fManualAdd : Form
    {
        public string code;
        public fManualAdd()
        {
            InitializeComponent();
        }

        private void fManualAdd_Load(object sender, EventArgs e)
        {
            txtEmpNo.Text = code;
            txtName.Clear();
            txtName.Focus();
            cbPlant.SelectedIndex = -1;
            cbShift.SelectedIndex = -1;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if(txtName.Text.Length > 0 && cbShift.SelectedIndex > -1 && cbPlant.SelectedIndex > -1)
            {
                DBClass.InsertoEmployee(txtEmpNo.Text, txtName.Text.Trim(), cbShift.SelectedItem.ToString(), cbPlant.SelectedItem.ToString());
                this.DialogResult = DialogResult.OK;
            }
            else
            {
                MessageBox.Show("Por favor, complete todos los campos.", "Campos incompletos", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }
    }
}
