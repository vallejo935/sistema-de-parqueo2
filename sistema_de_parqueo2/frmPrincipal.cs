using System;
using System.Windows.Forms;

namespace sistema_de_parqueo2.Presentacion
{
    public partial class frmPrincipal : Form
    {
        private Button btnControl;
        private Button btnEspacios;
        private Button btnCobros;
        private Button btnReportes;
        private Button btnSalir;

        public frmPrincipal()
        {
            InitializeComponent();
        }

        private void btnControl_Click(object sender, EventArgs e)
        {
            new frmControlAcceso().ShowDialog();
        }

        private void btnEspacios_Click(object sender, EventArgs e)
        {
            new frmEspacios().ShowDialog();
        }

        private void btnCobros_Click(object sender, EventArgs e)
        {
            new frmCobro().ShowDialog();
        }

        private void btnReportes_Click(object sender, EventArgs e)
        {
            new frmReportes().ShowDialog();
        }

        private void btnSalir_Click(object sender, EventArgs e)
        {
            Close();
        }

        private void InitializeComponent()
        {
            this.btnControl = new System.Windows.Forms.Button();
            this.btnEspacios = new System.Windows.Forms.Button();
            this.btnCobros = new System.Windows.Forms.Button();
            this.btnReportes = new System.Windows.Forms.Button();
            this.btnSalir = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // btnControl
            // 
            this.btnControl.BackColor = System.Drawing.Color.Azure;
            this.btnControl.Location = new System.Drawing.Point(179, 90);
            this.btnControl.Name = "btnControl";
            this.btnControl.Size = new System.Drawing.Size(152, 47);
            this.btnControl.TabIndex = 0;
            this.btnControl.Text = "Contro lAcceso";
            this.btnControl.UseVisualStyleBackColor = false;
            this.btnControl.Click += new System.EventHandler(this.button1_Click);
            // 
            // btnEspacios
            // 
            this.btnEspacios.BackColor = System.Drawing.Color.Azure;
            this.btnEspacios.Location = new System.Drawing.Point(179, 152);
            this.btnEspacios.Name = "btnEspacios";
            this.btnEspacios.Size = new System.Drawing.Size(152, 49);
            this.btnEspacios.TabIndex = 1;
            this.btnEspacios.Text = "Espacios";
            this.btnEspacios.UseVisualStyleBackColor = false;
            this.btnEspacios.Click += new System.EventHandler(this.button2_Click);
            // 
            // btnCobros
            // 
            this.btnCobros.BackColor = System.Drawing.Color.Azure;
            this.btnCobros.Location = new System.Drawing.Point(179, 216);
            this.btnCobros.Name = "btnCobros";
            this.btnCobros.Size = new System.Drawing.Size(152, 49);
            this.btnCobros.TabIndex = 2;
            this.btnCobros.Text = "Cobros";
            this.btnCobros.UseVisualStyleBackColor = false;
            this.btnCobros.Click += new System.EventHandler(this.button3_Click);
            // 
            // btnReportes
            // 
            this.btnReportes.BackColor = System.Drawing.Color.Azure;
            this.btnReportes.Location = new System.Drawing.Point(179, 293);
            this.btnReportes.Name = "btnReportes";
            this.btnReportes.Size = new System.Drawing.Size(152, 52);
            this.btnReportes.TabIndex = 3;
            this.btnReportes.Text = "Reportes";
            this.btnReportes.UseVisualStyleBackColor = false;
            this.btnReportes.Click += new System.EventHandler(this.button4_Click);
            // 
            // btnSalir
            // 
            this.btnSalir.BackColor = System.Drawing.Color.Azure;
            this.btnSalir.Location = new System.Drawing.Point(339, 386);
            this.btnSalir.Name = "btnSalir";
            this.btnSalir.Size = new System.Drawing.Size(127, 35);
            this.btnSalir.TabIndex = 4;
            this.btnSalir.Text = "Salir";
            this.btnSalir.UseVisualStyleBackColor = false;
            this.btnSalir.Click += new System.EventHandler(this.button5_Click);
            // 
            // frmPrincipal
            // 
            this.BackColor = System.Drawing.Color.SteelBlue;
            this.ClientSize = new System.Drawing.Size(541, 541);
            this.Controls.Add(this.btnSalir);
            this.Controls.Add(this.btnReportes);
            this.Controls.Add(this.btnCobros);
            this.Controls.Add(this.btnEspacios);
            this.Controls.Add(this.btnControl);
            this.Name = "frmPrincipal";
            this.ResumeLayout(false);

        }

        private void button1_Click(object sender, EventArgs e)
        {
            frmControlAcceso frm = new frmControlAcceso();
            frm.ShowDialog();
        }

        private void button4_Click(object sender, EventArgs e)
        {
            frmReportes frm = new frmReportes();
            frm.ShowDialog();
        }

        private void button3_Click(object sender, EventArgs e)
        {
            frmCobro frm = new frmCobro();
            frm.ShowDialog();

        }

        private void button2_Click(object sender, EventArgs e)
        {
            frmEspacios frm = new frmEspacios();
            frm.ShowDialog();
        }

        private void button5_Click(object sender, EventArgs e)
        {
            frmLogin login = new frmLogin();
            login.Show();
            this.Close();
        }
    }
}