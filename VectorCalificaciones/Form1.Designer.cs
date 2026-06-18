namespace VectorCalificaciones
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
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private System.Windows.Forms.Label lblTitulo;
        private System.Windows.Forms.Label lblTamano;
        private System.Windows.Forms.TextBox txtTamano;
        private System.Windows.Forms.Button btnCrearVector;
        private System.Windows.Forms.Label lblCalificacion;
        private System.Windows.Forms.TextBox txtCalificacion;
        private System.Windows.Forms.Button btnAgregar;
        private System.Windows.Forms.ListBox lstCalificaciones;
        private System.Windows.Forms.Button btnOrdenar;
        private System.Windows.Forms.Button btnCalcular;
        private System.Windows.Forms.Label lblPromedio;
        private System.Windows.Forms.Label lblMaximo;
        private System.Windows.Forms.Label lblMinimo;
        private System.Windows.Forms.Label lblPromedioValor;
        private System.Windows.Forms.Label lblMaximoValor;
        private System.Windows.Forms.Label lblMinimoValor;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.GroupBox grpResultados;
        private System.Windows.Forms.GroupBox grpAcciones;

        /// <summary>
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitulo = new System.Windows.Forms.Label();
            this.lblTamano = new System.Windows.Forms.Label();
            this.txtTamano = new System.Windows.Forms.TextBox();
            this.btnCrearVector = new System.Windows.Forms.Button();
            this.lblCalificacion = new System.Windows.Forms.Label();
            this.txtCalificacion = new System.Windows.Forms.TextBox();
            this.btnAgregar = new System.Windows.Forms.Button();
            this.lstCalificaciones = new System.Windows.Forms.ListBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.grpAcciones = new System.Windows.Forms.GroupBox();
            this.btnOrdenar = new System.Windows.Forms.Button();
            this.btnCalcular = new System.Windows.Forms.Button();
            this.grpResultados = new System.Windows.Forms.GroupBox();
            this.lblPromedio = new System.Windows.Forms.Label();
            this.lblPromedioValor = new System.Windows.Forms.Label();
            this.lblMaximo = new System.Windows.Forms.Label();
            this.lblMaximoValor = new System.Windows.Forms.Label();
            this.lblMinimo = new System.Windows.Forms.Label();
            this.lblMinimoValor = new System.Windows.Forms.Label();
            this.grpAcciones.SuspendLayout();
            this.grpResultados.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitulo
            //
            this.lblTitulo.AutoSize = true;
            this.lblTitulo.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblTitulo.Location = new System.Drawing.Point(20, 15);
            this.lblTitulo.Name = "lblTitulo";
            this.lblTitulo.Size = new System.Drawing.Size(379, 32);
            this.lblTitulo.TabIndex = 0;
            this.lblTitulo.Text = "Registro de Calificaciones (Vector)";
            //
            // lblTamano
            //
            this.lblTamano.AutoSize = true;
            this.lblTamano.Location = new System.Drawing.Point(20, 68);
            this.lblTamano.Name = "lblTamano";
            this.lblTamano.Size = new System.Drawing.Size(116, 15);
            this.lblTamano.TabIndex = 1;
            this.lblTamano.Text = "Tamaño del vector:";
            //
            // txtTamano
            //
            this.txtTamano.Location = new System.Drawing.Point(150, 65);
            this.txtTamano.Name = "txtTamano";
            this.txtTamano.Size = new System.Drawing.Size(60, 23);
            this.txtTamano.TabIndex = 2;
            //
            // btnCrearVector
            //
            this.btnCrearVector.Location = new System.Drawing.Point(220, 64);
            this.btnCrearVector.Name = "btnCrearVector";
            this.btnCrearVector.Size = new System.Drawing.Size(130, 25);
            this.btnCrearVector.TabIndex = 3;
            this.btnCrearVector.Text = "Crear Vector";
            this.btnCrearVector.UseVisualStyleBackColor = true;
            this.btnCrearVector.Click += new System.EventHandler(this.btnCrearVector_Click);
            //
            // lblCalificacion
            //
            this.lblCalificacion.AutoSize = true;
            this.lblCalificacion.Location = new System.Drawing.Point(20, 108);
            this.lblCalificacion.Name = "lblCalificacion";
            this.lblCalificacion.Size = new System.Drawing.Size(75, 15);
            this.lblCalificacion.TabIndex = 4;
            this.lblCalificacion.Text = "Calificación:";
            //
            // txtCalificacion
            //
            this.txtCalificacion.Location = new System.Drawing.Point(150, 105);
            this.txtCalificacion.Name = "txtCalificacion";
            this.txtCalificacion.Size = new System.Drawing.Size(60, 23);
            this.txtCalificacion.TabIndex = 5;
            //
            // btnAgregar
            //
            this.btnAgregar.Location = new System.Drawing.Point(220, 104);
            this.btnAgregar.Name = "btnAgregar";
            this.btnAgregar.Size = new System.Drawing.Size(130, 25);
            this.btnAgregar.TabIndex = 6;
            this.btnAgregar.Text = "Agregar";
            this.btnAgregar.UseVisualStyleBackColor = true;
            this.btnAgregar.Click += new System.EventHandler(this.btnAgregar_Click);
            //
            // lstCalificaciones
            //
            this.lstCalificaciones.FormattingEnabled = true;
            this.lstCalificaciones.ItemHeight = 15;
            this.lstCalificaciones.Location = new System.Drawing.Point(20, 148);
            this.lstCalificaciones.Name = "lstCalificaciones";
            this.lstCalificaciones.Size = new System.Drawing.Size(320, 244);
            this.lstCalificaciones.TabIndex = 7;
            //
            // lblEstado
            //
            this.lblEstado.AutoSize = true;
            this.lblEstado.ForeColor = System.Drawing.Color.DarkBlue;
            this.lblEstado.Location = new System.Drawing.Point(20, 400);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(0, 15);
            this.lblEstado.TabIndex = 8;
            //
            // grpAcciones
            //
            this.grpAcciones.Controls.Add(this.btnOrdenar);
            this.grpAcciones.Controls.Add(this.btnCalcular);
            this.grpAcciones.Location = new System.Drawing.Point(360, 148);
            this.grpAcciones.Name = "grpAcciones";
            this.grpAcciones.Size = new System.Drawing.Size(190, 100);
            this.grpAcciones.TabIndex = 9;
            this.grpAcciones.TabStop = false;
            this.grpAcciones.Text = "Acciones";
            //
            // btnOrdenar
            //
            this.btnOrdenar.Location = new System.Drawing.Point(15, 25);
            this.btnOrdenar.Name = "btnOrdenar";
            this.btnOrdenar.Size = new System.Drawing.Size(160, 28);
            this.btnOrdenar.TabIndex = 0;
            this.btnOrdenar.Text = "Ordenar (Burbuja)";
            this.btnOrdenar.UseVisualStyleBackColor = true;
            this.btnOrdenar.Click += new System.EventHandler(this.btnOrdenar_Click);
            //
            // btnCalcular
            //
            this.btnCalcular.Location = new System.Drawing.Point(15, 60);
            this.btnCalcular.Name = "btnCalcular";
            this.btnCalcular.Size = new System.Drawing.Size(160, 28);
            this.btnCalcular.TabIndex = 1;
            this.btnCalcular.Text = "Calcular Estadísticas";
            this.btnCalcular.UseVisualStyleBackColor = true;
            this.btnCalcular.Click += new System.EventHandler(this.btnCalcular_Click);
            //
            // grpResultados
            //
            this.grpResultados.Controls.Add(this.lblPromedio);
            this.grpResultados.Controls.Add(this.lblPromedioValor);
            this.grpResultados.Controls.Add(this.lblMaximo);
            this.grpResultados.Controls.Add(this.lblMaximoValor);
            this.grpResultados.Controls.Add(this.lblMinimo);
            this.grpResultados.Controls.Add(this.lblMinimoValor);
            this.grpResultados.Location = new System.Drawing.Point(360, 260);
            this.grpResultados.Name = "grpResultados";
            this.grpResultados.Size = new System.Drawing.Size(190, 132);
            this.grpResultados.TabIndex = 10;
            this.grpResultados.TabStop = false;
            this.grpResultados.Text = "Resultados";
            //
            // lblPromedio
            //
            this.lblPromedio.AutoSize = true;
            this.lblPromedio.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblPromedio.Location = new System.Drawing.Point(15, 30);
            this.lblPromedio.Name = "lblPromedio";
            this.lblPromedio.Size = new System.Drawing.Size(70, 19);
            this.lblPromedio.TabIndex = 0;
            this.lblPromedio.Text = "Promedio:";
            //
            // lblPromedioValor
            //
            this.lblPromedioValor.AutoSize = true;
            this.lblPromedioValor.Location = new System.Drawing.Point(110, 32);
            this.lblPromedioValor.Name = "lblPromedioValor";
            this.lblPromedioValor.Size = new System.Drawing.Size(13, 15);
            this.lblPromedioValor.TabIndex = 1;
            this.lblPromedioValor.Text = "-";
            //
            // lblMaximo
            //
            this.lblMaximo.AutoSize = true;
            this.lblMaximo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMaximo.Location = new System.Drawing.Point(15, 65);
            this.lblMaximo.Name = "lblMaximo";
            this.lblMaximo.Size = new System.Drawing.Size(58, 19);
            this.lblMaximo.TabIndex = 2;
            this.lblMaximo.Text = "Máximo:";
            //
            // lblMaximoValor
            //
            this.lblMaximoValor.AutoSize = true;
            this.lblMaximoValor.Location = new System.Drawing.Point(110, 67);
            this.lblMaximoValor.Name = "lblMaximoValor";
            this.lblMaximoValor.Size = new System.Drawing.Size(13, 15);
            this.lblMaximoValor.TabIndex = 3;
            this.lblMaximoValor.Text = "-";
            //
            // lblMinimo
            //
            this.lblMinimo.AutoSize = true;
            this.lblMinimo.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point);
            this.lblMinimo.Location = new System.Drawing.Point(15, 100);
            this.lblMinimo.Name = "lblMinimo";
            this.lblMinimo.Size = new System.Drawing.Size(56, 19);
            this.lblMinimo.TabIndex = 4;
            this.lblMinimo.Text = "Mínimo:";
            //
            // lblMinimoValor
            //
            this.lblMinimoValor.AutoSize = true;
            this.lblMinimoValor.Location = new System.Drawing.Point(110, 102);
            this.lblMinimoValor.Name = "lblMinimoValor";
            this.lblMinimoValor.Size = new System.Drawing.Size(13, 15);
            this.lblMinimoValor.TabIndex = 5;
            this.lblMinimoValor.Text = "-";
            //
            // Form1
            //
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(572, 432);
            this.Controls.Add(this.lblTitulo);
            this.Controls.Add(this.lblTamano);
            this.Controls.Add(this.txtTamano);
            this.Controls.Add(this.btnCrearVector);
            this.Controls.Add(this.lblCalificacion);
            this.Controls.Add(this.txtCalificacion);
            this.Controls.Add(this.btnAgregar);
            this.Controls.Add(this.lstCalificaciones);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.grpAcciones);
            this.Controls.Add(this.grpResultados);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Vector - Registro de Calificaciones";
            this.grpAcciones.ResumeLayout(false);
            this.grpResultados.ResumeLayout(false);
            this.grpResultados.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
    }
}
