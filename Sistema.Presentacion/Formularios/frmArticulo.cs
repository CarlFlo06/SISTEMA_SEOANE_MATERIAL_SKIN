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

namespace Sistema.Presentacion.Formularios
{
    public partial class frmArticulo : Form
    {
        //declaro variable nombreAnt
        //-> a nivel de formulario
        private string nombreAnt;

        //Declaro las variables
        private string RutaOrigen;
        private string RutaDestino;
        //Ruta del directorio donde se almacenan mis imagenes alt+92 = \\
        private string Directorio = "E:\\Sistema Seoane Noche\\imagenes\\";

        public frmArticulo()
        {
            InitializeComponent();
        }
        // Inicio de Metodos
        public void Formato()
        {
            //Columna 0 = Seleccionar
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[0].HeaderText = "SELECCIONAR";
            dgvListado.Columns[0].Width = 100;
            //Columna 1 = IdArticulo
            dgvListado.Columns[1].Visible = false;
            dgvListado.Columns[1].Width = 50;
            dgvListado.Columns[1].HeaderText = "ID";
            //Columna 2 = IdCategoria
            dgvListado.Columns[2].Visible = false;
            dgvListado.Columns[2].Width = 50;
            dgvListado.Columns[2].HeaderText = "IDCATEGORÍA";
            //Columna 3 = Categoria
            dgvListado.Columns[3].Width = 100;
            dgvListado.Columns[3].HeaderText = "CATEGORÍA";
            //Columna 4 = Codigo
            dgvListado.Columns[4].Width = 100;
            dgvListado.Columns[4].HeaderText = "CÓDIGO";
            //Columna 5 = Nombre
            dgvListado.Columns[5].Width = 150;
            dgvListado.Columns[5].HeaderText = "NOMBRE";
            //Columna 5 = Nombre
            dgvListado.Columns[6].Width = 100;
            dgvListado.Columns[6].HeaderText = "PRECIO VENTA";
            //Columna 5 = Nombre
            dgvListado.Columns[7].Width = 100;
            dgvListado.Columns[7].HeaderText = "STOCK";
            //Columna 8 = Descripción
            dgvListado.Columns[8].Width = 200;
            dgvListado.Columns[8].HeaderText = "DESCRIPCIÓN";
            //cOLUMNA 9 = Imagen
            dgvListado.Columns[9].Width = 100;
            dgvListado.Columns[9].HeaderText = "IMAGEN";
            //Columna 10 = Estado
            dgvListado.Columns[10].Width = 100;
            dgvListado.Columns[10].HeaderText = "ESTADO";
        }
        private void Limpiar()
        {
            txtId.Clear();
            txtNombre.Clear();
            txtPrecioVenta.Clear();
            txtStock.Clear();
            txtCodigo.Clear();
            txtImagen.Clear();
            txtDescripcion.Clear();
            txtBuscar.Clear();
            errorIcono.Clear();

            txtCodigo.BackgroundImage = null;
            picImagen.Image = null;
            //Muestro el boton insertar
            btnInsertar.Visible = true;
            //btnActualizar.Visible = false;
            btnGuardarCodigo.Enabled = false;

            dgvListado.Columns[0].Visible = false;
            btnActivar.Visible = false;
            btnDesactivar.Visible = false;
            btnEliminar.Visible = false;
            panelCodigo.BackgroundImage = null;
            panelCodigo2.BackgroundImage = null;

            // También puedes limpiar la imagen del PictureBox si lo estás usando
            picQR.Image = null;

            // Opcional: deshabilitar o esconder botones si ya no hay imágenes
            btnGuardarCodigo.Enabled = false;
            btnGuardarCodigo.Visible = false;
            btnGuardarQR.Visible = false;
        }

        private void Listar()
        {
            try
            {
                //Carga los datos en la grilla
                dgvListado.DataSource = NArticulo.Listar();
                //Formatea la grilla
                this.Formato();
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                /*foreach (DataGridViewRow row in dgvListado.Rows)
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
                }*/

            }
            catch (Exception ex)
            {
                MessageBox.Show(ex.Message + " - " + ex.StackTrace);
            }
        }
        private bool ValidarTexto()
        {
            //Limpio todos los iconos error
            errorIcono.Clear();
            //Verificar la valisdación de textBox en blanco
            bool OK = true;
            if (cboCategoria.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(cboCategoria, "Seleccione una Categoría");

            }
            if (txtNombre.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtNombre, "Ingrese un nombre");
            }
            if (txtPrecioVenta.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtPrecioVenta, "Ingrese un precio de venta");
            }
            if (txtStock.Text == string.Empty)
            {
                OK = false;
                errorIcono.SetError(txtStock, "Ingrese un stock");
            }
            return OK;
        }
        private void MensajeOk(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Titulo - Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        private void MensajeError(string Mensaje)
        {
            MessageBox.Show(Mensaje, "Titulo - Sistema de ventas", MessageBoxButtons.OK, MessageBoxIcon.Error);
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
                            Rpta = NArticulo.Activar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se activo el registro :" + Convert.ToString(row.Cells[3].Value));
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
                            Rpta = NArticulo.Desactivar(Codigo);

                            if (Rpta.Equals("OK"))
                            {
                                //Cells[2] = Columna Nombre
                                this.MensajeOk("Se desactivo el registro :" + Convert.ToString(row.Cells[3].Value));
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
                                File.Delete(this.Directorio + Imagen);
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
            if (ValidarTexto())//Esta función es de tipo BOOL por defecto devuelve TRUE
            {
                //MensajeOk("Verificacion Completa OK");
                //OK Validación Exitosa!!
                try
                {
                    string Rpta = "";
                    Rpta = NArticulo.Insertar(Convert.ToInt32(cboCategoria.SelectedValue), txtCodigo.Text.Trim(), txtNombre.Text.Trim(), Convert.ToDecimal(txtPrecioVenta.Text.Trim()), Convert.ToInt32(txtStock.Text), txtDescripcion.Text.Trim(), txtImagen.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se inserto el articulo de forma correcta");
                        //Guardamos la imagen = INICIO
                        //Validar si hay un nombre de imagen
                        if (txtImagen.Text != string.Empty)
                        {
                            this.RutaDestino = this.Directorio + txtImagen.Text;
                            File.Copy(this.RutaOrigen, this.RutaDestino);
                        }
                        //Guardamos la imagen = FIN
                        this.Limpiar();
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
            if (ValidarTexto())//Esta función es de tipo BOOL por defecto devuelve TRUE
            {
                //MensajeOk("Verificacion Completa OK");
                //OK Validación Exitosa!!
                try
                {
                    string Rpta = "";
                    Rpta = NArticulo.Actualizar(Convert.ToInt32(txtId.Text),
                        Convert.ToInt32(cboCategoria.SelectedValue), txtCodigo.Text.Trim(), this.nombreAnt, txtNombre.Text.Trim(), Convert.ToDecimal(txtPrecioVenta.Text), Convert.ToInt32(txtStock.Text), txtDescripcion.Text.Trim(), txtImagen.Text.Trim());
                    if (Rpta.Equals("OK"))
                    {
                        this.MensajeOk("Se actualizo el articulo de forma correcta");
                        //Guardamos la imagen = INICIO
                        //Validar si hay un nombre de imagen
                        //Verificamos si seleccionamos una nueva imagen
                        if (txtImagen.Text != string.Empty && this.RutaOrigen != null)
                        {
                            this.RutaDestino = this.Directorio + txtImagen.Text;
                            File.Copy(this.RutaOrigen, this.RutaDestino);
                        }
                        //Guardamos la imagen = FIN
                        this.Limpiar();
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
            else //false -> Hay errores de validación
            {
                MensajeError("Faltan datos");
            }
        }
        private void CargarCategoria()
        {
            cboCategoria.DataSource = NCategoria.Seleccionar();
            cboCategoria.DisplayMember = "nombre";
            cboCategoria.ValueMember = "idcategoria";
        }
        // Metodos Final

        private void frmArticulo_Load(object sender, EventArgs e)
        {
            //Evento Load : Carga Inicial
            this.Listar();
            this.CargarCategoria();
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
        private void btnGenerarCodigo_Click(object sender, EventArgs e)
        {
            if (txtCodigo.Text == string.Empty)
            {
                MensajeError("Ingrese codigo de barras");
            }
            else
            {
                BarcodeLib.Barcode Codigo = new BarcodeLib.Barcode();
                //Incluir la etiqueta
                Codigo.IncludeLabel = true;
                //Codigo de Barra tipo 128 (Blanco/Negro)
                panelCodigo.BackgroundImage = Codigo.Encode(BarcodeLib.TYPE.CODE128, txtCodigo.Text, Color.Black, Color.White, 400, 100);
                //Habilitamos el botón guardar código
                btnGuardarCodigo.Enabled = true;

                //Generar Código QR
                Zen.Barcode.CodeQrBarcodeDraw generarQR = Zen.Barcode.BarcodeDrawFactory.CodeQr;

                panelCodigo2.BackgroundImage = picQR.Image = generarQR.Draw(txtCodigo.Text, 100);

                btnGuardarCodigo.Visible = true;
                btnGuardarQR.Visible = true;
            }

            

            
        }
        private void btnGuardarCodigo_Click(object sender, EventArgs e)
        {
            //Clono la imagen del control panel
            Image imgFinal = (Image)panelCodigo.BackgroundImage.Clone();
            
            //Invoco al cuadro de dialogo guardar
            SaveFileDialog DialogoGuardar = new SaveFileDialog();
            DialogoGuardar.AddExtension = true;
            //Asignamos a la imagen el nombre de control txtCodigo
            DialogoGuardar.FileName = txtCodigo.Text.Trim();
            //Le damos el formato PNG por defecto
            DialogoGuardar.Filter = "Imagen PNG (*.png)|*.png";
            DialogoGuardar.ShowDialog();
            //Si el nombre de la imagen es diferente a Vacio lo formatea a PNG
            if (!string.IsNullOrEmpty(DialogoGuardar.FileName))
            {
                imgFinal.Save(DialogoGuardar.FileName, ImageFormat.Png);
                
            }
            imgFinal.Dispose();
            
        }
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
        private void txtPrecioVenta_KeyPress(object sender, KeyPressEventArgs e)
        {
            //Permite solo digitos, el punto decimal y las teclas de control (backspace, etc)
            if (!char.IsControl(e.KeyChar) && !char.IsDigit(e.KeyChar) && (e.KeyChar != '.'))
            {
                e.Handled = true; // Evita que el cáracter se escriba en el TextBox
            }

            //Solo permite un punto decimal
            if (e.KeyChar == '.' && (sender as TextBox).Text.IndexOf('.') > -1)
            {
                e.Handled = true;
            }
        }
        private void txtNombre_KeyPress(object sender, KeyPressEventArgs e)
        {
            txtNombre.CharacterCasing = CharacterCasing.Upper;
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
        private void txtStock_KeyPress(object sender, KeyPressEventArgs e)
        {
            if((e.KeyChar >= 32 && e.KeyChar <= 47) || (e.KeyChar >= 58 && e.KeyChar <= 255))
            {
                //MessageBox.Show("Solo números", "Advertencia", MessageBoxButtons.OK, MessageBoxIcon.Exclamation)
                e.Handled = true;
                return;
            }
        }
        private void dgvListado_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            try
            {
                //Evento CellDoubleClick: Doble en dgvListado
                this.Limpiar();
                btnInsertar.Visible = false;
                btnActualizar.Visible = true;
                txtId.Text = Convert.ToString(dgvListado.CurrentRow.Cells["ID"].Value);
                //Seleccionar el ID Categoria
                cboCategoria.SelectedValue = Convert.ToString(dgvListado.CurrentRow.Cells["idcategoria"].Value);
                txtCodigo.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Codigo"].Value);
                this.nombreAnt = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                txtNombre.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Nombre"].Value);
                txtPrecioVenta.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Precio_venta"].Value);
                txtStock.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Stock"].Value);
                txtDescripcion.Text = Convert.ToString(dgvListado.CurrentRow.Cells["Descripcion"].Value);
                string Imagen = "";
                Imagen = Convert.ToString(dgvListado.CurrentRow.Cells["Imagen"].Value);
                if (Imagen != string.Empty)
                {
                    picImagen.Image = Image.FromFile(this.Directorio + Imagen);
                    txtImagen.Text = Imagen;
                }
                else
                {
                    picImagen.Image = null;
                    txtImagen.Text = "";
                }
                ;
            }
            catch (Exception ex)
            {
                //Excepcion
                MessageBox.Show("Seleccione desde la celda nombre. " + "| Error: " + ex.Message);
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

        private void dgvListado_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.ColumnIndex == dgvListado.Columns["SELECCIONAR"].Index)
            {
                DataGridViewCheckBoxCell chkEliminar =
                    (DataGridViewCheckBoxCell)dgvListado.Rows[e.RowIndex].Cells["SELECCIONAR"];

                chkEliminar.Value = !Convert.ToBoolean(chkEliminar.Value);
            }
        }

        private void btnGuardarQR_Click(object sender, EventArgs e)
        {
            //Clono la imagen del control panel
            Image imgFinal = (Image)panelCodigo2.BackgroundImage.Clone();

            //Invoco al cuadro de dialogo guardar
            SaveFileDialog DialogoGuardar = new SaveFileDialog();
            DialogoGuardar.AddExtension = true;
            //Asignamos a la imagen el nombre de control txtCodigo
            DialogoGuardar.FileName = txtCodigo.Text.Trim();
            //Le damos el formato PNG por defecto
            DialogoGuardar.Filter = "Imagen PNG (*.png)|*.png";
            DialogoGuardar.ShowDialog();
            //Si el nombre de la imagen es diferente a Vacio lo formatea a PNG
            if (!string.IsNullOrEmpty(DialogoGuardar.FileName))
            {
                imgFinal.Save(DialogoGuardar.FileName, ImageFormat.Png);

            }
            imgFinal.Dispose();
        }

        private void btnRecargarTabla_Click(object sender, EventArgs e)
        {
            this.Listar();
        }
    }
}
