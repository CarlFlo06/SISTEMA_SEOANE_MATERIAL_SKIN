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
    public partial class frmProveedores : Form
    {
        private string NombreAnt;
        public frmProveedores()
        {
            InitializeComponent();
        }
        // Inicio Metodos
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
            /**cboRol.SelectedIndex = 0;
            txtId.Clear();
            txtNombre.Clear();
            txtNumeroDocumento.Clear();
            txtDireccion.Clear();
            txtTelefono.Clear();
            txtEmail.Clear();
            txtClave.Clear();
            txtEmail.Clear();*/
            txtNombre.Text = string.Empty;
            txtNumeroDocumento.Text = string.Empty;
            txtDireccion.Text = string.Empty;
            txtTelefono.Text = string.Empty;
            txtEmail.Text = string.Empty;
      
            
            cboTipoDocumento.SelectedIndex = 0;
            errorIcono.Clear();

            btnInsertar.Visible = true;
            btnActualizar.Visible = false;

            dgvListado.Columns[0].Visible = false;
            btnEliminar.Visible = false;
            chkSeleccionar.Checked = false;
        }
        private bool ValidarTexto()
        {
            //Limpiar mi control errorIcono
            errorIcono.Clear();
            //Declaro mi variable BOOLEANO OK - FALSO POSITIVO
            bool OK = true;
            if (txtNombre.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNombre, "Ingrese nombre");
            }
            if (cboTipoDocumento.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(cboTipoDocumento, "Ingrese tipo de documento");
            }
            if (txtNumeroDocumento.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNumeroDocumento, "Ingrese número de documento");
            }
            if (txtDireccion.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtDireccion, "Ingrese dirección");
            }
            if (txtTelefono.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtTelefono, "Ingrese telefono");
            }
            if (txtEmail.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtEmail, "Ingrese su Email");
            }
            return OK;
        }
        private void Listar()
        {
            cboTipoDocumento.SelectedIndex = 0;
            try
            {
                dgvListado.DataSource = NPersona.ListarProveedores();
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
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
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }
        private void frmProveedores_Load(object sender, EventArgs e)
        {
            this.Listar();
        }
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (ValidarTexto())
            {
                try
                {
                    string Rpta = "";
                    Rpta = NPersona.Insertar("PROVEEDOR", txtNombre.Text.Trim(), cboTipoDocumento.Text.Trim(), txtNumeroDocumento.Text.Trim(), txtDireccion.Text, txtTelefono.Text.Trim(), txtEmail.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.Limpiar();
                        this.MensajeOk("Se inserto el registro de forma correcta");
                        //Guardamos la imagen = INICIO
                        //Validar si hay un nombre de imagen
                        //Guardamos la imagen = FIN

                        //Actualizar la grilla con los nuevos datos
                        this.Listar();
                    }
                    else
                    {
                        this.MensajeError(Rpta);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + " - " + ex.StackTrace);
                }
            }
            else //false -> Hay errores de validación
            {
                MensajeError("Faltan datos");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (ValidarTexto())
            {
                try
                {
                    string Rpta = "";
                    Rpta = NPersona.Actualizar(Convert.ToInt32(txtId.Text.Trim()), "PROVEEDOR", this.NombreAnt, txtNombre.Text.Trim(), cboTipoDocumento.Text.Trim(), txtNumeroDocumento.Text.Trim(), txtDireccion.Text, txtTelefono.Text.Trim(), txtEmail.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.Limpiar();
                        this.MensajeOk("Se actualizo el registro de forma correcta");
                        //Guardamos la imagen = INICIO
                        //Validar si hay un nombre de imagen
                        //Guardamos la imagen = FIN

                        //Actualizar la grilla con los nuevos datos
                        this.Listar();
                    }
                    else
                    {
                        this.MensajeError(Rpta);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message + " - " + ex.StackTrace);
                }
            }
            else
            {
                MensajeError("Faltan datos");
            }
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Limpiar();
                btnInsertar.Visible = false;
                btnActualizar.Visible = true;
                txtId.Text = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
                this.NombreAnt = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                txtNombre.Text = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                cboTipoDocumento.Text = dgvListado.CurrentRow.Cells["Tipo_Documento"].Value.ToString();
                txtNumeroDocumento.Text = dgvListado.CurrentRow.Cells["Num_Documento"].Value.ToString();
                txtDireccion.Text = dgvListado.CurrentRow.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = dgvListado.CurrentRow.Cells["Telefono"].Value.ToString();
                txtEmail.Text = dgvListado.CurrentRow.Cells["Email"].Value.ToString();
                tabGeneral.SelectedIndex = 1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Seleccione desde la celda nombre: " + "| ERROR: " + ex.Message);
            }
        }

        private void txtNumeroDocumento_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                //MessageBox.Show("Solo números", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                e.Handled = true;
                return;
            }
        }

        private void txtTelefono_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                //MessageBox.Show("Solo números", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                e.Handled = true;
                return;
            }
        }
    }
}
