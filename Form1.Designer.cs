namespace ordenamientoMultihilo
{
    partial class Form1
    {
        /// <summary>
        /// Variable del diseñador necesaria.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Limpiar los recursos que se estén usando.
        /// </summary>
        /// <param name="disposing">true si los recursos administrados se deben desechar; false en caso contrario.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Código generado por el Diseñador de Windows Forms

        /// <summary>
        /// Método necesario para admitir el Diseñador. No se puede modificar
        /// el contenido de este método con el editor de código.
        /// </summary>
        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea3 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend3 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            System.Windows.Forms.DataVisualization.Charting.Series series3 = new System.Windows.Forms.DataVisualization.Charting.Series();
            this.progressBurbuja = new System.Windows.Forms.ProgressBar();
            this.lblBurbuja = new System.Windows.Forms.Label();
            this.progressQuick = new System.Windows.Forms.ProgressBar();
            this.lblQuick = new System.Windows.Forms.Label();
            this.progressMerge = new System.Windows.Forms.ProgressBar();
            this.progressSelect = new System.Windows.Forms.ProgressBar();
            this.lblMerge = new System.Windows.Forms.Label();
            this.lblSelect = new System.Windows.Forms.Label();
            this.label5 = new System.Windows.Forms.Label();
            this.txtCantidad = new System.Windows.Forms.TextBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.btnDetener = new System.Windows.Forms.Button();
            this.chartTiempos = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.btnIniciar = new System.Windows.Forms.Button();
            this.bgBurbuja = new System.ComponentModel.BackgroundWorker();
            this.bgQuick = new System.ComponentModel.BackgroundWorker();
            this.bgMerge = new System.ComponentModel.BackgroundWorker();
            this.bgSelect = new System.ComponentModel.BackgroundWorker();
            ((System.ComponentModel.ISupportInitialize)(this.chartTiempos)).BeginInit();
            this.SuspendLayout();
            // 
            // progressBurbuja
            // 
            this.progressBurbuja.Location = new System.Drawing.Point(138, 59);
            this.progressBurbuja.Name = "progressBurbuja";
            this.progressBurbuja.Size = new System.Drawing.Size(637, 47);
            this.progressBurbuja.TabIndex = 0;
            // 
            // lblBurbuja
            // 
            this.lblBurbuja.AutoSize = true;
            this.lblBurbuja.Location = new System.Drawing.Point(12, 75);
            this.lblBurbuja.Name = "lblBurbuja";
            this.lblBurbuja.Size = new System.Drawing.Size(91, 20);
            this.lblBurbuja.TabIndex = 1;
            this.lblBurbuja.Text = "Burbuja 0%";
            // 
            // progressQuick
            // 
            this.progressQuick.Location = new System.Drawing.Point(138, 158);
            this.progressQuick.Name = "progressQuick";
            this.progressQuick.Size = new System.Drawing.Size(637, 49);
            this.progressQuick.TabIndex = 2;
            // 
            // lblQuick
            // 
            this.lblQuick.AutoSize = true;
            this.lblQuick.Location = new System.Drawing.Point(12, 187);
            this.lblQuick.Name = "lblQuick";
            this.lblQuick.Size = new System.Drawing.Size(103, 20);
            this.lblQuick.TabIndex = 3;
            this.lblQuick.Text = "Quicksort 0%";
            // 
            // progressMerge
            // 
            this.progressMerge.Location = new System.Drawing.Point(138, 259);
            this.progressMerge.Name = "progressMerge";
            this.progressMerge.Size = new System.Drawing.Size(637, 49);
            this.progressMerge.TabIndex = 4;
            // 
            // progressSelect
            // 
            this.progressSelect.Location = new System.Drawing.Point(138, 373);
            this.progressSelect.Name = "progressSelect";
            this.progressSelect.Size = new System.Drawing.Size(637, 49);
            this.progressSelect.TabIndex = 5;
            // 
            // lblMerge
            // 
            this.lblMerge.AutoSize = true;
            this.lblMerge.Location = new System.Drawing.Point(0, 288);
            this.lblMerge.Name = "lblMerge";
            this.lblMerge.Size = new System.Drawing.Size(108, 20);
            this.lblMerge.TabIndex = 6;
            this.lblMerge.Text = "Mergesort 0%";
            // 
            // lblSelect
            // 
            this.lblSelect.AutoSize = true;
            this.lblSelect.Location = new System.Drawing.Point(0, 393);
            this.lblSelect.Name = "lblSelect";
            this.lblSelect.Size = new System.Drawing.Size(132, 20);
            this.lblSelect.TabIndex = 7;
            this.lblSelect.Text = "SelectionSort 0%";
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Location = new System.Drawing.Point(27, 491);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(225, 20);
            this.label5.TabIndex = 8;
            this.label5.Text = "Ingrese numero de elementos:";
            // 
            // txtCantidad
            // 
            this.txtCantidad.Location = new System.Drawing.Point(272, 485);
            this.txtCantidad.Name = "txtCantidad";
            this.txtCantidad.Size = new System.Drawing.Size(144, 26);
            this.txtCantidad.TabIndex = 9;
            // 
            // btnGenerar
            // 
            this.btnGenerar.Location = new System.Drawing.Point(267, 517);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(149, 38);
            this.btnGenerar.TabIndex = 10;
            this.btnGenerar.Text = "Generar Datos";
            this.btnGenerar.UseVisualStyleBackColor = true;
            this.btnGenerar.Click += new System.EventHandler(this.btnGenerar_Click);
            // 
            // btnDetener
            // 
            this.btnDetener.Location = new System.Drawing.Point(759, 491);
            this.btnDetener.Name = "btnDetener";
            this.btnDetener.Size = new System.Drawing.Size(179, 32);
            this.btnDetener.TabIndex = 11;
            this.btnDetener.Text = "Detener Ejecucion";
            this.btnDetener.UseVisualStyleBackColor = true;
            this.btnDetener.Click += new System.EventHandler(this.btnDetener_Click);
            // 
            // chartTiempos
            // 
            chartArea3.Name = "ChartArea1";
            this.chartTiempos.ChartAreas.Add(chartArea3);
            legend3.Name = "Legend1";
            this.chartTiempos.Legends.Add(legend3);
            this.chartTiempos.Location = new System.Drawing.Point(255, 585);
            this.chartTiempos.Name = "chartTiempos";
            series3.ChartArea = "ChartArea1";
            series3.Legend = "Legend1";
            series3.Name = "Series1";
            this.chartTiempos.Series.Add(series3);
            this.chartTiempos.Size = new System.Drawing.Size(639, 215);
            this.chartTiempos.TabIndex = 12;
            this.chartTiempos.Text = "chart1";
            // 
            // btnIniciar
            // 
            this.btnIniciar.Location = new System.Drawing.Point(483, 478);
            this.btnIniciar.Name = "btnIniciar";
            this.btnIniciar.Size = new System.Drawing.Size(203, 47);
            this.btnIniciar.TabIndex = 13;
            this.btnIniciar.Text = "Iniciar Ordenamiento";
            this.btnIniciar.UseVisualStyleBackColor = true;
            this.btnIniciar.Click += new System.EventHandler(this.btnIniciar_Click);
            // 
            // bgBurbuja
            // 
            this.bgBurbuja.WorkerReportsProgress = true;
            this.bgBurbuja.WorkerSupportsCancellation = true;
            this.bgBurbuja.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgBurbuja_DoWork);
            this.bgBurbuja.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgBurbuja_ProgressChanged);
            this.bgBurbuja.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgBurbuja_RunWorkerCompleted);
            // 
            // bgQuick
            // 
            this.bgQuick.WorkerReportsProgress = true;
            this.bgQuick.WorkerSupportsCancellation = true;
            this.bgQuick.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgQuick_DoWork);
            this.bgQuick.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgQuick_ProgressChanged);
            this.bgQuick.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgQuick_RunWorkerCompleted);
            // 
            // bgMerge
            // 
            this.bgMerge.WorkerReportsProgress = true;
            this.bgMerge.WorkerSupportsCancellation = true;
            this.bgMerge.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgMerge_DoWork);
            this.bgMerge.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgMerge_ProgressChanged);
            this.bgMerge.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgMerge_RunWorkerCompleted);
            // 
            // bgSelect
            // 
            this.bgSelect.WorkerReportsProgress = true;
            this.bgSelect.WorkerSupportsCancellation = true;
            this.bgSelect.DoWork += new System.ComponentModel.DoWorkEventHandler(this.bgSelect_DoWork);
            this.bgSelect.ProgressChanged += new System.ComponentModel.ProgressChangedEventHandler(this.bgSelect_ProgressChanged);
            this.bgSelect.RunWorkerCompleted += new System.ComponentModel.RunWorkerCompletedEventHandler(this.bgSelect_RunWorkerCompleted);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(950, 812);
            this.Controls.Add(this.btnIniciar);
            this.Controls.Add(this.chartTiempos);
            this.Controls.Add(this.btnDetener);
            this.Controls.Add(this.btnGenerar);
            this.Controls.Add(this.txtCantidad);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.lblSelect);
            this.Controls.Add(this.lblMerge);
            this.Controls.Add(this.progressSelect);
            this.Controls.Add(this.progressMerge);
            this.Controls.Add(this.lblQuick);
            this.Controls.Add(this.progressQuick);
            this.Controls.Add(this.lblBurbuja);
            this.Controls.Add(this.progressBurbuja);
            this.Name = "Form1";
            this.Text = "Form1";
            ((System.ComponentModel.ISupportInitialize)(this.chartTiempos)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ProgressBar progressBurbuja;
        private System.Windows.Forms.Label lblBurbuja;
        private System.Windows.Forms.ProgressBar progressQuick;
        private System.Windows.Forms.Label lblQuick;
        private System.Windows.Forms.ProgressBar progressMerge;
        private System.Windows.Forms.ProgressBar progressSelect;
        private System.Windows.Forms.Label lblMerge;
        private System.Windows.Forms.Label lblSelect;
        private System.Windows.Forms.Label label5;
        private System.Windows.Forms.TextBox txtCantidad;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Button btnDetener;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartTiempos;
        private System.Windows.Forms.Button btnIniciar;
        private System.ComponentModel.BackgroundWorker bgBurbuja;
        private System.ComponentModel.BackgroundWorker bgQuick;
        private System.ComponentModel.BackgroundWorker bgMerge;
        private System.ComponentModel.BackgroundWorker bgSelect;
    }
}

