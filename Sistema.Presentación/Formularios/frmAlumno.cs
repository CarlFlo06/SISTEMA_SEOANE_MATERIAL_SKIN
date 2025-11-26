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
    public partial class frmAlumno : Form
    {
        //declaro variable nombreAnt
        //-> a nivel de formulario
        private string NombreAnt;
        
        public frmAlumno()
        {
            InitializeComponent();
        }
        //Inicio Metodos
        private void MensajeOk(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Titulo - Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void MensajeError(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Titulo - Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        private void Formato()
        {
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[0].HeaderText = "Seleccionar";
            dgvListado.Columns[0].Width = 100;
            //Columna IdArtículo
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[1].HeaderText = "ID";
            dgvListado.Columns[1].Width = 50;
        }
        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPaterno.Clear();
            txtMaterno.Clear();
            txtEdad.Clear();
            errorIcono.Clear();
            btnActualizar.Visible = false;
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
                dgvListado.DataSource = NAlumno.Listar();
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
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
                dgvListado.DataSource = NAlumno.Buscar(txtBuscar.Text);
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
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
                    this.MensajeError("Faltan ingresar datos, " + "seran remarcados");
                    errorIcono.SetError(txtNombre, "Ingrese un Nombre");
                }
                else
                {
                    Rpta = NAlumno.Insertar(txtPaterno.Text.Trim(), txtMaterno.Text.Trim(), txtNombre.Text.Trim(), Convert.ToInt32(txtEdad.Text));
                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se registro el alumno con exito");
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
        private void Actualizar()
        {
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
                    Rpta = NAlumno.Actualizar(Convert.ToInt32(txtId.Text), txtPaterno.Text.Trim(), txtMaterno.Text.Trim(), this.NombreAnt, txtNombre.Text.Trim(), Convert.ToInt32(txtEdad.Text));
                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se actualizo el nombre con exito");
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
        private void Eliminar()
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
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Pregunto si mi columnaa eliminar "chkSeleccionar" [0] esten marcados
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Rpta = NAlumno.Eliminar(Codigo);
                            //Si es correcto va a la capa datos en DAlumno y usa la Clase(Metodo) Eliminar
                            if (Rpta.Equals("OK"))
                            {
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
        private void Activar()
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
                            Rpta = NAlumno.Activar(Codigo);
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
        private void Desactivar()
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
                            Rpta = NAlumno.Desactivar(Codigo);
                            //Si es correcto va a la capa datos en DAlumno y usa la Clase(Metodo) Eliminar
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
        //Final Metodos
        private void frmAlumno_Load(object sender, EventArgs e)
        {
            this.Listar();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            this.Actualizar();
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            this.Insertar();
        }

        private void btnEliminar_Click(object sender, EventArgs e)
        {
            this.Eliminar();
        }

        private void btnActivar_Click(object sender, EventArgs e)
        {
            this.Activar();
        }

        private void btnDesactivar_Click(object sender, EventArgs e)
        {
            this.Desactivar();
        }

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkEliminar = (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];

                chkEliminar.Value = !Convert.ToBoolean(chkEliminar.Value);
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar();
            tabGeneral.SelectedIndex = 0;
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
                txtPaterno.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Paterno"].Value);
                txtMaterno.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Materno"].Value);
                this.NombreAnt = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                txtNombre.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                
                txtEdad.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Edad"].Value);
                //Visualizo de manera automatica el tapPage Mantenimiento
                tabGeneral.SelectedIndex = 1;
            }
            catch (Exception)
            {
                MessageBox.Show("Seleccionar desde la celda Nombre");
            }
        }
    }
}
