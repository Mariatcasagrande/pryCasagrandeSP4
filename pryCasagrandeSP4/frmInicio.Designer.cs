namespace pryCasagrandeSP4
{
    partial class frmInicio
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series1 = new System.Windows.Forms.DataVisualization.Charting.Series();
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(frmInicio));
            this.chartDatos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.statusStripConexion = new System.Windows.Forms.StatusStrip();
            this.lblMensajeConexion = new System.Windows.Forms.ToolStripStatusLabel();
            this.lblTipodeGrafico = new System.Windows.Forms.Label();
            this.cboTipoDeGrafico = new System.Windows.Forms.ComboBox();
            this.btnKmxCamión = new System.Windows.Forms.Button();
            this.btnGastosxCamión = new System.Windows.Forms.Button();
            this.btnKlgxCamion = new System.Windows.Forms.Button();
            this.btnViaticosxCamion = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.chartDatos)).BeginInit();
            this.statusStripConexion.SuspendLayout();
            this.SuspendLayout();
            // 
            // chartDatos
            // 
            chartArea1.Name = "ChartArea1";
            this.chartDatos.ChartAreas.Add(chartArea1);
            legend1.Name = "Legend1";
            this.chartDatos.Legends.Add(legend1);
            this.chartDatos.Location = new System.Drawing.Point(210, 24);
            this.chartDatos.Margin = new System.Windows.Forms.Padding(4);
            this.chartDatos.Name = "chartDatos";
            this.chartDatos.Palette = System.Windows.Forms.DataVisualization.Charting.ChartColorPalette.SeaGreen;
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDatos.Series.Add(series1);
            this.chartDatos.Size = new System.Drawing.Size(895, 569);
            this.chartDatos.TabIndex = 0;
            // 
            // statusStripConexion
            // 
            this.statusStripConexion.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.statusStripConexion.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblMensajeConexion});
            this.statusStripConexion.Location = new System.Drawing.Point(0, 597);
            this.statusStripConexion.Name = "statusStripConexion";
            this.statusStripConexion.Padding = new System.Windows.Forms.Padding(1, 0, 19, 0);
            this.statusStripConexion.Size = new System.Drawing.Size(1105, 26);
            this.statusStripConexion.TabIndex = 1;
            this.statusStripConexion.Text = "statusStripMensaje";
            // 
            // lblMensajeConexion
            // 
            this.lblMensajeConexion.Name = "lblMensajeConexion";
            this.lblMensajeConexion.Size = new System.Drawing.Size(15, 20);
            this.lblMensajeConexion.Text = "-";
            // 
            // lblTipodeGrafico
            // 
            this.lblTipodeGrafico.AutoSize = true;
            this.lblTipodeGrafico.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTipodeGrafico.Location = new System.Drawing.Point(17, 24);
            this.lblTipodeGrafico.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTipodeGrafico.Name = "lblTipodeGrafico";
            this.lblTipodeGrafico.Size = new System.Drawing.Size(124, 20);
            this.lblTipodeGrafico.TabIndex = 2;
            this.lblTipodeGrafico.Text = "Tipo de Gráfico";
            // 
            // cboTipoDeGrafico
            // 
            this.cboTipoDeGrafico.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboTipoDeGrafico.FormattingEnabled = true;
            this.cboTipoDeGrafico.Items.AddRange(new object[] {
            "Gráfico de columna",
            "Gráfico de línea",
            "Gráfico de barra"});
            this.cboTipoDeGrafico.Location = new System.Drawing.Point(20, 60);
            this.cboTipoDeGrafico.Margin = new System.Windows.Forms.Padding(4);
            this.cboTipoDeGrafico.Name = "cboTipoDeGrafico";
            this.cboTipoDeGrafico.Size = new System.Drawing.Size(160, 28);
            this.cboTipoDeGrafico.TabIndex = 3;
            // 
            // btnKmxCamión
            // 
            this.btnKmxCamión.BackColor = System.Drawing.Color.PaleGreen;
            this.btnKmxCamión.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKmxCamión.Location = new System.Drawing.Point(20, 135);
            this.btnKmxCamión.Margin = new System.Windows.Forms.Padding(4);
            this.btnKmxCamión.Name = "btnKmxCamión";
            this.btnKmxCamión.Size = new System.Drawing.Size(160, 54);
            this.btnKmxCamión.TabIndex = 4;
            this.btnKmxCamión.Text = "Kilometros por Camión";
            this.btnKmxCamión.UseVisualStyleBackColor = false;
            this.btnKmxCamión.Click += new System.EventHandler(this.btnKmxCamión_Click);
            // 
            // btnGastosxCamión
            // 
            this.btnGastosxCamión.BackColor = System.Drawing.Color.PaleGreen;
            this.btnGastosxCamión.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGastosxCamión.Location = new System.Drawing.Point(19, 197);
            this.btnGastosxCamión.Margin = new System.Windows.Forms.Padding(4);
            this.btnGastosxCamión.Name = "btnGastosxCamión";
            this.btnGastosxCamión.Size = new System.Drawing.Size(161, 54);
            this.btnGastosxCamión.TabIndex = 5;
            this.btnGastosxCamión.Text = "Gastos por Camión";
            this.btnGastosxCamión.UseVisualStyleBackColor = false;
            this.btnGastosxCamión.Click += new System.EventHandler(this.btnGastosxCamión_Click);
            // 
            // btnKlgxCamion
            // 
            this.btnKlgxCamion.BackColor = System.Drawing.Color.PaleGreen;
            this.btnKlgxCamion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnKlgxCamion.Location = new System.Drawing.Point(20, 259);
            this.btnKlgxCamion.Margin = new System.Windows.Forms.Padding(4);
            this.btnKlgxCamion.Name = "btnKlgxCamion";
            this.btnKlgxCamion.Size = new System.Drawing.Size(160, 54);
            this.btnKlgxCamion.TabIndex = 6;
            this.btnKlgxCamion.Text = "Kilogramos por Camión";
            this.btnKlgxCamion.UseVisualStyleBackColor = false;
            this.btnKlgxCamion.Click += new System.EventHandler(this.btnKlgxCamion_Click);
            // 
            // btnViaticosxCamion
            // 
            this.btnViaticosxCamion.BackColor = System.Drawing.Color.PaleGreen;
            this.btnViaticosxCamion.Font = new System.Drawing.Font("Microsoft Sans Serif", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnViaticosxCamion.Location = new System.Drawing.Point(20, 321);
            this.btnViaticosxCamion.Margin = new System.Windows.Forms.Padding(4);
            this.btnViaticosxCamion.Name = "btnViaticosxCamion";
            this.btnViaticosxCamion.Size = new System.Drawing.Size(160, 54);
            this.btnViaticosxCamion.TabIndex = 7;
            this.btnViaticosxCamion.Text = "Viáticos por Camión";
            this.btnViaticosxCamion.UseVisualStyleBackColor = false;
            this.btnViaticosxCamion.Click += new System.EventHandler(this.btnViaticosxCamion_Click);
            // 
            // frmInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.AliceBlue;
            this.ClientSize = new System.Drawing.Size(1105, 623);
            this.Controls.Add(this.btnViaticosxCamion);
            this.Controls.Add(this.btnKlgxCamion);
            this.Controls.Add(this.btnGastosxCamión);
            this.Controls.Add(this.btnKmxCamión);
            this.Controls.Add(this.cboTipoDeGrafico);
            this.Controls.Add(this.lblTipodeGrafico);
            this.Controls.Add(this.statusStripConexion);
            this.Controls.Add(this.chartDatos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Margin = new System.Windows.Forms.Padding(4);
            this.Name = "frmInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Estadísticas por Camión";
            this.Load += new System.EventHandler(this.frmInicio_Load);
            ((System.ComponentModel.ISupportInitialize)(this.chartDatos)).EndInit();
            this.statusStripConexion.ResumeLayout(false);
            this.statusStripConexion.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataVisualization.Charting.Chart chartDatos;
        private System.Windows.Forms.StatusStrip statusStripConexion;
        private System.Windows.Forms.ToolStripStatusLabel lblMensajeConexion;
        private System.Windows.Forms.Label lblTipodeGrafico;
        private System.Windows.Forms.ComboBox cboTipoDeGrafico;
        private System.Windows.Forms.Button btnKmxCamión;
        private System.Windows.Forms.Button btnGastosxCamión;
        private System.Windows.Forms.Button btnKlgxCamion;
        private System.Windows.Forms.Button btnViaticosxCamion;
    }
}