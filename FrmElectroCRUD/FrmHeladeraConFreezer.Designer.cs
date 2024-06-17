namespace FrmElectroCRUD
{
    partial class FrmHeladeraConFreezer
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
            checkBoxFHielo = new CheckBox();
            checkBoxNoFrost = new CheckBox();
            SuspendLayout();
            // 
            // checkBoxFHielo
            // 
            checkBoxFHielo.AutoSize = true;
            checkBoxFHielo.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxFHielo.Location = new Point(486, 243);
            checkBoxFHielo.Name = "checkBoxFHielo";
            checkBoxFHielo.Size = new Size(129, 27);
            checkBoxFHielo.TabIndex = 12;
            checkBoxFHielo.Text = "Fabrica Hielo";
            checkBoxFHielo.UseVisualStyleBackColor = true;
            // 
            // checkBoxNoFrost
            // 
            checkBoxNoFrost.AutoSize = true;
            checkBoxNoFrost.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxNoFrost.Location = new Point(486, 333);
            checkBoxNoFrost.Name = "checkBoxNoFrost";
            checkBoxNoFrost.Size = new Size(95, 27);
            checkBoxNoFrost.TabIndex = 13;
            checkBoxNoFrost.Text = "No Frost";
            checkBoxNoFrost.UseVisualStyleBackColor = true;
            // 
            // FrmHeladeraConFreezer
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(checkBoxNoFrost);
            Controls.Add(checkBoxFHielo);
            Name = "FrmHeladeraConFreezer";
            Text = "Heladera Con Freezer";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(checkBoxFHielo, 0);
            Controls.SetChildIndex(checkBoxNoFrost, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxFHielo;
        private CheckBox checkBoxNoFrost;
    }
}