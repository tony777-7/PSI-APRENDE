namespace PSI_APRENDE
{
    partial class Form1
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(Form1));
            label1 = new Label();
            label2 = new Label();
            textBox1 = new TextBox();
            label3 = new Label();
            textBox2 = new TextBox();
            label4 = new Label();
            textBox3 = new TextBox();
            button1 = new Button();
            checkBox1 = new CheckBox();
            panelLogin = new Panel();
            btnOlvideContrasena = new Button();
            label5 = new Label();
            pictureBoxLogo = new PictureBox();
            panelLogin.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).BeginInit();
            SuspendLayout();
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI", 13.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(16, 24);
            label1.Name = "label1";
            label1.Size = new Size(135, 31);
            label1.TabIndex = 0;
            label1.Text = "Bienvenido";
            label1.Click += label1_Click;
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label2.Location = new Point(16, 108);
            label2.Name = "label2";
            label2.Size = new Size(179, 28);
            label2.TabIndex = 1;
            label2.Text = "Codigo Profesional";
            label2.Click += label2_Click;
            // 
            // textBox1
            // 
            textBox1.Location = new Point(16, 157);
            textBox1.Name = "textBox1";
            textBox1.Size = new Size(367, 27);
            textBox1.TabIndex = 2;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label3.Location = new Point(16, 207);
            label3.Name = "label3";
            label3.Size = new Size(181, 28);
            label3.TabIndex = 3;
            label3.Text = "Nombre de usuario";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(16, 257);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(367, 27);
            textBox2.TabIndex = 4;
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI", 12F, FontStyle.Regular, GraphicsUnit.Point, 0);
            label4.Location = new Point(16, 311);
            label4.Name = "label4";
            label4.Size = new Size(110, 28);
            label4.TabIndex = 5;
            label4.Text = "Contraseña";
            // 
            // textBox3
            // 
            textBox3.Location = new Point(16, 364);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(371, 27);
            textBox3.TabIndex = 6;
            textBox3.UseSystemPasswordChar = true;
            // 
            // button1
            // 
            button1.BackColor = Color.Teal;
            button1.Font = new Font("Segoe UI Variable Text", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(13, 504);
            button1.Name = "button1";
            button1.Size = new Size(381, 53);
            button1.TabIndex = 7;
            button1.Text = "INGRESAR";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // checkBox1
            // 
            checkBox1.AutoSize = true;
            checkBox1.Location = new Point(13, 423);
            checkBox1.Name = "checkBox1";
            checkBox1.Size = new Size(158, 24);
            checkBox1.TabIndex = 8;
            checkBox1.Text = "Mostrar contraseña";
            checkBox1.UseVisualStyleBackColor = true;
            checkBox1.CheckedChanged += checkBox1_CheckedChanged_1;
            // 
            // panelLogin
            // 
            panelLogin.BackColor = Color.White;
            panelLogin.Controls.Add(btnOlvideContrasena);
            panelLogin.Controls.Add(label5);
            panelLogin.Controls.Add(label2);
            panelLogin.Controls.Add(label1);
            panelLogin.Controls.Add(button1);
            panelLogin.Controls.Add(checkBox1);
            panelLogin.Controls.Add(textBox1);
            panelLogin.Controls.Add(label3);
            panelLogin.Controls.Add(textBox3);
            panelLogin.Controls.Add(textBox2);
            panelLogin.Controls.Add(label4);
            panelLogin.Location = new Point(575, 35);
            panelLogin.Margin = new Padding(3, 4, 3, 4);
            panelLogin.Name = "panelLogin";
            panelLogin.Size = new Size(422, 587);
            panelLogin.TabIndex = 9;
            // 
            // btnOlvideContrasena
            // 
            btnOlvideContrasena.FlatAppearance.BorderSize = 0;
            btnOlvideContrasena.FlatStyle = FlatStyle.Flat;
            btnOlvideContrasena.Font = new Font("Segoe UI", 9F, FontStyle.Italic, GraphicsUnit.Point, 0);
            btnOlvideContrasena.Location = new Point(203, 417);
            btnOlvideContrasena.Name = "btnOlvideContrasena";
            btnOlvideContrasena.Size = new Size(200, 30);
            btnOlvideContrasena.TabIndex = 12;
            btnOlvideContrasena.Text = "¿Olvidaste tu contraseña?";
            btnOlvideContrasena.UseVisualStyleBackColor = true;
            btnOlvideContrasena.Click += btnOlvideContrasena_Click;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 9F, FontStyle.Bold | FontStyle.Italic, GraphicsUnit.Point, 0);
            label5.ForeColor = SystemColors.ControlDarkDark;
            label5.Location = new Point(16, 72);
            label5.Name = "label5";
            label5.Size = new Size(340, 20);
            label5.TabIndex = 11;
            label5.Text = "Ingrese sus credenciales para acceder al sistema";
            // 
            // pictureBoxLogo
            // 
            pictureBoxLogo.BackColor = Color.Transparent;
            pictureBoxLogo.Image = (Image)resources.GetObject("pictureBoxLogo.Image");
            pictureBoxLogo.Location = new Point(67, 143);
            pictureBoxLogo.Margin = new Padding(3, 4, 3, 4);
            pictureBoxLogo.Name = "pictureBoxLogo";
            pictureBoxLogo.Size = new Size(393, 392);
            pictureBoxLogo.SizeMode = PictureBoxSizeMode.Zoom;
            pictureBoxLogo.TabIndex = 10;
            pictureBoxLogo.TabStop = false;
            // 
            // Form1
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 244, 243);
            ClientSize = new Size(1010, 681);
            Controls.Add(pictureBoxLogo);
            Controls.Add(panelLogin);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form1";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PSI APRENDE  - Inicio de Sesion";
            Load += Form1_Load;
            panelLogin.ResumeLayout(false);
            panelLogin.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)pictureBoxLogo).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private Label label1;
        private Label label2;
        private TextBox textBox1;
        private Label label3;
        private TextBox textBox2;
        private Label label4;
        private TextBox textBox3;
        private Button button1;
        private CheckBox checkBox1;
        private Panel panelLogin;
        private PictureBox pictureBoxLogo;
        private Label label5;
        private Button btnOlvideContrasena;
    }
}
