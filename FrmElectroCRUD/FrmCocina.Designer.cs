namespace FrmElectroCRUD
{
    partial class FrmCocina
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
            cmbBoxTipoUso = new ComboBox();
            cmbBoxConexion = new ComboBox();
            label1 = new Label();
            label2 = new Label();
            SuspendLayout();
            // 
            // cmbBoxTipoUso
            // 
            cmbBoxTipoUso.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBoxTipoUso.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbBoxTipoUso.ForeColor = SystemColors.WindowText;
            cmbBoxTipoUso.FormattingEnabled = true;
            cmbBoxTipoUso.Location = new Point(474, 66);
            cmbBoxTipoUso.MaxDropDownItems = 3;
            cmbBoxTipoUso.Name = "cmbBoxTipoUso";
            cmbBoxTipoUso.Size = new Size(121, 26);
            cmbBoxTipoUso.Sorted = true;
            cmbBoxTipoUso.TabIndex = 18;
            // 
            // cmbBoxConexion
            // 
            cmbBoxConexion.DropDownStyle = ComboBoxStyle.DropDownList;
            cmbBoxConexion.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            cmbBoxConexion.ForeColor = SystemColors.WindowText;
            cmbBoxConexion.FormattingEnabled = true;
            cmbBoxConexion.Location = new Point(474, 158);
            cmbBoxConexion.MaxDropDownItems = 3;
            cmbBoxConexion.Name = "cmbBoxConexion";
            cmbBoxConexion.Size = new Size(121, 26);
            cmbBoxConexion.Sorted = true;
            cmbBoxConexion.TabIndex = 19;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(482, 31);
            label1.Name = "label1";
            label1.Size = new Size(105, 23);
            label1.TabIndex = 20;
            label1.Text = "Tipo De Uso:\r\n";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(474, 113);
            label2.Name = "label2";
            label2.Size = new Size(142, 23);
            label2.TabIndex = 21;
            label2.Text = "Tipo De Conexión:\r\n";
            // 
            // FrmCocina
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(label2);
            Controls.Add(label1);
            Controls.Add(cmbBoxConexion);
            Controls.Add(cmbBoxTipoUso);
            Name = "FrmCocina";
            Text = "Cocina";
            Controls.SetChildIndex(txtNombre, 0);
            Controls.SetChildIndex(txtPrecio, 0);
            Controls.SetChildIndex(txtPotencia, 0);
            Controls.SetChildIndex(txtCapacidad, 0);
            Controls.SetChildIndex(cmbBoxTipoUso, 0);
            Controls.SetChildIndex(cmbBoxConexion, 0);
            Controls.SetChildIndex(label1, 0);
            Controls.SetChildIndex(label2, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private ComboBox cmbBoxTipoUso;
        private ComboBox cmbBoxConexion;
        private Label label1;
        private Label label2;
    }
}