using Sistema.Negocio;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
//using static System.Windows.Forms.VisualStyles.VisualStyleElement;

namespace Sistema.Presentación.Formularios
{
    public partial class frmArticulo : Form
    {
        //declaro variable nombreAnt
        //-> a nivel de formulario
        private string nombreAnt;
        private string RutaOrigen;
        private string RutaDestino;
        private string Directorio = "E:\\SISTEMA SEOANE DESAC\\Sistema con Alumno\\Sistema Seoane Noche\\Imagenes\\";

        public frmArticulo()
        {
            InitializeComponent();
            //cboCategoria.SelectedItem = "Seleccionar";
        }
        // Inicio Metodos
        public void Formato()
        {
            //Columna Seleccionar
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[0].HeaderText = "Seleccionar";
            dgvListado.Columns[0].Width = 100;
            //Columna IdArtículo
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[1].HeaderText = "ID";
            dgvListado.Columns[1].Width = 50;
            //Columna IdCategoria
            dgvListado.Columns[2].Visible = false;
            //dgvListado.Columns[2].HeaderText = "IDcategoria";
            //Columna Categoía
            dgvListado.Columns[3].HeaderText = "Categoría";
            dgvListado.Columns[3].Width = 100;
            //Columna Codigo
            dgvListado.Columns[4].HeaderText = "Código";
            dgvListado.Columns[4].Width = 100;
            //Columna Nombre
            dgvListado.Columns[5].HeaderText = "Nombre Art";
            dgvListado.Columns[5].Width = 100;
            //Columna Precio
            dgvListado.Columns[6].HeaderText = "Precio Venta";
            dgvListado.Columns[6].Width = 100;
            //Columna Stock
            dgvListado.Columns[7].HeaderText = "Stock";
            dgvListado.Columns[7].Width = 100;
            //Columna Descripción
            dgvListado.Columns[8].HeaderText = "Descripción";
            dgvListado.Columns[8].Width = 200;
            //Columna Imagen
            dgvListado.Columns[9].HeaderText = "Imagen";
            dgvListado.Columns[9].Width = 100;
            //Columna Estado
            dgvListado.Columns[10].HeaderText = "Estado";
            dgvListado.Columns[10].Width = 100;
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
            cboCategoria.SelectedIndex = 0;
            txtId.Clear();
            txtNombre.Clear();
            txtCodigo.Clear();
            txtPrecioVenta.Clear();
            txtStock.Clear();
            txtCodigo.Clear();
            txtImagen.Clear();
            txtDescripcion.Clear();
            txtBuscar.Clear();
            errorIcono.Clear();

            txtCodigo.BackgroundImage = null;
            picImagen.Image = null;

            btnInsertar.Visible = true;
            btnActualizar.Visible = false;
            btnGuardarCodigo.Enabled = false;

            dgvListado.Columns[0].Visible = false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
        }
        
        private void Listar()
        {
            cboCategoria.SelectedIndex = 0;
            txtImagen.CharacterCasing = CharacterCasing.Upper;
            try
            {
                dgvListado.DataSource = NArticulo.Listar();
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
                dgvListado.DataSource = NArticulo.Buscar(txtBuscar.Text);
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private void CargarCategoria()
        {
            cboCategoria.DataSource = NCategoria.Seleccionar();
            DataTable dt = NCategoria.Seleccionar();

            // Crear la fila "Seleccionar"
            DataRow fila = dt.NewRow();
            fila["idcategoria"] = 0;
            fila["nombre"] = "Seleccionar";

            // Insertarla en la primera posición
            dt.Rows.InsertAt(fila, 0);

            // Asignar al ComboBox
            cboCategoria.DataSource = dt;
            cboCategoria.DisplayMember = "nombre";
            cboCategoria.ValueMember = "idcategoria";
        }
        // Final Metodos
        private void frmArticulo_Load(object sender, EventArgs e)
        {
            //Evento Load : Carga Inicial
            this.Listar();
            //AsignarMayusculas(this);
            this.CargarCategoria();
        }

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            this.Buscar();
        }

        private bool ValidarTexto()
        {
            //Limpiar mi control errorIcono
            errorIcono.Clear();
            //Declaro mi variable BOOLEANO OK - FALSO POSITIVO
            bool OK = true;
            if (cboCategoria.Text == string.Empty || cboCategoria.SelectedIndex == 0)
            {
                OK = false;
                errorIcono.SetError(cboCategoria, "Selecciona una categoria");
            }
            if (txtNombre.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNombre, "Ingrese nombre");
            }
            if (txtNombre.Text.Any(c => char.IsLower(c)))
            {
                MessageBox.Show("El texto debe estar en mayúsculas.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            if (txtCodigo.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtCodigo, "Ingrese código");
            }
            if (txtPrecioVenta.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtPrecioVenta, "Ingrese precio de venta");
            }
            /*if (!decimal.TryParse(txtPrecioVenta.Text, out _))
            {
                MessageBox.Show("Por favor, ingrese un número decimal válido.", "Validación", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                txtPrecioVenta.Focus();
            }*/
            if (txtStock.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtStock, "Ingrese Stock");
            }
            if (txtImagen.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtImagen, "Ingrese Imagen");
            }
            if (txtDescripcion.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtDescripcion, "Ingrese Descripción");
            }
            return OK;
        }

        private void btnInsertar_Click(object sender, EventArgs e)
        {
            if (ValidarTexto())
            {
                try
                {
                    string Rpta = "";
                    Rpta = NArticulo.Insertar(Convert.ToInt32(cboCategoria.SelectedValue), txtCodigo.Text.Trim(), txtNombre.Text.Trim(), Convert.ToDecimal(txtPrecioVenta.Text.Trim()), Convert.ToInt32(txtStock.Text), txtDescripcion.Text.Trim(), txtImagen.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.Limpiar();
                        this.MensajeOk("Se inserto el registro de forma correcta");
                        //Guardamos la imagen = INICIO
                        //Validar si hay un nombre de imagen
                        if (txtImagen.Text != string.Empty)
                        {
                            this.RutaDestino = this.Directorio + txtImagen.Text;
                            File.Copy(this.RutaOrigen, this.RutaDestino);
                        }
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
        /*if (ValidarTexto()) //Por defecto es TRUE
            {
                
                string Rpta = "";
                //La caja contiene texto
                //SelectedValue devuelve el codigo idcategoria
                Rpta = NArticulo.Insertar(Convert.ToInt32(cboCategoria.SelectedValue), txtCodigo.Text.Trim(), txtNombre.Text.Trim(), Convert.ToDecimal(txtPrecioVenta.Text.Trim()), Convert.ToInt32(txtStock.Text.Trim()), txtDescripcion.Text.Trim(), txtImagen.Text.Trim());
                if (Rpta.Equals("OK"))
                {
                    if (txtImagen.Text != string.Empty && this.RutaOrigen != null)
                    {
                        this.RutaDestino = this.Directorio + txtImagen.Text;
                        File.Copy(this.RutaOrigen, this.RutaDestino);
                    }
                    this.Limpiar();
                    //Se guardo el registro
                    this.MensajeOk("Se registro el articulo con exito");
                    //Actualiza la tabla
                    this.Listar();
                }
            }
            else
            {
                this.MensajeError("Houston, tenemos problemas");
            }*/
        private void btnCargarImagen_Click(object sender, EventArgs e)
        {
            //Invocamos a la ventana Abrir
            OpenFileDialog archivo = new OpenFileDialog();
            //Filtro para archivos imagen JPG,JPEG,PNG
            archivo.Filter = "Archivo de Imagen (*.jpg,*.jpeg,*.png)|" + "*.jpg;*.jpeg;*.png";
            //Verifica
            if (archivo.ShowDialog() == DialogResult.OK)
            {
                picImagen.Image = Image.FromFile(archivo.FileName);//File Name es ruta absoluta
                //SubString sirve para cortar cadenas
                txtImagen.Text = archivo.FileName.Substring(archivo.FileName.LastIndexOf("\\") + 1);
                this.RutaOrigen = archivo.FileName;
            }
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            if (ValidarTexto())
            {
                try
                {
                    string Rpta = "";//Por defecto TRUE
                    Rpta = NArticulo.Actualizar(Convert.ToInt32(txtId.Text), Convert.ToInt32(cboCategoria.SelectedValue), txtCodigo.Text.Trim(), this.nombreAnt, txtNombre.Text.Trim(), Convert.ToDecimal(txtPrecioVenta.Text.Trim()), Convert.ToInt32(txtStock.Text), txtDescripcion.Text.Trim(), txtImagen.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.Limpiar();
                        this.MensajeOk("Se actualizo el registro de forma correcta");
                        //Guardamos la imagen = INICIO
                        //Validar si hay un nombre de imagen
                        if (txtImagen.Text != string.Empty)
                        {
                            this.RutaDestino = this.Directorio + txtImagen.Text;
                            File.Copy(this.RutaOrigen, this.RutaDestino);
                        }
                        //Guardamos la imagen = FIN

                        //Actualizar la grilla con los nuevos datos
                        this.Listar();
                        //Muestra la lista
                        tabGeneral.SelectedIndex = 0;
                        btnInsertar.Visible = true;
                        btnActualizar.Visible = false;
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
        private void btnGenerarCodigo_Click(object sender, EventArgs e)
        {
            BarcodeLib.Barcode Codigo = new BarcodeLib.Barcode();
            //Incluir la etiqueta
            Codigo.IncludeLabel = true;
            //Codigo de Barra tipo 128 (Blanco/Negro)
            panelCodigo.BackgroundImage = Codigo.Encode(BarcodeLib.TYPE.CODE128, txtCodigo.Text, Color.Black, Color.White, 400, 100);

            //Generar Código QR
            Zen.Barcode.CodeQrBarcodeDraw generarQR = Zen.Barcode.BarcodeDrawFactory.CodeQr;

            picQR.Image = generarQR.Draw(txtCodigo.Text, 100);
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            this.Limpiar();
            tabGeneral.SelectedIndex = 0;
        }
        //txtPrecioVenta.Text.Replace(".", ",");


        private void txtPrecioVenta_KeyPress(object sender, KeyPressEventArgs e)
        {       
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true;//
            }
           
            if ((e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1))
            {
                e.Handled = true;
               
            }
        }
        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                e.Handled = true;
                return;
            }
        }

        private void btnEliminar_Click(object sender, EventArgs e)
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
                    string Imagen = "";

                    //Recorro todo el grid con FOREACH
                    foreach (DataGridViewRow row in dgvListado.Rows)
                    {
                        //Recorrer todos los registros que esten marcados Chechek Cells[0] = Seleccionar
                        if (Convert.ToBoolean(row.Cells[0].Value))
                        {
                            //Cells[1] = Columna ID
                            Codigo = Convert.ToInt32(row.Cells[1].Value);
                            Imagen = Convert.ToString(row.Cells[9].Value);
                            Rpta = NArticulo.Eliminar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se elimino el registro :" + Convert.ToString(row.Cells[3].Value));
                                //Eliminar la imagen del directorio
                                File.Delete(this.Directorio+Imagen);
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

        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                this.Limpiar();
                btnInsertar.Visible = false;
                btnActualizar.Visible = true;
                txtId.Text = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
                //Seleccione el combo
                cboCategoria.SelectedValue = dgvListado.CurrentRow.Cells["idcategoria"].Value.ToString();
                txtCodigo.Text = dgvListado.CurrentRow.Cells["Codigo"].Value.ToString();
                this.nombreAnt = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                txtNombre.Text = dgvListado.CurrentRow.Cells["Nombre"].Value.ToString();
                txtPrecioVenta.Text = dgvListado.CurrentRow.Cells["Precio_Venta"].Value.ToString();
                txtStock.Text = dgvListado.CurrentRow.Cells["Stock"].Value.ToString();
                txtDescripcion.Text = dgvListado.CurrentRow.Cells["Descripcion"].Value.ToString();
                string Imagen = "";
                Imagen = dgvListado.CurrentRow.Cells["Imagen"].Value.ToString();
                if (Imagen != string.Empty)
                {
                    picImagen.Image = Image.FromFile(this.Directorio + Imagen);
                    txtImagen.Text = Imagen;
                }
                tabGeneral.SelectedIndex = 1;

            }
            catch (Exception ex)
            {
                MessageBox.Show("Seleccione desde la celda nombre: " + "| ERROR: " + ex.Message);
            }
        }

        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtNombre.CharacterCasing = CharacterCasing.Upper;
        }

        /*******************MAYUSCULA PARA LAS CAJAS DE TEXTO****************/
        /*private void ForzarMayusculas_TextChanged(object sender, EventArgs e)
        {
            TextBox txt = sender as TextBox;
            if (txt != null)
            {
                int pos = txt.SelectionStart;
                txt.Text = txt.Text.ToUpper();
                txt.SelectionStart = pos;
            }
        }
        private void AsignarMayusculas(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is TextBox)
                {
                    ((TextBox)c).TextChanged += ForzarMayusculas_TextChanged;
                }

                // Si tiene controles hijos, repetir
                if (c.HasChildren)
                {
                    AsignarMayusculas(c);
                }
            }
        }*/
        /*private void Mayuscula()
        {

            txtId.Text.ToUpper();
            txtNombre.Text.ToUpper();

            txtCodigo.Text.ToUpper();
            txtPrecioVenta.Text.ToUpper();
            txtStock.Text.ToUpper();
            txtCodigo.Text.ToUpper();
            txtImagen.Text.ToUpper();
            txtDescripcion.Text.ToUpper();
        }*/

        /******************SOLO TEXTO EN LAS CAJAS DE TEXTO**********************/
        /*private void soloTexto(object sender, KeyPressEventArgs e)
        { 
          
            if (!(char.IsLetter(e.KeyChar)) && (e.KeyChar != (char)Keys.Back))
            {
                e.Handled = true;
                return;

            }
        
        }*/
        private void txtNombre_Leave(object sender, EventArgs e)
        {
            /*if (txtNombre.Text.Any(c => char.IsLower(c)))
            {
                MessageBox.Show("El texto debe estar en mayúsculas.", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }*/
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

        private void btnActivar_Click(object sender, EventArgs e)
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
                            Rpta = NArticulo.Activar(Codigo);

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

        private void btnDesactivar_Click(object sender, EventArgs e)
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
                            Rpta = NArticulo.Desactivar(Codigo);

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

        private void txtImagen_KeyPress(object sender, KeyPressEventArgs e)
        {
            //txtImagen.CharacterCasing = CharacterCasing.Upper;
        }

        private void txtDescripcion_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtDescripcion.CharacterCasing = CharacterCasing.Upper;
        }

        private void txtCodigo_KeyPress(object sender, KeyPressEventArgs e)
        {
            if ((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                e.Handled = true;
                return;
            }
        }
    }
}
