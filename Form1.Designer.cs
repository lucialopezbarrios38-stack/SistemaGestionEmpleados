namespace SistemaGestionEmpleados
{
    partial class Form1
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.Panel panelHeader;
        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblSubtitulo;
        private System.Windows.Forms.GroupBox grpDatos;
        private System.Windows.Forms.Label lblNombre, lblApellido, lblGenero, lblNacimiento, lblIngreso, lblSalario, lblFoto;
        private System.Windows.Forms.TextBox txtNombre, txtApellido, txtNacimiento, txtIngreso, txtSalario;
        private System.Windows.Forms.ComboBox cmbGenero;
        private System.Windows.Forms.PictureBox picEmpleado;
        private System.Windows.Forms.Button btnFoto, btnGuardar, btnModificar, btnEliminar, btnLimpiar;
        private System.Windows.Forms.GroupBox grpCalculos;
        private System.Windows.Forms.Button btnEdad, btnAntiguedad, btnPrestaciones;
        private System.Windows.Forms.TextBox txtResultadoEdad, txtResultadoAntiguedad, txtResultadoPrestaciones;
        private System.Windows.Forms.Label lblFormula, lblPie;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.panelHeader = new System.Windows.Forms.Panel();
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblSubtitulo = new System.Windows.Forms.Label();
            this.grpDatos = new System.Windows.Forms.GroupBox();
            this.lblNombre = new System.Windows.Forms.Label();
            this.txtNombre = new System.Windows.Forms.TextBox();
            this.lblApellido = new System.Windows.Forms.Label();
            this.txtApellido = new System.Windows.Forms.TextBox();
            this.lblGenero = new System.Windows.Forms.Label();
            this.cmbGenero = new System.Windows.Forms.ComboBox();
            this.lblNacimiento = new System.Windows.Forms.Label();
            this.txtNacimiento = new System.Windows.Forms.TextBox();
            this.lblIngreso = new System.Windows.Forms.Label();
            this.txtIngreso = new System.Windows.Forms.TextBox();
            this.lblSalario = new System.Windows.Forms.Label();
            this.txtSalario = new System.Windows.Forms.TextBox();
            this.lblFoto = new System.Windows.Forms.Label();
            this.picEmpleado = new System.Windows.Forms.PictureBox();
            this.btnFoto = new System.Windows.Forms.Button();
            this.btnGuardar = new System.Windows.Forms.Button();
            this.btnModificar = new System.Windows.Forms.Button();
            this.btnEliminar = new System.Windows.Forms.Button();
            this.btnLimpiar = new System.Windows.Forms.Button();
            this.grpCalculos = new System.Windows.Forms.GroupBox();
            this.btnEdad = new System.Windows.Forms.Button();
            this.txtResultadoEdad = new System.Windows.Forms.TextBox();
            this.btnAntiguedad = new System.Windows.Forms.Button();
            this.txtResultadoAntiguedad = new System.Windows.Forms.TextBox();
            this.btnPrestaciones = new System.Windows.Forms.Button();
            this.txtResultadoPrestaciones = new System.Windows.Forms.TextBox();
            this.lblFormula = new System.Windows.Forms.Label();
            this.lblPie = new System.Windows.Forms.Label();
            this.label1 = new System.Windows.Forms.Label();
            this.panelHeader.SuspendLayout();
            this.grpDatos.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmpleado)).BeginInit();
            this.grpCalculos.SuspendLayout();
            this.SuspendLayout();
            // 
            // panelHeader
            // 
            this.panelHeader.BackColor = System.Drawing.Color.Thistle;
            this.panelHeader.Controls.Add(this.label1);
            this.panelHeader.Controls.Add(this.lblTitulo);
            this.panelHeader.Controls.Add(this.lblSubtitulo);
            this.panelHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelHeader.Location = new System.Drawing.Point(0, 0);
            this.panelHeader.Name = "panelHeader";
            this.panelHeader.Size = new System.Drawing.Size(900, 92);
            this.panelHeader.TabIndex = 0;
            // 
            // lblTitulo
            // 
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 21F, System.Drawing.FontStyle.Bold);
            this.lblTitulo.ForeColor = System.Drawing.Color.White;
            this.lblTitulo.Location = new System.Drawing.Point(28, 12);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(354, 38);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "SISTEMA DE EMPLEADOS";
            // 
            // lblSubtitulo
            // 
            this.lblSubtitulo.AutoSize = true;
            this.lblSubtitulo.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblSubtitulo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(218)))), ((int)(((byte)(230)))), ((int)(((byte)(242)))));
            this.lblSubtitulo.Location = new System.Drawing.Point(33, 58);
            this.lblSubtitulo.Name = "lblSubtitulo";
            this.lblSubtitulo.Size = new System.Drawing.Size(248, 17);
            this.lblSubtitulo.TabIndex = 1;
            this.lblSubtitulo.Text = "Registro y administración de información";
            // 
            // grpDatos
            // 
            this.grpDatos.Controls.Add(this.lblNombre);
            this.grpDatos.Controls.Add(this.txtNombre);
            this.grpDatos.Controls.Add(this.lblApellido);
            this.grpDatos.Controls.Add(this.txtApellido);
            this.grpDatos.Controls.Add(this.lblGenero);
            this.grpDatos.Controls.Add(this.cmbGenero);
            this.grpDatos.Controls.Add(this.lblNacimiento);
            this.grpDatos.Controls.Add(this.txtNacimiento);
            this.grpDatos.Controls.Add(this.lblIngreso);
            this.grpDatos.Controls.Add(this.txtIngreso);
            this.grpDatos.Controls.Add(this.lblSalario);
            this.grpDatos.Controls.Add(this.txtSalario);
            this.grpDatos.Controls.Add(this.lblFoto);
            this.grpDatos.Controls.Add(this.picEmpleado);
            this.grpDatos.Controls.Add(this.btnFoto);
            this.grpDatos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpDatos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(55)))), ((int)(((byte)(82)))));
            this.grpDatos.Location = new System.Drawing.Point(28, 112);
            this.grpDatos.Name = "grpDatos";
            this.grpDatos.Size = new System.Drawing.Size(844, 300);
            this.grpDatos.TabIndex = 1;
            this.grpDatos.TabStop = false;
            this.grpDatos.Text = "  DATOS DEL EMPLEADO  ";
            // 
            // lblNombre
            // 
            this.lblNombre.AutoSize = true;
            this.lblNombre.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNombre.ForeColor = System.Drawing.Color.DimGray;
            this.lblNombre.Location = new System.Drawing.Point(25, 43);
            this.lblNombre.Name = "lblNombre";
            this.lblNombre.Size = new System.Drawing.Size(51, 15);
            this.lblNombre.TabIndex = 0;
            this.lblNombre.Text = "Nombre";
            // 
            // txtNombre
            // 
            this.txtNombre.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNombre.Location = new System.Drawing.Point(28, 64);
            this.txtNombre.Name = "txtNombre";
            this.txtNombre.Size = new System.Drawing.Size(300, 25);
            this.txtNombre.TabIndex = 1;
            // 
            // lblApellido
            // 
            this.lblApellido.AutoSize = true;
            this.lblApellido.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblApellido.ForeColor = System.Drawing.Color.DimGray;
            this.lblApellido.Location = new System.Drawing.Point(25, 103);
            this.lblApellido.Name = "lblApellido";
            this.lblApellido.Size = new System.Drawing.Size(51, 15);
            this.lblApellido.TabIndex = 2;
            this.lblApellido.Text = "Apellido";
            // 
            // txtApellido
            // 
            this.txtApellido.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtApellido.Location = new System.Drawing.Point(28, 124);
            this.txtApellido.Name = "txtApellido";
            this.txtApellido.Size = new System.Drawing.Size(300, 25);
            this.txtApellido.TabIndex = 3;
            // 
            // lblGenero
            // 
            this.lblGenero.AutoSize = true;
            this.lblGenero.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblGenero.ForeColor = System.Drawing.Color.DimGray;
            this.lblGenero.Location = new System.Drawing.Point(25, 163);
            this.lblGenero.Name = "lblGenero";
            this.lblGenero.Size = new System.Drawing.Size(45, 15);
            this.lblGenero.TabIndex = 4;
            this.lblGenero.Text = "Género";
            // 
            // cmbGenero
            // 
            this.cmbGenero.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbGenero.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbGenero.Items.AddRange(new object[] {
            "Seleccione",
            "Femenino",
            "Masculino",
            "Otro"});
            this.cmbGenero.Location = new System.Drawing.Point(28, 184);
            this.cmbGenero.Name = "cmbGenero";
            this.cmbGenero.Size = new System.Drawing.Size(300, 25);
            this.cmbGenero.TabIndex = 5;
            // 
            // lblNacimiento
            // 
            this.lblNacimiento.AutoSize = true;
            this.lblNacimiento.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblNacimiento.ForeColor = System.Drawing.Color.DimGray;
            this.lblNacimiento.Location = new System.Drawing.Point(370, 43);
            this.lblNacimiento.Name = "lblNacimiento";
            this.lblNacimiento.Size = new System.Drawing.Size(198, 15);
            this.lblNacimiento.TabIndex = 6;
            this.lblNacimiento.Text = "Fecha de nacimiento (dd/mm/aaaa)";
            // 
            // txtNacimiento
            // 
            this.txtNacimiento.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNacimiento.Location = new System.Drawing.Point(373, 64);
            this.txtNacimiento.Name = "txtNacimiento";
            this.txtNacimiento.Size = new System.Drawing.Size(250, 25);
            this.txtNacimiento.TabIndex = 7;
            // 
            // lblIngreso
            // 
            this.lblIngreso.AutoSize = true;
            this.lblIngreso.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblIngreso.ForeColor = System.Drawing.Color.DimGray;
            this.lblIngreso.Location = new System.Drawing.Point(370, 103);
            this.lblIngreso.Name = "lblIngreso";
            this.lblIngreso.Size = new System.Drawing.Size(177, 15);
            this.lblIngreso.TabIndex = 8;
            this.lblIngreso.Text = "Fecha de ingreso (dd/mm/aaaa)";
            // 
            // txtIngreso
            // 
            this.txtIngreso.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtIngreso.Location = new System.Drawing.Point(373, 124);
            this.txtIngreso.Name = "txtIngreso";
            this.txtIngreso.Size = new System.Drawing.Size(250, 25);
            this.txtIngreso.TabIndex = 9;
            // 
            // lblSalario
            // 
            this.lblSalario.AutoSize = true;
            this.lblSalario.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblSalario.ForeColor = System.Drawing.Color.DimGray;
            this.lblSalario.Location = new System.Drawing.Point(370, 163);
            this.lblSalario.Name = "lblSalario";
            this.lblSalario.Size = new System.Drawing.Size(79, 15);
            this.lblSalario.TabIndex = 10;
            this.lblSalario.Text = "Salario básico";
            // 
            // txtSalario
            // 
            this.txtSalario.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSalario.Location = new System.Drawing.Point(373, 184);
            this.txtSalario.Name = "txtSalario";
            this.txtSalario.Size = new System.Drawing.Size(250, 25);
            this.txtSalario.TabIndex = 11;
            // 
            // lblFoto
            // 
            this.lblFoto.AutoSize = true;
            this.lblFoto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFoto.ForeColor = System.Drawing.Color.DimGray;
            this.lblFoto.Location = new System.Drawing.Point(682, 28);
            this.lblFoto.Name = "lblFoto";
            this.lblFoto.Size = new System.Drawing.Size(61, 15);
            this.lblFoto.TabIndex = 12;
            this.lblFoto.Text = "Fotografía";
            // 
            // picEmpleado
            // 
            this.picEmpleado.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(239)))), ((int)(((byte)(243)))), ((int)(((byte)(248)))));
            this.picEmpleado.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picEmpleado.Location = new System.Drawing.Point(677, 52);
            this.picEmpleado.Name = "picEmpleado";
            this.picEmpleado.Size = new System.Drawing.Size(135, 150);
            this.picEmpleado.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picEmpleado.TabIndex = 13;
            this.picEmpleado.TabStop = false;
            // 
            // btnFoto
            // 
            this.btnFoto.BackColor = System.Drawing.Color.Thistle;
            this.btnFoto.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFoto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnFoto.Location = new System.Drawing.Point(677, 214);
            this.btnFoto.Name = "btnFoto";
            this.btnFoto.Size = new System.Drawing.Size(135, 34);
            this.btnFoto.TabIndex = 14;
            this.btnFoto.Text = "📷 Cargar foto";
            this.btnFoto.UseVisualStyleBackColor = false;
            this.btnFoto.Click += new System.EventHandler(this.btnFoto_Click);
            // 
            // btnGuardar
            // 
            this.btnGuardar.BackColor = System.Drawing.Color.Thistle;
            this.btnGuardar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnGuardar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnGuardar.ForeColor = System.Drawing.Color.White;
            this.btnGuardar.Location = new System.Drawing.Point(28, 425);
            this.btnGuardar.Name = "btnGuardar";
            this.btnGuardar.Size = new System.Drawing.Size(145, 42);
            this.btnGuardar.TabIndex = 7;
            this.btnGuardar.Text = "Guardar empleado";
            this.btnGuardar.UseVisualStyleBackColor = false;
            this.btnGuardar.Click += new System.EventHandler(this.btnGuardar_Click);
            // 
            // btnModificar
            // 
            this.btnModificar.BackColor = System.Drawing.Color.Thistle;
            this.btnModificar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnModificar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnModificar.ForeColor = System.Drawing.Color.White;
            this.btnModificar.Location = new System.Drawing.Point(184, 425);
            this.btnModificar.Name = "btnModificar";
            this.btnModificar.Size = new System.Drawing.Size(145, 42);
            this.btnModificar.TabIndex = 6;
            this.btnModificar.Text = "Actualizar salario";
            this.btnModificar.UseVisualStyleBackColor = false;
            this.btnModificar.Click += new System.EventHandler(this.btnModificar_Click);
            // 
            // btnEliminar
            // 
            this.btnEliminar.BackColor = System.Drawing.Color.Thistle;
            this.btnEliminar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEliminar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEliminar.ForeColor = System.Drawing.Color.White;
            this.btnEliminar.Location = new System.Drawing.Point(340, 425);
            this.btnEliminar.Name = "btnEliminar";
            this.btnEliminar.Size = new System.Drawing.Size(130, 42);
            this.btnEliminar.TabIndex = 5;
            this.btnEliminar.Text = "Eliminar";
            this.btnEliminar.UseVisualStyleBackColor = false;
            this.btnEliminar.Click += new System.EventHandler(this.btnEliminar_Click);
            // 
            // btnLimpiar
            // 
            this.btnLimpiar.BackColor = System.Drawing.Color.Thistle;
            this.btnLimpiar.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLimpiar.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnLimpiar.ForeColor = System.Drawing.Color.White;
            this.btnLimpiar.Location = new System.Drawing.Point(481, 425);
            this.btnLimpiar.Name = "btnLimpiar";
            this.btnLimpiar.Size = new System.Drawing.Size(130, 42);
            this.btnLimpiar.TabIndex = 4;
            this.btnLimpiar.Text = "Limpiar";
            this.btnLimpiar.UseVisualStyleBackColor = false;
            this.btnLimpiar.Click += new System.EventHandler(this.btnLimpiar_Click);
            // 
            // grpCalculos
            // 
            this.grpCalculos.Controls.Add(this.btnEdad);
            this.grpCalculos.Controls.Add(this.txtResultadoEdad);
            this.grpCalculos.Controls.Add(this.btnAntiguedad);
            this.grpCalculos.Controls.Add(this.txtResultadoAntiguedad);
            this.grpCalculos.Controls.Add(this.btnPrestaciones);
            this.grpCalculos.Controls.Add(this.txtResultadoPrestaciones);
            this.grpCalculos.Controls.Add(this.lblFormula);
            this.grpCalculos.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpCalculos.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(31)))), ((int)(((byte)(55)))), ((int)(((byte)(82)))));
            this.grpCalculos.Location = new System.Drawing.Point(28, 485);
            this.grpCalculos.Name = "grpCalculos";
            this.grpCalculos.Size = new System.Drawing.Size(844, 180);
            this.grpCalculos.TabIndex = 3;
            this.grpCalculos.TabStop = false;
            this.grpCalculos.Text = "  CÁLCULOS DEL EMPLEADO  ";
            // 
            // btnEdad
            // 
            this.btnEdad.BackColor = System.Drawing.Color.Thistle;
            this.btnEdad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnEdad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnEdad.Location = new System.Drawing.Point(28, 38);
            this.btnEdad.Name = "btnEdad";
            this.btnEdad.Size = new System.Drawing.Size(210, 34);
            this.btnEdad.TabIndex = 0;
            this.btnEdad.Text = "Calcular edad";
            this.btnEdad.UseVisualStyleBackColor = false;
            this.btnEdad.Click += new System.EventHandler(this.btnEdad_Click);
            // 
            // txtResultadoEdad
            // 
            this.txtResultadoEdad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtResultadoEdad.Location = new System.Drawing.Point(255, 42);
            this.txtResultadoEdad.Name = "txtResultadoEdad";
            this.txtResultadoEdad.ReadOnly = true;
            this.txtResultadoEdad.Size = new System.Drawing.Size(190, 25);
            this.txtResultadoEdad.TabIndex = 1;
            // 
            // btnAntiguedad
            // 
            this.btnAntiguedad.BackColor = System.Drawing.Color.Thistle;
            this.btnAntiguedad.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAntiguedad.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnAntiguedad.Location = new System.Drawing.Point(28, 82);
            this.btnAntiguedad.Name = "btnAntiguedad";
            this.btnAntiguedad.Size = new System.Drawing.Size(210, 34);
            this.btnAntiguedad.TabIndex = 2;
            this.btnAntiguedad.Text = "Calcular antigüedad";
            this.btnAntiguedad.UseVisualStyleBackColor = false;
            this.btnAntiguedad.Click += new System.EventHandler(this.btnAntiguedad_Click);
            // 
            // txtResultadoAntiguedad
            // 
            this.txtResultadoAntiguedad.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtResultadoAntiguedad.Location = new System.Drawing.Point(255, 86);
            this.txtResultadoAntiguedad.Name = "txtResultadoAntiguedad";
            this.txtResultadoAntiguedad.ReadOnly = true;
            this.txtResultadoAntiguedad.Size = new System.Drawing.Size(190, 25);
            this.txtResultadoAntiguedad.TabIndex = 3;
            // 
            // btnPrestaciones
            // 
            this.btnPrestaciones.BackColor = System.Drawing.Color.Thistle;
            this.btnPrestaciones.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrestaciones.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrestaciones.Location = new System.Drawing.Point(28, 126);
            this.btnPrestaciones.Name = "btnPrestaciones";
            this.btnPrestaciones.Size = new System.Drawing.Size(210, 34);
            this.btnPrestaciones.TabIndex = 4;
            this.btnPrestaciones.Text = "Calcular prestaciones";
            this.btnPrestaciones.UseVisualStyleBackColor = false;
            this.btnPrestaciones.Click += new System.EventHandler(this.btnPrestaciones_Click);
            // 
            // txtResultadoPrestaciones
            // 
            this.txtResultadoPrestaciones.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtResultadoPrestaciones.Location = new System.Drawing.Point(255, 130);
            this.txtResultadoPrestaciones.Name = "txtResultadoPrestaciones";
            this.txtResultadoPrestaciones.ReadOnly = true;
            this.txtResultadoPrestaciones.Size = new System.Drawing.Size(190, 25);
            this.txtResultadoPrestaciones.TabIndex = 5;
            // 
            // lblFormula
            // 
            this.lblFormula.AutoSize = true;
            this.lblFormula.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblFormula.ForeColor = System.Drawing.Color.DimGray;
            this.lblFormula.Location = new System.Drawing.Point(500, 86);
            this.lblFormula.Name = "lblFormula";
            this.lblFormula.Size = new System.Drawing.Size(338, 19);
            this.lblFormula.TabIndex = 6;
            this.lblFormula.Text = "Fórmula del ejercicio:\\np = (antigüedad × salario) / 12";
            // 
            // lblPie
            // 
            this.lblPie.AutoSize = true;
            this.lblPie.Font = new System.Drawing.Font("Segoe UI", 8.5F);
            this.lblPie.ForeColor = System.Drawing.Color.Gray;
            this.lblPie.Location = new System.Drawing.Point(30, 680);
            this.lblPie.Name = "lblPie";
            this.lblPie.Size = new System.Drawing.Size(258, 15);
            this.lblPie.TabIndex = 0;
            this.lblPie.Text = "Sistema de Gestión de Empleados | Proyecto C#";
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.ForeColor = System.Drawing.Color.DarkViolet;
            this.label1.Location = new System.Drawing.Point(775, 12);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(113, 75);
            this.label1.TabIndex = 15;
            this.label1.Text = "୨୧ 🦋 ୨୧\n✿ ───── 🌷 ───── ✿\n♡₊˚ 🦋・₊✧\n🌸 ⋆｡˚ ☁︎ ˚｡⋆ 🌸\n꧁༺ ♡ ༻꧂";
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(249)))), ((int)(((byte)(252)))));
            this.ClientSize = new System.Drawing.Size(900, 710);
            this.Controls.Add(this.lblPie);
            this.Controls.Add(this.grpCalculos);
            this.Controls.Add(this.btnLimpiar);
            this.Controls.Add(this.btnEliminar);
            this.Controls.Add(this.btnModificar);
            this.Controls.Add(this.btnGuardar);
            this.Controls.Add(this.grpDatos);
            this.Controls.Add(this.panelHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(916, 718);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Sistema de Gestión de Empleados";
            this.Load += new System.EventHandler(this.Form1_Load);
            this.panelHeader.ResumeLayout(false);
            this.panelHeader.PerformLayout();
            this.grpDatos.ResumeLayout(false);
            this.grpDatos.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picEmpleado)).EndInit();
            this.grpCalculos.ResumeLayout(false);
            this.grpCalculos.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }
        private System.Windows.Forms.Label label1;
    }
}
