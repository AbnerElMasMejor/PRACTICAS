namespace GeneradorISO8583
{
    partial class Form1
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
            this.panelDatosTransaccion = new System.Windows.Forms.Panel();
            this.groupBox1 = new System.Windows.Forms.GroupBox();
            this.txtMarca = new System.Windows.Forms.TextBox();
            this.lblMarca = new System.Windows.Forms.Label();
            this.txtNumeroTarjeta = new System.Windows.Forms.TextBox();
            this.lblNumeroTarjeta = new System.Windows.Forms.Label();
            this.btnGenerarTransaccion = new System.Windows.Forms.Button();
            this.txtDescripcion = new System.Windows.Forms.TextBox();
            this.lblDescripcion = new System.Windows.Forms.Label();
            this.txtTotalCompra = new System.Windows.Forms.TextBox();
            this.lblTotalCompra = new System.Windows.Forms.Label();
            this.txtIvaCompra = new System.Windows.Forms.TextBox();
            this.lblIvaCompra = new System.Windows.Forms.Label();
            this.txtMontoCompra = new System.Windows.Forms.TextBox();
            this.lblMontoCompra = new System.Windows.Forms.Label();
            this.txtNombreComprador = new System.Windows.Forms.TextBox();
            this.lblNombreComprador = new System.Windows.Forms.Label();
            this.txtNit = new System.Windows.Forms.TextBox();
            this.lblNit = new System.Windows.Forms.Label();
            this.lblTituloDatos = new System.Windows.Forms.Label();
            this.panelRespuestaServidor = new System.Windows.Forms.Panel();
            this.groupBox3 = new System.Windows.Forms.GroupBox();
            this.txtEstadoTransaccion = new System.Windows.Forms.TextBox();
            this.lblEstadoTransaccion = new System.Windows.Forms.Label();
            this.groupBox2 = new System.Windows.Forms.GroupBox();
            this.txtCodigoRespuesta = new System.Windows.Forms.TextBox();
            this.lblCodigoRespuesta = new System.Windows.Forms.Label();
            this.txtCodigoAutorizacion = new System.Windows.Forms.TextBox();
            this.lblCodigoAutorizacion = new System.Windows.Forms.Label();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.lblTituloRespuesta = new System.Windows.Forms.Label();
            this.panelMensajeSolicitud = new System.Windows.Forms.Panel();
            this.txtMensajeSolicitud = new System.Windows.Forms.TextBox();
            this.lblTituloMensajeSolicitud = new System.Windows.Forms.Label();
            this.panelMensajeRespuesta = new System.Windows.Forms.Panel();
            this.txtMensajeRespuesta = new System.Windows.Forms.TextBox();
            this.lblTituloMensajeRespuesta = new System.Windows.Forms.Label();
            this.panelDatosTransaccion.SuspendLayout();
            this.groupBox1.SuspendLayout();
            this.panelRespuestaServidor.SuspendLayout();
            this.groupBox3.SuspendLayout();
            this.groupBox2.SuspendLayout();
            this.panelMensajeSolicitud.SuspendLayout();
            this.panelMensajeRespuesta.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelDatosTransaccion
            // 
            this.panelDatosTransaccion.BackColor = System.Drawing.Color.White;
            this.panelDatosTransaccion.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelDatosTransaccion.Controls.Add(this.groupBox1);
            this.panelDatosTransaccion.Controls.Add(this.btnGenerarTransaccion);
            this.panelDatosTransaccion.Controls.Add(this.txtDescripcion);
            this.panelDatosTransaccion.Controls.Add(this.lblDescripcion);
            this.panelDatosTransaccion.Controls.Add(this.txtTotalCompra);
            this.panelDatosTransaccion.Controls.Add(this.lblTotalCompra);
            this.panelDatosTransaccion.Controls.Add(this.txtIvaCompra);
            this.panelDatosTransaccion.Controls.Add(this.lblIvaCompra);
            this.panelDatosTransaccion.Controls.Add(this.txtMontoCompra);
            this.panelDatosTransaccion.Controls.Add(this.lblMontoCompra);
            this.panelDatosTransaccion.Controls.Add(this.txtNombreComprador);
            this.panelDatosTransaccion.Controls.Add(this.lblNombreComprador);
            this.panelDatosTransaccion.Controls.Add(this.txtNit);
            this.panelDatosTransaccion.Controls.Add(this.lblNit);
            this.panelDatosTransaccion.Controls.Add(this.lblTituloDatos);
            this.panelDatosTransaccion.Location = new System.Drawing.Point(20, 20);
            this.panelDatosTransaccion.Name = "panelDatosTransaccion";
            this.panelDatosTransaccion.Size = new System.Drawing.Size(500, 620);
            this.panelDatosTransaccion.TabIndex = 0;
            // 
            // groupBox1
            // 
            this.groupBox1.Controls.Add(this.txtMarca);
            this.groupBox1.Controls.Add(this.lblMarca);
            this.groupBox1.Controls.Add(this.txtNumeroTarjeta);
            this.groupBox1.Controls.Add(this.lblNumeroTarjeta);
            this.groupBox1.Location = new System.Drawing.Point(3, 186);
            this.groupBox1.Name = "groupBox1";
            this.groupBox1.Size = new System.Drawing.Size(492, 123);
            this.groupBox1.TabIndex = 16;
            this.groupBox1.TabStop = false;
            // 
            // txtMarca
            // 
            this.txtMarca.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMarca.Location = new System.Drawing.Point(16, 85);
            this.txtMarca.MaxLength = 19;
            this.txtMarca.Name = "txtMarca";
            this.txtMarca.Size = new System.Drawing.Size(460, 25);
            this.txtMarca.TabIndex = 8;
            // 
            // lblMarca
            // 
            this.lblMarca.AutoSize = true;
            this.lblMarca.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMarca.Location = new System.Drawing.Point(16, 63);
            this.lblMarca.Name = "lblMarca";
            this.lblMarca.Size = new System.Drawing.Size(55, 19);
            this.lblMarca.TabIndex = 7;
            this.lblMarca.Text = "Marca:";
            // 
            // txtNumeroTarjeta
            // 
            this.txtNumeroTarjeta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNumeroTarjeta.Location = new System.Drawing.Point(16, 28);
            this.txtNumeroTarjeta.MaxLength = 19;
            this.txtNumeroTarjeta.Name = "txtNumeroTarjeta";
            this.txtNumeroTarjeta.Size = new System.Drawing.Size(460, 25);
            this.txtNumeroTarjeta.TabIndex = 3;
            // 
            // lblNumeroTarjeta
            // 
            this.lblNumeroTarjeta.AutoSize = true;
            this.lblNumeroTarjeta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNumeroTarjeta.Location = new System.Drawing.Point(16, 3);
            this.lblNumeroTarjeta.Name = "lblNumeroTarjeta";
            this.lblNumeroTarjeta.Size = new System.Drawing.Size(139, 19);
            this.lblNumeroTarjeta.TabIndex = 5;
            this.lblNumeroTarjeta.Text = "Número de Tarjeta:";
            // 
            // btnGenerarTransaccion
            // 
            this.btnGenerarTransaccion.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.btnGenerarTransaccion.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnGenerarTransaccion.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGenerarTransaccion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnGenerarTransaccion.ForeColor = System.Drawing.Color.White;
            this.btnGenerarTransaccion.Location = new System.Drawing.Point(20, 560);
            this.btnGenerarTransaccion.Name = "btnGenerarTransaccion";
            this.btnGenerarTransaccion.Size = new System.Drawing.Size(460, 40);
            this.btnGenerarTransaccion.TabIndex = 9;
            this.btnGenerarTransaccion.Text = "GENERAR TRANSACCION";
            this.btnGenerarTransaccion.UseVisualStyleBackColor = false;
            this.btnGenerarTransaccion.Click += new System.EventHandler(this.btnGenerarTransaccion_Click);
            // 
            // txtDescripcion
            // 
            this.txtDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtDescripcion.Location = new System.Drawing.Point(20, 515);
            this.txtDescripcion.MaxLength = 20;
            this.txtDescripcion.Name = "txtDescripcion";
            this.txtDescripcion.Size = new System.Drawing.Size(460, 25);
            this.txtDescripcion.TabIndex = 8;
            // 
            // lblDescripcion
            // 
            this.lblDescripcion.AutoSize = true;
            this.lblDescripcion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDescripcion.Location = new System.Drawing.Point(20, 490);
            this.lblDescripcion.Name = "lblDescripcion";
            this.lblDescripcion.Size = new System.Drawing.Size(91, 19);
            this.lblDescripcion.TabIndex = 15;
            this.lblDescripcion.Text = "Descripción:";
            // 
            // txtTotalCompra
            // 
            this.txtTotalCompra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtTotalCompra.Location = new System.Drawing.Point(20, 455);
            this.txtTotalCompra.Name = "txtTotalCompra";
            this.txtTotalCompra.Size = new System.Drawing.Size(460, 25);
            this.txtTotalCompra.TabIndex = 7;
            // 
            // lblTotalCompra
            // 
            this.lblTotalCompra.AutoSize = true;
            this.lblTotalCompra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTotalCompra.Location = new System.Drawing.Point(20, 430);
            this.lblTotalCompra.Name = "lblTotalCompra";
            this.lblTotalCompra.Size = new System.Drawing.Size(141, 19);
            this.lblTotalCompra.TabIndex = 13;
            this.lblTotalCompra.Text = "Total de la Compra:";
            // 
            // txtIvaCompra
            // 
            this.txtIvaCompra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIvaCompra.Location = new System.Drawing.Point(20, 395);
            this.txtIvaCompra.Name = "txtIvaCompra";
            this.txtIvaCompra.Size = new System.Drawing.Size(460, 25);
            this.txtIvaCompra.TabIndex = 6;
            // 
            // lblIvaCompra
            // 
            this.lblIvaCompra.AutoSize = true;
            this.lblIvaCompra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblIvaCompra.Location = new System.Drawing.Point(20, 370);
            this.lblIvaCompra.Name = "lblIvaCompra";
            this.lblIvaCompra.Size = new System.Drawing.Size(130, 19);
            this.lblIvaCompra.TabIndex = 11;
            this.lblIvaCompra.Text = "IVA de la Compra:";
            // 
            // txtMontoCompra
            // 
            this.txtMontoCompra.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtMontoCompra.Location = new System.Drawing.Point(20, 335);
            this.txtMontoCompra.Name = "txtMontoCompra";
            this.txtMontoCompra.Size = new System.Drawing.Size(460, 25);
            this.txtMontoCompra.TabIndex = 5;
            this.txtMontoCompra.TextChanged += new System.EventHandler(this.txtMontoCompra_TextChanged);
            // 
            // lblMontoCompra
            // 
            this.lblMontoCompra.AutoSize = true;
            this.lblMontoCompra.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblMontoCompra.Location = new System.Drawing.Point(20, 310);
            this.lblMontoCompra.Name = "lblMontoCompra";
            this.lblMontoCompra.Size = new System.Drawing.Size(152, 19);
            this.lblMontoCompra.TabIndex = 9;
            this.lblMontoCompra.Text = "Monto de la Compra:";
            // 
            // txtNombreComprador
            // 
            this.txtNombreComprador.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombreComprador.Location = new System.Drawing.Point(20, 155);
            this.txtNombreComprador.MaxLength = 70;
            this.txtNombreComprador.Name = "txtNombreComprador";
            this.txtNombreComprador.Size = new System.Drawing.Size(460, 25);
            this.txtNombreComprador.TabIndex = 2;
            // 
            // lblNombreComprador
            // 
            this.lblNombreComprador.AutoSize = true;
            this.lblNombreComprador.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNombreComprador.Location = new System.Drawing.Point(20, 130);
            this.lblNombreComprador.Name = "lblNombreComprador";
            this.lblNombreComprador.Size = new System.Drawing.Size(177, 19);
            this.lblNombreComprador.TabIndex = 3;
            this.lblNombreComprador.Text = "Nombre del Comprador:";
            // 
            // txtNit
            // 
            this.txtNit.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNit.Location = new System.Drawing.Point(20, 95);
            this.txtNit.MaxLength = 15;
            this.txtNit.Name = "txtNit";
            this.txtNit.Size = new System.Drawing.Size(460, 25);
            this.txtNit.TabIndex = 1;
            // 
            // lblNit
            // 
            this.lblNit.AutoSize = true;
            this.lblNit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNit.Location = new System.Drawing.Point(20, 70);
            this.lblNit.Name = "lblNit";
            this.lblNit.Size = new System.Drawing.Size(36, 19);
            this.lblNit.TabIndex = 1;
            this.lblNit.Text = "NIT:";
            // 
            // lblTituloDatos
            // 
            this.lblTituloDatos.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(102)))), ((int)(((byte)(204)))));
            this.lblTituloDatos.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloDatos.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloDatos.ForeColor = System.Drawing.Color.White;
            this.lblTituloDatos.Location = new System.Drawing.Point(0, 0);
            this.lblTituloDatos.Name = "lblTituloDatos";
            this.lblTituloDatos.Size = new System.Drawing.Size(498, 50);
            this.lblTituloDatos.TabIndex = 0;
            this.lblTituloDatos.Text = "DATOS DE LA TRANSACCION";
            this.lblTituloDatos.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelRespuestaServidor
            // 
            this.panelRespuestaServidor.BackColor = System.Drawing.Color.White;
            this.panelRespuestaServidor.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelRespuestaServidor.Controls.Add(this.groupBox3);
            this.panelRespuestaServidor.Controls.Add(this.groupBox2);
            this.panelRespuestaServidor.Controls.Add(this.btnLimpiar);
            this.panelRespuestaServidor.Controls.Add(this.lblTituloRespuesta);
            this.panelRespuestaServidor.Location = new System.Drawing.Point(538, 23);
            this.panelRespuestaServidor.Name = "panelRespuestaServidor";
            this.panelRespuestaServidor.Size = new System.Drawing.Size(500, 496);
            this.panelRespuestaServidor.TabIndex = 1;
            // 
            // groupBox3
            // 
            this.groupBox3.Controls.Add(this.txtEstadoTransaccion);
            this.groupBox3.Controls.Add(this.lblEstadoTransaccion);
            this.groupBox3.Location = new System.Drawing.Point(7, 66);
            this.groupBox3.Name = "groupBox3";
            this.groupBox3.Size = new System.Drawing.Size(486, 81);
            this.groupBox3.TabIndex = 9;
            this.groupBox3.TabStop = false;
            // 
            // txtEstadoTransaccion
            // 
            this.txtEstadoTransaccion.BackColor = System.Drawing.Color.LightGray;
            this.txtEstadoTransaccion.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.txtEstadoTransaccion.Location = new System.Drawing.Point(17, 28);
            this.txtEstadoTransaccion.Name = "txtEstadoTransaccion";
            this.txtEstadoTransaccion.ReadOnly = true;
            this.txtEstadoTransaccion.Size = new System.Drawing.Size(460, 29);
            this.txtEstadoTransaccion.TabIndex = 2;
            this.txtEstadoTransaccion.Text = "PENDIENTE";
            this.txtEstadoTransaccion.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            // 
            // lblEstadoTransaccion
            // 
            this.lblEstadoTransaccion.AutoSize = true;
            this.lblEstadoTransaccion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblEstadoTransaccion.Location = new System.Drawing.Point(13, 4);
            this.lblEstadoTransaccion.Name = "lblEstadoTransaccion";
            this.lblEstadoTransaccion.Size = new System.Drawing.Size(176, 19);
            this.lblEstadoTransaccion.TabIndex = 1;
            this.lblEstadoTransaccion.Text = "Estado de la Transacción:";
            // 
            // groupBox2
            // 
            this.groupBox2.Controls.Add(this.txtCodigoRespuesta);
            this.groupBox2.Controls.Add(this.lblCodigoRespuesta);
            this.groupBox2.Controls.Add(this.txtCodigoAutorizacion);
            this.groupBox2.Controls.Add(this.lblCodigoAutorizacion);
            this.groupBox2.Location = new System.Drawing.Point(6, 224);
            this.groupBox2.Name = "groupBox2";
            this.groupBox2.Size = new System.Drawing.Size(488, 164);
            this.groupBox2.TabIndex = 8;
            this.groupBox2.TabStop = false;
            // 
            // txtCodigoRespuesta
            // 
            this.txtCodigoRespuesta.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtCodigoRespuesta.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCodigoRespuesta.Location = new System.Drawing.Point(14, 123);
            this.txtCodigoRespuesta.Name = "txtCodigoRespuesta";
            this.txtCodigoRespuesta.ReadOnly = true;
            this.txtCodigoRespuesta.Size = new System.Drawing.Size(460, 25);
            this.txtCodigoRespuesta.TabIndex = 6;
            // 
            // lblCodigoRespuesta
            // 
            this.lblCodigoRespuesta.AutoSize = true;
            this.lblCodigoRespuesta.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCodigoRespuesta.Location = new System.Drawing.Point(10, 101);
            this.lblCodigoRespuesta.Name = "lblCodigoRespuesta";
            this.lblCodigoRespuesta.Size = new System.Drawing.Size(154, 19);
            this.lblCodigoRespuesta.TabIndex = 5;
            this.lblCodigoRespuesta.Text = "Código de Respuesta:";
            // 
            // txtCodigoAutorizacion
            // 
            this.txtCodigoAutorizacion.BackColor = System.Drawing.Color.WhiteSmoke;
            this.txtCodigoAutorizacion.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtCodigoAutorizacion.Location = new System.Drawing.Point(14, 27);
            this.txtCodigoAutorizacion.Name = "txtCodigoAutorizacion";
            this.txtCodigoAutorizacion.ReadOnly = true;
            this.txtCodigoAutorizacion.Size = new System.Drawing.Size(460, 25);
            this.txtCodigoAutorizacion.TabIndex = 4;
            // 
            // lblCodigoAutorizacion
            // 
            this.lblCodigoAutorizacion.AutoSize = true;
            this.lblCodigoAutorizacion.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblCodigoAutorizacion.Location = new System.Drawing.Point(10, 5);
            this.lblCodigoAutorizacion.Name = "lblCodigoAutorizacion";
            this.lblCodigoAutorizacion.Size = new System.Drawing.Size(172, 19);
            this.lblCodigoAutorizacion.TabIndex = 3;
            this.lblCodigoAutorizacion.Text = "Código de Autorización:";
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnLimpiar.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(363, 461);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 30);
            this.btnLimpiar.TabIndex = 7;
            this.btnLimpiar.Text = "LIMPIAR";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // lblTituloRespuesta
            // 
            this.lblTituloRespuesta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this.lblTituloRespuesta.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloRespuesta.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblTituloRespuesta.ForeColor = System.Drawing.Color.White;
            this.lblTituloRespuesta.Location = new System.Drawing.Point(0, 0);
            this.lblTituloRespuesta.Name = "lblTituloRespuesta";
            this.lblTituloRespuesta.Size = new System.Drawing.Size(498, 50);
            this.lblTituloRespuesta.TabIndex = 0;
            this.lblTituloRespuesta.Text = "RESPUESTA DEL SERVIDOR";
            this.lblTituloRespuesta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMensajeSolicitud
            // 
            this.panelMensajeSolicitud.BackColor = System.Drawing.Color.White;
            this.panelMensajeSolicitud.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMensajeSolicitud.Controls.Add(this.txtMensajeSolicitud);
            this.panelMensajeSolicitud.Controls.Add(this.lblTituloMensajeSolicitud);
            this.panelMensajeSolicitud.Location = new System.Drawing.Point(1059, 22);
            this.panelMensajeSolicitud.Name = "panelMensajeSolicitud";
            this.panelMensajeSolicitud.Size = new System.Drawing.Size(500, 300);
            this.panelMensajeSolicitud.TabIndex = 2;
            // 
            // txtMensajeSolicitud
            // 
            this.txtMensajeSolicitud.BackColor = System.Drawing.Color.White;
            this.txtMensajeSolicitud.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtMensajeSolicitud.Location = new System.Drawing.Point(6, 48);
            this.txtMensajeSolicitud.Multiline = true;
            this.txtMensajeSolicitud.Name = "txtMensajeSolicitud";
            this.txtMensajeSolicitud.ReadOnly = true;
            this.txtMensajeSolicitud.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMensajeSolicitud.Size = new System.Drawing.Size(488, 245);
            this.txtMensajeSolicitud.TabIndex = 1;
            // 
            // lblTituloMensajeSolicitud
            // 
            this.lblTituloMensajeSolicitud.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(0)))), ((int)(((byte)(153)))), ((int)(((byte)(51)))));
            this.lblTituloMensajeSolicitud.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloMensajeSolicitud.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloMensajeSolicitud.ForeColor = System.Drawing.Color.White;
            this.lblTituloMensajeSolicitud.Location = new System.Drawing.Point(0, 0);
            this.lblTituloMensajeSolicitud.Name = "lblTituloMensajeSolicitud";
            this.lblTituloMensajeSolicitud.Size = new System.Drawing.Size(498, 40);
            this.lblTituloMensajeSolicitud.TabIndex = 0;
            this.lblTituloMensajeSolicitud.Text = "MENSAJE ISO 8583 - SOLICITUD";
            this.lblTituloMensajeSolicitud.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // panelMensajeRespuesta
            // 
            this.panelMensajeRespuesta.BackColor = System.Drawing.Color.White;
            this.panelMensajeRespuesta.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.panelMensajeRespuesta.Controls.Add(this.txtMensajeRespuesta);
            this.panelMensajeRespuesta.Controls.Add(this.lblTituloMensajeRespuesta);
            this.panelMensajeRespuesta.Location = new System.Drawing.Point(1059, 356);
            this.panelMensajeRespuesta.Name = "panelMensajeRespuesta";
            this.panelMensajeRespuesta.Size = new System.Drawing.Size(500, 259);
            this.panelMensajeRespuesta.TabIndex = 3;
            // 
            // txtMensajeRespuesta
            // 
            this.txtMensajeRespuesta.BackColor = System.Drawing.Color.White;
            this.txtMensajeRespuesta.Font = new System.Drawing.Font("Consolas", 8.5F);
            this.txtMensajeRespuesta.Location = new System.Drawing.Point(7, 47);
            this.txtMensajeRespuesta.Multiline = true;
            this.txtMensajeRespuesta.Name = "txtMensajeRespuesta";
            this.txtMensajeRespuesta.ReadOnly = true;
            this.txtMensajeRespuesta.ScrollBars = System.Windows.Forms.ScrollBars.Vertical;
            this.txtMensajeRespuesta.Size = new System.Drawing.Size(488, 200);
            this.txtMensajeRespuesta.TabIndex = 1;
            // 
            // lblTituloMensajeRespuesta
            // 
            this.lblTituloMensajeRespuesta.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(51)))), ((int)(((byte)(153)))));
            this.lblTituloMensajeRespuesta.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblTituloMensajeRespuesta.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTituloMensajeRespuesta.ForeColor = System.Drawing.Color.White;
            this.lblTituloMensajeRespuesta.Location = new System.Drawing.Point(0, 0);
            this.lblTituloMensajeRespuesta.Name = "lblTituloMensajeRespuesta";
            this.lblTituloMensajeRespuesta.Size = new System.Drawing.Size(498, 40);
            this.lblTituloMensajeRespuesta.TabIndex = 0;
            this.lblTituloMensajeRespuesta.Text = "MENSAJE ISO 8583 - RESPUESTA";
            this.lblTituloMensajeRespuesta.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1580, 660);
            this.Controls.Add(this.panelMensajeRespuesta);
            this.Controls.Add(this.panelMensajeSolicitud);
            this.Controls.Add(this.panelRespuestaServidor);
            this.Controls.Add(this.panelDatosTransaccion);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Generador ISO 8583";
            this.panelDatosTransaccion.ResumeLayout(false);
            this.panelDatosTransaccion.PerformLayout();
            this.groupBox1.ResumeLayout(false);
            this.groupBox1.PerformLayout();
            this.panelRespuestaServidor.ResumeLayout(false);
            this.groupBox3.ResumeLayout(false);
            this.groupBox3.PerformLayout();
            this.groupBox2.ResumeLayout(false);
            this.groupBox2.PerformLayout();
            this.panelMensajeSolicitud.ResumeLayout(false);
            this.panelMensajeSolicitud.PerformLayout();
            this.panelMensajeRespuesta.ResumeLayout(false);
            this.panelMensajeRespuesta.PerformLayout();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelDatosTransaccion;
        private System.Windows.Forms.Button btnGenerarTransaccion;
        private System.Windows.Forms.TextBox txtDescripcion;
        private System.Windows.Forms.Label lblDescripcion;
        private System.Windows.Forms.TextBox txtTotalCompra;
        private System.Windows.Forms.Label lblTotalCompra;
        private System.Windows.Forms.TextBox txtIvaCompra;
        private System.Windows.Forms.Label lblIvaCompra;
        private System.Windows.Forms.TextBox txtMontoCompra;
        private System.Windows.Forms.Label lblMontoCompra;
        private System.Windows.Forms.Label lblMarca;
        private System.Windows.Forms.TextBox txtNumeroTarjeta;
        private System.Windows.Forms.Label lblNumeroTarjeta;
        private System.Windows.Forms.TextBox txtNombreComprador;
        private System.Windows.Forms.Label lblNombreComprador;
        private System.Windows.Forms.TextBox txtNit;
        private System.Windows.Forms.Label lblNit;
        private System.Windows.Forms.Label lblTituloDatos;
        private System.Windows.Forms.Panel panelRespuestaServidor;
        private System.Windows.Forms.Button btnLimpiar;
        private System.Windows.Forms.TextBox txtCodigoRespuesta;
        private System.Windows.Forms.Label lblCodigoRespuesta;
        private System.Windows.Forms.TextBox txtCodigoAutorizacion;
        private System.Windows.Forms.Label lblCodigoAutorizacion;
        private System.Windows.Forms.TextBox txtEstadoTransaccion;
        private System.Windows.Forms.Label lblEstadoTransaccion;
        private System.Windows.Forms.Label lblTituloRespuesta;
        private System.Windows.Forms.Panel panelMensajeSolicitud;
        private System.Windows.Forms.TextBox txtMensajeSolicitud;
        private System.Windows.Forms.Label lblTituloMensajeSolicitud;
        private System.Windows.Forms.Panel panelMensajeRespuesta;
        private System.Windows.Forms.TextBox txtMensajeRespuesta;
        private System.Windows.Forms.Label lblTituloMensajeRespuesta;
        private System.Windows.Forms.GroupBox groupBox1;
        private System.Windows.Forms.GroupBox groupBox3;
        private System.Windows.Forms.GroupBox groupBox2;
        private System.Windows.Forms.TextBox txtMarca;
    }
}