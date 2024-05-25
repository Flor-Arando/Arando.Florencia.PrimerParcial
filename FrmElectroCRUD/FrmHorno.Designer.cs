namespace FrmElectroCRUD
{
    partial class FrmHorno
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
            checkBoxTemporizador = new CheckBox();
            checkBoxLuz = new CheckBox();
            SuspendLayout();
            // 
            // checkBoxTemporizador
            // 
            checkBoxTemporizador.AutoSize = true;
            checkBoxTemporizador.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxTemporizador.Location = new Point(483, 240);
            checkBoxTemporizador.Name = "checkBoxTemporizador";
            checkBoxTemporizador.Size = new Size(136, 23);
            checkBoxTemporizador.TabIndex = 10;
            checkBoxTemporizador.Text = "Temporizador";
            checkBoxTemporizador.UseVisualStyleBackColor = true;
            // 
            // checkBoxLuz
            // 
            checkBoxLuz.AutoSize = true;
            checkBoxLuz.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxLuz.Location = new Point(483, 335);
            checkBoxLuz.Name = "checkBoxLuz";
            checkBoxLuz.Size = new Size(136, 23);
            checkBoxLuz.TabIndex = 11;
            checkBoxLuz.Text = "Luz Interior";
            checkBoxLuz.UseVisualStyleBackColor = true;
            // 
            // FrmHorno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(checkBoxLuz);
            Controls.Add(checkBoxTemporizador);
            Name = "FrmHorno";
            Text = "FrmHorno";
            Load += FrmHorno_Load;
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(checkBoxTemporizador, 0);
            Controls.SetChildIndex(checkBoxLuz, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxTemporizador;
        private CheckBox checkBoxLuz;
    }
}