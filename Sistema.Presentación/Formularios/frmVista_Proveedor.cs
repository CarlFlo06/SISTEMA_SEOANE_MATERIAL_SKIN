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
    public partial class frmVista_Proveedor : Form
    {
        public frmVista_Proveedor()
        {
            InitializeComponent();
        }
        public void Formato()
        {
            //Columna Seleccionar
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[0].HeaderText = "SELECCIONAR";
            dgvListado.Columns[0].Width = 100;
            //Columna IdUsuario
            dgvListado.Columns[1].Visible = true;
            dgvListado.Columns[1].HeaderText = "PROVEEDOR_ID";
            dgvListado.Columns[1].Width = 100;
            //Columna Tipo de Persona
            dgvListado.Columns[2].HeaderText = "TIPO PERSONA";
            dgvListado.Columns[2].Width = 100;
            //Columna Nombre
            dgvListado.Columns[3].HeaderText = "NOMBRE";
            dgvListado.Columns[3].Width = 150;
            //Columna Tipo de Documento
            dgvListado.Columns[4].HeaderText = "TIPO DOC";
            dgvListado.Columns[4].Width = 100;
            //Columna Número de Documento
            dgvListado.Columns[5].HeaderText = "NÚMERO DOC";
            dgvListado.Columns[5].Width = 100;
            //Columna Dirección
            dgvListado.Columns[6].HeaderText = "DIRECCIÓN";
            dgvListado.Columns[6].Width = 200;
            //Columna Telefono
            dgvListado.Columns[7].HeaderText = "TELEFONO";
            dgvListado.Columns[7].Width = 100;
            //Columna Email
            dgvListado.Columns[8].HeaderText = "EMAIL";
            dgvListado.Columns[8].Width = 150;
            //Columna Estado
            //dgvListado.Columns[9].HeaderText = "ESTADO";
            //dgvListado.Columns[9].Width = 80;
        }
        private void MensajeOk(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Titulo - Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void MensajeError(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Titulo - Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void Limpiar()
        {
           
        }
        /*private bool ValidarTexto()
        {
           
        }*/
        private void Listar()
        {
            
            try
            {
                dgvListado.DataSource = NPersona.ListarProveedores();
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                //this.Formato();
                foreach (DataGridViewRow row in dgvListado.Rows)
                {
                    // Evita la fila nueva (si está habilitada)
                    if (!row.IsNewRow)
                    {
                        foreach (DataGridViewCell cell in row.Cells)
                        {
                            if (cell.Value != null && cell.Value is string)
                            {
                                cell.Value = cell.Value.ToString().ToUpper();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void Buscar()
        {
            try
            {
                //Origen de Datos desde NArticulo
                dgvListado.DataSource = NPersona.BuscarProveedores(txtBuscar.Text);
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void frmVista_Proveedor_Load(object sender, EventArgs e)
        {
            this.Listar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            Variables.IdProveedor = Convert.ToInt32(dgvListado.CurrentRow.Cells["ID"].Value);
            Variables.NombreProveedor = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
            this.Close(); // Cierra el formulario
        }
    }
}
