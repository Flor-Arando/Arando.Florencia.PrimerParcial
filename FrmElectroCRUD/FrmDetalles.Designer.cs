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
            label1 = new Label();
            btnRegresar = new Button();
            richTextBoxDetalles = new RichTextBox();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(208, 35);
            label1.Name = "label1";
            label1.Size = new Size(235, 21);
            label1.TabIndex = 1;
            label1.Text = "INFORMACIÓN DEL PRODUCTO";
            // 
            // btnRegresar
            // 
            btnRegresar.Font = new Font("Consolas", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnRegresar.Location = new Point(236, 475);
            btnRegresar.Name = "btnRegresar";
            btnRegresar.Size = new Size(153, 32);
            btnRegresar.TabIndex = 2;
            btnRegresar.Text = "Volver a Menú";
            btnRegresar.UseVisualStyleBackColor = true;
            btnRegresar.Click += btnRegresar_Click;
            // 
            // richTextBoxDetalles
            // 
            richTextBoxDetalles.Location = new Point(66, 78);
            richTextBoxDetalles.Name = "richTextBoxDetalles";
            richTextBoxDetalles.Size = new Size(537, 351);
            richTextBoxDetalles.TabIndex = 5;
            richTextBoxDetalles.Text = "";
            richTextBoxDetalles.TextChanged += richTextBoxDetalles_TextChanged;
            // 
            // FrmDetalles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(richTextBoxDetalles);
            Controls.Add(btnRegresar);
            Controls.Add(label1);
            MinimizeBox = false;
            Name = "FrmDetalles";
            Text = "Detalles ";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private Button btnRegresar;
        private RichTextBox richTextBoxDetalles;
    }
}