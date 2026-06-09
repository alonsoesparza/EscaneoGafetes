using ExcelDataReader;
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SQLite;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Xml;
using System.Xml.Linq;

namespace EscaneoGafetesV3
{
    public class DBClass
    {
        static string _dBName;
        public DBClass(string dBName)
        {
            _dBName = dBName;
            CreateDB();
        }
        private void CreateDB()
        {
            string cadenaConexion = $"Data Source={_dBName};Version=3;";

            try
            {
                using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                {
                    conexion.Open();
                    string sqlTablas = @"CREATE TABLE IF NOT EXISTS employees (
                                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        EmpNo TEXT NOT NULL UNIQUE,
                                        LName TEXT NOT NULL,
                                        Shift TEXT NOT NULL,
                                        Plant TEXT NOT NULL,
                                        InputType TEXT NOT NULL
                                    );
                                    CREATE TABLE IF NOT EXISTS scanned (
                                        id INTEGER PRIMARY KEY AUTOINCREMENT,
                                        EmpNo TEXT NOT NULL,
                                        ScanDate TEXT NOT NULL
                                    );";

                    using (SQLiteCommand comando = new SQLiteCommand(sqlTablas, conexion))
                    {
                        comando.ExecuteNonQuery();
                    }
                }
                //MessageBox.Show("Base de datos lista y tablas creadas.", "Éxito");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al configurar BD: " + ex.Message);
            }
        }
        public static void BulkImportEmployees(string excelPath)
        {
            string cadenaConexion = $@"Data Source={_dBName};Version=3;";
            // Esto registra las codificaciones adicionales como la 1252
            System.Text.Encoding.RegisterProvider(System.Text.CodePagesEncodingProvider.Instance);

            try
            {
                using (var stream = File.Open(excelPath, FileMode.Open, FileAccess.Read))
                {
                    // Auto-detecta si es .xls o .xlsx
                    using (var reader = ExcelReaderFactory.CreateReader(stream))
                    {
                        var result = reader.AsDataSet(new ExcelDataSetConfiguration()
                        {
                            ConfigureDataTable = (_) => new ExcelDataTableConfiguration() { UseHeaderRow = true }
                        });

                        DataTable dt = result.Tables[0]; // Tomamos la primera hoja

                        using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                        {
                            conexion.Open();

                            // TRUCO DE RENDIMIENTO: Iniciar una Transacción
                            using (var transaccion = conexion.BeginTransaction())
                            {
                                string sql = "INSERT INTO employees(EmpNo, LName, Shift, Plant, InputType) VALUES(@empNo, @lName, @Shift, @Plant, @InputType)";

                                using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                                {
                                    // Creamos los parámetros una sola vez para reutilizarlos
                                    comando.Parameters.Add("@empNo", DbType.String);
                                    comando.Parameters.Add("@lName", DbType.String);
                                    comando.Parameters.Add("@Shift", DbType.String);
                                    comando.Parameters.Add("@Plant", DbType.String);
                                    comando.Parameters.Add("@InputType", DbType.String);

                                    foreach (DataRow fila in dt.Rows)
                                    {
                                        // Asignamos los valores de las columnas del Excel
                                        comando.Parameters["@empNo"].Value = fila[0];
                                        comando.Parameters["@lName"].Value = fila[1].ToString().Replace(",", " ");
                                        comando.Parameters["@Shift"].Value = fila[2].ToString();
                                        comando.Parameters["@Plant"].Value = fila[3];
                                        comando.Parameters["@InputType"].Value = "Auto";
                                        comando.ExecuteNonQuery();
                                    }
                                }
                                // Al hacer Commit, SQLite guarda todo de golpe en el disco
                                transaccion.Commit();
                            }
                        }
                    }
                }
                Console.WriteLine("Carga masiva completada con éxito.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en la carga masiva: " + ex.Message);
            }
        }
        public static void Inserto(string empNo)
        {
            string cadenaConexion = $@"Data Source={_dBName};Version=3;";
            try
            {
                using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                {
                    conexion.Open();

                    // TRUCO DE RENDIMIENTO: Iniciar una Transacción
                    using (var transaccion = conexion.BeginTransaction())
                    {
                        string sql = "INSERT INTO scanned(EmpNo, ScanDate) VALUES(@empNo, @ScanDate)";

                        using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                        {
                            // Creamos los parámetros una sola vez para reutilizarlos
                            comando.Parameters.Add("@empNo", DbType.String);
                            comando.Parameters.Add("@ScanDate", DbType.String);

                            comando.Parameters["@empNo"].Value = empNo;
                            comando.Parameters["@ScanDate"].Value = DateTime.Now.ToString("yyyy-MM-dd HH:mm:ss");
                            comando.ExecuteNonQuery();
                    
                        }
                        // Al hacer Commit, SQLite guarda todo de golpe en el disco
                        transaccion.Commit();
                    }
                }
                Console.WriteLine("Insercion completada con éxito.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en la Insercion: " + ex.Message);
            }
        }
        public static void InsertoEmployee(string empNo, string LName, string Shift, string Plant)
        {
            string cadenaConexion = $@"Data Source={_dBName};Version=3;";
            try
            {
                using (SQLiteConnection conexion = new SQLiteConnection(cadenaConexion))
                {
                    conexion.Open();

                    // TRUCO DE RENDIMIENTO: Iniciar una Transacción
                    using (var transaccion = conexion.BeginTransaction())
                    {
                        string sql = "INSERT INTO employees(EmpNo, LName, Shift, Plant, InputType) VALUES(@empNo, @lName, @Shift, @Plant, @InputType)";

                        using (SQLiteCommand comando = new SQLiteCommand(sql, conexion))
                        {
                            // Creamos los parámetros una sola vez para reutilizarlos
                            comando.Parameters.Add("@empNo", DbType.String);
                            comando.Parameters.Add("@lName", DbType.String);
                            comando.Parameters.Add("@Shift", DbType.String);
                            comando.Parameters.Add("@Plant", DbType.String);
                            comando.Parameters.Add("@InputType", DbType.String);

                            // Asignamos los valores de las columnas del Excel
                            comando.Parameters["@empNo"].Value = empNo;
                            comando.Parameters["@lName"].Value = LName;
                            comando.Parameters["@Shift"].Value = Shift;
                            comando.Parameters["@Plant"].Value = Plant;
                            comando.Parameters["@InputType"].Value = "Manual";
                            comando.ExecuteNonQuery();
                            
                        }
                        // Al hacer Commit, SQLite guarda todo de golpe en el disco
                        transaccion.Commit();
                    }
                }
                Console.WriteLine("Insercion completada con éxito.");
            }
            catch (Exception ex)
            {
                Console.WriteLine("Error en la Insercion: " + ex.Message);
            }
        }
        public static DataTable GetData(string consulta)
        {
            DataTable tabla = new DataTable();

            // El 'using' asegura que la conexión se cierre y se limpie solita
            using (SQLiteConnection conexion = new SQLiteConnection($@"Data Source={_dBName};Version=3;"))
            {
                try
                {
                    conexion.Open();
                    using (SQLiteDataAdapter adaptador = new SQLiteDataAdapter(consulta, conexion))
                    {
                        // El adaptador llena el DataTable automáticamente
                        adaptador.Fill(tabla);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("¡Rayos! Algo salió mal: " + ex.Message);
                }
            }

            return tabla;
        }
    }
}
