namespace ContabilidadGeneral
{
    partial class FormBalanceGeneral
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormBalanceGeneral));
            this.groupBoxFecha = new System.Windows.Forms.GroupBox();
            this.btnGenerar = new System.Windows.Forms.Button();
            this.dtpFecha = new System.Windows.Forms.DateTimePicker();
            this.label1 = new System.Windows.Forms.Label();
            this.groupBoxActivos = new System.Windows.Forms.GroupBox();
            this.dgvActivos = new System.Windows.Forms.DataGridView();
            this.lblTotalActivos = new System.Windows.Forms.Label();
            this.groupBoxPasivos = new System.Windows.Forms.GroupBox();
            this.dgvPasivos = new System.Windows.Forms.DataGridView();
            this.lblTotalPasivos = new System.Windows.Forms.Label();
            this.groupBoxCapital = new System.Windows.Forms.GroupBox();
            this.dgvCapital = new System.Windows.Forms.DataGridView();
            this.lblTotalCapital = new System.Windows.Forms.Label();
            this.panelEcuacion = new System.Windows.Forms.Panel();
            this.lblEcuacion = new System.Windows.Forms.Label();
            this.lblTotalPasivoCapital = new System.Windows.Forms.Label();
            this.btnCerrar = new System.Windows.Forms.Button();
            this.btnExportar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.label3 = new System.Windows.Forms.Label();
            this.label2 = new System.Windows.Forms.Label();
            this.groupBoxFecha.SuspendLayout();
            this.groupBoxActivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivos)).BeginInit();
            this.groupBoxPasivos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPasivos)).BeginInit();
            this.groupBoxCapital.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCapital)).BeginInit();
            this.panelEcuacion.SuspendLayout();
            this.SuspendLayout();
            // 
            // groupBoxFecha
            // 
            this.groupBoxFecha.Controls.Add(this.btnGenerar);
            this.groupBoxFecha.Controls.Add(this.dtpFecha);
            this.groupBoxFecha.Controls.Add(this.label1);
            this.groupBoxFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxFecha.Location = new System.Drawing.Point(12, 12);
            this.groupBoxFecha.Name = "groupBoxFecha";
            this.groupBoxFecha.Size = new System.Drawing.Size(1060, 70);
            this.groupBoxFecha.TabIndex = 0;
            this.groupBoxFecha.TabStop = false;
            this.groupBoxFecha.Text = "Fecha de Consulta";
            // 
            // btnGenerar
            // 
            this.btnGenerar.BackColor = System.Drawing.Color.RoyalBlue;
            this.btnGenerar.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnGenerar.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnGenerar.Location = new System.Drawing.Point(267, 17);
            this.btnGenerar.Name = "btnGenerar";
            this.btnGenerar.Size = new System.Drawing.Size(151, 42);
            this.btnGenerar.TabIndex = 13;
            this.btnGenerar.Text = "Generar Balance";
            this.btnGenerar.UseVisualStyleBackColor = false;
            // 
            // dtpFecha
            // 
            this.dtpFecha.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.dtpFecha.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpFecha.Location = new System.Drawing.Point(100, 30);
            this.dtpFecha.Name = "dtpFecha";
            this.dtpFecha.Size = new System.Drawing.Size(150, 21);
            this.dtpFecha.TabIndex = 2;
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F);
            this.label1.Location = new System.Drawing.Point(15, 33);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(76, 15);
            this.label1.TabIndex = 1;
            this.label1.Text = "Fecha Corte:";
            // 
            // groupBoxActivos
            // 
            this.groupBoxActivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(143)))), ((int)(((byte)(140)))));
            this.groupBoxActivos.Controls.Add(this.label3);
            this.groupBoxActivos.Controls.Add(this.dgvActivos);
            this.groupBoxActivos.Controls.Add(this.lblTotalActivos);
            this.groupBoxActivos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxActivos.Location = new System.Drawing.Point(12, 88);
            this.groupBoxActivos.Name = "groupBoxActivos";
            this.groupBoxActivos.Size = new System.Drawing.Size(520, 450);
            this.groupBoxActivos.TabIndex = 1;
            this.groupBoxActivos.TabStop = false;
            // 
            // dgvActivos
            // 
            this.dgvActivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvActivos.Location = new System.Drawing.Point(15, 25);
            this.dgvActivos.Name = "dgvActivos";
            this.dgvActivos.Size = new System.Drawing.Size(490, 380);
            this.dgvActivos.TabIndex = 1;
            // 
            // lblTotalActivos
            // 
            this.lblTotalActivos.AutoSize = true;
            this.lblTotalActivos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalActivos.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblTotalActivos.Location = new System.Drawing.Point(15, 415);
            this.lblTotalActivos.Name = "lblTotalActivos";
            this.lblTotalActivos.Size = new System.Drawing.Size(161, 18);
            this.lblTotalActivos.TabIndex = 0;
            this.lblTotalActivos.Text = "Total Activos: Q0.00";
            // 
            // groupBoxPasivos
            // 
            this.groupBoxPasivos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(1)))), ((int)(((byte)(89)))), ((int)(((byte)(88)))));
            this.groupBoxPasivos.Controls.Add(this.label2);
            this.groupBoxPasivos.Controls.Add(this.dgvPasivos);
            this.groupBoxPasivos.Controls.Add(this.lblTotalPasivos);
            this.groupBoxPasivos.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxPasivos.Location = new System.Drawing.Point(552, 88);
            this.groupBoxPasivos.Name = "groupBoxPasivos";
            this.groupBoxPasivos.Size = new System.Drawing.Size(520, 220);
            this.groupBoxPasivos.TabIndex = 2;
            this.groupBoxPasivos.TabStop = false;
            // 
            // dgvPasivos
            // 
            this.dgvPasivos.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvPasivos.Location = new System.Drawing.Point(15, 25);
            this.dgvPasivos.Name = "dgvPasivos";
            this.dgvPasivos.Size = new System.Drawing.Size(490, 150);
            this.dgvPasivos.TabIndex = 1;
            // 
            // lblTotalPasivos
            // 
            this.lblTotalPasivos.AutoSize = true;
            this.lblTotalPasivos.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalPasivos.ForeColor = System.Drawing.Color.DarkRed;
            this.lblTotalPasivos.Location = new System.Drawing.Point(15, 185);
            this.lblTotalPasivos.Name = "lblTotalPasivos";
            this.lblTotalPasivos.Size = new System.Drawing.Size(166, 18);
            this.lblTotalPasivos.TabIndex = 0;
            this.lblTotalPasivos.Text = "Total Pasivos: Q0.00";
            // 
            // groupBoxCapital
            // 
            this.groupBoxCapital.Controls.Add(this.dgvCapital);
            this.groupBoxCapital.Controls.Add(this.lblTotalCapital);
            this.groupBoxCapital.Font = new System.Drawing.Font("Microsoft Sans Serif", 9F, System.Drawing.FontStyle.Bold);
            this.groupBoxCapital.Location = new System.Drawing.Point(552, 314);
            this.groupBoxCapital.Name = "groupBoxCapital";
            this.groupBoxCapital.Size = new System.Drawing.Size(520, 224);
            this.groupBoxCapital.TabIndex = 3;
            this.groupBoxCapital.TabStop = false;
            this.groupBoxCapital.Text = "CAPITAL";
            // 
            // dgvCapital
            // 
            this.dgvCapital.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvCapital.Location = new System.Drawing.Point(15, 25);
            this.dgvCapital.Name = "dgvCapital";
            this.dgvCapital.Size = new System.Drawing.Size(490, 150);
            this.dgvCapital.TabIndex = 1;
            // 
            // lblTotalCapital
            // 
            this.lblTotalCapital.AutoSize = true;
            this.lblTotalCapital.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalCapital.ForeColor = System.Drawing.Color.DarkGreen;
            this.lblTotalCapital.Location = new System.Drawing.Point(15, 185);
            this.lblTotalCapital.Name = "lblTotalCapital";
            this.lblTotalCapital.Size = new System.Drawing.Size(158, 18);
            this.lblTotalCapital.TabIndex = 0;
            this.lblTotalCapital.Text = "Total Capital: Q0.00";
            // 
            // panelEcuacion
            // 
            this.panelEcuacion.BackColor = System.Drawing.Color.WhiteSmoke;
            this.panelEcuacion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelEcuacion.Controls.Add(this.lblEcuacion);
            this.panelEcuacion.Controls.Add(this.lblTotalPasivoCapital);
            this.panelEcuacion.Location = new System.Drawing.Point(12, 544);
            this.panelEcuacion.Name = "panelEcuacion";
            this.panelEcuacion.Size = new System.Drawing.Size(1060, 80);
            this.panelEcuacion.TabIndex = 4;
            // 
            // lblEcuacion
            // 
            this.lblEcuacion.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblEcuacion.Font = new System.Drawing.Font("Microsoft Sans Serif", 12F, System.Drawing.FontStyle.Bold);
            this.lblEcuacion.Location = new System.Drawing.Point(0, 0);
            this.lblEcuacion.Name = "lblEcuacion";
            this.lblEcuacion.Size = new System.Drawing.Size(1058, 40);
            this.lblEcuacion.TabIndex = 0;
            this.lblEcuacion.Text = "Ecuación Contable: Activo = Pasivo + Capital";
            this.lblEcuacion.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblTotalPasivoCapital
            // 
            this.lblTotalPasivoCapital.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.lblTotalPasivoCapital.Font = new System.Drawing.Font("Microsoft Sans Serif", 11F, System.Drawing.FontStyle.Bold);
            this.lblTotalPasivoCapital.ForeColor = System.Drawing.Color.DarkSlateGray;
            this.lblTotalPasivoCapital.Location = new System.Drawing.Point(0, 40);
            this.lblTotalPasivoCapital.Name = "lblTotalPasivoCapital";
            this.lblTotalPasivoCapital.Size = new System.Drawing.Size(1058, 38);
            this.lblTotalPasivoCapital.TabIndex = 1;
            this.lblTotalPasivoCapital.Text = "Total Pasivo + Capital: Q0.00";
            this.lblTotalPasivoCapital.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // btnCerrar
            // 
            this.btnCerrar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnCerrar.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnCerrar.Location = new System.Drawing.Point(12, 638);
            this.btnCerrar.Name = "btnCerrar";
            this.btnCerrar.Size = new System.Drawing.Size(75, 47);
            this.btnCerrar.TabIndex = 10;
            this.btnCerrar.Text = "Cerrar";
            this.btnCerrar.UseVisualStyleBackColor = false;
            // 
            // btnExportar
            // 
            this.btnExportar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnExportar.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnExportar.Location = new System.Drawing.Point(852, 638);
            this.btnExportar.Name = "btnExportar";
            this.btnExportar.Size = new System.Drawing.Size(107, 42);
            this.btnExportar.TabIndex = 11;
            this.btnExportar.Text = "Exportar";
            this.btnExportar.UseVisualStyleBackColor = false;
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.SystemColors.ControlLightLight;
            this.btnLimpiar.Font = new System.Drawing.Font("Microsoft Tai Le", 12F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnLimpiar.Location = new System.Drawing.Point(965, 637);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(107, 42);
            this.btnLimpiar.TabIndex = 12;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label3.Location = new System.Drawing.Point(15, 2);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(72, 16);
            this.label3.TabIndex = 3;
            this.label3.Text = "ACTIVOS";
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Microsoft Sans Serif", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.ForeColor = System.Drawing.SystemColors.ControlLightLight;
            this.label2.Location = new System.Drawing.Point(12, 3);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(72, 16);
            this.label2.TabIndex = 4;
            this.label2.Text = "PASIVOS";
            // 
            // FormBalanceGeneral
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = ((System.Drawing.Image)(resources.GetObject("$this.BackgroundImage")));
            this.ClientSize = new System.Drawing.Size(1084, 691);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnExportar);
            this.Controls.Add(this.btnCerrar);
            this.Controls.Add(this.panelEcuacion);
            this.Controls.Add(this.groupBoxCapital);
            this.Controls.Add(this.groupBoxPasivos);
            this.Controls.Add(this.groupBoxActivos);
            this.Controls.Add(this.groupBoxFecha);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormBalanceGeneral";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Balance General";
            this.Load += new System.EventHandler(this.FormBalanceGeneral_Load);
            this.groupBoxFecha.ResumeLayout(false);
            this.groupBoxFecha.PerformLayout();
            this.groupBoxActivos.ResumeLayout(false);
            this.groupBoxActivos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvActivos)).EndInit();
            this.groupBoxPasivos.ResumeLayout(false);
            this.groupBoxPasivos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvPasivos)).EndInit();
            this.groupBoxCapital.ResumeLayout(false);
            this.groupBoxCapital.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCapital)).EndInit();
            this.panelEcuacion.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.GroupBox groupBoxFecha;
        private System.Windows.Forms.DateTimePicker dtpFecha;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.GroupBox groupBoxActivos;
        private System.Windows.Forms.DataGridView dgvActivos;
        private System.Windows.Forms.Label lblTotalActivos;
        private System.Windows.Forms.GroupBox groupBoxPasivos;
        private System.Windows.Forms.DataGridView dgvPasivos;
        private System.Windows.Forms.Label lblTotalPasivos;
        private System.Windows.Forms.GroupBox groupBoxCapital;
        private System.Windows.Forms.DataGridView dgvCapital;
        private System.Windows.Forms.Label lblTotalCapital;
        private System.Windows.Forms.Panel panelEcuacion;
        private System.Windows.Forms.Label lblEcuacion;
        private System.Windows.Forms.Label lblTotalPasivoCapital;
        private System.Windows.Forms.Button btnCerrar;
        private System.Windows.Forms.Button btnExportar;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.Button btnGenerar;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.Label label2;
    }
}