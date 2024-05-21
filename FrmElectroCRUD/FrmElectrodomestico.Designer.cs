namespace FrmElectroCRUD
{
    partial class FrmElectrodomestico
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
            btnGuardar = new Button();
            lblNombre = new Label();
            txtNombre = new TextBox();
            LblPrecio = new Label();
            txtPrecio = new TextBox();
            lblPotencia = new Label();
            txtPotencia = new TextBox();
            txtCapacidad = new TextBox();
            lblCapacidad = new Label();
            SuspendLayout();
            // 
            // btnGuardar
            // 
            btnGuardar.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnGuardar.Location = new Point(51, 453);
            btnGuardar.Name = "btnGuardar";
            btnGuardar.Size = new Size(75, 23);
            btnGuardar.TabIndex = 0;
            btnGuardar.Text = "Guardar";
            btnGuardar.UseVisualStyleBackColor = true;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblNombre.Location = new Point(51, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(72, 19);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre:\r\n";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtNombre.Location = new Point(51, 63);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(329, 26);
            txtNombre.TabIndex = 3;
            // 
            // LblPrecio
            // 
            LblPrecio.AutoSize = true;
            LblPrecio.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            LblPrecio.Location = new Point(51, 113);
            LblPrecio.Name = "LblPrecio";
            LblPrecio.Size = new Size(72, 19);
            LblPrecio.TabIndex = 4;
            LblPrecio.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPrecio.Location = new Point(51, 155);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(329, 26);
            txtPrecio.TabIndex = 5;
            // 
            // lblPotencia
            // 
            lblPotencia.AutoSize = true;
            lblPotencia.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblPotencia.Location = new Point(51, 201);
            lblPotencia.Name = "lblPotencia";
            lblPotencia.Size = new Size(90, 19);
            lblPotencia.TabIndex = 6;
            lblPotencia.Text = "Potencia:";
            // 
            // txtPotencia
            // 
            txtPotencia.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPotencia.Location = new Point(51, 238);
            txtPotencia.Name = "txtPotencia";
            txtPotencia.Size = new Size(329, 26);
            txtPotencia.TabIndex = 7;
            // 
            // txtCapacidad
            // 
            txtCapacidad.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtCapacidad.Location = new Point(51, 333);
            txtCapacidad.Name = "txtCapacidad";
            txtCapacidad.Size = new Size(329, 26);
            txtCapacidad.TabIndex = 8;
            // 
            // lblCapacidad
            // 
            lblCapacidad.AutoSize = true;
            lblCapacidad.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCapacidad.Location = new Point(51, 288);
            lblCapacidad.Name = "lblCapacidad";
            lblCapacidad.Size = new Size(99, 19);
            lblCapacidad.TabIndex = 9;
            lblCapacidad.Text = "Capacidad:";
            // 
            // FrmElectrodomestico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(454, 530);
            Controls.Add(lblCapacidad);
            Controls.Add(txtCapacidad);
            Controls.Add(txtPotencia);
            Controls.Add(lblPotencia);
            Controls.Add(txtPrecio);
            Controls.Add(LblPrecio);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnGuardar);
            Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(3, 2, 3, 2);
            Name = "FrmElectrodomestico";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Electrodomestico";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnGuardar;
        private Label lblNombre;
        private TextBox txtNombre;
        private Label LblPrecio;
        private TextBox txtPrecio;
        private Label lblPotencia;
        private TextBox txtPotencia;
        private TextBox txtCapacidad;
        private Label lblCapacidad;
    }
}