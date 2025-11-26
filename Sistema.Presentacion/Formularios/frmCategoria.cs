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
    public partial class frmCategoria : Form
    {
        //declaro variable nombreAnt
        //-> a nivel de formulario
        private string nombreAnt;
        public frmCategoria()
        {
            InitializeComponent();
        }
        // Inicio de Metodos
        private void Formato()
        {
            //Columna Seleccionar
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[0].HeaderText = "SELECCIONAR";
            //Columna ID
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[1].HeaderText = "ID";
            //Columna Nombre
            dgvListado.Columns[2].HeaderText = "NOMBRE";
            //Columna Descripción
            dgvListado.Columns[3].HeaderText = "DESCRIPCIÓN";
            dgvListado.Columns[3].Width = 280;
            //Columna Estado
            dgvListado.Columns[4].HeaderText = "ESTADO";
        }
        private void Listar()
        {
            try
            {
                //Carga los datos en la grilla
                dgvListado.DataSource = NCategoria.Listar();
                //Cuenta los registros y muetra en lblTotal
                //lblTotal.Text = "Cantidad de Registros :" + Convert.ToString(dgvListado.Rows.Count);
                lblTotal.Text = "Cantidad de Registros :" + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void Limpiar()
        {
            //Limpiar Cajas de Texto
            txtBuscar.Clear();
            txtNombre.Clear();
            txtId.Clear();
            txtDescripcion.Clear();

            //Muestra el boton Insertar
            btnInsertar.Visible = true;
            //Ocultael boton Actualizar
            btnActualizar.Visible = false;
            errorIcono.Clear();

            dgvListado.Columns[0].Visible = false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
        }
        private void MensajeError(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Sistema de ventas Seoane", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void MensajeOk(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Sistema de ventas Seoane", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void Buscar()
        {
            /*string busqueda = txtBuscar.Text.Trim();

            if (string.IsNullOrEmpty(busqueda))
            {
                MessageBox.Show("Por favor ingrese un término válido para buscar.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            
            //DataTable resultados = NCategoria.Buscar(busqueda);

            if (NCategoria.Buscar(txtBuscar.Text).Rows.Count == 0)
            {
                MessageBox.Show("No se encontraron resultados.", "Sin resultados", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }*/


            try
            {
                dgvListado.DataSource = NCategoria.Buscar(txtBuscar.Text);
                //lblTotal.Text = "Cantidad de Registros :" + Convert.ToString(dgvListado.Rows.Count);
                lblTotal.Text = "Cantidad de Registros :" + dgvListado.Rows.Count;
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
                            Rpta = NCategoria.Activar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se activo el registro :" + Convert.ToString(row.Cells[2].Value));
                                chkSeleccionar.Checked = false;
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
                            Rpta = NCategoria.Desactivar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se desactivo el registro :" + Convert.ToString(row.Cells[2].Value));
                                chkSeleccionar.Checked = false;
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
                            Rpta = NCategoria.Eliminar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se elimino el registro :" + Convert.ToString(row.Cells[2].Value));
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
        }
        private void Insertar()
        {
            try
            {
                string Rpta = "";
                if (txtNombre.Text == string.Empty)
                {
                    this.MensajeError("Falta ingresar algunos datos, seran remarcados");
                    errorIcono.SetError(txtNombre, "Ingrese un Nombre");
                }
                else
                {
                    Rpta = NCategoria.Insertar(txtNombre.Text.Trim(), txtDescripcion.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se inserto el registro de forma correcta");
                        this.Limpiar();
                        //Actualizar la grilla con los nuevos datos
                        this.Listar();
                    }
                    else
                    {
                        this.MensajeError(Rpta);
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void Actualizar()
        {
            // || alt+124
            string Rpta = "";
            if (txtNombre.Text == string.Empty || txtId.Text == string.Empty)
            {
                this.MensajeError("Falta ingresar datos, seran remarcados");
                errorIcono.SetError(txtNombre, "Ingrese un Nombre");
            }
            else
            {
                Rpta = NCategoria.Actualizar(Convert.ToInt32(txtId.Text), this.nombreAnt, txtNombre.Text.Trim(), txtDescripcion.Text.Trim());
                if (Rpta.Equals("OK"))
                {
                    this.MensajeOk("Se Actualizo el registro de forma correcta");
                    this.Limpiar();
                    this.Listar();
                }
                else
                {
                    this.MensajeError(Rpta);
                }
            }
        }
        //Final de Metodos

        private void frmCategoria_Load(object sender, EventArgs e)
        {
            //El evento LOAD iniciara con Listar()
            this.Listar();
            //this.btnActualizar.Visible = false;
        }
        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }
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
        /*private void dgvListado_DoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            //Limpiar las cajas de texto
            this.Limpiar();
            //Mostramos el boton actualizar
            btnActualizar.Visible = true;
            btnInsertar.Visible = false;
            txtId.Text = Convert.ToString(dgvListado.CurrentRow.Cells["ID"].Value);
            txtNombre.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
            this.nombreAnt = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
            txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Descripcion"].Value);
            //Visualizo de manera automatica el tapPage Mantenimiento
            tabGeneral.SelectedIndex = 1;

        }*/
        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            //El check Seleccionar esta ACTIVO
            //Esta columna corresponde a Seleccionar
            if (chkSeleccionar.Checked)
            {
                dgvListado.Columns[0].Visible = true;
                btnActivar.Visible = true;
                btnDesactivar.Visible = true;
                btnEliminar.Visible = true;
            }
            else
            {
                //El check Seleccioanr esta INACTIVO
                dgvListado.Columns[0].Visible = false;
                btnActivar.Visible = false;
                btnDesactivar.Visible = false;
                btnEliminar.Visible = false;
            }
        }
        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //Limpiar las cajas de texto
                this.Limpiar();
                //Mostramos el boton actualizar
                btnActualizar.Visible = true;
                btnInsertar.Visible = false;
                txtId.Text = Convert.ToString(dgvListado.CurrentRow.Cells["ID"].Value);
                txtNombre.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                this.nombreAnt = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Descripcion"].Value);
                //Visualizo de manera automatica el tapPage Mantenimiento
                tabGeneral.SelectedIndex = 1;
            }
            catch (Exception)
            {
                MessageBox.Show("Seleccionar desde la celda Nombre");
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
    }
}
