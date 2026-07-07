using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using sistema_de_parqueo2.Datos;

namespace sistema_de_parqueo2.Presentacion
{
    public partial class frmCobro : Form
    {
        public frmCobro()
        {
            InitializeComponent();
            cargarCobros2();
        }

        private void cargarCobros2()
        {
            string sql = @"SELECT c.CobrosID, t.Placa, t.TipoVehiculo, t.Minutos,
                      c.TotalCobrado, c.MetodoPago, c.FechaCobro
               FROM Cobros2 c JOIN Tickets2 t ON c.TicketID = t.TicketID
               ORDER BY c.FechaCobro DESC";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sql, conn))
            {
                var da = new SqlDataAdapter(cmd);
                var dt = new System.Data.DataTable();
                da.Fill(dt);
                dgvCobros.DataSource = dt;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            cargarCobros2();
        }

        private void btnActualizar_Click_1(object sender, EventArgs e)
        {
            string sql = @"SELECT t.Placa, t.TipoVehiculo, t.Minutos,
                      c.TotalCobrado, c.MetodoPago, c.FechaCobro
               FROM Cobros2 c JOIN Tickets2 t ON c.TicketID = t.TicketID
               ORDER BY c.FechaCobro DESC";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
            {
                var da = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd);
                var dt = new System.Data.DataTable();
                da.Fill(dt);
                dgvCobros.DataSource = dt;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvCobros.SelectedRows.Count == 0)
                { MessageBox.Show("Selecciona un cobro"); return; }

                int cobrosID = Convert.ToInt32(dgvCobros.SelectedRows[0].Cells["CobrosID"].Value);

                if (MessageBox.Show("¿Eliminar este cobro?", "Confirmar",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string sql = "DELETE FROM Cobros2 WHERE CobrosID=@id";
                    using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@id", cobrosID);
                        cmd.ExecuteNonQuery();
                    }
                    MessageBox.Show("Cobro eliminado");
                    cargarCobros2();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }

        private void frmCobro_Load(object sender, EventArgs e)
        {

        }
    }




}