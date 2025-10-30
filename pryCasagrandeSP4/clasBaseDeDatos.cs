using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.IO;
using System.Windows.Forms;
using System.Data.OleDb;
using System.Reflection.Emit;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Data;
using System.Drawing;



namespace pryCasagrandeSP4
{
    internal class clasBaseDeDatos
    {
        //Variables de conexión
        OleDbConnection miConexion;   // Maneja la conexión con la base de datos Access

        // MÉTODO CONECTAR A LA BASE DE DATOS
        public void ConectarBase(ToolStripStatusLabel lblMensaje)
        {
            try
            {
                // Crea una conexión a la base de datos Access (.accdb)
                miConexion = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\\..\\BaseDeDatos\\control_transporte.accdb");
                miConexion.Open();  // Abre la conexión
                lblMensaje.Text = "Conexión establecida con Access"; // Mensaje de éxito
            }
            catch (Exception error)
            {
                // Si hay un error, se muestra en la barra de estado
                lblMensaje.Text = "Error de conexión: " + error.Message;
            }
        }

        // MÉTODO CARGAR DATOS EN EL GRÁFICO
        public void CargarChart(Chart chartDatos, string titulo, string ejeY, string consulta, SeriesChartType tipo)
        {
            try
            {
                //Limpia el gráfico anterior
                chartDatos.Series.Clear();
                chartDatos.Titles.Clear();

                // 🟢 Reinicia el máximo para que se ajuste automáticamente
                chartDatos.ChartAreas[0].AxisY.Maximum = double.NaN; // Deja que el gráfico decida el máximo
                chartDatos.ChartAreas[0].RecalculateAxesScale();      // Recalcula el rango del eje Y

                //Configura los ejes y estilo del gráfico
                chartDatos.ChartAreas[0].AxisX.Title = "Camiones";// Título eje X
                chartDatos.ChartAreas[0].AxisY.Title = ejeY;// Título eje Y
                chartDatos.ChartAreas[0].AxisX.MajorGrid.Enabled = false;// Oculta líneas verticales
                chartDatos.ChartAreas[0].AxisX.Interval = 1;// Muestra cada camión
                chartDatos.ChartAreas[0].AxisX.LabelStyle.Angle = -45;// Rota etiquetas del eje X para que se vea mejor

                //Crea la serie (conjunto de barras o puntos)
                Series serie = chartDatos.Series.Add("Camiones");
                serie.ChartType = tipo;// Tipo de gráfico (columna, línea, barra)
                serie.IsValueShownAsLabel = true;// Muestra valores numéricos sobre cada barra
                chartDatos.Titles.Add(titulo);// Agrega título principal al gráfico

                //Se conecta a la base de datos Access
                using (OleDbConnection conexion = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\\..\\BaseDeDatos\\control_transporte.accdb"))
                {
                    conexion.Open(); // Abre la conexión

                    // Ejecuta la consulta SQL recibida por parámetro
                    OleDbCommand comando = new OleDbCommand(consulta, conexion);
                    OleDbDataReader lector = comando.ExecuteReader();

                    //Recorre todos los registros y los agrega al gráfico
                    while (lector.Read())
                    {
                        string camion = lector["Camión"].ToString();// Nombre del camión
                        double valor = Convert.ToDouble(lector[1]);// usa la segunda columna del SELECT
                        int index = serie.Points.AddY(valor);// Agrega el valor al gráfico
                        serie.Points[index].AxisLabel = camion;// Etiqueta debajo del punto/barra
                    }
                }
            }
            catch (Exception ex)
            {
                // Si algo falla (por ejemplo, nombre de columna incorrecto), muestra un mensaje
                MessageBox.Show("Error al generar el gráfico: " + ex.Message);
            }
        }
        // Mostrar kilómetros por camión
        public void MostrarKilometros(Chart chartDatos, SeriesChartType tipo)
        {
            string consulta = "SELECT Camión, Kilómetros FROM transporte";
            CargarChart(chartDatos, "Kilómetros recorridos por camión", "Kilómetros", consulta, tipo);
        }
        // Mostrar kilogramos por camión
        public void MostrarKilogramos(Chart chartDatos, SeriesChartType tipo)
        {
            string consulta = "SELECT Camión, kg FROM transporte";
            CargarChart(chartDatos, "Kilogramos transportados por camión", "Kilogramos", consulta, tipo);
        }
        // Mostrar gasto en combustible por camión
        public void MostrarGastoCombustible(Chart chartDatos, SeriesChartType tipo)
        {
            string consulta = "SELECT Camión, (Litros * Precio) FROM transporte";
            CargarChart(chartDatos, "Gasto en combustible por camión", "Pesos ($)", consulta, tipo);
        }
        // Mostrar gasto total con viáticos por camión
        public void MostrarTotalConViaticos(Chart chartDatos, SeriesChartType tipo)
        {
            string consulta = "SELECT Camión, ((Litros * Precio) + Viáticos) FROM transporte";
            CargarChart(chartDatos, "Gasto total (Combustible + Viáticos)", "Pesos ($)", consulta, tipo);
        }
    }
}
