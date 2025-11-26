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
    public partial class frmIngreso : Form
    {
        private DataTable dtDetalle = new DataTable(); //Tabla para almacenar detalle de Ingreso
        public frmIngreso()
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
            dgvListado.Columns[1].HeaderText = "ID";
            dgvListado.Columns[1].Width = 100;
            //Columna Tipo de Persona
            dgvListado.Columns[2].HeaderText = "ID_USUARIO";
            dgvListado.Columns[2].Width = 100;
            //Columna Nombre
            dgvListado.Columns[3].HeaderText = "USUARIO";
            dgvListado.Columns[3].Width = 150;
            //Columna Tipo de Documento
            dgvListado.Columns[4].HeaderText = "PROVEEDOR";
            dgvListado.Columns[4].Width = 100;
            //Columna Número de Documento
            dgvListado.Columns[5].HeaderText = "TIPO DE COMPROBANTE";
            dgvListado.Columns[5].Width = 100;
            //Columna Dirección
            dgvListado.Columns[6].HeaderText = "SERIE";
            dgvListado.Columns[6].Width = 200;
            //Columna Telefono
            dgvListado.Columns[7].HeaderText = "NÚMERO";
            dgvListado.Columns[7].Width = 100;
            //Columna Email
            dgvListado.Columns[8].HeaderText = "FECHA";
            dgvListado.Columns[8].Width = 150;
            //Columna Impuesto
            dgvListado.Columns[9].HeaderText = "IMPUESTO";
            dgvListado.Columns[9].Width = 150;
            //Columna Total
            dgvListado.Columns[10].HeaderText = "TOTAL";
            dgvListado.Columns[10].Width = 150;
            //Columna Estado
            dgvListado.Columns[11].HeaderText = "ESTADO";
            dgvListado.Columns[11].Width = 80;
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
            
            //txtNombre.Text = string.Empty;
            //txtNumeroDocumento.Text = string.Empty;
            //txtDireccion.Text = string.Empty;
            //txtTelefono.Text = string.Empty;
            //txtEmail.Text = string.Empty;


            //cbotipodocumento.selectedindex = 0;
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
            /*if (txtNombre.Text == string.Empty)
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
            }*/
            return OK;
        }
        private void Listar()
        {
            
            try
            {
                dgvListado.DataSource = NIngreso.Listar();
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
                dgvListado.DataSource = NIngreso.Buscar(txtBuscar.Text);
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }

        private void CrearTablaDetalle()
        {
            //Crea una nueva tabla para almacenar los detalles del ingreso
            //Genero las columnas de la tabla
            this.dtDetalle.Columns.Add("idarticulo", System.Type.GetType("System.Int32"));
            this.dtDetalle.Columns.Add("codigo", System.Type.GetType("System.String"));
            this.dtDetalle.Columns.Add("articulo", System.Type.GetType("System.String"));
            this.dtDetalle.Columns.Add("cantidad", System.Type.GetType("System.Int32"));
            this.dtDetalle.Columns.Add("precio", System.Type.GetType("System.Decimal"));
            this.dtDetalle.Columns.Add("importe", System.Type.GetType("System.Decimal"));

            dgvDetalle.DataSource = this.dtDetalle; //Asigna la tabla al DataGridView

            //fomenta al DataGridView
            dgvDetalle.Columns[0].Visible = false; //Oculta la columna idarticulo
            dgvDetalle.Columns[1].Width = 100; //Ancho de la columna codigo
            dgvDetalle.Columns[1].HeaderText = "CODIGO"; //Tiyulo de la columna código
            dgvDetalle.Columns[2].Width = 250; //Ancho de la columna artículo
            dgvDetalle.Columns[2].HeaderText = "ARTICULO"; //Titulo de la columna articulo
            dgvDetalle.Columns[3].Width = 80; //Ancho de la columna cantidad
            dgvDetalle.Columns[3].HeaderText = "CANTIDAD"; //Titulo de la columna cantidad
            dgvDetalle.Columns[4].Width = 80; //Ancho de la columna precio
            dgvDetalle.Columns[4].HeaderText = "PRECIO"; //Titulo de la columna precio
            dgvDetalle.Columns[5].Width = 80; //Ancho de la columna importe
            dgvDetalle.Columns[5].HeaderText = "IMPORTE"; //Titulo de la columna importe

            //Columnas de solo lectura
            dgvDetalle.Columns[1].ReadOnly = true; //Columna Codigo
            dgvDetalle.Columns[2].ReadOnly = true; //Columna Articulo
            dgvDetalle.Columns[3].ReadOnly = true; //Columna Importe
        }

        private void frmIngreso_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.CrearTablaDetalle();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private void btnBuscarProveedor_Click(object sender, EventArgs e)
        {
            //Nueva instancia del formulario de proveedor
            frmVista_Proveedor vista = new frmVista_Proveedor();
            vista.ShowDialog(); //Mustra el formulario de proveedor como dialogo
            txtIdProveedor.Text = Variables.IdProveedor.ToString(); //Asigna el id del proveedor seleccionado
            txtNombreProveedor.Text = Variables.NombreProveedor; //Asigna el nombre del proveedor seleccionado al textBox
        }
    }
}
