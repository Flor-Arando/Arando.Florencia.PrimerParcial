namespace FrmElectroCRUD
{
    partial class FormEntry
    {
        /// <summary>
        ///  Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        ///  Clean up any resources being used.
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
        ///  Required method for Designer support - do not modify
        ///  the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            btnLogin = new Button();
            labelEmail = new Label();
            textBoxPass = new TextBox();
            labelPassword = new Label();
            txtBoxCorreo = new TextBox();
            SuspendLayout();
            // 
            // btnLogin
            // 
            btnLogin.BackColor = SystemColors.ScrollBar;
            btnLogin.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnLogin.Location = new Point(55, 333);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(239, 30);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = false;
            btnLogin.Click += btnLogin_Click;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            labelEmail.Location = new Point(55, 47);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(66, 23);
            labelEmail.TabIndex = 1;
            labelEmail.Text = "E-mail :";
            // 
            // textBoxPass
            // 
            textBoxPass.BackColor = SystemColors.Window;
            textBoxPass.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            textBoxPass.Location = new Point(55, 213);
            textBoxPass.Name = "textBoxPass";
            textBoxPass.Size = new Size(239, 30);
            textBoxPass.TabIndex = 3;
            textBoxPass.Text = "12345678";
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            labelPassword.Location = new Point(55, 168);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(100, 23);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "Contraseña :";
            // 
            // txtBoxCorreo
            // 
            txtBoxCorreo.BackColor = SystemColors.Window;
            txtBoxCorreo.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            txtBoxCorreo.Location = new Point(55, 93);
            txtBoxCorreo.Name = "txtBoxCorreo";
            txtBoxCorreo.Size = new Size(239, 30);
            txtBoxCorreo.TabIndex = 5;
            txtBoxCorreo.Text = "admin@admin.com";
            // 
            // FormEntry
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.WhiteSmoke;
            ClientSize = new Size(351, 419);
            Controls.Add(txtBoxCorreo);
            Controls.Add(labelPassword);
            Controls.Add(textBoxPass);
            Controls.Add(labelEmail);
            Controls.Add(btnLogin);
            MaximizeBox = false;
            Name = "FormEntry";
            ShowIcon = false;
            StartPosition = FormStartPosition.CenterScreen;
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnLogin;
        private Label labelEmail;
        private TextBox textBoxPass;
        private Label labelPassword;
        private TextBox txtBoxCorreo;
    }
}
