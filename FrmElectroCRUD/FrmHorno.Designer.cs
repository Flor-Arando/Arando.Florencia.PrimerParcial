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
            checkBox1 = new CheckBox();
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
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBox1.Location = new Point(483, 335);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(136, 23);
            checkBox1.TabIndex = 11;
            checkBox1.Text = "Luz Interior";
            checkBox1.UseVisualStyleBackColor = true;
            // 
            // FrmHorno
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(800, 450);
            Controls.Add(checkBox1);
            Controls.Add(checkBoxTemporizador);
            Name = "FrmHorno";
            Text = "FrmHorno";
            Controls.SetChildIndex(checkBoxTemporizador, 0);
            Controls.SetChildIndex(checkBox1, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxTemporizador;
        private CheckBox checkBox1;
    }
}