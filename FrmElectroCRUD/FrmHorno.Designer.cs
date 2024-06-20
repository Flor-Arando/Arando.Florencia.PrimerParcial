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
            checkBoxTermostato = new CheckBox();
            SuspendLayout();
            // 
            // checkBoxTemporizador
            // 
            checkBoxTemporizador.AutoSize = true;
            checkBoxTemporizador.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxTemporizador.Location = new Point(483, 240);
            checkBoxTemporizador.Name = "checkBoxTemporizador";
            checkBoxTemporizador.Size = new Size(131, 27);
            checkBoxTemporizador.TabIndex = 10;
            checkBoxTemporizador.Text = "Temporizador";
            checkBoxTemporizador.UseVisualStyleBackColor = true;
            // 
            // checkBoxTermostato
            // 
            checkBoxTermostato.AutoSize = true;
            checkBoxTermostato.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxTermostato.Location = new Point(483, 335);
            checkBoxTermostato.Name = "checkBoxTermostato";
            checkBoxTermostato.Size = new Size(112, 27);
            checkBoxTermostato.TabIndex = 11;
            checkBoxTermostato.Text = "Termostato";
            checkBoxTermostato.UseVisualStyleBackColor = true;
            // 
            // FrmHorno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(checkBoxTermostato);
            Controls.Add(checkBoxTemporizador);
            Name = "FrmHorno";
            Text = "Horno";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(checkBoxTemporizador, 0);
            Controls.SetChildIndex(checkBoxTermostato, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxTemporizador;
        private CheckBox checkBoxTermostato;
    }
}