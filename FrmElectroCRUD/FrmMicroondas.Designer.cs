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
            checkBoxTieneLuz = new CheckBox();
            checkBoxGrill = new CheckBox();
            SuspendLayout();
            // 
            // checkBoxTieneLuz
            // 
            checkBoxTieneLuz.AutoSize = true;
            checkBoxTieneLuz.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxTieneLuz.Location = new Point(508, 63);
            checkBoxTieneLuz.Name = "checkBoxTieneLuz";
            checkBoxTieneLuz.Size = new Size(121, 27);
            checkBoxTieneLuz.TabIndex = 10;
            checkBoxTieneLuz.Text = "Luz Interior";
            checkBoxTieneLuz.UseVisualStyleBackColor = true;
            // 
            // checkBoxGrill
            // 
            checkBoxGrill.AutoSize = true;
            checkBoxGrill.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxGrill.Location = new Point(508, 162);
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
            Controls.Add(checkBoxTieneLuz);
            Name = "FrmMicroondas";
            Text = "Microondas";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(checkBoxTieneLuz, 0);
            Controls.SetChildIndex(checkBoxGrill, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxTieneLuz;
        private CheckBox checkBoxGrill;
    }
}