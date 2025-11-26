using Sistema.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace Sistema.Presentación.Formularios
{
    public partial class frmRol : Form
    {
        public frmRol()
        {
            InitializeComponent();
        }
        public void Formato()
        {   
            //Columna ID
            dgvListado.Columns[0].Width = 100;
            dgvListado.Columns[0].HeaderText = "ID";
            //Columna Nombre
            dgvListado.Columns[1].Width = 200;
            dgvListado.Columns[1].HeaderText = "NOMBRE ROL";
            
        }

        private void Listar()
        {
            try
            {
                dgvListado.DataSource = NRol.Listar();
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }

        private void frmRol_Load(object sender, EventArgs e)
        {
            this.Listar();
        }
    }
}
