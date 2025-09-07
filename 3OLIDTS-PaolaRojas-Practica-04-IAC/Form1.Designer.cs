namespace _3OLIDTS_PaolaRojas_Practica_04_IAC
{
    partial class Form1
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            lbNombre = new Label();
            lbApellidos = new Label();
            lbTelefono = new Label();
            lbEstatura = new Label();
            lbEdad = new Label();
            tbNombre = new TextBox();
            tbEstatura = new TextBox();
            tbTelefono = new TextBox();
            tbApellidos = new TextBox();
            tbEdad = new TextBox();
            gbGenero = new GroupBox();
            rbFemenino = new RadioButton();
            rbMasculino = new RadioButton();
            btnGuardar = new Button();
            btnLimpiar = new Button();
            gbGenero.SuspendLayout();
            SuspendLayout();
            // 
            // lbNombre
            // 
            lbNombre.AutoSize = true;
            lbNombre.Location = new Point(49, 47);
            lbNombre.Name = "lbNombre";
            lbNombre.Size = new Size(83, 20);
            lbNombre.TabIndex = 0;
            lbNombre.Text = "Nombre(s):";
            // 
            // lbApellidos
            // 
            lbApellidos.AutoSize = true;
            lbApellidos.Location = new Point(49, 109);
            lbApellidos.Name = "lbApellidos";
            lbApellidos.Size = new Size(75, 20);
            lbApellidos.TabIndex = 1;
            lbApellidos.Text = "Apellidos:";
            // 
            // lbTelefono
            // 
            lbTelefono.AutoSize = true;
            lbTelefono.Location = new Point(65, 180);
            lbTelefono.Name = "lbTelefono";
            lbTelefono.Size = new Size(70, 20);
            lbTelefono.TabIndex = 2;
            lbTelefono.Text = "Telefono:";
            // 
            // lbEstatura
            // 
            lbEstatura.AutoSize = true;
            lbEstatura.Location = new Point(65, 253);
            lbEstatura.Name = "lbEstatura";
            lbEstatura.Size = new Size(65, 20);
            lbEstatura.TabIndex = 3;
            lbEstatura.Text = "Estatura:";
            // 
            // lbEdad
            // 
            lbEdad.AutoSize = true;
            lbEdad.Location = new Point(65, 347);
            lbEdad.Name = "lbEdad";
            lbEdad.Size = new Size(46, 20);
            lbEdad.TabIndex = 4;
            lbEdad.Text = "Edad:";
            // 
            // tbNombre
            // 
            tbNombre.Location = new Point(143, 40);
            tbNombre.Name = "tbNombre";
            tbNombre.Size = new Size(125, 27);
            tbNombre.TabIndex = 5;
            // 
            // tbEstatura
            // 
            tbEstatura.Location = new Point(143, 253);
            tbEstatura.Name = "tbEstatura";
            tbEstatura.Size = new Size(125, 27);
            tbEstatura.TabIndex = 6;
            // 
            // tbTelefono
            // 
            tbTelefono.Location = new Point(143, 177);
            tbTelefono.Name = "tbTelefono";
            tbTelefono.Size = new Size(125, 27);
            tbTelefono.TabIndex = 7;
            // 
            // tbApellidos
            // 
            tbApellidos.Location = new Point(143, 109);
            tbApellidos.Name = "tbApellidos";
            tbApellidos.Size = new Size(125, 27);
            tbApellidos.TabIndex = 8;
            // 
            // tbEdad
            // 
            tbEdad.Location = new Point(143, 340);
            tbEdad.Name = "tbEdad";
            tbEdad.Size = new Size(125, 27);
            tbEdad.TabIndex = 9;
            // 
            // gbGenero
            // 
            gbGenero.Controls.Add(rbFemenino);
            gbGenero.Controls.Add(rbMasculino);
            gbGenero.Location = new Point(28, 406);
            gbGenero.Name = "gbGenero";
            gbGenero.Size = new Size(352, 109);
            gbGenero.TabIndex = 10;
            gbGenero.TabStop = false;
            gbGenero.Text = "Genero";
            // 
            // rbFemenino
            // 
            rbFemenino.AutoSize = true;
            rbFemenino.Location = new Point(199, 53);
            rbFemenino.Name = "rbFemenino";
            rbFemenino.Size = new Size(95, 24);
            rbFemenino.TabIndex = 1;
            rbFemenino.TabStop = true;
            rbFemenino.Text = "Femenino";
            rbFemenino.UseVisualStyleBackColor = true;
            // 
            // rbMasculino
            // 
            rbMasculino.AutoSize = true;
            rbMasculino.Location = new Point(18, 53);
            rbMasculino.Name = "rbMasculino";
            rbMasculino.Size = new Size(97, 24);
            rbMasculino.TabIndex = 0;
            rbMasculino.TabStop = true;
            rbMasculino.Text = "Masculino";
            rbMasculino.UseVisualStyleBackColor = true;
            // 
            // btnGuardar
            // 
            btnGuardar.Location = new Point(65, 555);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(94, 29);
            btnGuardar.TabIndex = 11;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            btnGuardar.Click += btnGuardar_Click;
            // 
            // btnLimpiar
            // 
            btnLimpiar.Location = new Point(215, 555);
            btnLimpiar.Name = "btnLimpiar";
            btnLimpiar.Size = new Size(94, 29);
            btnLimpiar.TabIndex = 12;
            btnLimpiar.Text = "Limpiar";
            btnLimpiar.UseVisualStyleBackColor = true;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(455, 645);
            Controls.Add(btnLimpiar);
            Controls.Add(btnGuardar);
            Controls.Add(gbGenero);
            Controls.Add(tbEdad);
            Controls.Add(tbApellidos);
            Controls.Add(tbTelefono);
            Controls.Add(tbEstatura);
            Controls.Add(tbNombre);
            Controls.Add(lbEdad);
            Controls.Add(lbEstatura);
            Controls.Add(lbTelefono);
            Controls.Add(lbApellidos);
            Controls.Add(lbNombre);
            Name = "Form1";
            Text = "Form1";
            gbGenero.ResumeLayout(false);
            gbGenero.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lbNombre;
        private Label lbApellidos;
        private Label lbTelefono;
        private Label lbEstatura;
        private Label lbEdad;
        private TextBox tbNombre;
        private TextBox tbEstatura;
        private TextBox tbTelefono;
        private TextBox tbApellidos;
        private TextBox tbEdad;
        private GroupBox gbGenero;
        private RadioButton rbFemenino;
        private RadioButton rbMasculino;
        private Button btnGuardar;
        private Button btnLimpiar;
    }
}
