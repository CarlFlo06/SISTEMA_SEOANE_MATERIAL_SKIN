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

namespace Sistema.Presentacion.Formularios
{
    public partial class frmUsuario : Form
    {
        private string EmailAnt = "";
        public frmUsuario()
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
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[1].HeaderText = "ID";
            dgvListado.Columns[1].Width = 50;
            //Columna IdRol
            dgvListado.Columns[2].Visible = false;
            dgvListado.Columns[2].HeaderText = "IDROL";
            dgvListado.Columns[2].Width = 50;
            //Columna Rol de Usuario
            dgvListado.Columns[3].HeaderText = "ROL DE USUARIO";
            dgvListado.Columns[3].Width = 100;
            //Columna Nombre
            dgvListado.Columns[4].HeaderText = "NOMBRE";
            dgvListado.Columns[4].Width = 150;
            //Columna Tipo de Documento
            dgvListado.Columns[5].HeaderText = "TIPO DOC";
            dgvListado.Columns[5].Width = 100;
            //Columna Número de Documento
            dgvListado.Columns[6].HeaderText = "NÚMERO DOC";
            dgvListado.Columns[6].Width = 100;
            //Columna Dirección
            dgvListado.Columns[7].HeaderText = "DIRECCIÓN";
            dgvListado.Columns[7].Width = 200;
            //Columna Telefono
            dgvListado.Columns[8].HeaderText = "TELEFONO";
            dgvListado.Columns[8].Width = 100;
            //Columna Email
            dgvListado.Columns[9].HeaderText = "EMAIL";
            dgvListado.Columns[9].Width = 150;
            //Columna Estado
            dgvListado.Columns[10].HeaderText = "ESTADO";
            dgvListado.Columns[10].Width = 80;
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
            txtClave.Text = string.Empty;
            cboRol.SelectedIndex = 0; //Selecciona el primer elemento
            cboTipoDocumento.SelectedIndex = 0;
            errorIcono.Clear();

            btnInsertar.Visible = true;
            btnActualizar.Visible = false;

            dgvListado.Columns[0].Visible = false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
            chkSeleccionar.Checked = false;
        }
        private bool ValidarTexto()
        {
            //Limpiar mi control errorIcono
            errorIcono.Clear();
            //Declaro mi variable BOOLEANO OK - FALSO POSITIVO
            bool OK = true;
            /*if (cboRol.Text == string.Empty || cboRol.SelectedIndex == 0)
            {
                OK = false;
                errorIcono.SetError(cboRol, "Selecciona un rol");
            }*/
            if (cboRol.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(cboRol, "Selecciona un rol");
            }
            if (txtNombre.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNombre, "Ingrese nombre");
            }
            /*if (txtNombre.Text.Any(c => char.IsLower(c)))
            {
                MessageBox.Show("El texto debe estar en mayúsculas.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }*/
            /*if (txtTipoDocumento.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtTipoDocumento, "Ingrese tipo de documento");
            }*/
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
            /*if (txtClave.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtClave, "Ingrese su clave");
            }*/
            return OK;
        }
        private void CargaRol()
        {
            cboRol.DataSource = NRol.Listar();
            cboRol.ValueMember = "idrol";
            cboRol.DisplayMember = "nombre";
        }
        private void Listar()
        {
            cboRol.SelectedIndex = 0;
            cboTipoDocumento.SelectedIndex = 0;
            try
            {
                dgvListado.DataSource = NUsuario.Listar();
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
                dgvListado.DataSource = NUsuario.Buscar(txtBuscar.Text);
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void Activar()
        {
            try
            {
                //Resultado de MessageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas activar el(los) los registros :", "Sistema Seoane", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                //Si la opcion es OK
                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";

                    //Recorro todo el grid con FOREACH
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Recorrer todos los registros que esten marcados Chechek Cells[0] = Seleccionar
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            //Cells[1] = Columna ID
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NUsuario.Activar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se activo el registro :" + Convert.ToString(row.Cells[3].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    //Al final actualizo la grilla
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
            chkSeleccionar.Checked = false;
        }

        private void Desactivar()
        {
            try
            {
                //Resultado de MessageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas desactivar el(los) los registros :", "Sistema Seoane", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                //Si la opcion es OK
                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";

                    //Recorro todo el grid con FOREACH
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Recorrer todos los registros que esten marcados Chechek Cells[0] = Seleccionar
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            //Cells[1] = Columna ID
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NUsuario.Desactivar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se desactivo el registro :" + Convert.ToString(row.Cells[3].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    //Al final actualizo la grilla
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
            chkSeleccionar.Checked = false;
        }
        private void Eliminar()
        {
            try
            {
                //Resultado de MessageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas eliminar los registros :", "Sistema Seoane", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                //Si la opcion es OK
                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";

                    //Recorro todo el grid con FOREACH
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Recorrer todos los registros que esten marcados Chechek Cells[0] = Seleccionar
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            //Cells[1] = Columna ID
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NUsuario.Eliminar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se elimino el registro :" + Convert.ToString(row.Cells[3].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    //Al final actualizo la grilla
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
            chkSeleccionar.Checked = false;
        }
        private void Insertar()
        {
            if (ValidarTexto())
            {
                try
                {
                    string Rpta = "";
                    Rpta = NUsuario.Insertar(Convert.ToInt32(cboRol.SelectedValue), txtNombre.Text.Trim(), cboTipoDocumento.Text.Trim() /*txtTipoDocumento.Text.Trim()*/, txtNumeroDocumento.Text.Trim(), txtDireccion.Text, txtTelefono.Text.Trim(), txtEmail.Text.Trim(), txtClave.Text.Trim());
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
        private void Actualizar()
        {
            if (ValidarTexto())
            {
                try
                {
                    string Rpta = "";
                    Rpta = NUsuario.Actualizar(Convert.ToInt32(txtId.Text.Trim()), Convert.ToInt32(cboRol.SelectedValue), txtNombre.Text.Trim(), cboTipoDocumento.Text.Trim() /*txtTipoDocumento.Text.Trim()*/, txtNumeroDocumento.Text.Trim(), txtDireccion.Text, txtTelefono.Text.Trim(), this.EmailAnt, txtEmail.Text.Trim(), txtClave.Text.Trim());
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

        // Final Metodos
        private void btnActivar_Click(object sender, EventArgs e)
        {
            this.Activar();
        }
        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            this.Desactivar();
        }
        private void btnEliminar_Click(object sender, EventArgs e)
        {
            this.Eliminar();
        }
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            this.Insertar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            this.Actualizar();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar();
            tabGeneral.SelectedIndex = 0;
        }

        private void frmUsuario_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.CargaRol();
        }

        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            //Pregunto si el checkbox esta seleccionado
            if (chkSeleccionar.Checked)
            {
                dgvListado.Columns[0].Visible = true;
                btnActivar.Visible = true;
                btnDesactivar.Visible = true;
                btnEliminar.Visible = true;
            }
            else
            {
                dgvListado.Columns[0].Visible = false;
                btnActivar.Visible = false;
                btnDesactivar.Visible = false;
                btnEliminar.Visible = false;
            }
        }

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["SELECCIONAR"].Index)
            {
                DataGridViewCheckBoxCell chkEliminar =
                    (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["SELECCIONAR"];

                chkEliminar.Value = !Convert.ToBoolean(chkEliminar.Value);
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
                //Seleccione el combo
                cboRol.SelectedValue = dgvListado.CurrentRow.Cells["idrol"].Value.ToString();
                txtNombre.Text = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                cboTipoDocumento.Text = dgvListado.CurrentRow.Cells["Tipo_Documento"].Value.ToString();
                txtNumeroDocumento.Text = dgvListado.CurrentRow.Cells["Num_Documento"].Value.ToString();
                txtDireccion.Text = dgvListado.CurrentRow.Cells["Direccion"].Value.ToString();
                txtTelefono.Text = dgvListado.CurrentRow.Cells["Telefono"].Value.ToString();
                this.EmailAnt = dgvListado.CurrentRow.Cells["Email"].Value.ToString();
                txtEmail.Text = dgvListado.CurrentRow.Cells["Email"].Value.ToString();
                tabGeneral.SelectedIndex = 1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Seleccione desde la celda nombre: " + "| ERROR: " + ex.Message);
            }
        }
        private void txtNombre_TextChanged(object sender, EventArgs e)
        {
            txtNombre.CharacterCasing = CharacterCasing.Upper;
        }

        private void txtDireccion_TextChanged(object sender, EventArgs e)
        {
            txtDireccion.CharacterCasing = CharacterCasing.Upper;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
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
