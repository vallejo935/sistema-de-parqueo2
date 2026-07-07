using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using sistema_de_parqueo2.Datos;
using sistema_de_parqueo2.Negocio;

namespace sistema_de_parqueo2.Presentacion
{
    public partial class frmControlAcceso : Form
    {
        public frmControlAcceso()
        {
            InitializeComponent();
            cboTipo.Items.Add("AutoParticular");
            cboTipo.Items.Add("Motocicleta");
            cboTipo.Items.Add("AutoBus");
            cboTipo.SelectedIndex = 0;
            cargarVehiculos();
        }

        private void btnEntrada_Click(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper();
            string tipo = cboTipo.SelectedItem.ToString();
            if (placa == "") { MessageBox.Show("Ingrese la placa"); return; }

            string sqlEspacio = "SELECT TOP 1 EspacioID, Codigo FROM Espacios2 WHERE Estado='Libre' AND TipoVehiculo=@t";
            int espacioID = 0;
            string codigoEspacio = "";

            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlEspacio, conn))
            {
                cmd.Parameters.AddWithValue("@t", tipo);
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    espacioID = (int)reader["EspacioID"];
                    codigoEspacio = reader["Codigo"].ToString();
                }
                else
                {
                    MessageBox.Show("No hay Espacios2 disponibles para " + tipo);
                    return;
                }
            }

            var ticket = new Ticket(placa, DateTime.Now);

            string sqlTicket = @"INSERT INTO Tickets22 (Placa, TipoVehiculo, EspacioID, FechaEntrada, TipoTicket)
                                 VALUES (@p, @t, @e, @f, 'PorHora')";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlTicket, conn))
            {
                cmd.Parameters.AddWithValue("@p", ticket.Placa);
                cmd.Parameters.AddWithValue("@t", tipo);
                cmd.Parameters.AddWithValue("@e", espacioID);
                cmd.Parameters.AddWithValue("@f", ticket.Entrada);
                cmd.ExecuteNonQuery();
            }

            string sqlUpdate = "UPDATE Espacios2222 SET Estado='Ocupado' WHERE EspacioID=@id";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlUpdate, conn))
            {
                cmd.Parameters.AddWithValue("@id", espacioID);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Entrada registrada. Espacio: " + codigoEspacio);
            txtPlaca.Clear();
            cargarVehiculos();
        }

        private void btnSalida_Click(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper();
            if (placa == "") { MessageBox.Show("Ingrese la placa"); return; }

            string sqlBuscar = @"SELECT TicketID, TipoVehiculo, EspacioID, FechaEntrada 
                                 FROM Tickets2 WHERE Placa=@p AND FechaSalida IS NULL";
            int ticketID = 0, espacioID = 0;
            string tipoVehiculo = "";
            DateTime fechaEntrada = DateTime.Now;

            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlBuscar, conn))
            {
                cmd.Parameters.AddWithValue("@p", placa);
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    ticketID = (int)reader["TicketID"];
                    tipoVehiculo = reader["TipoVehiculo"].ToString();
                    espacioID = (int)reader["EspacioID"];
                    fechaEntrada = (DateTime)reader["FechaEntrada"];
                }
                else
                {
                    MessageBox.Show("Vehículo no encontrado");
                    return;
                }
            }

            int minutos = (int)(DateTime.Now - fechaEntrada).TotalMinutes;
            decimal cobro = TarifaService.Calcular(tipoVehiculo, minutos);

            string sqlSalida = "UPDATE Tickets2 SET FechaSalida=GETDATE(), Minutos=@m WHERE TicketID=@id";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlSalida, conn))
            {
                cmd.Parameters.AddWithValue("@m", minutos);
                cmd.Parameters.AddWithValue("@id", ticketID);
                cmd.ExecuteNonQuery();
            }

            string sqlEspacio = "UPDATE Espacios2222 SET Estado='Libre' WHERE EspacioID=@id";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlEspacio, conn))
            {
                cmd.Parameters.AddWithValue("@id", espacioID);
                cmd.ExecuteNonQuery();
            }

            string sqlCobro = "INSERT INTO Cobros222 (TicketID, TotalCobrado, MetodoPago) VALUES (@tid, @total, 'Efectivo')";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlCobro, conn))
            {
                cmd.Parameters.AddWithValue("@tid", ticketID);
                cmd.Parameters.AddWithValue("@total", cobro);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show($"Salida registrada. Tiempo: {minutos} min. Total: RD$ {cobro}");
            txtPlaca.Clear();
            cargarVehiculos();
        }

        private void cargarVehiculos()
        {
            string sql = @"SELECT t.Placa, t.TipoVehiculo, e.Codigo AS Espacio, t.FechaEntrada
                           FROM Tickets2 t JOIN Espacios2 e ON t.EspacioID = e.EspacioID
                           WHERE t.FechaSalida IS NULL";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sql, conn))
            {
                var da = new SqlDataAdapter(cmd);
                var dt = new System.Data.DataTable();
                da.Fill(dt);
                dgvVehiculos.DataSource = dt;
            }
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnEntrada_Click_1(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper();
            string tipo = cboTipo.SelectedItem.ToString();
            if (placa == "") { MessageBox.Show("Ingrese la placa"); return; }

            string sqlEspacio = "SELECT TOP 1 EspacioID, Codigo FROM Espacios2 WHERE Estado='Libre' AND TipoVehiculo=@t";
            int espacioID = 0;
            string codigoEspacio = "";

            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlEspacio, conn))
            {
                cmd.Parameters.AddWithValue("@t", tipo);
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    espacioID = (int)reader["EspacioID"];
                    codigoEspacio = reader["Codigo"].ToString();
                }
                else
                {
                    MessageBox.Show("No hay espacios para " + tipo);
                    return;
                }
            }

            var ticket = new sistema_de_parqueo2.Negocio.Ticket(placa, DateTime.Now);

            string sqlTicket = @"INSERT INTO Tickets2 (Placa, TipoVehiculo, EspacioID, FechaEntrada, TipoTicket)
                     VALUES (@p, @t, @e, @f, 'PorHora')";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlTicket, conn))
            {
                cmd.Parameters.AddWithValue("@p", ticket.Placa);
                cmd.Parameters.AddWithValue("@t", tipo);
                cmd.Parameters.AddWithValue("@e", espacioID);
                cmd.Parameters.AddWithValue("@f", ticket.Entrada);
                cmd.ExecuteNonQuery();
            }

            string sqlUpdate = "UPDATE Espacios2 SET Estado='Ocupado' WHERE EspacioID=@id";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlUpdate, conn))
            {
                cmd.Parameters.AddWithValue("@id", espacioID);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show("Entrada registrada. Espacio: " + codigoEspacio);
            txtPlaca.Clear();
            cargarVehiculos();
        }
        private void btnSalida_Click_1(object sender, EventArgs e)
        {
            string placa = txtPlaca.Text.Trim().ToUpper();
            if (placa == "") { MessageBox.Show("Ingrese la placa"); return; }

            string sqlBuscar = @"SELECT TicketID, TipoVehiculo, EspacioID, FechaEntrada 
                     FROM Tickets2 WHERE Placa=@p AND FechaSalida IS NULL";
            int ticketID = 0, espacioID = 0;
            string tipoVehiculo = "";
            DateTime fechaEntrada = DateTime.Now;

            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlBuscar, conn))
            {
                cmd.Parameters.AddWithValue("@p", placa);
                var reader = cmd.ExecuteReader();
                if (reader.HasRows)
                {
                    reader.Read();
                    ticketID = (int)reader["TicketID"];
                    tipoVehiculo = reader["TipoVehiculo"].ToString();
                    espacioID = (int)reader["EspacioID"];
                    fechaEntrada = (DateTime)reader["FechaEntrada"];
                }
                else
                {
                    MessageBox.Show("Vehículo no encontrado");
                    return;
                }
            }

            int minutos = (int)(DateTime.Now - fechaEntrada).TotalMinutes;
            decimal cobro = sistema_de_parqueo2.Negocio.TarifaService.Calcular(tipoVehiculo, minutos);

            string sqlSalida = "UPDATE Tickets2 SET FechaSalida=GETDATE(), Minutos=@m WHERE TicketID=@id";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlSalida, conn))
            {
                cmd.Parameters.AddWithValue("@m", minutos);
                cmd.Parameters.AddWithValue("@id", ticketID);
                cmd.ExecuteNonQuery();
            }

            string sqlEspacio2 = "UPDATE Espacios2 SET Estado='Libre' WHERE EspacioID=@id";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlEspacio2, conn))
            {
                cmd.Parameters.AddWithValue("@id", espacioID);
                cmd.ExecuteNonQuery();
            }

            string sqlCobro = "INSERT INTO Cobros2 (TicketID, TotalCobrado, MetodoPago) VALUES (@tid, @total, 'Efectivo')";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlCobro, conn))
            {
                cmd.Parameters.AddWithValue("@tid", ticketID);
                cmd.Parameters.AddWithValue("@total", cobro);
                cmd.ExecuteNonQuery();
            }

            MessageBox.Show($"Salida registrada. Tiempo: {minutos} min. Total: RD$ {cobro}");
            txtPlaca.Clear();
            cargarVehiculos();
        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void button1_Click(object sender, EventArgs e)
        {
            new frmEspacios().Show();
        }

        private void button2_Click(object sender, EventArgs e)
        {
            new frmCobro().Show();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            new frmReportes().Show();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                if (dgvVehiculos.SelectedRows.Count == 0)
                { MessageBox.Show("Selecciona un vehículo"); return; }

                string placa = dgvVehiculos.SelectedRows[0].Cells["Placa"].Value.ToString();

                if (MessageBox.Show("¿Eliminar registro de " + placa + "?", "Confirmar",
                    MessageBoxButtons.YesNo) == DialogResult.Yes)
                {
                    string sql = "DELETE FROM Tickets2 WHERE Placa=@p AND FechaSalida IS NULL";
                    using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sql, conn))
                    {
                        cmd.Parameters.AddWithValue("@p", placa);
                        cmd.ExecuteNonQuery();
                    }

                    // Liberar el espacio también
                    string sqlEspacio = @"UPDATE Espacios2 SET Estado='Libre' 
                              WHERE EspacioID = (
                              SELECT TOP 1 EspacioID FROM Tickets2 
                              WHERE Placa=@p ORDER BY FechaEntrada DESC)";
                    using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
                    using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlEspacio, conn))
                    {
                        cmd.Parameters.AddWithValue("@p", placa);
                        cmd.ExecuteNonQuery();
                    }

                    MessageBox.Show("Registro eliminado");
                    cargarVehiculos();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message);
            }
        }
    }
}