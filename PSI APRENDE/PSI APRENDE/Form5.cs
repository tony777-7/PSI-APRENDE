using System;
using System.Windows.Forms;
using MySqlConnector;
namespace PSI_APRENDE
{
    public partial class Form5 : Form
    {
        private void CargarProfesionales()
        {
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"SELECT id_profesional, nombre,
                           telefono, especialidad
                           FROM profesional
                           ORDER BY id_profesional";

                    using (var comando = new MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        dataGridView1.Rows.Clear();
                        comboBoxProfesional.Items.Clear();

                        while (lector.Read())
                        {
                            string id = lector["id_profesional"].ToString();
                            string nombre = lector["nombre"].ToString();
                            string telefono = lector["telefono"].ToString();
                            string especialidad = lector["especialidad"].ToString();

                            dataGridView1.Rows.Add(
                                id, nombre, telefono, especialidad
                            );

                            comboBoxProfesional.Items.Add(
                                id + " - " + nombre
                            );
                        }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show(
                    "Error al cargar profesionales: " + error.Message);
            }
        }
        public Form5()
        {
            InitializeComponent();
        }

        private void tabPage1_Click(object sender, EventArgs e)
        {
        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
        }

        // BOTON GUARDAR PROFESIONAL
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(textBox2.Text) ||
        string.IsNullOrWhiteSpace(textBox3.Text) ||
        string.IsNullOrWhiteSpace(textBox4.Text))
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            if (textBox2.Text.Trim().Length < 3)
            {
                MessageBox.Show("Ingrese un nombre válido");
                return;
            }

            if (textBox3.Text.Length < 7 ||
                textBox3.Text.Length > 8)
            {
                MessageBox.Show("El teléfono debe tener 7 u 8 números");
                return;
            }

            foreach (char numero in textBox3.Text)
            {
                if (!char.IsDigit(numero))
                {
                    MessageBox.Show("El teléfono solo debe contener números");
                    return;
                }
            }

            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"INSERT INTO profesional
                           (nombre, telefono, especialidad)
                           VALUES
                           (@nombre, @telefono, @especialidad)";

                    using (var comando = new MySqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue(
                            "@nombre", textBox2.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@telefono", textBox3.Text.Trim());

                        comando.Parameters.AddWithValue(
                            "@especialidad", textBox4.Text.Trim());

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show(
                    "Profesional registrado correctamente en MySQL");

                textBox1.Clear();
                textBox2.Clear();
                textBox3.Clear();
                textBox4.Clear();

                CargarProfesionales();
            }
            catch (Exception error)
            {
                MessageBox.Show(
                    "Error al guardar profesional: " + error.Message);
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (comboBoxProfesional.SelectedIndex == -1 ||
       comboBoxRol.SelectedIndex == -1 ||
       textBox6.Text == "" ||
       textBox7.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }
            string profesional = comboBoxProfesional.Text.Split('-')[0].Trim();

            foreach (DataGridViewRow fila in dataGridView2.Rows)
            {
                if (!fila.IsNewRow &&
                    Convert.ToString(fila.Cells[0].Value) == textBox6.Text)
                {
                    MessageBox.Show("El usuario ya existe");
                    return;
                }
            }
            dataGridView2.Rows.Add(
                textBox6.Text,
                profesional,
                comboBoxRol.Text,
                "Activo"
            );

            MessageBox.Show("Cuenta creada correctamente");

            comboBoxProfesional.SelectedIndex = -1;
            comboBoxRol.SelectedIndex = -1;

            textBox6.Clear();
            textBox7.Clear();
        }


        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null ||
        dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Seleccione una cuenta");
            }
            else
            {
                dataGridView2.CurrentRow.Cells[3].Value = "Inactivo";

                MessageBox.Show("Cuenta desactivada correctamente");
            }
        }

        private void Form5_Load(object sender, EventArgs e)
        {
            CargarProfesionales();
        }
    }
}