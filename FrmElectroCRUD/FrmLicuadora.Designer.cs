namespace FrmElectroCRUD
{
    partial class FrmLicuadora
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
            checkBoxPulsador = new CheckBox();
            label1 = new Label();
            txtBoxCantVelocidad = new TextBox();
            SuspendLayout();
            // 
            // checkBoxPulsador
            // 
            checkBoxPulsador.AutoSize = true;
            checkBoxPulsador.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxPulsador.Location = new Point(458, 155);
            checkBoxPulsador.Name = "checkBoxPulsador";
            checkBoxPulsador.Size = new Size(121, 27);
            checkBoxPulsador.TabIndex = 10;
            checkBoxPulsador.Text = "Con Pulsador";
            checkBoxPulsador.UseVisualStyleBackColor = true;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(458, 31);
            label1.Name = "label1";
            label1.Size = new Size(100, 23);
            label1.TabIndex = 11;
            label1.Text = "Velocidades:";
            // 
            // txtBoxCantVelocidad
            // 
            txtBoxCantVelocidad.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtBoxCantVelocidad.Location = new Point(458, 66);
            txtBoxCantVelocidad.Name = "txtBoxCantVelocidad";
            txtBoxCantVelocidad.Size = new Size(136, 30);
            txtBoxCantVelocidad.TabIndex = 12;
            txtBoxCantVelocidad.TextAlign = HorizontalAlignment.Right;
            // 
            // FrmLicuadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(txtBoxCantVelocidad);
            Controls.Add(label1);
            Controls.Add(checkBoxPulsador);
            Name = "FrmLicuadora";
            Text = "Licuadora";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(checkBoxPulsador, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(txtBoxCantVelocidad, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxPulsador;
        private Label label1;
        private TextBox txtBoxCantVelocidad;
    }
}