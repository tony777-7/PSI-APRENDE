namespace PSI_APRENDE
{
    partial class Form3
    {

        private System.ComponentModel.IContainer components = null;
            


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


        private void InitializeComponent()
        {
            DataGridViewCellStyle dataGridViewCellStyle1 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle2 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle3 = new DataGridViewCellStyle();
            DataGridViewCellStyle dataGridViewCellStyle4 = new DataGridViewCellStyle();
            tabpage = new TabControl();
            tabPage1 = new TabPage();
            dataGridView1 = new DataGridView();
            ID = new DataGridViewTextBoxColumn();
            Nombre = new DataGridViewTextBoxColumn();
            Apellido = new DataGridViewTextBoxColumn();
            Telefono = new DataGridViewTextBoxColumn();
            FechaNacimiento = new DataGridViewTextBoxColumn();
            label6 = new Label();
            button3 = new Button();
            button2 = new Button();
            button1 = new Button();
            dateTimePicker1 = new DateTimePicker();
            textBox3 = new TextBox();
            label5 = new Label();
            label4 = new Label();
            textBox2 = new TextBox();
            label3 = new Label();
            label2 = new Label();
            txtNombre = new TextBox();
            label1 = new Label();
            tabPage2 = new TabPage();
            comboBoxProfesionalCita = new ComboBox();
            comboBoxPacienteCita = new ComboBox();
            comboBoxEstadoCita = new ComboBox();
            dtpFechaCita = new DateTimePicker();
            dataGridView2 = new DataGridView();
            Paciente = new DataGridViewTextBoxColumn();
            Profesional = new DataGridViewTextBoxColumn();
            Fecha = new DataGridViewTextBoxColumn();
            Estado = new DataGridViewTextBoxColumn();
            label12 = new Label();
            button6 = new Button();
            button5 = new Button();
            button4 = new Button();
            textBox7 = new TextBox();
            textBox5 = new TextBox();
            textBox4 = new TextBox();
            label11 = new Label();
            label10 = new Label();
            label9 = new Label();
            label8 = new Label();
            label7 = new Label();
            button7 = new Button();
            IdCita = new DataGridViewTextBoxColumn();
            tabpage.SuspendLayout();
            tabPage1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).BeginInit();
            tabPage2.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).BeginInit();
            SuspendLayout();
            // 
            // tabpage
            // 
            tabpage.Controls.Add(tabPage1);
            tabpage.Controls.Add(tabPage2);
            tabpage.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabpage.Location = new Point(23, 27);
            tabpage.Name = "tabpage";
            tabpage.SelectedIndex = 0;
            tabpage.Size = new Size(1086, 693);
            tabpage.TabIndex = 0;
            // 
            // tabPage1
            // 
            tabPage1.BackColor = Color.White;
            tabPage1.Controls.Add(dataGridView1);
            tabPage1.Controls.Add(label6);
            tabPage1.Controls.Add(button3);
            tabPage1.Controls.Add(button2);
            tabPage1.Controls.Add(button1);
            tabPage1.Controls.Add(dateTimePicker1);
            tabPage1.Controls.Add(textBox3);
            tabPage1.Controls.Add(label5);
            tabPage1.Controls.Add(label4);
            tabPage1.Controls.Add(textBox2);
            tabPage1.Controls.Add(label3);
            tabPage1.Controls.Add(label2);
            tabPage1.Controls.Add(txtNombre);
            tabPage1.Controls.Add(label1);
            tabPage1.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            tabPage1.Location = new Point(4, 34);
            tabPage1.Name = "tabPage1";
            tabPage1.Padding = new Padding(3);
            tabPage1.Size = new Size(1078, 655);
            tabPage1.TabIndex = 0;
            tabPage1.Text = "Pacientes";
            // 
            // dataGridView1
            // 
            dataGridView1.AllowUserToAddRows = false;
            dataGridView1.AllowUserToResizeRows = false;
            dataGridView1.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView1.BackgroundColor = Color.White;
            dataGridViewCellStyle1.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = Color.FromArgb(23, 107, 115);
            dataGridViewCellStyle1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle1.ForeColor = Color.White;
            dataGridViewCellStyle1.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = DataGridViewTriState.True;
            dataGridView1.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            dataGridView1.ColumnHeadersHeight = 35;
            dataGridView1.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView1.Columns.AddRange(new DataGridViewColumn[] { ID, Nombre, Apellido, Telefono, FechaNacimiento });
            dataGridViewCellStyle2.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = Color.White;
            dataGridViewCellStyle2.Font = new Font("Segoe UI", 9.75F, FontStyle.Regular, GraphicsUnit.Point, 0);
            dataGridViewCellStyle2.ForeColor = Color.FromArgb(36, 55, 70);
            dataGridViewCellStyle2.SelectionBackColor = Color.FromArgb(63, 167, 160);
            dataGridViewCellStyle2.SelectionForeColor = Color.White;
            dataGridViewCellStyle2.WrapMode = DataGridViewTriState.False;
            dataGridView1.DefaultCellStyle = dataGridViewCellStyle2;
            dataGridView1.EnableHeadersVisualStyles = false;
            dataGridView1.GridColor = Color.FromArgb(220, 235, 233);
            dataGridView1.Location = new Point(46, 388);
            dataGridView1.MultiSelect = false;
            dataGridView1.Name = "dataGridView1";
            dataGridView1.RowHeadersVisible = false;
            dataGridView1.RowHeadersWidth = 51;
            dataGridView1.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView1.Size = new Size(922, 248);
            dataGridView1.TabIndex = 13;
            dataGridView1.CellClick += dataGridView1_CellClick;
            dataGridView1.CellContentClick += dataGridView1_CellContentClick_1;
            // 
            // ID
            // 
            ID.HeaderText = "ID";
            ID.MinimumWidth = 6;
            ID.Name = "ID";
            // 
            // Nombre
            // 
            Nombre.HeaderText = "Nombre";
            Nombre.MinimumWidth = 6;
            Nombre.Name = "Nombre";
            // 
            // Apellido
            // 
            Apellido.HeaderText = "Apellido";
            Apellido.MinimumWidth = 6;
            Apellido.Name = "Apellido";
            // 
            // Telefono
            // 
            Telefono.HeaderText = "Telefono";
            Telefono.MinimumWidth = 6;
            Telefono.Name = "Telefono";
            // 
            // FechaNacimiento
            // 
            FechaNacimiento.HeaderText = "Fecha de nacimiento";
            FechaNacimiento.MinimumWidth = 6;
            FechaNacimiento.Name = "FechaNacimiento";
            // 
            // label6
            // 
            label6.AutoSize = true;
            label6.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label6.Location = new Point(46, 344);
            label6.Name = "label6";
            label6.Size = new Size(223, 24);
            label6.TabIndex = 12;
            label6.Text = "LISTA DE PACIENTES";
            // 
            // button3
            // 
            button3.BackColor = Color.FromArgb(232, 244, 243);
            button3.Cursor = Cursors.Hand;
            button3.FlatStyle = FlatStyle.Flat;
            button3.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button3.ForeColor = Color.FromArgb(23, 107, 115);
            button3.Location = new Point(661, 249);
            button3.Name = "button3";
            button3.Size = new Size(213, 52);
            button3.TabIndex = 11;
            button3.Text = "Limpiar";
            button3.UseVisualStyleBackColor = false;
            button3.Click += button3_Click;
            // 
            // button2
            // 
            button2.BackColor = Color.FromArgb(232, 244, 243);
            button2.Cursor = Cursors.Hand;
            button2.FlatStyle = FlatStyle.Flat;
            button2.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button2.ForeColor = Color.FromArgb(23, 107, 115);
            button2.Location = new Point(357, 249);
            button2.Name = "button2";
            button2.Size = new Size(213, 52);
            button2.TabIndex = 10;
            button2.Text = "Modificar";
            button2.UseVisualStyleBackColor = false;
            button2.Click += button2_Click;
            // 
            // button1
            // 
            button1.BackColor = Color.FromArgb(23, 107, 115);
            button1.Cursor = Cursors.Hand;
            button1.FlatStyle = FlatStyle.Flat;
            button1.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button1.ForeColor = Color.White;
            button1.Location = new Point(56, 249);
            button1.Name = "button1";
            button1.Size = new Size(213, 52);
            button1.TabIndex = 9;
            button1.Text = "Guardar";
            button1.UseVisualStyleBackColor = false;
            button1.Click += button1_Click;
            // 
            // dateTimePicker1
            // 
            dateTimePicker1.Location = new Point(466, 179);
            dateTimePicker1.Name = "dateTimePicker1";
            dateTimePicker1.Size = new Size(356, 32);
            dateTimePicker1.TabIndex = 8;
            // 
            // textBox3
            // 
            textBox3.Location = new Point(46, 179);
            textBox3.Name = "textBox3";
            textBox3.Size = new Size(305, 32);
            textBox3.TabIndex = 6;
            // 
            // label5
            // 
            label5.AutoSize = true;
            label5.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label5.Location = new Point(466, 144);
            label5.Name = "label5";
            label5.Size = new Size(169, 23);
            label5.TabIndex = 5;
            label5.Text = "Fecha de nacimiento";
            // 
            // label4
            // 
            label4.AutoSize = true;
            label4.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label4.Location = new Point(46, 144);
            label4.Name = "label4";
            label4.Size = new Size(75, 23);
            label4.TabIndex = 4;
            label4.Text = "Telefono";
            // 
            // textBox2
            // 
            textBox2.Location = new Point(466, 96);
            textBox2.Name = "textBox2";
            textBox2.Size = new Size(356, 32);
            textBox2.TabIndex = 1;
            textBox2.TextChanged += textBox2_TextChanged;
            // 
            // label3
            // 
            label3.AutoSize = true;
            label3.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label3.Location = new Point(466, 59);
            label3.Name = "label3";
            label3.Size = new Size(72, 23);
            label3.TabIndex = 3;
            label3.Text = "Apellido";
            // 
            // label2
            // 
            label2.AutoSize = true;
            label2.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label2.ForeColor = Color.Teal;
            label2.Location = new Point(25, 15);
            label2.Name = "label2";
            label2.Size = new Size(397, 25);
            label2.TabIndex = 2;
            label2.Text = "REGISTRAR O MODIFICAR PACIENTE";
            label2.Click += label2_Click;
            // 
            // txtNombre
            // 
            txtNombre.Location = new Point(46, 96);
            txtNombre.Name = "txtNombre";
            txtNombre.Size = new Size(305, 32);
            txtNombre.TabIndex = 1;
            txtNombre.TextChanged += txtNombre_TextChanged;
            // 
            // label1
            // 
            label1.AutoSize = true;
            label1.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label1.Location = new Point(46, 59);
            label1.Name = "label1";
            label1.Size = new Size(73, 23);
            label1.TabIndex = 0;
            label1.Text = "Nombre";
            // 
            // tabPage2
            // 
            tabPage2.BackColor = Color.White;
            tabPage2.Controls.Add(comboBoxProfesionalCita);
            tabPage2.Controls.Add(comboBoxPacienteCita);
            tabPage2.Controls.Add(comboBoxEstadoCita);
            tabPage2.Controls.Add(dtpFechaCita);
            tabPage2.Controls.Add(dataGridView2);
            tabPage2.Controls.Add(label12);
            tabPage2.Controls.Add(button6);
            tabPage2.Controls.Add(button5);
            tabPage2.Controls.Add(button4);
            tabPage2.Controls.Add(textBox7);
            tabPage2.Controls.Add(textBox5);
            tabPage2.Controls.Add(textBox4);
            tabPage2.Controls.Add(label11);
            tabPage2.Controls.Add(label10);
            tabPage2.Controls.Add(label9);
            tabPage2.Controls.Add(label8);
            tabPage2.Controls.Add(label7);
            tabPage2.Location = new Point(4, 34);
            tabPage2.Name = "tabPage2";
            tabPage2.Padding = new Padding(3);
            tabPage2.Size = new Size(1078, 655);
            tabPage2.TabIndex = 1;
            tabPage2.Text = "Citas";
            // 
            // comboBoxProfesionalCita
            // 
            comboBoxProfesionalCita.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxProfesionalCita.Font = new Font("Segoe UI", 10.2F, FontStyle.Regular, GraphicsUnit.Point, 0);
            comboBoxProfesionalCita.FormattingEnabled = true;
            comboBoxProfesionalCita.Location = new Point(628, 115);
            comboBoxProfesionalCita.Name = "comboBoxProfesionalCita";
            comboBoxProfesionalCita.Size = new Size(339, 31);
            comboBoxProfesionalCita.TabIndex = 18;
            // 
            // comboBoxPacienteCita
            // 
            comboBoxPacienteCita.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxPacienteCita.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxPacienteCita.FormattingEnabled = true;
            comboBoxPacienteCita.Location = new Point(76, 115);
            comboBoxPacienteCita.Name = "comboBoxPacienteCita";
            comboBoxPacienteCita.Size = new Size(330, 31);
            comboBoxPacienteCita.TabIndex = 17;
            // 
            // comboBoxEstadoCita
            // 
            comboBoxEstadoCita.DropDownStyle = ComboBoxStyle.DropDownList;
            comboBoxEstadoCita.Font = new Font("Segoe UI Semibold", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            comboBoxEstadoCita.FormattingEnabled = true;
            comboBoxEstadoCita.Items.AddRange(new object[] { "Programada", "", "Realizada", "", "Cancelada" });
            comboBoxEstadoCita.Location = new Point(628, 226);
            comboBoxEstadoCita.Name = "comboBoxEstadoCita";
            comboBoxEstadoCita.Size = new Size(339, 31);
            comboBoxEstadoCita.TabIndex = 16;
            // 
            // dtpFechaCita
            // 
            dtpFechaCita.CustomFormat = "dd/MM/yyyy HH:mm";
            dtpFechaCita.Font = new Font("Segoe UI", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dtpFechaCita.Format = DateTimePickerFormat.Custom;
            dtpFechaCita.Location = new Point(76, 223);
            dtpFechaCita.Name = "dtpFechaCita";
            dtpFechaCita.ShowUpDown = true;
            dtpFechaCita.Size = new Size(330, 30);
            dtpFechaCita.TabIndex = 15;
            // 
            // dataGridView2
            // 
            dataGridView2.AllowUserToAddRows = false;
            dataGridView2.AllowUserToDeleteRows = false;
            dataGridView2.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dataGridView2.BackgroundColor = Color.White;
            dataGridViewCellStyle3.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle3.BackColor = Color.FromArgb(23, 107, 115);
            dataGridViewCellStyle3.Font = new Font("Segoe UI Black", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle3.ForeColor = Color.White;
            dataGridViewCellStyle3.SelectionBackColor = SystemColors.Highlight;
            dataGridViewCellStyle3.SelectionForeColor = SystemColors.HighlightText;
            dataGridViewCellStyle3.WrapMode = DataGridViewTriState.True;
            dataGridView2.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle3;
            dataGridView2.ColumnHeadersHeight = 35;
            dataGridView2.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridView2.Columns.AddRange(new DataGridViewColumn[] { Paciente, Profesional, Fecha, Estado, IdCita });
            dataGridViewCellStyle4.Alignment = DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle4.BackColor = Color.White;
            dataGridViewCellStyle4.Font = new Font("Segoe UI", 11.25F, FontStyle.Bold, GraphicsUnit.Point, 0);
            dataGridViewCellStyle4.ForeColor = SystemColors.ControlText;
            dataGridViewCellStyle4.SelectionBackColor = Color.FromArgb(63, 167, 160);
            dataGridViewCellStyle4.SelectionForeColor = Color.White;
            dataGridViewCellStyle4.WrapMode = DataGridViewTriState.False;
            dataGridView2.DefaultCellStyle = dataGridViewCellStyle4;
            dataGridView2.EnableHeadersVisualStyles = false;
            dataGridView2.GridColor = Color.FromArgb(220, 235, 233);
            dataGridView2.Location = new Point(88, 428);
            dataGridView2.MultiSelect = false;
            dataGridView2.Name = "dataGridView2";
            dataGridView2.RowHeadersWidth = 51;
            dataGridView2.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dataGridView2.Size = new Size(913, 207);
            dataGridView2.TabIndex = 14;
            dataGridView2.CellContentClick += dataGridView2_CellContentClick;
            // 
            // Paciente
            // 
            Paciente.HeaderText = "Paciente";
            Paciente.MinimumWidth = 6;
            Paciente.Name = "Paciente";
            // 
            // Profesional
            // 
            Profesional.HeaderText = "Profesional";
            Profesional.MinimumWidth = 6;
            Profesional.Name = "Profesional";
            // 
            // Fecha
            // 
            Fecha.HeaderText = "Fecha";
            Fecha.MinimumWidth = 6;
            Fecha.Name = "Fecha";
            // 
            // Estado
            // 
            Estado.HeaderText = "Estado";
            Estado.MinimumWidth = 6;
            Estado.Name = "Estado";
            // 
            // label12
            // 
            label12.AutoSize = true;
            label12.Font = new Font("Tahoma", 12F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label12.Location = new Point(87, 378);
            label12.Name = "label12";
            label12.Size = new Size(226, 24);
            label12.TabIndex = 13;
            label12.Text = "CITAS REGISTRADAS";
            // 
            // button6
            // 
            button6.BackColor = Color.FromArgb(230, 90, 97);
            button6.Cursor = Cursors.Hand;
            button6.FlatAppearance.BorderSize = 0;
            button6.FlatStyle = FlatStyle.Flat;
            button6.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button6.ForeColor = Color.White;
            button6.Location = new Point(710, 291);
            button6.Name = "button6";
            button6.Size = new Size(213, 52);
            button6.TabIndex = 12;
            button6.Text = "Cancelar";
            button6.UseVisualStyleBackColor = false;
            button6.Click += button6_Click;
            // 
            // button5
            // 
            button5.BackColor = Color.FromArgb(232, 244, 243);
            button5.Cursor = Cursors.Hand;
            button5.FlatAppearance.BorderSize = 0;
            button5.FlatStyle = FlatStyle.Flat;
            button5.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button5.ForeColor = Color.FromArgb(23, 107, 115);
            button5.Location = new Point(398, 291);
            button5.Name = "button5";
            button5.Size = new Size(213, 52);
            button5.TabIndex = 11;
            button5.Text = "Modificar";
            button5.UseVisualStyleBackColor = false;
            button5.Click += button5_Click;
            // 
            // button4
            // 
            button4.BackColor = Color.FromArgb(23, 107, 115);
            button4.Cursor = Cursors.Hand;
            button4.FlatAppearance.BorderSize = 0;
            button4.FlatStyle = FlatStyle.Flat;
            button4.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button4.ForeColor = Color.White;
            button4.Location = new Point(100, 291);
            button4.Name = "button4";
            button4.Size = new Size(213, 52);
            button4.TabIndex = 10;
            button4.Text = "Registrar cita";
            button4.UseVisualStyleBackColor = false;
            button4.Click += button4_Click;
            // 
            // textBox7
            // 
            textBox7.Location = new Point(628, 224);
            textBox7.Name = "textBox7";
            textBox7.Size = new Size(330, 32);
            textBox7.TabIndex = 8;
            // 
            // textBox5
            // 
            textBox5.Location = new Point(628, 113);
            textBox5.Name = "textBox5";
            textBox5.Size = new Size(330, 32);
            textBox5.TabIndex = 6;
            // 
            // textBox4
            // 
            textBox4.Location = new Point(76, 115);
            textBox4.Name = "textBox4";
            textBox4.Size = new Size(330, 32);
            textBox4.TabIndex = 5;
            // 
            // label11
            // 
            label11.AutoSize = true;
            label11.Font = new Font("Segoe UI Variable Display", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label11.Location = new Point(76, 187);
            label11.Name = "label11";
            label11.Size = new Size(110, 22);
            label11.TabIndex = 4;
            label11.Text = "Fecha y hora";
            // 
            // label10
            // 
            label10.AutoSize = true;
            label10.Font = new Font("Segoe UI Variable Display", 10.8F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label10.Location = new Point(76, 77);
            label10.Name = "label10";
            label10.Size = new Size(83, 24);
            label10.TabIndex = 3;
            label10.Text = "Paciente";
            // 
            // label9
            // 
            label9.AutoSize = true;
            label9.Font = new Font("Segoe UI Variable Display", 10.2F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label9.Location = new Point(628, 79);
            label9.Name = "label9";
            label9.Size = new Size(99, 22);
            label9.TabIndex = 2;
            label9.Text = "Profesional";
            label9.Click += label9_Click;
            // 
            // label8
            // 
            label8.AutoSize = true;
            label8.Font = new Font("Segoe UI Variable Display", 9F, FontStyle.Bold, GraphicsUnit.Point, 0);
            label8.Location = new Point(628, 187);
            label8.Name = "label8";
            label8.Size = new Size(123, 20);
            label8.TabIndex = 1;
            label8.Text = "Estado de la cita";
            // 
            // label7
            // 
            label7.AutoSize = true;
            label7.Font = new Font("Microsoft Sans Serif", 12F, FontStyle.Bold, GraphicsUnit.Point, 178);
            label7.Location = new Point(27, 16);
            label7.Name = "label7";
            label7.Size = new Size(296, 25);
            label7.TabIndex = 0;
            label7.Text = "PROGRAMACION DE CITAS";
            // 
            // button7
            // 
            button7.BackColor = Color.FromArgb(23, 107, 115);
            button7.Cursor = Cursors.Hand;
            button7.FlatAppearance.BorderSize = 0;
            button7.FlatStyle = FlatStyle.Flat;
            button7.Font = new Font("Segoe UI", 9.75F, FontStyle.Bold, GraphicsUnit.Point, 0);
            button7.ForeColor = Color.White;
            button7.Location = new Point(425, 727);
            button7.Margin = new Padding(3, 4, 3, 4);
            button7.Name = "button7";
            button7.Size = new Size(251, 56);
            button7.TabIndex = 2;
            button7.Text = "Menu Principal";
            button7.UseVisualStyleBackColor = false;
            button7.Click += button7_Click;
            // 
            // IdCita
            // 
            IdCita.HeaderText = "ID";
            IdCita.MinimumWidth = 6;
            IdCita.Name = "IdCita";
            IdCita.ReadOnly = true;
            // 
            // Form3
            // 
            AutoScaleDimensions = new SizeF(8F, 20F);
            AutoScaleMode = AutoScaleMode.Font;
            BackColor = Color.FromArgb(232, 244, 243);
            ClientSize = new Size(1125, 815);
            Controls.Add(button7);
            Controls.Add(tabpage);
            FormBorderStyle = FormBorderStyle.FixedSingle;
            MaximizeBox = false;
            Name = "Form3";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "PSI APRENDE - Gestion de Pacientes y Citas";
            Load += Form3_Load_1;
            tabpage.ResumeLayout(false);
            tabPage1.ResumeLayout(false);
            tabPage1.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView1).EndInit();
            tabPage2.ResumeLayout(false);
            tabPage2.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)dataGridView2).EndInit();
            ResumeLayout(false);
        }

        #endregion

        private TabControl tabpage;
        private TabPage tabPage1;
        private TextBox txtNombre;
        private Label label1;
        private TabPage tabPage2;
        private Label label2;
        private DateTimePicker dateTimePicker1;
        private TextBox textBox3;
        private Label label5;
        private Label label4;
        private TextBox textBox2;
        private Label label3;
        private Label label6;
        private Button button3;
        private Button button2;
        private Button button1;
        private DataGridView dataGridView1;
        private DataGridViewTextBoxColumn ID;
        private DataGridViewTextBoxColumn Nombre;
        private DataGridViewTextBoxColumn Apellido;
        private DataGridViewTextBoxColumn Telefono;
        private DataGridViewTextBoxColumn FechaNacimiento;
        private TextBox textBox7;
        private TextBox textBox5;
        private TextBox textBox4;
        private Label label11;
        private Label label10;
        private Label label9;
        private Label label8;
        private Label label7;
        private Label label12;
        private Button button6;
        private Button button5;
        private Button button4;
        private DataGridView dataGridView2;
        private DataGridViewTextBoxColumn Paciente;
        private DataGridViewTextBoxColumn Profesional;
        private DataGridViewTextBoxColumn Fecha;
        private DataGridViewTextBoxColumn Estado;
        private Button button7;
        private DateTimePicker dtpFechaCita;
        private ComboBox comboBoxEstadoCita;
        private ComboBox comboBoxPacienteCita;
        private ComboBox comboBoxProfesionalCita;
        private DataGridViewTextBoxColumn IdCita;
    }
}