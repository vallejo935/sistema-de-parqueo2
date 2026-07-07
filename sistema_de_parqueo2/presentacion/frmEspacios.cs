using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using sistema_de_parqueo2.Datos;

namespace sistema_de_parqueo2.Presentacion
{
    public partial class frmEspacios : Form
    {
        public frmEspacios()
        {
            InitializeComponent();
            cargarEspacios2();
        }

        private void cargarEspacios2()
        {
            string sql = "SELECT Codigo, Zona, TipoVehiculo, Estado FROM Espacios2 ORDER BY Zona, Codigo";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sql, conn))
            {
                var da = new SqlDataAdapter(cmd);
                var dt = new System.Data.DataTable();
                da.Fill(dt);
                dgvEspacios.DataSource = dt;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            cargarEspacios2();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEspacios.SelectedRows.Count == 0)
                { MessageBox.Show("Selecciona un espacio"); return; }

                string codigo = dgvEspacios.SelectedRows[0].Cells["Codigo"].Value.ToString();
                string estado = dgvEspacios.SelectedRows[0].Cells["Estado"].Value.ToString();

                if (estado == "Ocupado")
                { MessageBox.Show("No puedes eliminar un espacio ocupado"); return; }

                if (MessageBox.Show("¿Eliminar espacio " + codigo + "?", "Confirmar",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string sql = "DELETE FROM Espacios2 WHERE Codigo=@c";
                    using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@c", codigo);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Espacio eliminado");
                    cargarEspacios2();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void btnEditar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvEspacios.SelectedRows.Count == 0)
                { MessageBox.Show("Selecciona un espacio"); return; }
                if (cboEstado.SelectedItem == null)
                { MessageBox.Show("Selecciona un estado"); return; }

                string codigo = dgvEspacios.SelectedRows[0].Cells["Codigo"].Value.ToString();
                string nuevoEstado = cboEstado.SelectedItem.ToString();

                string sql = "UPDATE Espacios2 SET Estado=@e WHERE Codigo=@c";
                using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
                using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
                {
                    cmd.Parameters.AddWithValue("@e", nuevoEstado);
                    cmd.Parameters.AddWithValue("@c", codigo);
                    cmd.ExecuteNonQuery();
                }
                MessageBox.Show("Estado actualizado a: " + nuevoEstado);
                cargarEspacios2();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}