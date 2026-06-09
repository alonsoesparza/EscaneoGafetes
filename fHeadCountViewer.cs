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
    public partial class fHeadCountViewer : Form
    {
        public fHeadCountViewer()
        {
            InitializeComponent();
        }

        private void fHeadCountViewer_Load(object sender, EventArgs e)
        {
            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string FullPathDB = Path.Combine(exePath, "asistencia.db");
            DBClass dB = new DBClass(FullPathDB);
            string sql = "SELECT * FROM employees"; // Tu consulta aquí
            dgvDatos.DataSource = DBClass.GetData(sql);
            dgvDatos.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
        }
    }
}
