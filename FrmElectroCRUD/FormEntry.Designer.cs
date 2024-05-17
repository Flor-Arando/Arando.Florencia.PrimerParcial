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
            btnLogin.Location = new Point(324, 275);
            btnLogin.Name = "btnLogin";
            btnLogin.Size = new Size(239, 27);
            btnLogin.TabIndex = 0;
            btnLogin.Text = "LOGIN";
            btnLogin.UseVisualStyleBackColor = true;
            btnLogin.Click += btnLogin_Click;
            // 
            // labelEmail
            // 
            labelEmail.AutoSize = true;
            labelEmail.Location = new Point(324, 47);
            labelEmail.Name = "labelEmail";
            labelEmail.Size = new Size(47, 15);
            labelEmail.TabIndex = 1;
            labelEmail.Text = "E-mail :";
            // 
            // textBoxPass
            // 
            textBoxPass.BackColor = SystemColors.Window;
            textBoxPass.Location = new Point(324, 181);
            textBoxPass.Name = "textBoxPass";
            textBoxPass.Size = new Size(239, 23);
            textBoxPass.TabIndex = 3;
            textBoxPass.Text = "12345678";
            textBoxPass.TextChanged += textBoxPass_TextChanged;
            // 
            // labelPassword
            // 
            labelPassword.AutoSize = true;
            labelPassword.Location = new Point(324, 137);
            labelPassword.Name = "labelPassword";
            labelPassword.Size = new Size(63, 15);
            labelPassword.TabIndex = 4;
            labelPassword.Text = "Password :";
            // 
            // txtBoxCorreo
            // 
            txtBoxCorreo.BackColor = SystemColors.Window;
            txtBoxCorreo.Location = new Point(324, 85);
            txtBoxCorreo.Name = "txtBoxCorreo";
            txtBoxCorreo.Size = new Size(239, 23);
            txtBoxCorreo.TabIndex = 5;
            txtBoxCorreo.Text = "admin@admin.com";
            txtBoxCorreo.TextChanged += txtBoxCorreo_TextChanged;
            // 
            // FormEntry
            // 
            AutoScaleDimensions = new SizeF(7F, 15F);
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(898, 389);
            Controls.Add(txtBoxCorreo);
            Controls.Add(labelPassword);
            Controls.Add(textBoxPass);
            Controls.Add(labelEmail);
            Controls.Add(btnLogin);
            Name = "FormEntry";
            Text = "Form1";
            Load += FormEntry_Load;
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
