namespace interfazPpal
{
    partial class FrmIngresarEditarProveedorBus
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
            this.cmbProveedores = new System.Windows.Forms.ComboBox();
            this.lblBuscar = new System.Windows.Forms.Label();
            this.dgvBus = new System.Windows.Forms.DataGridView();
            this.pnlBus = new System.Windows.Forms.Panel();
            this.txtTipoBus = new System.Windows.Forms.TextBox();
            this.npdCantidadAsientos = new System.Windows.Forms.NumericUpDown();
            this.lblCantidadAsientos = new System.Windows.Forms.Label();
            this.npdAsientosSemicama = new System.Windows.Forms.NumericUpDown();
            this.lbbAsientosSemicama = new System.Windows.Forms.Label();
            this.npdAsientosCama = new System.Windows.Forms.NumericUpDown();
            this.lblAsientosCama = new System.Windows.Forms.Label();
            this.lblTransporte = new System.Windows.Forms.Label();
            this.txtNombreProveedor = new System.Windows.Forms.TextBox();
            this.lblNombreProveedor = new System.Windows.Forms.Label();
            this.txtCelular = new System.Windows.Forms.TextBox();
            this.lblCelular = new System.Windows.Forms.Label();
            this.txtProvincia = new System.Windows.Forms.TextBox();
            this.lblProvincia = new System.Windows.Forms.Label();
            this.txtPartido = new System.Windows.Forms.TextBox();
            this.lblPartido = new System.Windows.Forms.Label();
            this.txtLocalidad = new System.Windows.Forms.TextBox();
            this.lblLocalidad = new System.Windows.Forms.Label();
            this.txtNumero = new System.Windows.Forms.TextBox();
            this.lblNumero = new System.Windows.Forms.Label();
            this.lblDestino = new System.Windows.Forms.Label();
            this.btnEditar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.BtnCancelar = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.txtCuit = new System.Windows.Forms.TextBox();
            this.txtCalle = new System.Windows.Forms.TextBox();
            this.txtTelefono = new System.Windows.Forms.TextBox();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.lblTelefono = new System.Windows.Forms.Label();
            this.lblCalle = new System.Windows.Forms.Label();
            this.lblCuit = new System.Windows.Forms.Label();
            this.lblApellido = new System.Windows.Forms.Label();
            this.lblNombre = new System.Windows.Forms.Label();
            this.cmbDestinos = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBus)).BeginInit();
            this.pnlBus.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.npdCantidadAsientos)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.npdAsientosSemicama)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.npdAsientosCama)).BeginInit();
            this.SuspendLayout();
            // 
            // cmbProveedores
            // 
            this.cmbProveedores.FormattingEnabled = true;
            this.cmbProveedores.ItemHeight = 20;
            this.cmbProveedores.Location = new System.Drawing.Point(600, 224);
            this.cmbProveedores.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.cmbProveedores.Name = "cmbProveedores";
            this.cmbProveedores.Size = new System.Drawing.Size(136, 28);
            this.cmbProveedores.TabIndex = 104;
            // 
            // lblBuscar
            // 
            this.lblBuscar.AutoSize = true;
            this.lblBuscar.Location = new System.Drawing.Point(605, 272);
            this.lblBuscar.Name = "lblBuscar";
            this.lblBuscar.Size = new System.Drawing.Size(135, 20);
            this.lblBuscar.TabIndex = 121;
            this.lblBuscar.Text = "Buscar Proveedor";
            // 
            // dgvBus
            // 
            this.dgvBus.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvBus.Location = new System.Drawing.Point(775, 51);
            this.dgvBus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvBus.Name = "dgvBus";
            this.dgvBus.RowHeadersWidth = 51;
            this.dgvBus.RowTemplate.Height = 24;
            this.dgvBus.Size = new System.Drawing.Size(570, 446);
            this.dgvBus.TabIndex = 105;
            // 
            // pnlBus
            // 
            this.pnlBus.Controls.Add(this.txtTipoBus);
            this.pnlBus.Controls.Add(this.npdCantidadAsientos);
            this.pnlBus.Controls.Add(this.lblCantidadAsientos);
            this.pnlBus.Controls.Add(this.npdAsientosSemicama);
            this.pnlBus.Controls.Add(this.lbbAsientosSemicama);
            this.pnlBus.Controls.Add(this.npdAsientosCama);
            this.pnlBus.Controls.Add(this.lblAsientosCama);
            this.pnlBus.Controls.Add(this.lblTransporte);
            this.pnlBus.Location = new System.Drawing.Point(64, 552);
            this.pnlBus.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.pnlBus.Name = "pnlBus";
            this.pnlBus.Size = new System.Drawing.Size(616, 116);
            this.pnlBus.TabIndex = 120;
            // 
            // txtTipoBus
            // 
            this.txtTipoBus.Location = new System.Drawing.Point(123, 28);
            this.txtTipoBus.Margin = new System.Windows.Forms.Padding(4, 5, 4, 5);
            this.txtTipoBus.Name = "txtTipoBus";
            this.txtTipoBus.Size = new System.Drawing.Size(187, 26);
            this.txtTipoBus.TabIndex = 22;
            // 
            // npdCantidadAsientos
            // 
            this.npdCantidadAsientos.Location = new System.Drawing.Point(123, 69);
            this.npdCantidadAsientos.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.npdCantidadAsientos.Name = "npdCantidadAsientos";
            this.npdCantidadAsientos.Size = new System.Drawing.Size(50, 26);
            this.npdCantidadAsientos.TabIndex = 23;
            // 
            // lblCantidadAsientos
            // 
            this.lblCantidadAsientos.AutoSize = true;
            this.lblCantidadAsientos.Location = new System.Drawing.Point(24, 69);
            this.lblCantidadAsientos.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblCantidadAsientos.Name = "lblCantidadAsientos";
            this.lblCantidadAsientos.Size = new System.Drawing.Size(99, 40);
            this.lblCantidadAsientos.TabIndex = 138;
            this.lblCantidadAsientos.Text = "Cantidad de\r\n      Asientos:";
            // 
            // npdAsientosSemicama
            // 
            this.npdAsientosSemicama.Location = new System.Drawing.Point(536, 71);
            this.npdAsientosSemicama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.npdAsientosSemicama.Name = "npdAsientosSemicama";
            this.npdAsientosSemicama.Size = new System.Drawing.Size(53, 26);
            this.npdAsientosSemicama.TabIndex = 24;
            // 
            // lbbAsientosSemicama
            // 
            this.lbbAsientosSemicama.AutoSize = true;
            this.lbbAsientosSemicama.Location = new System.Drawing.Point(379, 71);
            this.lbbAsientosSemicama.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lbbAsientosSemicama.Name = "lbbAsientosSemicama";
            this.lbbAsientosSemicama.Size = new System.Drawing.Size(157, 20);
            this.lbbAsientosSemicama.TabIndex = 137;
            this.lbbAsientosSemicama.Text = "Asientos SemiCama:";
            // 
            // npdAsientosCama
            // 
            this.npdAsientosCama.Location = new System.Drawing.Point(312, 69);
            this.npdAsientosCama.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.npdAsientosCama.Name = "npdAsientosCama";
            this.npdAsientosCama.Size = new System.Drawing.Size(53, 26);
            this.npdAsientosCama.TabIndex = 25;
            // 
            // lblAsientosCama
            // 
            this.lblAsientosCama.AutoSize = true;
            this.lblAsientosCama.Location = new System.Drawing.Point(194, 71);
            this.lblAsientosCama.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblAsientosCama.Name = "lblAsientosCama";
            this.lblAsientosCama.Size = new System.Drawing.Size(125, 20);
            this.lblAsientosCama.TabIndex = 135;
            this.lblAsientosCama.Text = "Asientos Cama :";
            // 
            // lblTransporte
            // 
            this.lblTransporte.AutoSize = true;
            this.lblTransporte.Location = new System.Drawing.Point(17, 28);
            this.lblTransporte.Margin = new System.Windows.Forms.Padding(4, 0, 4, 0);
            this.lblTransporte.Name = "lblTransporte";
            this.lblTransporte.Size = new System.Drawing.Size(101, 20);
            this.lblTransporte.TabIndex = 133;
            this.lblTransporte.Text = "Tipo de Bus :";
            // 
            // txtNombreProveedor
            // 
            this.txtNombreProveedor.Location = new System.Drawing.Point(223, 72);
            this.txtNombreProveedor.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNombreProveedor.Name = "txtNombreProveedor";
            this.txtNombreProveedor.Size = new System.Drawing.Size(306, 26);
            this.txtNombreProveedor.TabIndex = 87;
            // 
            // lblNombreProveedor
            // 
            this.lblNombreProveedor.AutoSize = true;
            this.lblNombreProveedor.Location = new System.Drawing.Point(83, 76);
            this.lblNombreProveedor.Name = "lblNombreProveedor";
            this.lblNombreProveedor.Size = new System.Drawing.Size(129, 20);
            this.lblNombreProveedor.TabIndex = 118;
            this.lblNombreProveedor.Text = "Nombre Del Bus:";
            // 
            // txtCelular
            // 
            this.txtCelular.Location = new System.Drawing.Point(223, 491);
            this.txtCelular.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCelular.Name = "txtCelular";
            this.txtCelular.Size = new System.Drawing.Size(306, 26);
            this.txtCelular.TabIndex = 99;
            // 
            // lblCelular
            // 
            this.lblCelular.AutoSize = true;
            this.lblCelular.Location = new System.Drawing.Point(158, 499);
            this.lblCelular.Name = "lblCelular";
            this.lblCelular.Size = new System.Drawing.Size(62, 20);
            this.lblCelular.TabIndex = 117;
            this.lblCelular.Text = "Celular:";
            // 
            // txtProvincia
            // 
            this.txtProvincia.Location = new System.Drawing.Point(223, 386);
            this.txtProvincia.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtProvincia.Name = "txtProvincia";
            this.txtProvincia.Size = new System.Drawing.Size(306, 26);
            this.txtProvincia.TabIndex = 96;
            // 
            // lblProvincia
            // 
            this.lblProvincia.AutoSize = true;
            this.lblProvincia.Location = new System.Drawing.Point(142, 394);
            this.lblProvincia.Name = "lblProvincia";
            this.lblProvincia.Size = new System.Drawing.Size(76, 20);
            this.lblProvincia.TabIndex = 116;
            this.lblProvincia.Text = "Provincia:";
            // 
            // txtPartido
            // 
            this.txtPartido.Location = new System.Drawing.Point(223, 345);
            this.txtPartido.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtPartido.Name = "txtPartido";
            this.txtPartido.Size = new System.Drawing.Size(306, 26);
            this.txtPartido.TabIndex = 95;
            // 
            // lblPartido
            // 
            this.lblPartido.AutoSize = true;
            this.lblPartido.Location = new System.Drawing.Point(108, 332);
            this.lblPartido.Name = "lblPartido";
            this.lblPartido.Size = new System.Drawing.Size(116, 40);
            this.lblPartido.TabIndex = 115;
            this.lblPartido.Text = "Partido o \r\nDepartamento:\r\n";
            // 
            // txtLocalidad
            // 
            this.txtLocalidad.Location = new System.Drawing.Point(223, 305);
            this.txtLocalidad.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtLocalidad.Name = "txtLocalidad";
            this.txtLocalidad.Size = new System.Drawing.Size(306, 26);
            this.txtLocalidad.TabIndex = 94;
            // 
            // lblLocalidad
            // 
            this.lblLocalidad.AutoSize = true;
            this.lblLocalidad.Location = new System.Drawing.Point(137, 312);
            this.lblLocalidad.Name = "lblLocalidad";
            this.lblLocalidad.Size = new System.Drawing.Size(81, 20);
            this.lblLocalidad.TabIndex = 114;
            this.lblLocalidad.Text = "Localidad:";
            // 
            // txtNumero
            // 
            this.txtNumero.Location = new System.Drawing.Point(468, 265);
            this.txtNumero.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNumero.Name = "txtNumero";
            this.txtNumero.Size = new System.Drawing.Size(60, 26);
            this.txtNumero.TabIndex = 93;
            // 
            // lblNumero
            // 
            this.lblNumero.AutoSize = true;
            this.lblNumero.Location = new System.Drawing.Point(431, 265);
            this.lblNumero.Name = "lblNumero";
            this.lblNumero.Size = new System.Drawing.Size(33, 20);
            this.lblNumero.TabIndex = 113;
            this.lblNumero.Text = "N° :";
            // 
            // lblDestino
            // 
            this.lblDestino.AutoSize = true;
            this.lblDestino.Location = new System.Drawing.Point(150, 121);
            this.lblDestino.Name = "lblDestino";
            this.lblDestino.Size = new System.Drawing.Size(72, 20);
            this.lblDestino.TabIndex = 112;
            this.lblDestino.Text = "Destino :";
            // 
            // btnEditar
            // 
            this.btnEditar.Location = new System.Drawing.Point(261, 715);
            this.btnEditar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEditar.Name = "btnEditar";
            this.btnEditar.Size = new System.Drawing.Size(84, 52);
            this.btnEditar.TabIndex = 101;
            this.btnEditar.Text = "Editar";
            this.btnEditar.UseVisualStyleBackColor = true;
            this.btnEditar.Click += new System.EventHandler(this.btnEditar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.Location = new System.Drawing.Point(382, 715);
            this.btnEliminar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(141, 52);
            this.btnEliminar.TabIndex = 102;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = true;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click_1);
            // 
            // BtnCancelar
            // 
            this.BtnCancelar.Location = new System.Drawing.Point(548, 715);
            this.BtnCancelar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.BtnCancelar.Name = "BtnCancelar";
            this.BtnCancelar.Size = new System.Drawing.Size(105, 52);
            this.BtnCancelar.TabIndex = 103;
            this.BtnCancelar.Text = "Cancelar";
            this.BtnCancelar.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            this.btnGuardar.Location = new System.Drawing.Point(132, 715);
            this.btnGuardar.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(84, 52);
            this.btnGuardar.TabIndex = 100;
            this.btnGuardar.Text = "Guardar";
            this.btnGuardar.UseVisualStyleBackColor = true;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click_1);
            // 
            // txtApellido
            // 
            this.txtApellido.Location = new System.Drawing.Point(223, 194);
            this.txtApellido.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(306, 26);
            this.txtApellido.TabIndex = 90;
            // 
            // txtCuit
            // 
            this.txtCuit.Location = new System.Drawing.Point(223, 226);
            this.txtCuit.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCuit.Name = "txtCuit";
            this.txtCuit.Size = new System.Drawing.Size(306, 26);
            this.txtCuit.TabIndex = 91;
            // 
            // txtCalle
            // 
            this.txtCalle.Location = new System.Drawing.Point(223, 265);
            this.txtCalle.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtCalle.Name = "txtCalle";
            this.txtCalle.Size = new System.Drawing.Size(205, 26);
            this.txtCalle.TabIndex = 92;
            // 
            // txtTelefono
            // 
            this.txtTelefono.Location = new System.Drawing.Point(223, 456);
            this.txtTelefono.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtTelefono.Name = "txtTelefono";
            this.txtTelefono.Size = new System.Drawing.Size(306, 26);
            this.txtTelefono.TabIndex = 98;
            // 
            // txtEmail
            // 
            this.txtEmail.Location = new System.Drawing.Point(223, 424);
            this.txtEmail.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(306, 26);
            this.txtEmail.TabIndex = 97;
            // 
            // txtNombre
            // 
            this.txtNombre.Location = new System.Drawing.Point(223, 160);
            this.txtNombre.Margin = new System.Windows.Forms.Padding(3, 2, 3, 2);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(306, 26);
            this.txtNombre.TabIndex = 89;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Location = new System.Drawing.Point(155, 428);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(65, 20);
            this.lblEmail.TabIndex = 111;
            this.lblEmail.Text = "E-mail : ";
            // 
            // lblTelefono
            // 
            this.lblTelefono.AutoSize = true;
            this.lblTelefono.Location = new System.Drawing.Point(23, 462);
            this.lblTelefono.Name = "lblTelefono";
            this.lblTelefono.Size = new System.Drawing.Size(75, 20);
            this.lblTelefono.TabIndex = 110;
            this.lblTelefono.Text = "Telefono:";
            // 
            // lblCalle
            // 
            this.lblCalle.AutoSize = true;
            this.lblCalle.Location = new System.Drawing.Point(170, 269);
            this.lblCalle.Name = "lblCalle";
            this.lblCalle.Size = new System.Drawing.Size(48, 20);
            this.lblCalle.TabIndex = 109;
            this.lblCalle.Text = "Calle:";
            // 
            // lblCuit
            // 
            this.lblCuit.AutoSize = true;
            this.lblCuit.Location = new System.Drawing.Point(177, 234);
            this.lblCuit.Name = "lblCuit";
            this.lblCuit.Size = new System.Drawing.Size(45, 20);
            this.lblCuit.TabIndex = 108;
            this.lblCuit.Text = "Cuit :";
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Location = new System.Drawing.Point(70, 198);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(152, 20);
            this.lblApellido.TabIndex = 107;
            this.lblApellido.Text = "Apellido Del Titular : ";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Location = new System.Drawing.Point(78, 164);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(144, 20);
            this.lblNombre.TabIndex = 106;
            this.lblNombre.Text = "Nombre Del Titular:";
            // 
            // cmbDestinos
            // 
            this.cmbDestinos.FormattingEnabled = true;
            this.cmbDestinos.Location = new System.Drawing.Point(228, 121);
            this.cmbDestinos.Name = "cmbDestinos";
            this.cmbDestinos.Size = new System.Drawing.Size(121, 28);
            this.cmbDestinos.TabIndex = 122;
            this.cmbDestinos.SelectedIndexChanged += new System.EventHandler(this.cmbDestinos_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Location = new System.Drawing.Point(99, 462);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(117, 20);
            this.label1.TabIndex = 123;
            this.label1.Text = "(nro todo junto)";
            // 
            // FrmIngresarEditarProveedorBus
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1410, 972);
            this.Controls.Add(this.label1);
            this.Controls.Add(this.cmbDestinos);
            this.Controls.Add(this.cmbProveedores);
            this.Controls.Add(this.lblBuscar);
            this.Controls.Add(this.dgvBus);
            this.Controls.Add(this.pnlBus);
            this.Controls.Add(this.txtNombreProveedor);
            this.Controls.Add(this.lblNombreProveedor);
            this.Controls.Add(this.txtCelular);
            this.Controls.Add(this.lblCelular);
            this.Controls.Add(this.txtProvincia);
            this.Controls.Add(this.lblProvincia);
            this.Controls.Add(this.txtPartido);
            this.Controls.Add(this.lblPartido);
            this.Controls.Add(this.txtLocalidad);
            this.Controls.Add(this.lblLocalidad);
            this.Controls.Add(this.txtNumero);
            this.Controls.Add(this.lblNumero);
            this.Controls.Add(this.lblDestino);
            this.Controls.Add(this.btnEditar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.BtnCancelar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.txtApellido);
            this.Controls.Add(this.txtCuit);
            this.Controls.Add(this.txtCalle);
            this.Controls.Add(this.txtTelefono);
            this.Controls.Add(this.txtEmail);
            this.Controls.Add(this.txtNombre);
            this.Controls.Add(this.lblEmail);
            this.Controls.Add(this.lblTelefono);
            this.Controls.Add(this.lblCalle);
            this.Controls.Add(this.lblCuit);
            this.Controls.Add(this.lblApellido);
            this.Controls.Add(this.lblNombre);
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "FrmIngresarEditarProveedorBus";
            this.Text = "FrmIngresarEditarProveedorBus";
            this.Load += new System.EventHandler(this.FrmIngresarEditarProveedorBus_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvBus)).EndInit();
            this.pnlBus.ResumeLayout(false);
            this.pnlBus.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.npdCantidadAsientos)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.npdAsientosSemicama)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.npdAsientosCama)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.ComboBox cmbProveedores;
        private System.Windows.Forms.Label lblBuscar;
        private System.Windows.Forms.DataGridView dgvBus;
        private System.Windows.Forms.Panel pnlBus;
        private System.Windows.Forms.TextBox txtTipoBus;
        private System.Windows.Forms.NumericUpDown npdCantidadAsientos;
        private System.Windows.Forms.Label lblCantidadAsientos;
        private System.Windows.Forms.NumericUpDown npdAsientosSemicama;
        private System.Windows.Forms.Label lbbAsientosSemicama;
        private System.Windows.Forms.NumericUpDown npdAsientosCama;
        private System.Windows.Forms.Label lblAsientosCama;
        private System.Windows.Forms.Label lblTransporte;
        private System.Windows.Forms.TextBox txtNombreProveedor;
        private System.Windows.Forms.Label lblNombreProveedor;
        private System.Windows.Forms.TextBox txtCelular;
        private System.Windows.Forms.Label lblCelular;
        private System.Windows.Forms.TextBox txtProvincia;
        private System.Windows.Forms.Label lblProvincia;
        private System.Windows.Forms.TextBox txtPartido;
        private System.Windows.Forms.Label lblPartido;
        private System.Windows.Forms.TextBox txtLocalidad;
        private System.Windows.Forms.Label lblLocalidad;
        private System.Windows.Forms.TextBox txtNumero;
        private System.Windows.Forms.Label lblNumero;
        private System.Windows.Forms.Label lblDestino;
        private System.Windows.Forms.Button btnEditar;
        private System.Windows.Forms.Button btnEliminar;
        private System.Windows.Forms.Button BtnCancelar;
        private System.Windows.Forms.Button btnGuardar;
        private System.Windows.Forms.TextBox txtApellido;
        private System.Windows.Forms.TextBox txtCuit;
        private System.Windows.Forms.TextBox txtCalle;
        private System.Windows.Forms.TextBox txtTelefono;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.TextBox txtNombre;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.Label lblTelefono;
        private System.Windows.Forms.Label lblCalle;
        private System.Windows.Forms.Label lblCuit;
        private System.Windows.Forms.Label lblApellido;
        private System.Windows.Forms.Label lblNombre;
        private System.Windows.Forms.ComboBox cmbDestinos;
        private System.Windows.Forms.Label label1;
    }
}