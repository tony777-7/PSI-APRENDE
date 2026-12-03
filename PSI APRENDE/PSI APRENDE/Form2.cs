
namespace PSI_APRENDE
{
    public partial class Form2 : Form
    {
        private Usuario usuarioActual;
        public Form2()
        {
            InitializeComponent();
        }

        public Form2(Usuario usuario) : this()
        {
            usuarioActual = usuario;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            Form3 pacientes = new Form3();
            this.Hide();
            pacientes.ShowDialog();
            this.Show();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            if (usuarioActual == null)
            {
                MessageBox.Show("No se ha identificado al usuario");
                return;
            }
            Form4 seguimiento = new Form4();
            this.Hide();
            seguimiento.ShowDialog();
            this.Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            if (usuarioActual is not Administrador || !usuarioActual.Activo)
            {
                MessageBox.Show("Solo el administrador puede acceder a este módulo");
                return;
            }
            Form5 administracion = new Form5();
            this.Hide();
            administracion.ShowDialog();
            this.Show();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            DialogResult respuesta = MessageBox.Show(
                "¿Desea cerrar sesión?",
                "Cerrar sesión",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (respuesta == DialogResult.Yes)
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
            }
        }

        private void button5_Click(object sender, EventArgs e)
        {

            try
            {
                using (var conexion = Conexion.Conectar())
                {
                    string sql = @"SELECT CHECK_CLAUSE
                       FROM information_schema.CHECK_CONSTRAINTS
                       WHERE CONSTRAINT_SCHEMA = DATABASE()
                       AND CONSTRAINT_NAME = 'chk_sesion_estado'";

                    using (var comando = new MySqlConnector.MySqlCommand(sql, conexion))
                    using (var lector = comando.ExecuteReader())
                    {
                        string resultado = "";

                        while (lector.Read())
                        {
                            resultado += lector["CHECK_CLAUSE"].ToString();
                        }

                        MessageBox.Show(resultado, "Estados permitidos");
                    }
                }
            }
            catch (Exception error)
            {
                MessageBox.Show("Error: " + error.Message);
            }

        }

        private void Form2_Load(object sender, EventArgs e)
        {

        }

        private void pictureBox2_Click(object sender, EventArgs e)
        {

        }
    }
}
