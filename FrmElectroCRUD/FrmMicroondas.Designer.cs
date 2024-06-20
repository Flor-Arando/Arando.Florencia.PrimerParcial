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
            cmbBxTipoComida = new ComboBox();
            txtBxCantGramos = new TextBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // checkBoxPantallaTactil
            // 
            checkBoxPantallaTactil.AutoSize = true;
            checkBoxPantallaTactil.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            checkBoxPantallaTactil.Location = new Point(508, 63);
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
            checkBoxGrill.Location = new Point(508, 155);
            checkBoxGrill.Name = "checkBoxGrill";
            checkBoxGrill.Size = new Size(135, 27);
            checkBoxGrill.TabIndex = 11;
            checkBoxGrill.Text = "Grill Eléctrico";
            checkBoxGrill.UseVisualStyleBackColor = true;
            // 
            // cmbBxTipoComida
            // 
            cmbBxTipoComida.AllowDrop = true;
            cmbBxTipoComida.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            cmbBxTipoComida.FormattingEnabled = true;
            cmbBxTipoComida.Location = new Point(512, 333);
            cmbBxTipoComida.Name = "cmbBxTipoComida";
            cmbBxTipoComida.Size = new Size(96, 31);
            cmbBxTipoComida.TabIndex = 12;
            // 
            // txtBxCantGramos
            // 
            txtBxCantGramos.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtBxCantGramos.Location = new Point(512, 281);
            txtBxCantGramos.Name = "txtBxCantGramos";
            txtBxCantGramos.Size = new Size(61, 30);
            txtBxCantGramos.TabIndex = 13;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(461, 238);
            label1.Name = "label1";
            label1.Size = new Size(182, 23);
            label1.TabIndex = 14;
            label1.Text = "Demo de Calentamiento:";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(579, 288);
            label2.Name = "label2";
            label2.Size = new Size(33, 23);
            label2.TabIndex = 15;
            label2.Text = "Gr.";
            // 
            // FrmMicroondas
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(txtBxCantGramos);
            Controls.Add(cmbBxTipoComida);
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
            Controls.SetChildIndex(cmbBxTipoComida, 0);
            Controls.SetChildIndex(txtBxCantGramos, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(label2, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private CheckBox checkBoxPantallaTactil;
        private CheckBox checkBoxGrill;
        private ComboBox cmbBxTipoComida;
        private TextBox txtBxCantGramos;
        private Label label1;
        private Label label2;
    }
}