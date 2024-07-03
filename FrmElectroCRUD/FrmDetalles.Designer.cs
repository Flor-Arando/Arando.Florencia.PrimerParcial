namespace FrmElectroCRUD
{
    partial class FrmDetalles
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
            lblNombreElectro = new Label();
            richTextBoxDetalles = new RichTextBox();
            btnVolver = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // lblNombreElectro
            // 
            lblNombreElectro.AutoSize = true;
            lblNombreElectro.Font = new Font("Comic Sans MS", 12F, FontStyle.Underline, GraphicsUnit.Point);
            lblNombreElectro.Location = new Point(261, 50);
            lblNombreElectro.Name = "lblNombreElectro";
            lblNombreElectro.Size = new Size(63, 23);
            lblNombreElectro.TabIndex = 1;
            lblNombreElectro.Text = "nombre";
            // 
            // richTextBoxDetalles
            // 
            richTextBoxDetalles.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            richTextBoxDetalles.Location = new Point(73, 86);
            richTextBoxDetalles.Name = "richTextBoxDetalles";
            richTextBoxDetalles.ReadOnly = true;
            richTextBoxDetalles.Size = new Size(521, 373);
            richTextBoxDetalles.TabIndex = 5;
            richTextBoxDetalles.Text = "";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = SystemColors.ButtonShadow;
            btnVolver.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnVolver.Location = new Point(262, 485);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(141, 30);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver a Menú";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12F, FontStyle.Underline, GraphicsUnit.Point);
            label1.Location = new Point(110, 50);
            label1.Name = "label1";
            label1.Size = new Size(150, 23);
            label1.TabIndex = 7;
            label1.Text = "Información sobre:";
            // 
            // FrmDetalles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(688, 557);
            Controls.Add(label1);
            Controls.Add(btnVolver);
            Controls.Add(richTextBoxDetalles);
            Controls.Add(lblNombreElectro);
            MaximizeBox = false;
            Name = "FrmDetalles";
            ShowIcon = false;
            Text = "Detalles del producto";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label lblNombreElectro;
        private RichTextBox richTextBoxDetalles;
        private Button btnVolver;
        private Label label1;
    }
}