using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static System.Windows.Forms.VisualStyles.VisualStyleElement;
using System.Windows.Forms.DataVisualization.Charting;

namespace pryCasagrandeSP4
{
    public partial class frmInicio : Form
    {
        private clasBaseDeDatos ConexionBaseOL;

        public frmInicio()
        {
            InitializeComponent();
        }

        private SeriesChartType ObtenerTipoGrafico()
        {
            // Primero, validamos que haya una selección
            if (cboTipoDeGrafico.SelectedItem == null)
            {
                MessageBox.Show("Por favor, seleccioná un tipo de gráfico antes de continuar.",
                                "Tipo de gráfico no seleccionado",
                                MessageBoxButtons.OK,
                                MessageBoxIcon.Warning);
                // No salimos del programa, solo devolvemos un tipo por defecto
                return SeriesChartType.Column;
            }
            else
            {
                switch (cboTipoDeGrafico.SelectedItem.ToString())
                {
                    case "Gráfico de columna": return SeriesChartType.Column;
                    case "Gráfico de línea": return SeriesChartType.Line;
                    case "Gráfico de barra": return SeriesChartType.Bar;
                    case "Gráfico circular": return SeriesChartType.Pie;
                    default: return SeriesChartType.Column;
                }
            }
        }

        private void frmInicio_Load(object sender, EventArgs e)
        {
            ConexionBaseOL = new clasBaseDeDatos();
            ConexionBaseOL.ConectarBase(lblMensajeConexion);
        }

        private void btnKmxCamión_Click(object sender, EventArgs e)
        {
            ConexionBaseOL.MostrarKilometros(chartDatos, ObtenerTipoGrafico());
        }

        private void btnKlgxCamion_Click(object sender, EventArgs e)
        {
            ConexionBaseOL.MostrarKilogramos(chartDatos, ObtenerTipoGrafico());
        }

        private void btnGastosxCamión_Click(object sender, EventArgs e)
        {
            ConexionBaseOL.MostrarGastoCombustible(chartDatos, ObtenerTipoGrafico());
        }

        private void btnViaticosxCamion_Click(object sender, EventArgs e)
        {
            ConexionBaseOL.MostrarTotalConViaticos(chartDatos, ObtenerTipoGrafico());
        }
    }

}

