namespace FrmElectroCRUD
{
    partial class FrmHeladera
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
            checkBoxDispenser = new CheckBox();
            checkBoxTieneLuz = new CheckBox();
            SuspendLayout();
            // 
            // checkBoxDispenser
            // 
            checkBoxDispenser.AutoSize = true;
            checkBoxDispenser.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxDispenser.Location = new Point(486, 83);
            checkBoxDispenser.Name = "checkBoxDispenser";
            checkBoxDispenser.Size = new Size(167, 27);
            checkBoxDispenser.TabIndex = 10;
            checkBoxDispenser.Text = "Dispenser De Agua";
            checkBoxDispenser.UseVisualStyleBackColor = true;
            // 
            // checkBoxTieneLuz
            // 
            checkBoxTieneLuz.AutoSize = true;
            checkBoxTieneLuz.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxTieneLuz.Location = new Point(486, 158);
            checkBoxTieneLuz.Name = "checkBoxTieneLuz";
            checkBoxTieneLuz.Size = new Size(121, 27);
            checkBoxTieneLuz.TabIndex = 11;
            checkBoxTieneLuz.Text = "Luz Interior";
            checkBoxTieneLuz.UseVisualStyleBackColor = true;
            // 
            // FrmHeladera
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(checkBoxTieneLuz);
            Controls.Add(checkBoxDispenser);
            Name = "FrmHeladera";
            Text = "Heladera";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(checkBoxDispenser, 0);
            Controls.SetChildIndex(checkBoxTieneLuz, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxDispenser;
        private CheckBox checkBoxTieneLuz;
    }
}