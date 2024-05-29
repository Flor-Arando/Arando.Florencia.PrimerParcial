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
            richTextBoxDetalles = new RichTextBox();
            btnVolver = new Button();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label1.Location = new Point(208, 35);
            label1.Name = "label1";
            label1.Size = new Size(269, 23);
            label1.TabIndex = 1;
            label1.Text = "INFORMACIÓN DEL PRODUCTO";
            // 
            // richTextBoxDetalles
            // 
            richTextBoxDetalles.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            richTextBoxDetalles.Location = new Point(66, 78);
            richTextBoxDetalles.Name = "richTextBoxDetalles";
            richTextBoxDetalles.ReadOnly = true;
            richTextBoxDetalles.Size = new Size(537, 387);
            richTextBoxDetalles.TabIndex = 5;
            richTextBoxDetalles.Text = "";
            // 
            // btnVolver
            // 
            btnVolver.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnVolver.Location = new Point(248, 490);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(152, 30);
            btnVolver.TabIndex = 6;
            btnVolver.Text = "Volver a Menú";
            btnVolver.UseVisualStyleBackColor = true;
            btnVolver.Click += btnVolver_Click;
            // 
            // FrmDetalles
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(688, 557);
            Controls.Add(btnVolver);
            Controls.Add(richTextBoxDetalles);
            Controls.Add(label1);
            MinimizeBox = false;
            Name = "FrmDetalles";
            ShowIcon = false;
            Text = "Detalles del producto";
            TopMost = true;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion
        private Label label1;
        private RichTextBox richTextBoxDetalles;
        private Button btnVolver;
    }
}