using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SQLite;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace EscaneoGafetesV3
{
    public partial class fMain : Form
    {
        DBClass? dB;
        public fMain()
        {
            InitializeComponent();
        }
        private void fMain_Load(object sender, EventArgs e)
        {
            string exePath = AppDomain.CurrentDomain.BaseDirectory;
            string FullPathDB = Path.Combine(exePath, "asistencia.db");
            dB = new DBClass(FullPathDB);
            Clean();
        }
        private void cargarHCToolStripMenuItem_Click(object sender, EventArgs e)
        {
            // 1. Instanciar el cuadro de diálogo
            using (OpenFileDialog openFileDialog = new OpenFileDialog())
            {
                // 2. Configuración del diálogo
                openFileDialog.Title = "Seleccionar archivo de Excel para importar empleados";
                openFileDialog.InitialDirectory = Environment.GetFolderPath(Environment.SpecialFolder.Desktop);

                // Filtro para mostrar solo archivos de Excel (.xls y .xlsx)
                openFileDialog.Filter = "Archivos de Excel (*.xlsx; *.xls)|*.xlsx;*.xls|Todos los archivos (*.*)|*.*";
                openFileDialog.FilterIndex = 1;
                openFileDialog.RestoreDirectory = true;

                // 3. Mostrar el diálogo y verificar si el usuario dio clic en "Abrir"
                if (openFileDialog.ShowDialog() == DialogResult.OK)
                {
                    // Obtener la ruta del archivo seleccionado
                    string rutaArchivo = openFileDialog.FileName;

                    try
                    {
                        // Cambiar el cursor a "espera" para que el usuario sepa que está trabajando
                        Cursor.Current = Cursors.WaitCursor;

                        // Llamar a la función bulk que creamos anteriormente
                        DBClass.BulkImportEmployees(rutaArchivo);

                        MessageBox.Show("¡Datos cargados exitosamente!", "Proceso Terminado",
                                        MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show($"Error al procesar el archivo: {ex.Message}", "Error",
                                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    finally
                    {
                        // Regresar el cursor a la normalidad
                        Cursor.Current = Cursors.Default;
                    }
                }
            }
        }
        private void reporteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            fHeadCountViewer f = new fHeadCountViewer();
            f.ShowDialog();
        }
        private void Clean()
        {
            txtCode.Clear();
            txtName.Clear();
            txtShift.Clear();
            txtPlant.Clear();

            txtCurrentScan.Clear();
            lstView.Items.Clear();

            picBx.Visible = false;

            // Configuración básica
            lstView.View = View.Details; // Modo tabla
            lstView.FullRowSelect = true; // Seleccionar toda la fila
            lstView.GridLines = true;      // Mostrar líneas

            // Agregar columnas
            lstView.Columns.Add("NumEmp", 100);
            lstView.Columns.Add("Nom", 200);
        }
        private void txtCode_KeyDown(object sender, KeyEventArgs e)
        {
            picBx.Visible = false;
            if (e.KeyCode == Keys.Enter)
            {
                e.SuppressKeyPress = true;
                string codigoEscaneado = txtCode.Text.Trim();
                txtCurrentScan.Text = $"{codigoEscaneado}";
                if (!string.IsNullOrEmpty(codigoEscaneado))
                {
                    if (CheckIfExist(codigoEscaneado))
                    {
                        if (CheckIfScanned(codigoEscaneado))
                        {
                            picBx.Visible = true;
                            AddToLog(codigoEscaneado, $@"{txtName.Text} [REescaneado]");
                        }
                    }
                    else
                    {
                        DialogResult resultado = MessageBox.Show("El empleado no existe, ¿Deseas agregarlo?", "Confirmación", MessageBoxButtons.YesNo, MessageBoxIcon.Question);
                        // Evaluamos la respuesta
                        if (resultado == DialogResult.Yes)
                        {
                            AddNewEmployee(codigoEscaneado);
                            CheckIfExist(codigoEscaneado);
                            if (CheckIfScanned(codigoEscaneado))
                            {
                                picBx.Visible = true;
                                AddToLog(codigoEscaneado, $@"{txtName.Text} [REescaneado]");
                            }
                            else
                            {
                                AddToLog(codigoEscaneado, $@"{txtName.Text} [Insertado OK] [MANUAL]");
                            }
                        }
                        else
                        {
                            AddToLog(codigoEscaneado, "No Existe");
                        }
                    }
                    txtCode.Clear();
                }
            }
        }
        private bool CheckIfExist(string code)
        {
            string sql = $@"SELECT LName, Shift, Plant FROM employees WHERE EmpNo = '{code}';";
            using (DataTable dT = DBClass.GetData(sql))
            {
                if (dT.Rows.Count > 0)
                {
                    foreach (DataRow dr in dT.Rows)
                    {
                        txtName.Text = dr[0].ToString().Replace(",", " ");
                        txtShift.Text = $@"Turno: {dr[1].ToString()}";
                        txtPlant.Text = $@"Planta: {dr[2].ToString()}";
                    }
                    return true;
                }
                else
                {
                    return false;
                }
            }
        }
        private bool CheckIfScanned(string code)
        {
            string sql = $@"SELECT EmpNo, ScanDate FROM scanned WHERE EmpNo = '{code}';";
            using (DataTable dT = DBClass.GetData(sql))
            {
                if (dT.Rows.Count > 0)
                {
                    return true;
                }
                else
                {
                    DBClass.Inserto(code);
                    AddToLog(code, $@"{txtName.Text} [Insertado OK]");
                    return false;
                }
            }
        }
        private void AddNewEmployee(string code) {
            using (fManualAdd ventana = new fManualAdd())
            {
                ventana.code = code;
                DialogResult resultado = ventana.ShowDialog();
            }
        }
        private void AddToLog(string code, string name)
        {
            if (lstView.Items.Count > 500)
            {
                lstView.Items.Clear();
            }

            lstView.Items.Insert(0, new ListViewItem(new[] { code, name }));
            lstView.AutoResizeColumns(ColumnHeaderAutoResizeStyle.ColumnContent);
        }
        public void ExportCSV(string consultaSql, string nombreArchivo)
        {
            // 1. Obtenemos los datos con la función que ya tenemos
            DataTable dt = DBClass.GetData(consultaSql);

            if (dt.Rows.Count == 0)
            {
                MessageBox.Show("No hay datos para exportar.");
                return;
            }

            try
            {
                StringBuilder sb = new StringBuilder();

                // 2. Crear los encabezados de las columnas
                string[] nombresColumnas = dt.Columns.Cast<DataColumn>()
                                             .Select(column => column.ColumnName)
                                             .ToArray();
                sb.AppendLine(string.Join(",", nombresColumnas));

                // 3. Crear las filas
                foreach (DataRow fila in dt.Rows)
                {
                    string[] campos = fila.ItemArray.Select(campo => campo.ToString()).ToArray();
                    sb.AppendLine(string.Join(",", campos));
                }

                // 4. Guardar el archivo físicamente
                // Usamos Encoding.UTF8 con el "sig" para que Excel reconozca tildes y caracteres
                File.WriteAllText(nombreArchivo, sb.ToString(), Encoding.UTF8);

                // 5. ¡La magia! Abrir el archivo con el programa predeterminado (Excel)
                Process.Start(new ProcessStartInfo(nombreArchivo) { UseShellExecute = true });
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al exportar: " + ex.Message);
            }
        }
        private void reporteDeEscaneoToolStripMenuItem_Click(object sender, EventArgs e)
        {
            string fileName = $"ReporteEscaneo_{DateTime.Now:yyyyMMdd_HHmmss}.csv";
            ExportCSV($@"SELECT A.EmpNo, LName, Shift, ScanDate, Plant, InputType FROM scanned A LEFT JOIN employees E ON (A.EmpNo = E.EmpNo);", fileName);
        }
    }

}
