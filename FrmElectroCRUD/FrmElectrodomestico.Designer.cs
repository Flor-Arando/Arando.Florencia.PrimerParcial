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
            btnAceptar = new Button();
            lblNombre = new Label();
            txtNombre = new TextBox();
            LblPrecio = new Label();
            txtPrecio = new TextBox();
            lblPotencia = new Label();
            txtPotencia = new TextBox();
            txtCapacidad = new TextBox();
            lblCapacidad = new Label();
            btnCancelar = new Button();
            SuspendLayout();
            // 
            // btnAceptar
            // 
            btnAceptar.BackColor = Color.Silver;
            btnAceptar.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnAceptar.Location = new Point(103, 430);
            btnAceptar.Name = "btnAceptar";
            btnAceptar.Size = new Size(90, 31);
            btnAceptar.TabIndex = 0;
            btnAceptar.Text = "Aceptar\r\n";
            btnAceptar.UseVisualStyleBackColor = false;
            btnAceptar.Click += btnAceptar_Click;
            // 
            // lblNombre
            // 
            lblNombre.AutoSize = true;
            lblNombre.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblNombre.Location = new Point(51, 31);
            lblNombre.Name = "lblNombre";
            lblNombre.Size = new Size(162, 23);
            lblNombre.TabIndex = 2;
            lblNombre.Text = "Nombre y/o Modelo:\r\n";
            // 
            // txtNombre
            // 
            txtNombre.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtNombre.Location = new Point(51, 63);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(329, 30);
            txtNombre.TabIndex = 3;
            // 
            // LblPrecio
            // 
            LblPrecio.AutoSize = true;
            LblPrecio.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            LblPrecio.Location = new Point(51, 113);
            LblPrecio.Name = "LblPrecio";
            LblPrecio.Size = new Size(60, 23);
            LblPrecio.TabIndex = 4;
            LblPrecio.Text = "Precio:";
            // 
            // txtPrecio
            // 
            txtPrecio.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPrecio.Location = new Point(51, 155);
            txtPrecio.Name = "txtPrecio";
            txtPrecio.Size = new Size(329, 30);
            txtPrecio.TabIndex = 5;
            // 
            // lblPotencia
            // 
            lblPotencia.AutoSize = true;
            lblPotencia.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblPotencia.Location = new Point(51, 201);
            lblPotencia.Name = "lblPotencia";
            lblPotencia.Size = new Size(138, 23);
            lblPotencia.TabIndex = 6;
            lblPotencia.Text = "Potencia (Watts):";
            // 
            // txtPotencia
            // 
            txtPotencia.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtPotencia.Location = new Point(51, 238);
            txtPotencia.Name = "txtPotencia";
            txtPotencia.Size = new Size(329, 30);
            txtPotencia.TabIndex = 7;
            // 
            // txtCapacidad
            // 
            txtCapacidad.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtCapacidad.Location = new Point(51, 333);
            txtCapacidad.Name = "txtCapacidad";
            txtCapacidad.Size = new Size(329, 30);
            txtCapacidad.TabIndex = 8;
            // 
            // lblCapacidad
            // 
            lblCapacidad.AutoSize = true;
            lblCapacidad.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCapacidad.Location = new Point(51, 288);
            lblCapacidad.Name = "lblCapacidad";
            lblCapacidad.Size = new Size(150, 23);
            lblCapacidad.TabIndex = 9;
            lblCapacidad.Text = "Capacidad (Litros):";
            // 
            // btnCancelar
            // 
            btnCancelar.BackColor = Color.Silver;
            btnCancelar.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnCancelar.Location = new Point(242, 430);
            btnCancelar.Name = "btnCancelar";
            btnCancelar.Size = new Size(90, 31);
            btnCancelar.TabIndex = 10;
            btnCancelar.Text = "Cancelar";
            btnCancelar.UseVisualStyleBackColor = false;
            btnCancelar.Click += btnCancelar_Click;
            // 
            // FrmElectrodomestico
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(688, 557);
            Controls.Add(btnCancelar);
            Controls.Add(lblCapacidad);
            Controls.Add(txtCapacidad);
            Controls.Add(txtPotencia);
            Controls.Add(lblPotencia);
            Controls.Add(txtPrecio);
            Controls.Add(LblPrecio);
            Controls.Add(txtNombre);
            Controls.Add(lblNombre);
            Controls.Add(btnAceptar);
            Font = new Font("Consolas", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FrmElectrodomestico";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Electrodomestico";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnAceptar;
        private Label lblNombre;
        protected TextBox txtNombre;
        private Label LblPrecio;
        protected TextBox txtPrecio;
        private Label lblPotencia;
        protected TextBox txtPotencia;
        protected TextBox txtCapacidad;
        private Label lblCapacidad;
        private Button btnCancelar;
    }
}