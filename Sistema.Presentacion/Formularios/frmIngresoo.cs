using MaterialSkin;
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
    public partial class frmIngresoo : MaterialSkin.Controls.MaterialForm
    {
        private DataTable dtDetalle = new DataTable();
        public frmIngresoo()
        {
            InitializeComponent();
            var materialSkinManager = MaterialSkinManager.Instance;
            materialSkinManager.AddFormToManage(this);
            materialSkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            materialSkinManager.ColorScheme = new ColorScheme(Primary.Blue700, Primary.Blue900, Primary.Blue900, Accent.Blue700, TextShade.WHITE);
        }

        private void frmIngresoo_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.CrearTablaDetalle();
        }

        private void mswCambiarModo_CheckedChanged(object sender, EventArgs e)
        {
            if (mswCambiarModo.Checked)
            {
                SkinManager.Theme = MaterialSkinManager.Themes.DARK;
                dgvArticulo.DefaultCellStyle.ForeColor = Color.Black;
                dgvListado.DefaultCellStyle.ForeColor = Color.Black;
                dgvDetalleIngreso.DefaultCellStyle.ForeColor = Color.Black;
                dgvDetalle.DefaultCellStyle.ForeColor = Color.Black;
            }
            else
            {
                SkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            }
            this.Refresh();
        }
        private void mrbVerde_CheckedChanged(object sender, EventArgs e)
        {
            if (mrbVerde.Checked)
            {
                MaterialSkinManager.Instance.ColorScheme = new ColorScheme(Primary.Green700, Primary.Green900, Primary.Green900, Accent.Blue700, TextShade.WHITE);

            }
        }
        public void Formato()
        {
            //Columna Seleccionar
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[0].HeaderText = "SELECCIONAR";
            dgvListado.Columns[0].Width = 100;
            //Columna IdUsuario
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[1].HeaderText = "ID";
            dgvListado.Columns[1].Width = 100;
            //Columna Tipo de Persona
            dgvListado.Columns[2].Visible = false;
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
            dgvListado.Columns[6].Width = 100;
            //Columna Telefono
            dgvListado.Columns[7].HeaderText = "NUMERO";
            dgvListado.Columns[7].Width = 100;
            //Columna Email
            dgvListado.Columns[8].HeaderText = "FECHA";
            dgvListado.Columns[8].Width = 100;

            dgvListado.Columns[9].HeaderText = "IMPUESTO";
            dgvListado.Columns[9].Width = 100;

            dgvListado.Columns[10].HeaderText = "TOTAL";
            dgvListado.Columns[10].Width = 100;
            //Columna Estado
            dgvListado.Columns[11].HeaderText = "ESTADO";
            dgvListado.Columns[11].Width = 80;

        }
        private void FormatoArticulo()
        {
            dgvArticulo.Columns[0].Visible = false; //IdArticulo
            dgvArticulo.Columns[1].Visible = false; //IdCategoria
            dgvArticulo.Columns[2].Width = 100;
            dgvArticulo.Columns[2].HeaderText = "CATEGORIA";
            dgvArticulo.Columns[3].Width = 100;
            dgvArticulo.Columns[3].HeaderText = "CODIGO";
            dgvArticulo.Columns[4].Width = 150;
            dgvArticulo.Columns[4].HeaderText = "NOMBRE";
            dgvArticulo.Columns[5].Width = 100;
            dgvArticulo.Columns[5].HeaderText = "PRECIO VENTA";
            dgvArticulo.Columns[6].Width = 60;
            dgvArticulo.Columns[6].HeaderText = "STOCK";
            dgvArticulo.Columns[7].Width = 200;
            dgvArticulo.Columns[7].HeaderText = "DESCRIPCION";
            dgvArticulo.Columns[8].Visible = false;
            dgvArticulo.Columns[9].Width = 100;
            dgvArticulo.Columns[9].HeaderText = "ESTADO";
        }
        private void FormatoMostrar()
        {
            dgvDetalleIngreso.Columns[0].Visible = false;
            dgvDetalleIngreso.Columns[1].Width = 70;
            dgvDetalleIngreso.Columns[1].HeaderText = "CODIGO";
            dgvDetalleIngreso.Columns[2].Width = 250;
            dgvDetalleIngreso.Columns[2].HeaderText = "ARTICULO";
            dgvDetalleIngreso.Columns[3].Width = 80;
            dgvDetalleIngreso.Columns[3].HeaderText = "CANTIDAD";
            dgvDetalleIngreso.Columns[4].Width = 80;
            dgvDetalleIngreso.Columns[4].HeaderText = "PRECIO";
            dgvDetalleIngreso.Columns[5].Width = 80;
            dgvDetalleIngreso.Columns[5].HeaderText = "IMPORTE";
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
            txtBuscar.Clear();
            ; txtIdProveedor.Clear();
            txtNombreProveedor.Clear();
            txtSerie.Clear();
            txtNumeroComprobante.Clear();
            txtCodigo.Clear();
            dtDetalle.Clear(); // Limpia la tabla temporal
            txtSubTotal.Text = "0.00";
            txtImpuesto.Text = "0.00";
            txtTotal.Text = "0.00";
            errorIcono.Clear();


            txtArticuloNombre.Clear();
            //txtSubTotal.Clear();
            //txtTotal.Clear();
            //txtImpuesto.Clear();



            btnInsertar.Visible = true;
            //btnActualizar.Visible = false;

            dgvListado.Columns[0].Visible = false;
            //btnEliminar.Visible = false;
            chkSeleccionar.Checked = false;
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

        private bool ValidarTextoBlanco()
        {
            //Limpiar mi control errorIcono
            errorIcono.Clear();
            //Declaro mi variable BOOLEANO OK - FALSO POSITIVO
            bool OK = true;
            if (txtIdProveedor.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtIdProveedor, "Ingrese Proveedor");
            }
            if (txtImpuesto.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtImpuesto, "Ingrese Impuesto");
            }
            if (txtNumeroComprobante.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNumeroComprobante, "Ingrese número de documento");
            }
            if (dtDetalle.Rows.Count == 0)
            {
                OK = false;
                errorIcono.SetError(dgvDetalle, "Ingrese detalle de venta");
            }

            return OK;
        }
        private void ResaltarAnulado()
        {
            foreach (DataGridViewRow row in dgvListado.Rows)
            {
                string estado = Convert.ToString(row.Cells["ESTADO"].Value);
                if (estado == "ANULADO")
                {
                    row.DefaultCellStyle.BackColor = Color.Red; // Fija color roho
                    row.DefaultCellStyle.ForeColor = Color.White; // Letra color blanco
                }
            }

        }
        private void Listar()
        {

            try
            {
                dgvListado.DataSource = NIngreso.Listar();
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
                this.ResaltarAnulado(); //Resalta los ingresos anulados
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
        private void frmIngreso_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.CrearTablaDetalle();
            SkinManager.Theme = MaterialSkinManager.Themes.LIGHT;
            SkinManager.ColorScheme = new ColorScheme(Primary.Red900, Primary.Blue900, Primary.Blue900, Accent.Green700, TextShade.WHITE);
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private void btnBuscarProveedor_Click(object sender, EventArgs e)
        {
            frmVista_Proveedor vista = new frmVista_Proveedor();
            vista.ShowDialog();
            //if (Variables.IdProveedor >= 1)
            //{
            txtIdProveedor.Text = Variables.IdProveedor.ToString();
            txtNombreProveedor.Text = Variables.NombreProveedor;
            //}


        }

        private void frmIngreso_KeyDown(object sender, KeyEventArgs e)
        {
            //Verificar si la tecla presionada es F10
            if (e.KeyCode == Keys.F10)
            {
                // Llamar al método asociado al botón
                btnBuscarProveedor_Click(sender, e); // Llama al evento Click del botón
            }

            // Cerrar formulario con F12
            if (e.KeyCode == Keys.F12)
            {
                this.Close();
            }

            // También puedes cerrar con ESC
            if (e.KeyCode == Keys.Escape)
            {
                this.Close();
            }

            /*if (e.KeyCode == Keys.Escape)
            {
                DialogResult result = MessageBox.Show(
                    "¿Deseas cerrar el formulario?",
                    "Confirmar cierre",
                    MessageBoxButtons.YesNo,
                    MessageBoxIcon.Question
                );

                if (result == DialogResult.Yes)
                {
                    this.Close();
                }
            }*/
        }

        private void btnBuscarArticulo_Click(object sender, EventArgs e)
        {
            pnlArticulo.Visible = true; //Muestra el panel de articulo
        }
        private void CalcularTotales()
        {
            decimal Total = 0;
            decimal SubTotal = 0;
            //Recorrer el DtDetalle
            /*foreach (DataRow FilaTemp in dtDetalle.Rows)
            {
                //Total es un acumulador +
                Total = Total + Convert.ToDecimal(FilaTemp["importe"]);
            }*/
            if (dtDetalle.Rows.Count == 0)
            {
                Total = 0; //SubTotal = 0
            }
            else
            {
                //Recorrer el DtDetalle y tiene al menos 1 fila
                foreach (DataRow FilaTemp in dtDetalle.Rows)
                {
                    //Total es un acumulador +
                    Total = Total + Convert.ToDecimal(FilaTemp["importe"]);
                }
            }
            SubTotal = Total / (1 + Convert.ToDecimal(txtIgv.Text));
            txtTotal.Text = Total.ToString("#0.00#"); //Formato 125.00
            txtSubTotal.Text = SubTotal.ToString("#0.00#");
            txtImpuesto.Text = (Total - SubTotal).ToString("#0.00#");
        }
        private void AgregarDetalle(int IdArticulo, string Codigo, string Nombre, decimal Precio)
        {
            //Declaro una variable booleana para verificar si el artículo ya existe en el detalle
            bool Agregar = true;
            //Recorre todas las filas del detalle buscando el articulo
            foreach (DataRow FilaTemp in dtDetalle.Rows)
            {
                //Si el articulo ya existe en el detalle
                if (Convert.ToInt32(FilaTemp["idarticulo"]) == IdArticulo)
                {
                    Agregar = false; //No se agrega el articulo
                    this.MensajeError("El artículo ya fue agregado al detalle");
                }
            }
            if (Agregar) // Agregar TRUE
            {
                DataRow Fila = dtDetalle.NewRow(); //Crea una nueva fila
                Fila["idarticulo"] = IdArticulo;
                Fila["codigo"] = Codigo;
                Fila["articulo"] = Nombre;
                Fila["cantidad"] = 1;
                Fila["precio"] = Precio;
                Fila["importe"] = Precio;
                this.dtDetalle.Rows.Add(Fila); //Agregar la fila a la tabla
                this.CalcularTotales(); //Actualiza los totales
            }

        }
        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                if (e.KeyCode == Keys.Enter)
                {
                    DataTable tabla = new DataTable();
                    tabla = NArticulo.BuscarCodigo(txtCodigo.Text.Trim());
                    if (tabla.Rows.Count == 0)
                    {
                        MensajeError("No existe el artículo con ese código");
                    }
                    else
                    {
                        this.AgregarDetalle(
                            Convert.ToInt32(tabla.Rows[0][0]),
                            Convert.ToString(tabla.Rows[0][1]),
                            Convert.ToString(tabla.Rows[0][2]),
                            Convert.ToDecimal(tabla.Rows[0][3]));
                    }
                    txtCodigo.Clear();
                    txtCodigo.Focus();
                }
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void btnCerrarArticulo_Click(object sender, EventArgs e)
        {
            pnlArticulo.Visible = false; //Oculta el panel de artículo
        }

        private void btnBusquedaArticulo_Click(object sender, EventArgs e)
        {
            try
            {
                dgvArticulo.DataSource = NArticulo.Buscar(txtArticuloNombre.Text.Trim());
                this.FormatoArticulo();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void dgvArticulo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int IdArticulo;
            string Codigo, Nombre;
            decimal PrecioVenta;
            IdArticulo = Convert.ToInt32(dgvArticulo.CurrentRow.Cells["ID"].Value);
            Codigo = Convert.ToString(dgvArticulo.CurrentRow.Cells["Codigo"].Value);
            Nombre = Convert.ToString(dgvArticulo.CurrentRow.Cells["Nombre"].Value);
            PrecioVenta = Convert.ToDecimal(dgvArticulo.CurrentRow.Cells["Precio_Venta"].Value);
            //Invoco a función agregarDetalle
            this.AgregarDetalle(IdArticulo, Codigo, Nombre, PrecioVenta);
            pnlArticulo.Visible = false; //Oculta el panle de articulo
            txtArticuloNombre.Clear();
        }

        private void dgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            //Cuando se termina de editar una celda
            DataRow Fila = (DataRow)dtDetalle.Rows[e.RowIndex];
            decimal Precio = Convert.ToDecimal(Fila["precio"]);
            int Cantidad = Convert.ToInt32(Fila["cantidad"]);
            Fila["importe"] = Precio * Cantidad; //Actualiza el importe
            this.CalcularTotales(); //Actualiza los totales
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar(); //Limpia los controles del formulario
            tabGeneral.SelectedIndex = 0; //Selecciona la pestaña Listado
        }

        private void dgvDetalle_KeyDown(object sender, KeyEventArgs e)
        {
            int Cantidad = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["cantidad"].Value);
            decimal Precio = Convert.ToDecimal(dgvDetalle.CurrentRow.Cells["precio"].Value);
            decimal Importe = Convert.ToDecimal(dgvDetalle.CurrentRow.Cells["importe"].Value);

            //dgvDetalle.Columns["cantidad"].ReadOnly = false;
            if (e.KeyCode == Keys.Add)
            {

                Cantidad = Cantidad + 1;
                dgvDetalle.CurrentRow.Cells["cantidad"].Value = Cantidad;
                Importe = Precio * Cantidad;
                dgvDetalle.CurrentRow.Cells["importe"].Value = Importe;
                this.CalcularTotales();
                //Cantidad = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["cantidad"].Value);

            }

            if (e.KeyCode == Keys.Subtract)
            {
                //int Cantidad = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["cantidad"].Value);
                if (Cantidad > 1)
                {
                    Cantidad = Cantidad - 1;
                    //Cantidad = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["cantidad"].Value);
                    dgvDetalle.CurrentRow.Cells["cantidad"].Value = Cantidad;
                    Importe = Precio * Cantidad;
                    dgvDetalle.CurrentRow.Cells["importe"].Value = Importe;
                    this.CalcularTotales();
                }
                else
                {
                    MessageBox.Show("La cantidad predeterminada es 1");
                }
            }
            if (e.KeyCode == Keys.Delete)
            {
                dgvDetalle.Rows.RemoveAt(dgvDetalle.CurrentRow.Index);
                this.CalcularTotales();
            }
        }

        private void dgvDetalle_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            //int Cantidad = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["cantidad"].Value);
            //Cantidad = Cantidad + 1;
            //dgvDetalle.CurrentRow.Cells["cantidad"].Value = Cantidad;


            //dgvDetalle.Columns["cantidad"].ReadOnly = false;
            //int Cantidad = Convert.ToInt32(dtDetalle.Rows[0][4]);

        }

        private void dgvArticulo_RowsRemoved(object sender, DataGridViewRowsRemovedEventArgs e)
        {
            //this.CalcularTotales(); //Acualiza los totales
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {

            if (ValidarTextoBlanco()) //Esta función es de tipo 600L por defecto devuelve TRUE
            {
                //MensajeOk("Verificación completa OK");
                // Ok validación exitos!!
                try
                {
                    string Rpta = "";
                    Rpta = NIngreso.Insertar(
                        Variables.IdUsuario, //IdUsuario
                        Convert.ToInt32(txtIdProveedor.Text), //IdProveedor)
                        cboComprobante.Text, //TipoComprobante
                        txtSerie.Text.Trim(), //Serie Comprobante
                        txtNumeroComprobante.Text.Trim(), //NumComprobante
                        Convert.ToDecimal(txtImpuesto.Text.Trim()), //Impuesto
                        Convert.ToDecimal(txtTotal.Text.Trim()), //Total
                        dtDetalle); //Tabla temporal de detalle de ingreso (artículo)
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

        private void dgvArticulo_UserDeletedRow(object sender, DataGridViewRowEventArgs e)
        {
            this.CalcularTotales(); //Acualiza los totales
        }

        private void btnCerrarDetalle_Click(object sender, EventArgs e)
        {
            pnlDetalleIngreso.Visible = false; //Oculta el panel de detalle de ingreso
        }

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //Llamamos al origen de datos NIngreso.ListarDetalle
                dgvDetalleIngreso.DataSource = NIngreso.ListarDetalle(Convert.ToInt32(dgvListado.CurrentRow.Cells["ID"].Value));
                this.FormatoMostrar();
                decimal Total, Subtotal, Impuesto;
                Impuesto = Convert.ToDecimal(dgvListado.CurrentRow.Cells["Impuesto"].Value);
                Total = Convert.ToDecimal(dgvListado.CurrentRow.Cells["Total"].Value);
                Subtotal = Total / (1 + Impuesto);
                txtDet_Impuesto.Text = Impuesto.ToString("#0.00#");
                txtDet_Subtotal.Text = Subtotal.ToString("#0.00#");
                txtDet_Total.Text = Total.ToString("#0.00#");
                pnlDetalleIngreso.Visible = true; //Muestra el panel de detalle ingreso
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message + " -> " + ex.StackTrace);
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

        private void chkSeleccionar_CheckedChanged(object sender, EventArgs e)
        {
            //El check Seleccionar esta ACTIVO
            //Esta columna corresponde a Seleccionar
            if (chkSeleccionar.Checked)
            {
                dgvListado.Columns[0].Visible = true;
                btnAnular.Visible = true;

            }
            else
            {
                //El check Seleccioanr esta INACTIVO
                dgvListado.Columns[0].Visible = false;
                btnAnular.Visible = false;
            }
        }

        private void btnAnular_Click(object sender, EventArgs e)
        {
            try
            {
                //Resultado de MessageBox
                DialogResult Opcion;
                Opcion = MessageBox.Show("Realmente deseas anular el(los) los registros :", "Sistema Seoane", MessageBoxButtons.OKCancel, MessageBoxIcon.Question);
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
                            Rpta = NIngreso.Anular(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se anulo el ingreso :" + Convert.ToString(row.Cells[2].Value) + " - " + Convert.ToString(row.Cells[2].Value));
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

        private void dgvListado_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            this.ResaltarAnulado();
        }

        private void pnlDetalleIngreso_MouseMove(object sender, MouseEventArgs e)
        {
            if (isDragging)
            {
                Point currentCursorPosition = e.Location;
                int deltaX = currentCursorPosition.X - lastCursorPosition.X;
                int deltaY = currentCursorPosition.Y - lastCursorPosition.Y;
                ((Control)sender).Left += deltaX;
                ((Control)sender).Top += deltaY;
            }
        }
        private bool isDragging = false;
        private Point lastCursorPosition;
        private void pnlDetalleIngreso_MouseDown(object sender, MouseEventArgs e)
        {

            if (e.Button == MouseButtons.Left)
            {
                isDragging = true;
                lastCursorPosition = e.Location;
            }
        }

        private void pnlDetalleIngreso_MouseUp(object sender, MouseEventArgs e)
        {
            isDragging = false;
        }

        private void materialRadioButton1_CheckedChanged(object sender, EventArgs e)
        {
            if (mrbNaranja.Checked)
            {
                MaterialSkinManager.Instance.ColorScheme = new ColorScheme(Primary.Orange700, Primary.Orange900, Primary.Orange900, Accent.Blue700, TextShade.WHITE);

            }
        }

        private void mrbRojo_CheckedChanged(object sender, EventArgs e)
        {
            if (mrbRojo.Checked)
            {
                MaterialSkinManager.Instance.ColorScheme = new ColorScheme(Primary.Red700, Primary.Red900, Primary.Red900, Accent.Blue700, TextShade.WHITE);

            }
        }
    }
}
