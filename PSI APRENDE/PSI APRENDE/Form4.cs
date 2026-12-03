
using System;
using System.Windows.Forms;
using MySqlConnector;
namespace PSI_APRENDE
{
    public partial class Form4 : Form
    {
        private void CargarCitasForm4()
        {
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"SELECT
                           c.id_cita,
                           p.nombre,
                           p.apellido,
                           pr.nombre AS profesional
                           FROM cita c
                           INNER JOIN paciente p
                           ON c.id_paciente = p.id_paciente
                           INNER JOIN profesional pr
                           ON c.id_profesional = pr.id_profesional
                           ORDER BY p.apellido, p.nombre";

                    using (var comando = new MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        comboBoxCita.Items.Clear();

                        while (lector.Read())
                        {
                            string cita = lector["id_cita"].ToString()
                                + " - " + lector["nombre"].ToString()
                                + " " + lector["apellido"].ToString()
                                + " - " + lector["profesional"].ToString();

                            comboBoxCita.Items.Add(cita);
                        }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al cargar citas: " + error.Message);
            }
        }

        private void CargarTiposAtencion()
        {
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = "SELECT id_tipo, nombre FROM tipo_atencion ORDER BY nombre";

                    using (var comando = new MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        comboBoxTipoAtencion.Items.Clear();

                        while (lector.Read())
                        {
                            string tipo = lector["id_tipo"].ToString()
                                + " - " + lector["nombre"].ToString();

                            comboBoxTipoAtencion.Items.Add(tipo);
                        }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al cargar tipos de atención: " + error.Message);
            }
        }
        private int BuscarHistorial(int idCita)
        {
            using (var conexion = Conexion.Conectar())
            {
                string sql = @"SELECT h.id_historial
                       FROM historial_paciente h
                       INNER JOIN cita c
                       ON h.id_paciente = c.id_paciente
                       WHERE c.id_cita = @idCita";

                using (var comando = new MySqlCommand(sql, conexion))
                {
                    comando.Parameters.AddWithValue("@idCita", idCita);

                    object? resultado = comando.ExecuteScalar();

                    if (resultado == null)
                    {
                        return 0;
                    }

                    return Convert.ToInt32(resultado);
                }
            }
        }





        public Form4()
        {
            InitializeComponent();
        }

        private void textBox1_TextChanged(object sender, EventArgs e)
        {
        }

        // GUARDAR SESION
        private void button1_Click(object sender, EventArgs e)
        {
            if (comboBoxCita.SelectedIndex == -1 ||
    comboBoxTipoAtencion.SelectedIndex == -1 ||
    comboBoxEstadoSesion.SelectedIndex == -1 ||
    textBox5.Text == "")
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            // Obtener los ID seleccionados
            int idCita = int.Parse(comboBoxCita.Text.Split('-')[0].Trim());
            int idTipo = int.Parse(comboBoxTipoAtencion.Text.Split('-')[0].Trim());

            try
            {
                // Buscar el historial del paciente
                int idHistorial = BuscarHistorial(idCita);

                if (idHistorial == 0)
                {
                    MessageBox.Show("El paciente de esta cita no tiene historial registrado");
                    return;
                }

                // Guardar la sesión en MySQL
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"INSERT INTO sesion
                           (id_cita, id_historial, id_tipo,
                            fecha_sesion, estado, resumen)
                           VALUES
                           (@cita, @historial, @tipo,
                            @fecha, @estado, @resumen)";

                    using (var comando = new MySqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@cita", idCita);
                        comando.Parameters.AddWithValue("@historial", idHistorial);
                        comando.Parameters.AddWithValue("@tipo", idTipo);
                        comando.Parameters.AddWithValue("@fecha", dateTimePicker1.Value);
                        comando.Parameters.AddWithValue("@estado", comboBoxEstadoSesion.Text);
                        comando.Parameters.AddWithValue("@resumen", textBox5.Text);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Sesión guardada correctamente en MySQL");

                comboBoxCita.SelectedIndex = -1;
                comboBoxTipoAtencion.SelectedIndex = -1;
                comboBoxEstadoSesion.SelectedIndex = -1;
                comboBoxEstadoSesion.SelectedIndex = -1;
                textBox5.Clear();
                dateTimePicker1.Value = DateTime.Now;
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al guardar sesión: " + error.Message);
            }
        }

        // CONSULTAR HISTORIAL
        private void button2_Click(object sender, EventArgs e)
        {
            if (textBox1.Text == "")
            {
                MessageBox.Show("Ingrese el nombre del paciente");
            }
            else
            {
                int encontrado = 0;

                foreach (DataGridViewRow fila in dataGridView1.Rows)
                {
                    if (!fila.IsNewRow && fila.Cells[0].Value != null)
                    {
                        if (fila.Cells[0].Value.ToString() == textBox1.Text)
                        {
                            encontrado = 1;
                            fila.Selected = true;
                        }
                        else
                        {
                            fila.Selected = false;
                        }
                    }
                }

                if (encontrado == 1)
                {
                    MessageBox.Show("Paciente encontrado");
                }
                else
                {
                    MessageBox.Show("No se encontraron atenciones");
                }
            }
        }

        private void button4_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void Form4_Load(object sender, EventArgs e)
        {
            CargarCitasForm4();
            CargarTiposAtencion();
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}
