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
            this.button3 = new System.Windows.Forms.Button();
            this.button4 = new System.Windows.Forms.Button();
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
            this.chartDatos.Location = new System.Drawing.Point(155, 49);
            this.chartDatos.Name = "chartDatos";
            series1.ChartArea = "ChartArea1";
            series1.Legend = "Legend1";
            series1.Name = "Series1";
            this.chartDatos.Series.Add(series1);
            this.chartDatos.Size = new System.Drawing.Size(543, 362);
            this.chartDatos.TabIndex = 0;
            // 
            // statusStripConexion
            // 
            this.statusStripConexion.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.lblMensajeConexion});
            this.statusStripConexion.Location = new System.Drawing.Point(0, 472);
            this.statusStripConexion.Name = "statusStripConexion";
            this.statusStripConexion.Size = new System.Drawing.Size(710, 22);
            this.statusStripConexion.TabIndex = 1;
            this.statusStripConexion.Text = "statusStripMensaje";
            // 
            // lblMensajeConexion
            // 
            this.lblMensajeConexion.Name = "lblMensajeConexion";
            this.lblMensajeConexion.Size = new System.Drawing.Size(12, 17);
            this.lblMensajeConexion.Text = "-";
            // 
            // lblTipodeGrafico
            // 
            this.lblTipodeGrafico.AutoSize = true;
            this.lblTipodeGrafico.Location = new System.Drawing.Point(12, 40);
            this.lblTipodeGrafico.Name = "lblTipodeGrafico";
            this.lblTipodeGrafico.Size = new System.Drawing.Size(78, 13);
            this.lblTipodeGrafico.TabIndex = 2;
            this.lblTipodeGrafico.Text = "Tipo de grafico";
            // 
            // cboTipoDeGrafico
            // 
            this.cboTipoDeGrafico.FormattingEnabled = true;
            this.cboTipoDeGrafico.Location = new System.Drawing.Point(15, 74);
            this.cboTipoDeGrafico.Name = "cboTipoDeGrafico";
            this.cboTipoDeGrafico.Size = new System.Drawing.Size(121, 21);
            this.cboTipoDeGrafico.TabIndex = 3;
            // 
            // btnKmxCamión
            // 
            this.btnKmxCamión.Location = new System.Drawing.Point(15, 110);
            this.btnKmxCamión.Name = "btnKmxCamión";
            this.btnKmxCamión.Size = new System.Drawing.Size(88, 44);
            this.btnKmxCamión.TabIndex = 4;
            this.btnKmxCamión.Text = "Kilometros por Camión";
            this.btnKmxCamión.UseVisualStyleBackColor = true;
            // 
            // btnGastosxCamión
            // 
            this.btnGastosxCamión.Location = new System.Drawing.Point(15, 160);
            this.btnGastosxCamión.Name = "btnGastosxCamión";
            this.btnGastosxCamión.Size = new System.Drawing.Size(88, 45);
            this.btnGastosxCamión.TabIndex = 5;
            this.btnGastosxCamión.Text = "Gastos por Camión";
            this.btnGastosxCamión.UseVisualStyleBackColor = true;
            // 
            // button3
            // 
            this.button3.Location = new System.Drawing.Point(15, 211);
            this.button3.Name = "button3";
            this.button3.Size = new System.Drawing.Size(75, 23);
            this.button3.TabIndex = 6;
            this.button3.Text = "button3";
            this.button3.UseVisualStyleBackColor = true;
            // 
            // button4
            // 
            this.button4.Location = new System.Drawing.Point(15, 289);
            this.button4.Name = "button4";
            this.button4.Size = new System.Drawing.Size(75, 23);
            this.button4.TabIndex = 7;
            this.button4.Text = "button4";
            this.button4.UseVisualStyleBackColor = true;
            // 
            // frmInicio
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(710, 494);
            this.Controls.Add(this.button4);
            this.Controls.Add(this.button3);
            this.Controls.Add(this.btnGastosxCamión);
            this.Controls.Add(this.btnKmxCamión);
            this.Controls.Add(this.cboTipoDeGrafico);
            this.Controls.Add(this.lblTipodeGrafico);
            this.Controls.Add(this.statusStripConexion);
            this.Controls.Add(this.chartDatos);
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.Name = "frmInicio";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Estadísticas por Camion";
            this.WindowState = System.Windows.Forms.FormWindowState.Minimized;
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
        private System.Windows.Forms.Button button3;
        private System.Windows.Forms.Button button4;
    }
}