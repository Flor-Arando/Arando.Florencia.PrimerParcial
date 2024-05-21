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
            button3 = new Button();
            cmbBoxTipoUso = new ComboBox();
            cmbBoxConexion = new ComboBox();
            SuspendLayout();
            // 
            // button3
            // 
            button3.Location = new Point(194, 453);
            button3.Name = "button3";
            button3.Size = new Size(75, 23);
            button3.TabIndex = 14;
            button3.Text = "button3";
            button3.UseVisualStyleBackColor = true;
            // 
            // cmbBoxTipoUso
            // 
            cmbBoxTipoUso.ForeColor = SystemColors.WindowText;
            cmbBoxTipoUso.FormattingEnabled = true;
            cmbBoxTipoUso.Items.AddRange(new object[] { "Doméstico", "Industrial", "Profesional" });
            cmbBoxTipoUso.Location = new Point(483, 63);
            cmbBoxTipoUso.MaxDropDownItems = 3;
            cmbBoxTipoUso.Name = "cmbBoxTipoUso";
            cmbBoxTipoUso.Size = new Size(121, 23);
            cmbBoxTipoUso.Sorted = true;
            cmbBoxTipoUso.TabIndex = 18;
            cmbBoxTipoUso.Text = "Tipo de uso:";
            cmbBoxTipoUso.SelectedIndexChanged += cmbBoxTipoUso_SelectedIndexChanged;
            // 
            // cmbBoxConexion
            // 
            cmbBoxConexion.ForeColor = SystemColors.WindowText;
            cmbBoxConexion.FormattingEnabled = true;
            cmbBoxConexion.Items.AddRange(new object[] { "Eléctrico", "Gas", "Multigas" });
            cmbBoxConexion.Location = new Point(483, 155);
            cmbBoxConexion.MaxDropDownItems = 3;
            cmbBoxConexion.Name = "cmbBoxConexion";
            cmbBoxConexion.Size = new Size(121, 23);
            cmbBoxConexion.Sorted = true;
            cmbBoxConexion.TabIndex = 19;
            cmbBoxConexion.Text = "Tipo de conexión:";
            cmbBoxConexion.SelectedIndexChanged += cmbBoxConexion_SelectedIndexChanged;
            // 
            // FrmCocina
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(cmbBoxConexion);
            Controls.Add(cmbBoxTipoUso);
            Controls.Add(button3);
            Name = "FrmCocina";
            Text = "FrmCocina";
            Controls.SetChildIndex(button3, 0);
            Controls.SetChildIndex(cmbBoxTipoUso, 0);
            Controls.SetChildIndex(cmbBoxConexion, 0);
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Button button3;
        private ComboBox cmbBoxTipoUso;
        private ComboBox cmbBoxConexion;
    }
}