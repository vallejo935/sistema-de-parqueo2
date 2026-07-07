using System;
using System.Windows.Forms;
using Microsoft.Data.SqlClient;
using sistema_de_parqueo2.Datos;

namespace sistema_de_parqueo2.Presentacion
{
    public partial class frmReportes : Form
    {
        public frmReportes()
        {
            InitializeComponent();
        }

        private void btnGenerar_Click(object sender, EventArgs e)
        {
            string sqlTotal = @"SELECT ISNULL(SUM(TotalCobrado),0) 
                                FROM Cobros2 
                                WHERE CAST(FechaCobro AS DATE) = CAST(GETDATE() AS DATE)";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlTotal, conn))
            {
                decimal total = (decimal)cmd.ExecuteScalar();
                lblTotal.Text = "Total del día: RD$ " + total.ToString("N2");
            }

            string sqlVehiculos = @"SELECT COUNT(*) FROM Tickets2 
                                    WHERE CAST(FechaEntrada AS DATE) = CAST(GETDATE() AS DATE)";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlVehiculos, conn))
            {
                int cantidad = (int)cmd.ExecuteScalar();
                lblVehiculos.Text = "Vehículos atendidos: " + cantidad;
            }

            string sqlDetalle = @"SELECT t.Placa, t.TipoVehiculo, t.FechaEntrada,
                                         t.FechaSalida, t.Minutos, c.TotalCobrado
                                  FROM Tickets2 t 
                                  LEFT JOIN Cobros c ON t.TicketID = c.TicketID
                                  WHERE CAST(t.FechaEntrada AS DATE) = CAST(GETDATE() AS DATE)
                                  ORDER BY t.FechaEntrada DESC";
            using (var conn = Conexion.Abrir())
            using (var cmd = new SqlCommand(sqlDetalle, conn))
            {
                var da = new SqlDataAdapter(cmd);
                var dt = new System.Data.DataTable();
                da.Fill(dt);
                dgvReporte.DataSource = dt;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {

        }

        private void lblTotal_Click(object sender, EventArgs e)
        {

        }

        private void btnGenerar_Click_1(object sender, EventArgs e)
        {
            string sqlTotal = @"SELECT ISNULL(SUM(TotalCobrado),0) 
                    FROM Cobros2 
                    WHERE CAST(FechaCobro AS DATE) = CAST(GETDATE() AS DATE)";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlTotal, conn))
            {
                decimal total = (decimal)cmd.ExecuteScalar();
                lblTotal.Text = "Total del día: RD$ " + total.ToString("N2");
            }

            string sqlVehiculos = @"SELECT COUNT(*) FROM Tickets2 
                        WHERE CAST(FechaEntrada AS DATE) = CAST(GETDATE() AS DATE)";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlVehiculos, conn))
            {
                int cantidad = (int)cmd.ExecuteScalar();
                lblVehiculos.Text = "Vehículos atendidos: " + cantidad;
            }

            string sqlDetalle = @"SELECT t.Placa, t.TipoVehiculo, t.FechaEntrada,
                             t.FechaSalida, t.Minutos, c.TotalCobrado
                      FROM Tickets2 t 
                      LEFT JOIN Cobros2 c ON t.TicketID = c.TicketID
                      WHERE CAST(t.FechaEntrada AS DATE) = CAST(GETDATE() AS DATE)
                      ORDER BY t.FechaEntrada DESC";
            using (var conn = sistema_de_parqueo2.Datos.Conexion.Abrir())
            using (var cmd = new Microsoft.Data.SqlClient.SqlCommand(sqlDetalle, conn))
            {
                var da = new Microsoft.Data.SqlClient.SqlDataAdapter(cmd);
                var dt = new System.Data.DataTable();
                da.Fill(dt);
                dgvReporte.DataSource = dt;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            
        }

        private void dgvReporte_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }
    }
}