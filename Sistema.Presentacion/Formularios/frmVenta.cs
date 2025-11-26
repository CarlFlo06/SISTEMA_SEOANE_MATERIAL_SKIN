using Sistema.Negocio;
using System;
using System.Collections;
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
    public partial class frmVenta : MaterialSkin.Controls.MaterialForm
    {
        private DataTable dtDetalleVenta = new DataTable();
        public frmVenta()
        {
            InitializeComponent();
        }

        // Inicio Metodos
        private void Formato()
        {
            //Oculta las columnas innecesarias
            dgvListado.Columns[0].Visible = false; //Seleccionar
            dgvListado.Columns[0].HeaderText = "SELECCIONAR"; //Seleccionar
            dgvListado.Columns[1].Visible = false; //IdIngreso
            dgvListado.Columns[2].Visible = false; //IdUsuario

            dgvListado.Columns[3].Width = 150;
            dgvListado.Columns[3].HeaderText = "USUARIO";
            dgvListado.Columns[4].Width = 150;
            dgvListado.Columns[4].HeaderText = "CLIENTE";
            dgvListado.Columns[5].Width = 100;
            dgvListado.Columns[5].HeaderText = "TIPO COMPROBANTE";
            dgvListado.Columns[6].Width = 70;
            dgvListado.Columns[6].HeaderText = "SERIE";
            dgvListado.Columns[7].Width = 70;
            dgvListado.Columns[7].HeaderText = "NUMERO";
            dgvListado.Columns[8].Width = 60;
            dgvListado.Columns[8].HeaderText = "FECHA";
            dgvListado.Columns[9].Width = 100;
            dgvListado.Columns[9].HeaderText = "IMPUESTO";
            dgvListado.Columns[10].Width = 100;
            dgvListado.Columns[10].HeaderText = "TOTAL";
            dgvListado.Columns[11].Width = 100;
            dgvListado.Columns[11].HeaderText = "ESTADO";
        }
        private void FormatoMostrar()
        {
            dgvDetalleVenta.Columns[0].Visible = false;
            dgvDetalleVenta.Columns[1].Width = 70;
            dgvDetalleVenta.Columns[1].HeaderText = "CODIGO";
            dgvDetalleVenta.Columns[2].Width = 250;
            dgvDetalleVenta.Columns[2].HeaderText = "ARTICULO";
            dgvDetalleVenta.Columns[3].Width = 80;
            dgvDetalleVenta.Columns[3].HeaderText = "CANTIDAD";
            dgvDetalleVenta.Columns[4].Width = 80;
            dgvDetalleVenta.Columns[4].HeaderText = "PRECIO";
            dgvDetalleVenta.Columns[5].Width = 80;
            dgvDetalleVenta.Columns[5].HeaderText = "DESCUENTO";
            dgvDetalleVenta.Columns[6].Width = 80;
            dgvDetalleVenta.Columns[6].HeaderText = "IMPORTE";
        }
        private bool ValidarTextoBlanco()
        {
            //Limpiar mi control errorIcono
            errorIcono.Clear();
            //Declaro mi variable BOOLEANO OK - FALSO POSITIVO
            bool OK = true;
            if (txtIdCliente.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtIdCliente, "Ingrese Proveedor");
            }
            if (txtImpuesto.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtImpuesto, "Ingrese el Impuesto");
            }
            if (txtNumeroComprobante.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNumeroComprobante, "Ingrese número de documento");
            }
            if (dtDetalleVenta.Rows.Count == 0)
            {
                OK = false;
                errorIcono.SetError(dgvDetalle, "Ingrese detalle de venta");
            }

            return OK;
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
            dgvArticulo.Columns[9].Width = 70;
            dgvArticulo.Columns[9].HeaderText = "ESTADO";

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
            txtBuscar.Clear(); //Limpia el textbox buscar
            txtId.Clear();
            txtCodigo.Clear();
            txtIdCliente.Clear();
            txtNombreCliente.Clear();
            txtSerieComprobante.Clear();
            txtNumeroComprobante.Clear();
            dtDetalleVenta.Clear(); //Limpia la tabla temporal
            txtSubTotal.Text = "0.00";
            txtImpuesto.Text = "0.00";
            txtTotal.Text = "0.00";
            errorIcono.Clear(); //Limpia los iconos de error
            dgvListado.Columns[0].Visible = false; //Seleccionar
            chkSeleccionar.Checked = false; //Desmarca el checkbox
            btnInsertar.Visible = true; //Boton Insertar

        }
        private void CrearTabla()
        {
            //Crea una nueva tabla para almacenar los detalles del ingreso
            //Genero las columnas de la tabla
            this.dtDetalleVenta.Columns.Add("idarticulo", System.Type.GetType("System.Int32"));
            this.dtDetalleVenta.Columns.Add("codigo", System.Type.GetType("System.String"));
            this.dtDetalleVenta.Columns.Add("articulo", System.Type.GetType("System.String"));
            this.dtDetalleVenta.Columns.Add("stock", System.Type.GetType("System.Int32"));
            this.dtDetalleVenta.Columns.Add("cantidad", System.Type.GetType("System.Int32"));
            this.dtDetalleVenta.Columns.Add("precio", System.Type.GetType("System.Decimal"));
            this.dtDetalleVenta.Columns.Add("descuento", System.Type.GetType("System.Decimal"));
            this.dtDetalleVenta.Columns.Add("importe", System.Type.GetType("System.Decimal"));

            dgvDetalle.DataSource = this.dtDetalleVenta; //Asigna la tabla al DataGridView

            //Formatea el DataGridView
            dgvDetalle.Columns[0].Visible = false; //Oculta la columna idarticulo
            dgvDetalle.Columns[1].Width = 100; //Ancho de la columna codigo
            dgvDetalle.Columns[1].HeaderText = "CODIGO"; //Titulo de la columna codigo
            dgvDetalle.Columns[2].Width = 250; //Ancho de la columna articulo
            dgvDetalle.Columns[2].HeaderText = "ARTICULO"; //Titulo de la columna articulo
            dgvDetalle.Columns[3].Width = 80; //Ancho de la columna cantidad
            dgvDetalle.Columns[3].HeaderText = "STOCK"; //Titulo de la columna cantidad
            dgvDetalle.Columns[4].Width = 80; //Ancho de la columna cantidad
            dgvDetalle.Columns[4].HeaderText = "CANTIDAD"; //Titulo de la columna cantidad
            dgvDetalle.Columns[5].Width = 80; //Ancho de la columna precio
            dgvDetalle.Columns[5].HeaderText = "PRECIO"; //Titulo de la columna precio
            dgvDetalle.Columns[6].Width = 80; //Ancho de la columna precio
            dgvDetalle.Columns[6].HeaderText = "DESCUENTO"; //Titulo de la columna precio
            dgvDetalle.Columns[7].Width = 80; //Ancho de la columna importe
            dgvDetalle.Columns[7].HeaderText = "IMPORTE"; //Titulo de la columna importe

            // Columnas de solo lectura
            dgvDetalle.Columns[1].ReadOnly = true; //Columna codigo
            dgvDetalle.Columns[2].ReadOnly = true; //Columna articulo
            dgvDetalle.Columns[3].ReadOnly = true; //Columna stock
            dgvDetalle.Columns[7].ReadOnly = true; //Columna importe
        }
        private void AgregarDetalle(
            int IdArticulo,
            string Codigo,
            string Nombre,
            int Stock,
            decimal Precio
            )
        {
            //Declaro una variable booleana para verificar si el articulo ya existe en el detalle
            bool Agregar = true;
            //Recorre todas las filas del detalle buscando el articulo
            foreach (DataRow FilaTemp in dtDetalleVenta.Rows)
            {
                //Si el articulo ya existe en el detalle
                if (Convert.ToInt32(FilaTemp["idarticulo"]) == IdArticulo)
                {
                    Agregar = false; //No se agrega el articulo
                    this.MensajeError("El articulo ya fue agregado al detalle");
                }
            }
            if (Agregar) // Agregar TRUE
            {
                DataRow Fila = dtDetalleVenta.NewRow(); //Crea una nueva fila
                Fila["idarticulo"] = IdArticulo;
                Fila["codigo"] = Codigo;
                Fila["articulo"] = Nombre;
                Fila["stock"] = Stock;
                Fila["cantidad"] = 1;
                Fila["precio"] = Precio;
                Fila["descuento"] = 0;
                Fila["importe"] = Precio;
                this.dtDetalleVenta.Rows.Add(Fila); //Agrega la fila a la tabla
                this.CalcularTotales(); //Actualiza los totales
            }

        }
        /*private void CalcularTotales()
        {
            decimal Total = 0;
            decimal Subtotal = 0;
            //Preguntar si hay filas en el DtDetalle
            if (dtDetalleVenta.Rows.Count == 0)
            {
                Total = 0;

            }
            else
            {
                //Recorrer el DtDetalle y tiene al menos 1 fila
                foreach (DataRow FilaTemp in dtDetalleVenta.Rows)
                {
                    //Total es un acumulador +
                    Total = Total + Convert.ToDecimal(FilaTemp["importe"]);
                }
            }

            Subtotal = Total / (1 + Convert.ToDecimal(txtIgv.Text));
            txtTotal.Text = Total.ToString("#0.00#"); //Formato 125.00
            txtSubTotal.Text = Subtotal.ToString("#0.00#");
            txtImpuesto.Text = (Total - Subtotal).ToString("#0.00#");
        }*/
        private void CalcularTotales()
        {
            decimal Total = 0;
            decimal Subtotal = 0;
            //Preguntar si hay filas en el DtDetalle
            if (dtDetalleVenta.Rows.Count == 0)
            {
                Total = 0;

            }
            else
            {
                //Recorrer el DtDetalle y tiene al menos 1 fila
                foreach (DataRow FilaTemp in dtDetalleVenta.Rows)
                {
                    //Total es un acumulador +
                    Total = Total + Convert.ToDecimal(FilaTemp["importe"]);
                }
            }

            Subtotal = Total / (1 + Convert.ToDecimal(txtIgv.Text));
            txtTotal.Text = Total.ToString("#0.00#"); //Formato 125.00
            txtSubTotal.Text = Subtotal.ToString("#0.00#");
            txtImpuesto.Text = (Total - Subtotal).ToString("#0.00#");
        }

        private void Listar()
        {
            try
            {
                //Carga los datos en la grilla
                dgvListado.DataSource = NVenta.Listar();
                //Formatea la grilla
                this.Formato();
                // Cuenta los registros y muestra en lblTotal
                lblTotal.Text = "Cantidad de Registros :" +
                dgvListado.Rows.Count;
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
                //Carga los datos en la grilla
                dgvListado.DataSource = NVenta.Buscar(txtBuscar.Text);
                //Formatea la grilla
                this.Formato();
                // Cuenta los registros y muestra en lblTotal
                lblTotal.Text = "Cantidad de Registros :" +
                dgvListado.Rows.Count;
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }

        private void frmVenta_Load(object sender, EventArgs e)
        {
            this.Listar();
            this.CrearTabla();
            this.Limpiar();
            cboTipoComprobante.SelectedIndex = 0;
            dgvListado.Columns[0].Visible = false;
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private void btnBuscarCliente_Click(object sender, EventArgs e)
        {
            frmVista_ClienteVenta vista = new frmVista_ClienteVenta();
            vista.ShowDialog();
            //if (Variables.IdProveedor >= 1)
            //{
            txtIdCliente.Text = Variables.IdCliente.ToString();
            txtNombreCliente.Text = Variables.NombreCliente;
            //}
        }

        private void txtCodigo_KeyDown(object sender, KeyEventArgs e)
        {
            try
            {
                //Presiona la tecla Enter
                if (e.KeyCode == Keys.Enter)
                {
                    DataTable tabla = new DataTable();
                    tabla = NArticulo.BuscarCodigoVenta(txtCodigo.Text.Trim());
                    if (tabla.Rows.Count <= 0)
                    {
                        MensajeError("No existe el articulo con ese codigo o el articulo no CUENTA CON STOCK");
                    }
                    else
                    {
                        this.AgregarDetalle(
                            Convert.ToInt32(tabla.Rows[0][0]), //IdArticulo 
                            Convert.ToString(tabla.Rows[0][1]), //Codigo
                            Convert.ToString(tabla.Rows[0][2]), //Nombre
                            Convert.ToInt32(tabla.Rows[0][4]), //Stock
                            Convert.ToDecimal(tabla.Rows[0][3])  //PrecioVenta
                            );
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

        private void btnBusquedaArticulo_Click(object sender, EventArgs e)
        {
            try
            {
                dgvArticulo.DataSource = NArticulo.BuscarVentaxNombre(txtArticuloNombre.Text.Trim());
                this.FormatoArticulo();
            }
            catch (Exception ex)
            {
                MensajeError(ex.Message);
            }
        }

        private void dgvArticulo_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            int IdArticulo, Stock;
            string Codigo, Nombre;
            decimal Precio;
            IdArticulo = Convert.ToInt32(dgvArticulo.CurrentRow.Cells["ID"].Value);
            Codigo = Convert.ToString(dgvArticulo.CurrentRow.Cells["Codigo"].Value);
            Nombre = Convert.ToString(dgvArticulo.CurrentRow.Cells["Nombre"].Value);
            Stock = Convert.ToInt32(dgvArticulo.CurrentRow.Cells["Stock"].Value);
            Precio = Convert.ToDecimal(dgvArticulo.CurrentRow.Cells["Precio_Venta"].Value);
            //Invoco a funcion AgregarDetalle
            //MensajeOk(IdArticulo + " - " + Codigo + " - " + Nombre + " - " + Precio);
            this.AgregarDetalle(IdArticulo, Codigo, Nombre, Stock, Precio);
            pnlArticulo.Visible = false; //Oculta el panel de articulo
            txtArticuloNombre.Clear();
        }

        private void btnBuscarArticulo_Click(object sender, EventArgs e)
        {
            pnlArticulo.Visible = true;
        }

        private void btnCerrarArticulo_Click(object sender, EventArgs e)
        {
            pnlArticulo.Visible = false;
        }

        private void dgvDetalle_CellEndEdit(object sender, DataGridViewCellEventArgs e)
        {
            DataRow Fila = (DataRow)dtDetalleVenta.Rows[e.RowIndex];
            string Articulo = Fila["articulo"].ToString();
            int Cantidad = Convert.ToInt32(Fila["cantidad"]);
            int Stock = Convert.ToInt32(Fila["stock"]);
            decimal Precio = Convert.ToDecimal(Fila["precio"]);
            decimal Descuento = Convert.ToDecimal(Fila["descuento"]);
            //Validar que la cantidad no sea mayor al stock
            // (Cantidad > 1)
            //{
                if (Cantidad > Stock)
                {
                    Cantidad = Stock; //La cantidad no puede superar al stock jamassssss!!!!!!!
                    this.MensajeError("La cantidad de venta del Articulo: " + Articulo +
                        " supera el stock disponible: " + Stock);
                    Fila["cantidad"] = Cantidad;
                }
                Fila["importe"] = (Precio * Cantidad) - Descuento;
                this.CalcularTotales();
            //}
            //else
            //{
                //MessageBox.Show("La cantidad predeterminada es 1");
            //}

        }

        private void dgvDetalle_KeyDown(object sender, KeyEventArgs e)
        {
            string Articulo = Convert.ToString(dgvDetalle.CurrentRow.Cells["articulo"].Value);
            int Cantidad = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["cantidad"].Value);
            int Stock = Convert.ToInt32(dgvDetalle.CurrentRow.Cells["stock"].Value);
            decimal Precio = Convert.ToDecimal(dgvDetalle.CurrentRow.Cells["precio"].Value);
            decimal Importe = Convert.ToDecimal(dgvDetalle.CurrentRow.Cells["importe"].Value);

            //dgvDetalle.Columns["cantidad"].ReadOnly = false;
            if (e.KeyCode == Keys.Add)
            {

                Cantidad = Cantidad + 1;
                dgvDetalle.CurrentRow.Cells["cantidad"].Value = Cantidad;
                Importe = Precio * Cantidad;
                dgvDetalle.CurrentRow.Cells["importe"].Value = Importe;
                if (Cantidad > Stock)
                {
                    Cantidad = Stock; //La cantidad no puede superar al stock jamassssss!!!!!!!
                    this.MensajeError("La cantidad de venta del Articulo: " + Articulo +
                        " supera el stock disponible: " + Stock);
                    dgvDetalle.CurrentRow.Cells["cantidad"].Value = Cantidad;
                }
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

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar(); //Limpia los controles del formulario
            tabGeneral.SelectedIndex = 0; //Selecciona la pestaña Listado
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
                    Rpta = NVenta.Insertar(
                        Variables.IdUsuario, //IdUsuario
                        Convert.ToInt32(txtIdCliente.Text), //IdProveedor)
                        cboTipoComprobante.Text, //TipoComprobante
                        txtSerieComprobante.Text.Trim(), //Serie Comprobante
                        txtNumeroComprobante.Text.Trim(), //NumComprobante
                        Convert.ToDecimal(txtImpuesto.Text.Trim()), //Impuesto
                        Convert.ToDecimal(txtTotal.Text.Trim()), //Total
                        dtDetalleVenta); //Tabla temporal de detalle de ingreso (artículo)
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

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //Llamamos al origen de datos NIngreso.ListarDetalle
                dgvDetalleVenta.DataSource = NVenta.ListarDetalle(Convert.ToInt32(dgvListado.CurrentRow.Cells["ID"].Value));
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

        private void btnCerrarDetalle_Click(object sender, EventArgs e)
        {
            pnlDetalleIngreso.Visible = false;
        }

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["Seleccionar"].Index)
            {
                DataGridViewCheckBoxCell chkEliminar = (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["Seleccionar"];

                chkEliminar.Value = !Convert.ToBoolean(chkEliminar.Value);
            }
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
                            Rpta = NVenta.Anular(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se anulo la venta :" + Convert.ToString(row.Cells[2].Value) + " - " + Convert.ToString(row.Cells[2].Value));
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

        private void cboTipoComprobante_SelectedIndexChanged(object sender, EventArgs e)
        {
            string UltimoNro;
            UltimoNro = NVenta.UltimoNro(cboTipoComprobante.Text);
            txtNumeroComprobante.Text = (Convert.ToInt32(UltimoNro)).ToString();
            txtSerieComprobante.Text = "001";
            lblNroComprobante.Text = cboTipoComprobante.Text + " NRO:" +
                (Convert.ToInt32(UltimoNro).ToString("00000"));
        }
    }
}
