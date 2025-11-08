namespace EJERCICIO_2._9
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
            this.txtNumClientes = new System.Windows.Forms.TextBox();
            this.lbxFila = new System.Windows.Forms.ListBox();
            this.lblEstado = new System.Windows.Forms.Label();
            this.btnIniciarSimulacion = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // txtNumClientes
            // 
            this.txtNumClientes.Location = new System.Drawing.Point(452, 53);
            this.txtNumClientes.Name = "txtNumClientes";
            this.txtNumClientes.Size = new System.Drawing.Size(294, 22);
            this.txtNumClientes.TabIndex = 0;
            // 
            // lbxFila
            // 
            this.lbxFila.FormattingEnabled = true;
            this.lbxFila.ItemHeight = 16;
            this.lbxFila.Location = new System.Drawing.Point(209, 165);
            this.lbxFila.Name = "lbxFila";
            this.lbxFila.Size = new System.Drawing.Size(213, 196);
            this.lbxFila.TabIndex = 1;
            // 
            // lblEstado
            // 
            this.lblEstado.AutoSize = true;
            this.lblEstado.Location = new System.Drawing.Point(576, 109);
            this.lblEstado.Name = "lblEstado";
            this.lblEstado.Size = new System.Drawing.Size(0, 16);
            this.lblEstado.TabIndex = 2;
            // 
            // btnIniciarSimulacion
            // 
            this.btnIniciarSimulacion.Location = new System.Drawing.Point(602, 210);
            this.btnIniciarSimulacion.Name = "btnIniciarSimulacion";
            this.btnIniciarSimulacion.Size = new System.Drawing.Size(181, 53);
            this.btnIniciarSimulacion.TabIndex = 3;
            this.btnIniciarSimulacion.Text = "INICIAR SIMULACIÓN";
            this.btnIniciarSimulacion.UseVisualStyleBackColor = true;
            this.btnIniciarSimulacion.Click += new System.EventHandler(this.btnIniciarSimulacion_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1268, 450);
            this.Controls.Add(this.btnIniciarSimulacion);
            this.Controls.Add(this.lblEstado);
            this.Controls.Add(this.lbxFila);
            this.Controls.Add(this.txtNumClientes);
            this.Name = "Form1";
            this.Text = "BANCO";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.TextBox txtNumClientes;
        private System.Windows.Forms.ListBox lbxFila;
        private System.Windows.Forms.Label lblEstado;
        private System.Windows.Forms.Button btnIniciarSimulacion;
    }
}

