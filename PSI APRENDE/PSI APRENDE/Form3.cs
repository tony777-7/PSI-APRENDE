using System;
using System.Windows.Forms;
using MySqlConnector;
namespace PSI_APRENDE
{
    public partial class Form3 : Form
    {

        private void CargarPacientes()
        {
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = "SELECT id_paciente, nombre, apellido, telefono, fecha_nacimiento FROM paciente";

                    using (var comando = new MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        dataGridView1.Rows.Clear();

                        while (lector.Read())
                        {
                            dataGridView1.Rows.Add(
                                lector["id_paciente"],
                                lector["nombre"],
                                lector["apellido"],
                                lector["telefono"],
                                Convert.ToDateTime(lector["fecha_nacimiento"]).ToShortDateString()
                            );
                        }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al cargar pacientes: " + error.Message);
            }
        }
        private void CargarPacientesCita()
        {
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = "SELECT id_paciente, nombre, apellido FROM paciente ORDER BY apellido, nombre";

                    using (var comando = new MySqlConnector.MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        comboBoxPacienteCita.Items.Clear();

                        while (lector.Read())
                        {
                            string paciente = lector["id_paciente"].ToString()
                                + " - " + lector["nombre"].ToString()
                                + " " + lector["apellido"].ToString();

                            comboBoxPacienteCita.Items.Add(paciente);
                        }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al cargar pacientes: " + error.Message);
            }
        }

        private void CargarProfesionalesCita()
        {
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = "SELECT id_profesional, nombre FROM profesional ORDER BY nombre";

                    using (var comando = new MySqlConnector.MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        comboBoxProfesionalCita.Items.Clear();

                        while (lector.Read())
                        {
                            string profesional = lector["id_profesional"].ToString()
                                + " - " + lector["nombre"].ToString();

                            comboBoxProfesionalCita.Items.Add(profesional);
                        }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al cargar profesionales: " + error.Message);
            }
        }

        private void CargarCitas()
        {
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"SELECT
                                 c.id_cita,
                                 CONCAT(p.nombre, ' ', p.apellido) AS paciente,
                                 pr.nombre AS profesional,
                                 c.fecha_hora,
                                 c.estado
                                 FROM cita c
                                 INNER JOIN paciente p
                                 ON c.id_paciente = p.id_paciente
                                 INNER JOIN profesional pr
                                 ON c.id_profesional = pr.id_profesional
                                 ORDER BY c.fecha_hora DESC";

                    using (var comando = new MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        dataGridView2.Rows.Clear();

                        while (lector.Read())
                        {
                            dataGridView2.Rows.Add(
                                lector["paciente"].ToString(),
                                lector["profesional"].ToString(),
                            Convert.ToDateTime(lector["fecha_hora"])
                                .ToString("dd/MM/yyyy HH:mm"),
                                 lector["estado"].ToString(),
                                 lector["id_cita"]
                             );
                        }
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al cargar citas: " + error.Message);
            }
        }


        int contador = 1;

        public Form3()
        {
            InitializeComponent();
        }
        private void Form3_Load(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView1_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dataGridView1_CellContentClick_1(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void label9_Click(object sender, EventArgs e)
        {

        }

        private void dataGridView2_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                int fila = e.RowIndex;
                textBox4.Text = Convert.ToString(dataGridView2.Rows[fila].Cells[0].Value);
                textBox5.Text = Convert.ToString(dataGridView2.Rows[fila].Cells[1].Value);
                DateTime fecha;
                if (DateTime.TryParse(
                    Convert.ToString(dataGridView2.Rows[fila].Cells[2].Value),
                    out fecha))
                {
                    dtpFechaCita.Value = fecha;
                }
                comboBoxEstadoCita.SelectedItem =
                    Convert.ToString(dataGridView2.Rows[fila].Cells[3].Value);
            }
        }

        private void txtNombre_TextChanged(object sender, EventArgs e)
        {

        }

        private void textBox2_TextChanged(object sender, EventArgs e)
        {

        }

        // BOTON GUARDAR
        private void button1_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNombre.Text))
            {
                MessageBox.Show("Ingrese el nombre del paciente");
                txtNombre.Focus();
                return;
            }

            // Validar apellido
            if (string.IsNullOrWhiteSpace(textBox2.Text))
            {
                MessageBox.Show("Ingrese el apellido del paciente");
                textBox2.Focus();
                return;
            }

            // Validar telefono
            if (string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Ingrese el telefono del paciente");
                textBox3.Focus();
                return;
            }

            foreach (char letra in txtNombre.Text)
            {
                if (!char.IsLetter(letra) && letra != ' ')
                {
                    MessageBox.Show("El nombre solo debe contener letras");
                    return;
                }
            }

            foreach (char letra in textBox2.Text)
            {
                if (!char.IsLetter(letra) && letra != ' ')
                {
                    MessageBox.Show("El apellido solo debe contener letras");
                    return;
                }
            }

            if (textBox3.Text.Length < 7 || textBox3.Text.Length > 15)
            {
                MessageBox.Show("El telefono debe tener entre 7 y 15 numeros");
                return;
            }

            foreach (char numero in textBox3.Text)
            {
                if (!char.IsDigit(numero))
                {
                    MessageBox.Show("El telefono solo debe contener numeros");
                    return;
                }
            }

            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser futura");
                return;
            }


            // Guardar paciente y crear su historial
            try
            {
                using (var conexion = Conexion.Conectar())
                using (var transaccion = conexion.BeginTransaction())
                {
                    try
                    {
                        // 1. Registrar paciente
                        string sqlPaciente = @"INSERT INTO paciente
                    (nombre, apellido, telefono, fecha_nacimiento)
                    VALUES (@nombre, @apellido, @telefono, @fecha)";

                        long idPaciente;

                        using (var comando = new MySqlCommand(
                            sqlPaciente, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                            comando.Parameters.AddWithValue("@apellido", textBox2.Text.Trim());
                            comando.Parameters.AddWithValue("@telefono", textBox3.Text.Trim());
                            comando.Parameters.AddWithValue("@fecha", dateTimePicker1.Value.Date);

                            comando.ExecuteNonQuery();
                            idPaciente = comando.LastInsertedId;
                        }

                        // 2. Crear historial del paciente
                        string sqlHistorial = @"INSERT INTO historial_paciente
                    (id_paciente, codigo, estado)
                    VALUES (@id, @codigo, @estado)";

                        using (var comando = new MySqlCommand(
                            sqlHistorial, conexion, transaccion))
                        {
                            comando.Parameters.AddWithValue("@id", idPaciente);
                            comando.Parameters.AddWithValue("@codigo", "HIST-" + idPaciente);
                            comando.Parameters.AddWithValue("@estado", "Activo");

                            comando.ExecuteNonQuery();
                        }

                        // 3. Confirmar los dos registros
                        transaccion.Commit();
                    }
                    catch
                    {
                        transaccion.Rollback();
                        throw;
                    }
                }

                MessageBox.Show("Paciente e historial registrados correctamente");

                LimpiarCampos();
                CargarPacientes();
                CargarPacientesCita();
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al guardar paciente: " + error.Message);
            }

        }

        // BOTON MODIFICAR
        private void button2_Click(object sender, EventArgs e)
        {
            if (dataGridView1.CurrentRow == null ||
        dataGridView1.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Seleccione un paciente");
                return;
            }

            // Validar los campos
            if (string.IsNullOrWhiteSpace(txtNombre.Text) ||
                string.IsNullOrWhiteSpace(textBox2.Text) ||
                string.IsNullOrWhiteSpace(textBox3.Text))
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            foreach (char letra in txtNombre.Text)
            {
                if (!char.IsLetter(letra) && letra != ' ')
                {
                    MessageBox.Show("El nombre solo debe contener letras");
                    return;
                }
            }

            foreach (char letra in textBox2.Text)
            {
                if (!char.IsLetter(letra) && letra != ' ')
                {
                    MessageBox.Show("El apellido solo debe contener letras");
                    return;
                }
            }

            if (textBox3.Text.Length < 7 || textBox3.Text.Length > 15)
            {
                MessageBox.Show("El teléfono debe tener entre 7 y 15 números");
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

            if (dateTimePicker1.Value.Date > DateTime.Today)
            {
                MessageBox.Show("La fecha de nacimiento no puede ser futura");
                return;
            }

            // Obtener el ID del paciente seleccionado
            if (!int.TryParse(
                Convert.ToString(dataGridView1.CurrentRow.Cells[0].Value),
                out int idPaciente))
            {
                MessageBox.Show("No se pudo identificar al paciente");
                return;
            }

            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"UPDATE paciente
                           SET nombre = @nombre,
                               apellido = @apellido,
                               telefono = @telefono,
                               fecha_nacimiento = @fecha
                           WHERE id_paciente = @id";
                    using (var comando = new MySqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@nombre", txtNombre.Text.Trim());
                        comando.Parameters.AddWithValue("@apellido", textBox2.Text.Trim());
                        comando.Parameters.AddWithValue("@telefono", textBox3.Text.Trim());
                        comando.Parameters.AddWithValue("@fecha", dateTimePicker1.Value.Date);
                        comando.Parameters.AddWithValue("@id", idPaciente);

                        int filas = comando.ExecuteNonQuery();

                        if (filas == 0)
                        {
                            MessageBox.Show("No se encontró el paciente en MySQL");
                            return;
                        }
                    }
                }
                MessageBox.Show("Paciente modificado correctamente");
                LimpiarCampos();
                CargarPacientes();
                CargarPacientesCita();
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al modificar paciente: " + error.Message);
            }
        }

        // BOTON LIMPIAR
        private void button3_Click(object sender, EventArgs e)
        {
            LimpiarCampos();
        }

        // LIMPIAR CAMPOS
        private void LimpiarCampos()
        {
            txtNombre.Clear();
            textBox2.Clear();
            textBox3.Clear();
            dateTimePicker1.Value = DateTime.Today;
            txtNombre.Focus();
        }
        // BOTON REGISTRAR CITA
        private void button4_Click(object sender, EventArgs e)
        {
            if (comboBoxPacienteCita.SelectedIndex == -1 ||
        comboBoxProfesionalCita.SelectedIndex == -1 ||
        comboBoxEstadoCita.SelectedIndex == -1)
            {
                MessageBox.Show("Complete todos los campos de la cita");
                return;
            }
            if (dtpFechaCita.Value < DateTime.Now)
            {
                MessageBox.Show("No puede registrar citas en fechas pasadas");
                return;
            }
            int idPaciente = int.Parse(
                comboBoxPacienteCita.Text.Split('-')[0].Trim());

            int idProfesional = int.Parse(
                comboBoxProfesionalCita.Text.Split('-')[0].Trim());
            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"INSERT INTO cita
                           (id_paciente, id_profesional, fecha_hora, estado)
                           VALUES
                           (@paciente, @profesional, @fecha, @estado)";

                    using (var comando = new MySqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@paciente", idPaciente);
                        comando.Parameters.AddWithValue("@profesional", idProfesional);
                        comando.Parameters.AddWithValue("@fecha", dtpFechaCita.Value);
                        comando.Parameters.AddWithValue("@estado", comboBoxEstadoCita.Text);

                        comando.ExecuteNonQuery();
                    }
                }

                MessageBox.Show("Cita registrada correctamente en MySQL");
                CargarCitas();

                comboBoxPacienteCita.SelectedIndex = -1;
                comboBoxProfesionalCita.SelectedIndex = -1;
                comboBoxEstadoCita.SelectedItem = "Programada";
                dtpFechaCita.Value = DateTime.Now.AddMinutes(5);
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al registrar cita: " + error.Message);
            }
        }


        // BOTON MODIFICAR CITA
        private void button5_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null ||
        dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Seleccione una cita");
                return;
            }

            // Comprobar los campos
            if (comboBoxPacienteCita.SelectedIndex == -1 ||
                comboBoxProfesionalCita.SelectedIndex == -1 ||
                comboBoxEstadoCita.SelectedIndex == -1)
            {
                MessageBox.Show("Complete todos los campos");
                return;
            }

            // Obtener ID de la cita seleccionada
            int idCita = Convert.ToInt32(
                dataGridView2.CurrentRow.Cells["IdCita"].Value);

            // Obtener ID del paciente y profesional
            int idPaciente = int.Parse(
                comboBoxPacienteCita.Text.Split('-')[0].Trim());

            int idProfesional = int.Parse(
                comboBoxProfesionalCita.Text.Split('-')[0].Trim());

            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"UPDATE cita
                           SET id_paciente = @paciente,
                               id_profesional = @profesional,
                               fecha_hora = @fecha,
                               estado = @estado
                           WHERE id_cita = @id";

                    using (var comando = new MySqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@paciente", idPaciente);
                        comando.Parameters.AddWithValue("@profesional", idProfesional);
                        comando.Parameters.AddWithValue("@fecha", dtpFechaCita.Value);
                        comando.Parameters.AddWithValue("@estado", comboBoxEstadoCita.Text);
                        comando.Parameters.AddWithValue("@id", idCita);

                        int filas = comando.ExecuteNonQuery();

                        if (filas == 0)
                        {
                            MessageBox.Show("No se encontró la cita");
                            return;
                        }
                    }
                }

                MessageBox.Show("Cita modificada correctamente en MySQL");

                CargarCitas();
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al modificar cita: " + error.Message);
            }
        }

        // BOTON CANCELAR CITA
        private void button6_Click(object sender, EventArgs e)
        {
            if (dataGridView2.CurrentRow == null ||
    dataGridView2.CurrentRow.IsNewRow)
            {
                MessageBox.Show("Seleccione una cita");
                return;
            }

            int idCita = Convert.ToInt32(
                dataGridView2.CurrentRow.Cells["IdCita"].Value);

            string estado = Convert.ToString(
                dataGridView2.CurrentRow.Cells[3].Value) ?? "";

            if (estado == "Cancelada")
            {
                MessageBox.Show("Esta cita ya está cancelada");
                return;
            }

            DialogResult respuesta = MessageBox.Show(
                "¿Está seguro de cancelar esta cita?",
                "Confirmar cancelación",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta != DialogResult.Yes)
            {
                return;
            }

            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"UPDATE cita
                       SET estado = 'Cancelada'
                       WHERE id_cita = @id
                       AND estado <> 'Cancelada'";
                    using (var comando = new MySqlConnector.MySqlCommand(sql, conexion))
                    {
                        comando.Parameters.AddWithValue("@id", idCita);

                        int filas = comando.ExecuteNonQuery();

                        if (filas == 0)
                        {
                            MessageBox.Show("No se pudo cancelar la cita");
                            return;
                        }
                    }
                }

                MessageBox.Show("Cita cancelada correctamente en MySQL");

                CargarCitas();
            }
            catch (Exception error)
            {
                MessageBox.Show("Error al cancelar cita: " + error.Message);
            }
        }

        private void button7_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView1_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0)
                return;

            DataGridViewRow fila = dataGridView1.Rows[e.RowIndex];

            txtNombre.Text = Convert.ToString(fila.Cells[1].Value);
            textBox2.Text = Convert.ToString(fila.Cells[2].Value);
            textBox3.Text = Convert.ToString(fila.Cells[3].Value);

            DateTime fecha;

            if (DateTime.TryParse(Convert.ToString(fila.Cells[4].Value), out fecha))
            {
                dateTimePicker1.Value = fecha;
            }
        }

        private void Form3_Load_1(object sender, EventArgs e)
        {
            CargarPacientes();
            CargarPacientesCita();
            CargarProfesionalesCita();
            CargarCitas();
        }

        private bool ValidarCita()
        {
            if (textBox4.Text == "" ||
        textBox5.Text == "" ||
        comboBoxEstadoCita.SelectedIndex == -1)
            {
                MessageBox.Show("Complete todos los campos de la cita");
                return false;
            }

            if (dtpFechaCita.Value < DateTime.Now)
            {
                MessageBox.Show("No puede registrar citas en fechas pasadas");
                return false;
            }

            return true;
        }
        private void LimpiarCita()
        {
            textBox4.Clear();
            textBox5.Clear();
            dtpFechaCita.Value = DateTime.Now.AddMinutes(5);
            comboBoxEstadoCita.SelectedItem = "Programada";
        }

    }
}  

