namespace FrmElectroCRUD
{
    partial class FrmLog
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
            richTextBoxUsuario = new RichTextBox();
            btnVolver = new Button();
            label1 = new Label();
            SuspendLayout();
            // 
            // richTextBoxUsuario
            // 
            richTextBoxUsuario.Font = new Font("Comic Sans MS", 9.75F, FontStyle.Regular, GraphicsUnit.Point);
            richTextBoxUsuario.Location = new Point(91, 84);
            richTextBoxUsuario.Name = "richTextBoxUsuario";
            richTextBoxUsuario.ReadOnly = true;
            richTextBoxUsuario.Size = new Size(503, 358);
            richTextBoxUsuario.TabIndex = 0;
            richTextBoxUsuario.Text = "";
            // 
            // btnVolver
            // 
            btnVolver.BackColor = Color.Silver;
            btnVolver.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnVolver.Location = new Point(268, 466);
            btnVolver.Name = "btnVolver";
            btnVolver.Size = new Size(131, 40);
            btnVolver.TabIndex = 1;
            btnVolver.Text = "Volver a Menú";
            btnVolver.UseVisualStyleBackColor = false;
            btnVolver.Click += btnVolver_Click;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Comic Sans MS", 12F, FontStyle.Underline, GraphicsUnit.Point);
            label1.Location = new Point(225, 42);
            label1.Name = "label1";
            label1.Size = new Size(259, 23);
            label1.TabIndex = 2;
            label1.Text = "INFORMACIÓN DEL USUARIO";
            // 
            // FrmLog
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(688, 557);
            Controls.Add(label1);
            Controls.Add(btnVolver);
            Controls.Add(richTextBoxUsuario);
            Name = "FrmLog";
            ShowIcon = false;
            Text = "Detalles del usuario";
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private RichTextBox richTextBoxUsuario;
        private Button btnVolver;
        private Label label1;
    }
}