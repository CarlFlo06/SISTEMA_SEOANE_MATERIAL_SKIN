using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Sistema.Negocio;
using System.Windows.Forms;

namespace Sistema.Presentación.Formularios
{
    public partial class frmCategoria : Form
    {
        //declaro variable nombreAnt
        //-> a nivel de formulario
        private string NombreAnt;
        public frmCategoria()
        {
            InitializeComponent();
            //Columna Seleccionar
            dgvListado.Columns[0].Visible = false;
            //dgvListado.Columns[1].Visible = false;
        }
        public void Formato()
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
            txtId.Clear();
            txtNombre.Clear();
            txtDescripcion.Clear();
            errorIcono.Clear();
            btnInsertar.Visible = true;

            dgvListado.Columns[0].Visible = false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
        }
        private void Listar()
        {
            try
            {
                dgvListado.DataSource = NCategoria.Listar();
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }

        private void frmCategoria_Load(object sender, EventArgs e)
        {
            this.Listar();
        }
        private void btnInsertar_Click(object sender, EventArgs e)
        {
            try
            {
                string Rpta = "";
                if (txtNombre.Text == string.Empty)
                {
                    this.MensajeError("Faltan ingresar datos, " + "seran remarcados");
                    errorIcono.SetError(txtNombre, "Ingrese un Nombre");
                }
                else
                {
                    Rpta = NCategoria.Insertar(txtNombre.Text.Trim(), txtDescripcion.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se registro la categoria con exito");
                        this.Limpiar();
                        //Actualiza la tabla
                        this.Listar();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            try
            {
                //Origen de Datos desde NCategoria
                dgvListado.DataSource = NCategoria.Buscar(txtBuscar.Text);
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }

        private void dgvListado_DoubleClick(object sender, EventArgs e)
        {
            //Viene la magia
            try
            {
                this.Limpiar();
                btnActualizar.Visible = true;
                btnInsertar.Visible = false;

                txtId.Text = Convert.ToString(dgvListado.CurrentRow.Cells["ID"].Value);
                txtNombre.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                this.NombreAnt = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Descripcion"].Value);
                //Vaya al tabMantenimiento
                tabGeneral.SelectedIndex = 1;
            }
            catch (Exception)
            {
                MensajeError("Selecciona la celda nombre");
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            // | alt + 124
            try
            {
                string Rpta = "";
                if (txtNombre.Text == string.Empty || txtId.Text == string.Empty)
                {
                    this.MensajeError("Faltan ingresar datos, " + "seran trmarcados");
                    errorIcono.SetError(txtNombre, "Ingrese un Nombre");
                }
                else
                {
                    Rpta = NCategoria.Actualizar(Convert.ToInt32(txtId.Text), this.NombreAnt, txtNombre.Text.Trim(), txtDescripcion.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se actualizo la categoria con exito");
                        this.Limpiar();
                        this.Listar();
                    }
                }

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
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
            if (e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkEliminar = (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];

                chkEliminar.Value = !Convert.ToBoolean(chkEliminar.Value);
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            try
            {
                //Captura la respuesta de Ella -> MessdageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas eliminarme : ", "No eres tu, soy yo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";
                    //Recorrido de toda la tabla dgvListado
                    foreach(DataGridViewRow row in dgvListado.Rows)
                    {
                        //Pregunto si mi columnaa eliminar "chkSeleccionar" [0] esten marcados
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            Codigo = Convert.ToInt32 (row.Cells[1].Value);
                            Rpta = NCategoria.Eliminar(Codigo);
                            //Si es correcto va a la capa datos en DCategoria y usa la Clase(Metodo) Eliminar
                            if (Rpta.Equals("OK")){
                                this.MensajeOk("Se elimino el registro : " + Convert.ToString(row.Cells[2].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    //Se actualiza la tabla
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.Message + " - " + ex.StackTrace);
                }
            }
            chkSeleccionar.Checked = false;
        }
        private void btnActivar_Click(object sender, EventArgs e)
        {
            //Vamos Activarnos
            try
            {
                //Captura la respuesta de Ella -> MessdageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas activarme : ", "No eres tu, soy yo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";
                    //Recorrido de toda la tabla dgvListado
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Pregunto si mi columnaa eliminar "chkSeleccionar" [0] esten marcados
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NCategoria.Activar(Codigo);
                            //Si es correcto va a la capa datos en DCategoria y usa la Clase(Metodo) Eliminar
                            if (Rpta.Equals("OK"))
                            {
                                this.MensajeOk("Se activo el registro : " + Convert.ToString(row.Cells[2].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    //Se actualiza la tabla
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.Message + " - " + ex.StackTrace);
                }
            }
            chkSeleccionar.Checked = false;
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            //Vamos Activarnos
            try
            {
                //Captura la respuesta de Ella -> MessdageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas desactivarme : ", "No eres tu, soy yo", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
                if (Opcion == DialogResult.OK)
                {
                    int Codigo;
                    string Rpta = "";
                    //Recorrido de toda la tabla dgvListado
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Pregunto si mi columnaa eliminar "chkSeleccionar" [0] esten marcados
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NCategoria.Desactivar(Codigo);
                            //Si es correcto va a la capa datos en DCategoria y usa la Clase(Metodo) Eliminar
                            if (Rpta.Equals("OK"))
                            {
                                this.MensajeOk("Se desactivo el registro : " + Convert.ToString(row.Cells[2].Value));
                            }
                            else
                            {
                                this.MensajeError(Rpta);
                            }
                        }
                    }
                    //Se actualiza la tabla
                    this.Listar();
                }
            }
            catch (Exception ex)
            {
                {
                    MessageBox.Show(ex.Message + " - " + ex.StackTrace);
                }
            }
            chkSeleccionar.Checked = false;
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar();
            tabGeneral.SelectedIndex = 0;
        }
    }
}
