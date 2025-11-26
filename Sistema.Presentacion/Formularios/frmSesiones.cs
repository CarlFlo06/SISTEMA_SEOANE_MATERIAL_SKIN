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
    public partial class frmSesiones : Form
    {
        public int IdSesion;
        public int IdUsuario;
        public string Nombre;
        public int IdRol;
        public string Rol;
        public string Estado;
        //public DateTime FechaIngreso;
        public DateTime FechaSalida;
        public frmSesiones()
        {
            InitializeComponent();
        }
        public void Formato()
        {
            //Columna SELECCIONAR
            dgvListado.Columns[0].Visible = false;
            dgvListado.Columns[0].Width = 100;
            dgvListado.Columns[0].HeaderText = "SELECCIONAR";
            //Columna IDSEION
            dgvListado.Columns[1].Width = 50;
            dgvListado.Columns[1].HeaderText = "ID";
            //Columna IDUSUARIO
            //dgvListado.Columns[2].Visible = false;
            dgvListado.Columns[2].Width = 50;
            dgvListado.Columns[2].HeaderText = "ID_USUARIO";
            //Columna NOMBRE
            dgvListado.Columns[3].Width = 100;
            dgvListado.Columns[3].HeaderText = "NOMBRE";
            //Columna IDROL
            //dgvListado.Columns[4].Visible = false;
            dgvListado.Columns[4].Width = 50;
            dgvListado.Columns[4].HeaderText = "ID_ROL";
            //Columna ROL
            dgvListado.Columns[5].Width = 100;
            dgvListado.Columns[5].HeaderText = "ROL";
            //Columna ROL
            dgvListado.Columns[6].Width = 100;
            dgvListado.Columns[6].HeaderText = "FECHA INGRESO";
            //Columna ROL
            dgvListado.Columns[7].Width = 100;
            dgvListado.Columns[7].HeaderText = "FECHA SALIDA";

        }

        private void Listar()
        {
            try
            {
                dgvListado.DataSource = NSesion.Listar();

                //string FechaSalida = dtpFecha.Value.ToString("dd/MM/yyyy");

                //dtpFecha.Value = this.FechaSalida;
                //DataGridViewRow ultimaFila = dgvListado.Rows[dgvListado.Rows.Count - 1];
                //object valorId = ultimaFila.Cells["ID"].Value;
                //string id = valorId.ToString();
                //txtId.Text = id;
                //this.IdSesion = Convert.ToInt32(txtId.Text.Trim());
                //txtId.Text = dgvListado.CurrentRow.Cells["ID"].Value.ToString();
                
                lblTotal.Text = "Cantidad de Registros : " + dgvListado.Rows.Count;
                //Formatea la grilla
                this.Formato();
                //txtId.Text = this.IdUsuario.ToString(); 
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
                this.IdSesion = NSesion.ObtenerId();
                txtId.Text = this.IdSesion.ToString();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al obtener último IdSesion: " + ex.Message);
            }
            //Si existe coincidencia y el usuario está activo
            /*frmSesiones frm = new frmSesiones();
            frm.IdUsuario = this.IdUsuario;
            frm.Nombre = this.Nombre;
            frm.IdRol = this.IdRol;
            frm.Rol = this.Rol;*/

            //frm.Estado = this.Estado;
            //frm.Show();//Mostrar
            //this.Hide();//Ocultar
            //string FechaIngreso = dtpFecha.Value.ToString("dd/MM/yyyy");
            //NSesion.Insertar(this.IdUsuario, this.Nombre, this.IdRol, this.Rol, dtpFecha.Value, dtpFecha.Value);
            //txtListar.Text = (this.IdUsuario + this.Nombre + this.IdRol + this.Rol + dtpFecha.Value + " " + this.FechaSalida);
            //txtListar.Text = this.IdUsuario + this.Nombre + this.IdRol + this.Rol + dtpFecha.Value + " " + this.FechaSalida;

        }
        private void frmSesion_Load(object sender, EventArgs e)
        {
            //this.Listar();
            //this.Insertar();
        }

        private void btnActivar_Click(object sender, EventArgs e)
        {

        }
    }
}
