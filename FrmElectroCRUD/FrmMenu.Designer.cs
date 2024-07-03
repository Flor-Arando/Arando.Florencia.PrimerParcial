namespace FrmElectroCRUD
{
    partial class FrmMenu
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
            components = new System.ComponentModel.Container();
            btnCrear = new Button();
            btnEditar = new Button();
            btnEliminar = new Button();
            listBox1 = new ListBox();
            btnDetalle = new Button();
            menuStrip1 = new MenuStrip();
            archivoToolStripMenuItem = new ToolStripMenuItem();
            abrirToolStripMenuItem = new ToolStripMenuItem();
            guardarToolStripMenuItem1 = new ToolStripMenuItem();
            verToolStripMenuItem = new ToolStripMenuItem();
            nombreAZToolStripMenuItem = new ToolStripMenuItem();
            ascendenteToolStripMenuItem = new ToolStripMenuItem();
            descendenteToolStripMenuItem = new ToolStripMenuItem();
            menorPrecioToolStripMenuItem = new ToolStripMenuItem();
            menorToolStripMenuItem = new ToolStripMenuItem();
            mayorToolStripMenuItem = new ToolStripMenuItem();
            detallesToolStripMenuItem = new ToolStripMenuItem();
            usuariosToolStripMenuItem = new ToolStripMenuItem();
            listBox2 = new ListBox();
            lblCantidad = new Label();
            openFileDialog1 = new OpenFileDialog();
            saveFileDialog1 = new SaveFileDialog();
            toolTip1 = new ToolTip(components);
            toolTip2 = new ToolTip(components);
            lblNombreUusario = new Label();
            lblFecha = new Label();
            toolStrip1 = new ToolStrip();
            toolStripLabel1 = new ToolStripLabel();
            toolStripLabel2 = new ToolStripLabel();
            label2 = new Label();
            label3 = new Label();
            lblcantMax = new Label();
            lblHora = new Label();
            menuStrip1.SuspendLayout();
            toolStrip1.SuspendLayout();
            SuspendLayout();
            // 
            // btnCrear
            // 
            btnCrear.AutoSizeMode = AutoSizeMode.GrowAndShrink;
            btnCrear.BackColor = Color.FromArgb(0, 192, 0);
            btnCrear.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnCrear.ForeColor = Color.Black;
            btnCrear.Location = new Point(84, 388);
            btnCrear.Margin = new Padding(3, 2, 3, 2);
            btnCrear.Name = "btnCrear";
            btnCrear.Size = new Size(99, 32);
            btnCrear.TabIndex = 0;
            btnCrear.Text = "Agregar";
            btnCrear.UseVisualStyleBackColor = false;
            btnCrear.Click += btnCrear_Click;
            // 
            // btnEditar
            // 
            btnEditar.BackColor = Color.Orange;
            btnEditar.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnEditar.Location = new Point(465, 388);
            btnEditar.Margin = new Padding(3, 2, 3, 2);
            btnEditar.Name = "btnEditar";
            btnEditar.Size = new Size(98, 32);
            btnEditar.TabIndex = 1;
            btnEditar.Text = "Modificar";
            btnEditar.UseVisualStyleBackColor = false;
            btnEditar.Click += btnEditar_Click;
            // 
            // btnEliminar
            // 
            btnEliminar.BackColor = Color.Red;
            btnEliminar.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnEliminar.Location = new Point(615, 388);
            btnEliminar.Margin = new Padding(3, 2, 3, 2);
            btnEliminar.Name = "btnEliminar";
            btnEliminar.Size = new Size(98, 32);
            btnEliminar.TabIndex = 2;
            btnEliminar.Text = "Eliminar";
            btnEliminar.UseVisualStyleBackColor = false;
            btnEliminar.Click += btnEliminar_Click;
            // 
            // listBox1
            // 
            listBox1.Font = new Font("Comic Sans MS", 11F, FontStyle.Regular, GraphicsUnit.Point);
            listBox1.ForeColor = SystemColors.InfoText;
            listBox1.FormattingEnabled = true;
            listBox1.ItemHeight = 20;
            listBox1.Location = new Point(56, 97);
            listBox1.Margin = new Padding(3, 2, 3, 2);
            listBox1.Name = "listBox1";
            listBox1.Size = new Size(176, 204);
            listBox1.Sorted = true;
            listBox1.TabIndex = 3;
            // 
            // btnDetalle
            // 
            btnDetalle.BackColor = Color.DodgerBlue;
            btnDetalle.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            btnDetalle.Location = new Point(312, 388);
            btnDetalle.Margin = new Padding(3, 2, 3, 2);
            btnDetalle.Name = "btnDetalle";
            btnDetalle.Size = new Size(98, 32);
            btnDetalle.TabIndex = 4;
            btnDetalle.Text = "Ver";
            btnDetalle.UseVisualStyleBackColor = false;
            btnDetalle.Click += btnDetalle_Click;
            // 
            // menuStrip1
            // 
            menuStrip1.ImageScalingSize = new Size(20, 20);
            menuStrip1.Items.AddRange(new ToolStripItem[] { archivoToolStripMenuItem, verToolStripMenuItem, detallesToolStripMenuItem });
            menuStrip1.Location = new Point(0, 0);
            menuStrip1.Name = "menuStrip1";
            menuStrip1.Padding = new Padding(5, 2, 0, 2);
            menuStrip1.Size = new Size(785, 25);
            menuStrip1.TabIndex = 6;
            menuStrip1.Text = "menuStrip1";
            // 
            // archivoToolStripMenuItem
            // 
            archivoToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { abrirToolStripMenuItem, guardarToolStripMenuItem1 });
            archivoToolStripMenuItem.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point);
            archivoToolStripMenuItem.Name = "archivoToolStripMenuItem";
            archivoToolStripMenuItem.Size = new Size(62, 21);
            archivoToolStripMenuItem.Text = "Archivo";
            // 
            // abrirToolStripMenuItem
            // 
            abrirToolStripMenuItem.Name = "abrirToolStripMenuItem";
            abrirToolStripMenuItem.Size = new Size(120, 22);
            abrirToolStripMenuItem.Text = "Abrir";
            abrirToolStripMenuItem.Click += abrirToolStripMenuItem_Click;
            // 
            // guardarToolStripMenuItem1
            // 
            guardarToolStripMenuItem1.Name = "guardarToolStripMenuItem1";
            guardarToolStripMenuItem1.Size = new Size(120, 22);
            guardarToolStripMenuItem1.Text = "Guardar";
            guardarToolStripMenuItem1.Click += guardarToolStripMenuItem1_Click;
            // 
            // verToolStripMenuItem
            // 
            verToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { nombreAZToolStripMenuItem, menorPrecioToolStripMenuItem });
            verToolStripMenuItem.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point);
            verToolStripMenuItem.Name = "verToolStripMenuItem";
            verToolStripMenuItem.Size = new Size(66, 21);
            verToolStripMenuItem.Text = "Ordenar";
            // 
            // nombreAZToolStripMenuItem
            // 
            nombreAZToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { ascendenteToolStripMenuItem, descendenteToolStripMenuItem });
            nombreAZToolStripMenuItem.Name = "nombreAZToolStripMenuItem";
            nombreAZToolStripMenuItem.Size = new Size(118, 22);
            nombreAZToolStripMenuItem.Text = "Nombre";
            // 
            // ascendenteToolStripMenuItem
            // 
            ascendenteToolStripMenuItem.Name = "ascendenteToolStripMenuItem";
            ascendenteToolStripMenuItem.Size = new Size(145, 22);
            ascendenteToolStripMenuItem.Text = "Ascendente";
            ascendenteToolStripMenuItem.Click += ascendenteToolStripMenuItem_Click;
            // 
            // descendenteToolStripMenuItem
            // 
            descendenteToolStripMenuItem.Name = "descendenteToolStripMenuItem";
            descendenteToolStripMenuItem.Size = new Size(145, 22);
            descendenteToolStripMenuItem.Text = "Descendente";
            descendenteToolStripMenuItem.Click += descendenteToolStripMenuItem_Click;
            // 
            // menorPrecioToolStripMenuItem
            // 
            menorPrecioToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { menorToolStripMenuItem, mayorToolStripMenuItem });
            menorPrecioToolStripMenuItem.Name = "menorPrecioToolStripMenuItem";
            menorPrecioToolStripMenuItem.Size = new Size(118, 22);
            menorPrecioToolStripMenuItem.Text = "Precio";
            // 
            // menorToolStripMenuItem
            // 
            menorToolStripMenuItem.Name = "menorToolStripMenuItem";
            menorToolStripMenuItem.Size = new Size(110, 22);
            menorToolStripMenuItem.Text = "Menor";
            menorToolStripMenuItem.Click += menorToolStripMenuItem_Click;
            // 
            // mayorToolStripMenuItem
            // 
            mayorToolStripMenuItem.Name = "mayorToolStripMenuItem";
            mayorToolStripMenuItem.Size = new Size(110, 22);
            mayorToolStripMenuItem.Text = "Mayor";
            mayorToolStripMenuItem.Click += mayorToolStripMenuItem_Click;
            // 
            // detallesToolStripMenuItem
            // 
            detallesToolStripMenuItem.DropDownItems.AddRange(new ToolStripItem[] { usuariosToolStripMenuItem });
            detallesToolStripMenuItem.Font = new Font("Comic Sans MS", 9F, FontStyle.Regular, GraphicsUnit.Point);
            detallesToolStripMenuItem.Name = "detallesToolStripMenuItem";
            detallesToolStripMenuItem.Size = new Size(67, 21);
            detallesToolStripMenuItem.Text = "Detalles";
            // 
            // usuariosToolStripMenuItem
            // 
            usuariosToolStripMenuItem.Name = "usuariosToolStripMenuItem";
            usuariosToolStripMenuItem.Size = new Size(125, 22);
            usuariosToolStripMenuItem.Text = "Usuarios";
            usuariosToolStripMenuItem.Click += usuariosToolStripMenuItem_Click;
            // 
            // listBox2
            // 
            listBox2.Font = new Font("Comic Sans MS", 11F, FontStyle.Regular, GraphicsUnit.Point);
            listBox2.FormattingEnabled = true;
            listBox2.ItemHeight = 20;
            listBox2.Location = new Point(312, 97);
            listBox2.Margin = new Padding(3, 2, 3, 2);
            listBox2.Name = "listBox2";
            listBox2.Size = new Size(401, 264);
            listBox2.TabIndex = 7;
            // 
            // lblCantidad
            // 
            lblCantidad.AutoSize = true;
            lblCantidad.BackColor = SystemColors.GradientInactiveCaption;
            lblCantidad.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblCantidad.ForeColor = Color.Black;
            lblCantidad.Location = new Point(399, 72);
            lblCantidad.Name = "lblCantidad";
            lblCantidad.Size = new Size(41, 23);
            lblCantidad.TabIndex = 8;
            lblCantidad.Text = "cant";
            // 
            // openFileDialog1
            // 
            openFileDialog1.FileName = "openFileDialog1";
            // 
            // lblNombreUusario
            // 
            lblNombreUusario.AutoSize = true;
            lblNombreUusario.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblNombreUusario.Location = new Point(606, 22);
            lblNombreUusario.Name = "lblNombreUusario";
            lblNombreUusario.Size = new Size(0, 19);
            lblNombreUusario.TabIndex = 10;
            // 
            // lblFecha
            // 
            lblFecha.AutoSize = true;
            lblFecha.Font = new Font("Segoe UI", 10F, FontStyle.Regular, GraphicsUnit.Point);
            lblFecha.Location = new Point(687, 22);
            lblFecha.Name = "lblFecha";
            lblFecha.Size = new Size(0, 19);
            lblFecha.TabIndex = 11;
            // 
            // toolStrip1
            // 
            toolStrip1.Items.AddRange(new ToolStripItem[] { toolStripLabel1, toolStripLabel2 });
            toolStrip1.Location = new Point(0, 25);
            toolStrip1.Name = "toolStrip1";
            toolStrip1.Size = new Size(785, 26);
            toolStrip1.TabIndex = 12;
            toolStrip1.Text = "toolStrip1";
            // 
            // toolStripLabel1
            // 
            toolStripLabel1.Alignment = ToolStripItemAlignment.Right;
            toolStripLabel1.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            toolStripLabel1.Name = "toolStripLabel1";
            toolStripLabel1.Size = new Size(66, 23);
            toolStripLabel1.Text = "Usuario";
            // 
            // toolStripLabel2
            // 
            toolStripLabel2.Alignment = ToolStripItemAlignment.Right;
            toolStripLabel2.Font = new Font("Comic Sans MS", 11.25F, FontStyle.Regular, GraphicsUnit.Point);
            toolStripLabel2.Name = "toolStripLabel2";
            toolStripLabel2.Size = new Size(50, 23);
            toolStripLabel2.Text = "Fecha";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label2.Location = new Point(56, 72);
            label2.Name = "label2";
            label2.Size = new Size(99, 23);
            label2.TabIndex = 13;
            label2.Text = "Disponibles:";
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            label3.Location = new Point(312, 72);
            label3.Name = "label3";
            label3.Size = new Size(81, 23);
            label3.TabIndex = 14;
            label3.Text = "Cargados:";
            // 
            // lblcantMax
            // 
            lblcantMax.AutoSize = true;
            lblcantMax.Font = new Font("Comic Sans MS", 12F, FontStyle.Regular, GraphicsUnit.Point);
            lblcantMax.ForeColor = Color.Black;
            lblcantMax.Location = new Point(144, 72);
            lblcantMax.Name = "lblcantMax";
            lblcantMax.Size = new Size(73, 23);
            lblcantMax.TabIndex = 15;
            lblcantMax.Text = "cantMax";
            // 
            // lblHora
            // 
            lblHora.AutoSize = true;
            lblHora.Font = new Font("Comic Sans MS", 12F, FontStyle.Bold, GraphicsUnit.Point);
            lblHora.Location = new Point(697, 436);
            lblHora.Name = "lblHora";
            lblHora.Size = new Size(56, 23);
            lblHora.TabIndex = 16;
            lblHora.Text = "label1";
            // 
            // FrmMenu
            // 
            AutoScaleDimensions = new SizeF(7F, 14F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = SystemColors.GradientInactiveCaption;
            ClientSize = new Size(785, 477);
            Controls.Add(lblHora);
            Controls.Add(lblcantMax);
            Controls.Add(label3);
            Controls.Add(label2);
            Controls.Add(toolStrip1);
            Controls.Add(lblFecha);
            Controls.Add(lblNombreUusario);
            Controls.Add(lblCantidad);
            Controls.Add(listBox2);
            Controls.Add(btnDetalle);
            Controls.Add(listBox1);
            Controls.Add(btnEliminar);
            Controls.Add(btnEditar);
            Controls.Add(btnCrear);
            Controls.Add(menuStrip1);
            Font = new Font("Consolas", 9F, FontStyle.Regular, GraphicsUnit.Point);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MainMenuStrip = menuStrip1;
            Margin = new Padding(3, 2, 3, 2);
            MaximizeBox = false;
            Name = "FrmMenu";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Gestión de Electrodomésticos";
            FormClosing += FrmMenu_FormClosing;
            menuStrip1.ResumeLayout(false);
            menuStrip1.PerformLayout();
            toolStrip1.ResumeLayout(false);
            toolStrip1.PerformLayout();
            ResumeLayout(false);
            PerformLayout();
        }

        #endregion

        private Button btnCrear;
        private Button btnEditar;
        private Button btnEliminar;
        private ListBox listBox1;
        private Button btnDetalle;
        private MenuStrip menuStrip1;
        private ToolStripMenuItem archivoToolStripMenuItem;
        private ToolStripMenuItem abrirToolStripMenuItem;
        private ToolStripMenuItem guardarToolStripMenuItem1;
        private ListBox listBox2; // cambiar
        private Label lblCantidad;
        private ToolStripMenuItem verToolStripMenuItem;
        private ToolStripMenuItem nombreAZToolStripMenuItem;
        private ToolStripMenuItem menorPrecioToolStripMenuItem;
        private OpenFileDialog openFileDialog1;
        private SaveFileDialog saveFileDialog1;
        private ToolTip toolTip1;
        private ToolTip toolTip2;
        private Label lblNombreUusario;
        private Label lblFecha;
        private ToolStrip toolStrip1;
        private ToolStripLabel toolStripLabel1;
        private ToolStripLabel toolStripLabel2;
        private ToolStripMenuItem detallesToolStripMenuItem;
        private ToolStripMenuItem usuariosToolStripMenuItem;
        private ToolStripMenuItem ascendenteToolStripMenuItem;
        private ToolStripMenuItem descendenteToolStripMenuItem;
        private ToolStripMenuItem menorToolStripMenuItem;
        private ToolStripMenuItem mayorToolStripMenuItem;
        private Label label2;
        private Label label3;
        private Label lblcantMax;
        private Label lblHora;
    }
}