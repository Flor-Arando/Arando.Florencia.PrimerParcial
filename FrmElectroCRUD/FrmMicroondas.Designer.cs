namespace FrmElectroCRUD
{
    partial class FrmMicroondas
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
            checkBoxPantallaTactil = new CheckBox();
            checkBoxGrill = new CheckBox();
            SuspendLayout();
            // 
            // checkBoxPantallaTactil
            // 
            checkBoxPantallaTactil.AutoSize = true;
            checkBoxPantallaTactil.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxPantallaTactil.Location = new Point(488, 66);
            checkBoxPantallaTactil.Name = "checkBoxPantallaTactil";
            checkBoxPantallaTactil.Size = new Size(135, 27);
            checkBoxPantallaTactil.TabIndex = 10;
            checkBoxPantallaTactil.Text = "Pantalla Táctil";
            checkBoxPantallaTactil.UseVisualStyleBackColor = true;
            // 
            // checkBoxGrill
            // 
            checkBoxGrill.AutoSize = true;
            checkBoxGrill.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxGrill.Location = new Point(488, 158);
            checkBoxGrill.Name = "checkBoxGrill";
            checkBoxGrill.Size = new Size(135, 27);
            checkBoxGrill.TabIndex = 11;
            checkBoxGrill.Text = "Grill Eléctrico";
            checkBoxGrill.UseVisualStyleBackColor = true;
            // 
            // FrmMicroondas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(checkBoxGrill);
            Controls.Add(checkBoxPantallaTactil);
            Name = "FrmMicroondas";
            Text = "Microondas";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(checkBoxPantallaTactil, 0);
            Controls.SetChildIndex(checkBoxGrill, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxPantallaTactil;
        private CheckBox checkBoxGrill;
    }
}