using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using sistema_de_parqueo2.Datos;

namespace sistema_de_parqueo2.Presentacion
{
    public partial class frmLogin : Form
    {
        public frmLogin()
        {
            InitializeComponent();
        }

        private void btnEntrar_Click(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            string sql = "SELECT * FROM Operadores2 WHERE Usuario=@u AND Contrasena=@c";

            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@c", contrasena);
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    frmControlAcceso acceso = new frmControlAcceso();
                    acceso.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrar_Click_1(object sender, EventArgs e)
        {
            string usuario = txtUsuario.Text.Trim();
            string contrasena = txtContrasena.Text.Trim();

            string sql = "SELECT * FROM Operadores2 WHERE Usuario=@u AND Contrasena=@c";

            using (var conn = Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
            {
                cmd.Parameters.AddWithValue("@u", usuario);
                cmd.Parameters.AddWithValue("@c", contrasena);
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    frmPrincipal principal = new frmPrincipal();
                    principal.Show();
                    this.Hide();
                }
                else
                {
                    MessageBox.Show("Usuario o contraseña incorrectos");
                }
            }
        }
    }
}
