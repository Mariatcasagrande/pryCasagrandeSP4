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



namespace pryCasagrandeSP4
{
    internal class clasBaseDeDatos
    {
        OleDbConnection miConexion;
        OleDbCommand miComando;

        public void ConectarBase(ToolStripStatusLabel lblMensaje)
        {
            try
            {
                miConexion = new OleDbConnection("Provider=Microsoft.ACE.OLEDB.12.0;Data Source=..\\..\\BaseDeDatos\\control_transporte.accdb");
                miConexion.Open();
                lblMensaje.Text = "Conexion Acces";
                miConexion.Close();

            }
            catch (Exception error) 
            {
                lblMensaje.Text = error.Message;
            }
        }   
        public void HacerGrafico(Chart chartDatos)
        {
            // suponemos que 'tabla' es un objeto de tipo DataTable
            // con los campos 'ValorY' y 'ValorX'
            //chartDatos.Series.Clear(); // se limpia la colección de Series
            //chartDatos.Series.Add("Datos de la Tabla"); // se agrega una nueva serie
            //int i = 0;
            //foreach (DataRow dr in .Rows)
            //{
            // se agrega un nuevo punto de datos a la serie
            //   chartDatos.Series[0].Points.Add((double)dr["ValorY"]); // valor para el eje Y
            // al mismo punto se asigna el valor para el eje X (etiqueta)
            // chartDatos.Series[0].Points[i].AxisLabel = dr["ValorX"].ToString();
            //i++; // incrementa el indice para referenciar al punto agregado
            //}
           
             
        //    chartDatos.Series.Clear(); // se limpia la colección de Series
        //    chartDatos.DataBindTable(tabla.DefaultView, "Cultivo"); // se agrega una nueva serie
        //    int[] valores = new int[] { 1, 4, 3, 8, 2 };
        //    for (int i = 0; i < valores.Length; i++)
        //    {
        //        chartDatos.Series[0].Points.Add(valores[i]);
        //    }
        }
    }
}
