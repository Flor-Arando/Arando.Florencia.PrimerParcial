namespace FrmElectroCRUD
{
    partial class FrmTostadora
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
            lblCantNivel = new Label();
            checkBoxRanuras = new CheckBox();
            txtBoxCantNiveles = new TextBox();
            SuspendLayout();
            // 
            // lblCantNivel
            // 
            lblCantNivel.AutoSize = true;
            lblCantNivel.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCantNivel.Location = new Point(466, 31);
            lblCantNivel.Name = "lblCantNivel";
            lblCantNivel.Size = new Size(157, 23);
            lblCantNivel.TabIndex = 10;
            lblCantNivel.Text = "Niveles De Tostado:\r\n";
            // 
            // checkBoxRanuras
            // 
            checkBoxRanuras.AutoSize = true;
            checkBoxRanuras.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxRanuras.Location = new Point(466, 158);
            checkBoxRanuras.Name = "checkBoxRanuras";
            checkBoxRanuras.Size = new Size(118, 27);
            checkBoxRanuras.TabIndex = 11;
            checkBoxRanuras.Text = "Con Ranuras";
            checkBoxRanuras.UseVisualStyleBackColor = true;
            // 
            // txtBoxCantNiveles
            // 
            txtBoxCantNiveles.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtBoxCantNiveles.Location = new Point(466, 63);
            txtBoxCantNiveles.Name = "txtBoxCantNiveles";
            txtBoxCantNiveles.RightToLeft = RightToLeft.Yes;
            txtBoxCantNiveles.Size = new Size(157, 30);
            txtBoxCantNiveles.TabIndex = 12;
            // 
            // FrmTostadora
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(txtBoxCantNiveles);
            Controls.Add(checkBoxRanuras);
            Controls.Add(lblCantNivel);
            Name = "FrmTostadora";
            Text = "Tostadora";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(lblCantNivel, 0);
            Controls.SetChildIndex(checkBoxRanuras, 0);
            Controls.SetChildIndex(txtBoxCantNiveles, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Label lblCantNivel;
        private CheckBox checkBoxRanuras;
        private TextBox txtBoxCantNiveles;
    }
}