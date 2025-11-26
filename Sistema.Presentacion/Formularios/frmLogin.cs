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
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ListView;

namespace Sistema.Presentacion.Formularios
{
    public partial class frmLogin : Form
    {

        public frmLogin()
        {
            InitializeComponent();
            this.KeyPreview = true;
            btnIngresar.BackColor = Color.AntiqueWhite;
        }

        private void btnIngresar_Click(object sender, EventArgs e)
        {
            
            try
            {
                DataTable Tabla = new DataTable();
                Tabla = NUsuario.Login(txtEmail.Text.Trim(), txtClave.Text.Trim());
                
                if (Tabla.Rows.Count <= 0)
                {
                    //Si no existe coincidencia
                    MessageBox.Show("Email o Clave incorrectos", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
                else
                {
                    //Si existe coincidencia, pero el usuario no está activo
                    if (Convert.ToBoolean(Tabla.Rows[0][4]) == false)
                    {
                        MessageBox.Show("El Usuario no se encuentra ACTIVO", "Error",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                    else
                    { 
                        
                        //Si existe coincidencia y el usuario está activo
                        frmPrincipal frm = new frmPrincipal();
                        //Enviar el idusuario a la clase variables
                        Variables.IdUsuario = Convert.ToInt32(Tabla.Rows[0][0]);
                        frm.IdUsuario = Convert.ToInt32(Tabla.Rows[0][0]);
                        frm.IdRol = Convert.ToInt32(Tabla.Rows[0][1]);
                        frm.Rol = Tabla.Rows[0][2].ToString();
                        frm.Nombre = Tabla.Rows[0][3].ToString();
                        frm.Estado = Tabla.Rows[0][4].ToString();
                        frm.FechaIngreso = DateTime.Now;
                        frm.FechaSalida = DateTime.Now;
                        //NSesion.Insertar(frm.IdUsuario, frm.Nombre, frm.IdRol, frm.Rol, frm.FechaIngreso, frm.FechaSalida);
                        frm.Show();//Mostrar
                        this.Hide();//Ocultar


                        //frm2.IdUsuario = Convert.ToInt32(Tabla.Rows[0][0]);
                        /*frmSesiones frm2 = new frmSesiones();

                        frm2.IdUsuario = Convert.ToInt32(Tabla.Rows[0][0]);
                        frm2.IdRol = Convert.ToInt32(Tabla.Rows[0][1]);
                        frm2.Rol = Tabla.Rows[0][2].ToString();
                        frm2.Nombre = Tabla.Rows[0][3].ToString();
                        frm2.Estado = Tabla.Rows[0][4].ToString();
                        frm2.Show();//Mostrar*/

                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error: " + ex.Message, "Error", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
           
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        List<Button> botones = new List<Button>();

        private void GenerarNumeros()
        {
            botones = new List<Button> { button1, button2, button3, button4, button5, button6, button7, button8, button9, button10 };

            List<int> numAleatorios = Enumerable.Range(0, 10).ToList();

            Random random = new Random();

            numAleatorios = numAleatorios.OrderBy(n => random.Next()).ToList();

            for (int i = 0; i < botones.Count; i++)
            {
                botones[i].Text = numAleatorios[i].ToString();
            }

            foreach (Button btn in botones)
            {
                btn.Click += BotonNumerico_Click;
            }
        }

        private void BotonNumerico_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtClave.Text += btn.Text;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            this.GenerarNumeros();
        }

        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtClave.Clear();
        }

        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (txtClave.Text.Length > 0)
            {
                txtClave.Text = txtClave.Text.Substring(0, txtClave.Text.Length - 1);
            }
        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            //Verificar si la tecla presionada es F10
            if (e.KeyCode == System.Windows.Forms.Keys.Enter)
            {
                // Llamar al método asociado al botón
                btnIngresar_Click(sender, e); // Llama al evento Click del botón
            }
            if (e.KeyCode == System.Windows.Forms.Keys.Escape)
            {
                // Llamar al método asociado al botón
                btnCancelar_Click(sender, e); // Llama al evento Click del botón
            }
        }

        private void chkMostrarClave_CheckedChanged(object sender, EventArgs e)
        {
            if (chkMostrarClave.Checked)
            {
                txtClave.PasswordChar = '\0';
            }
            else
            {
                txtClave.PasswordChar = '*';
            }
        }

        private void btnIngresar_MouseEnter(object sender, EventArgs e)
        {
            btnIngresar.BackColor = Color.LightBlue; // Cambia al color que desees
        }

        private void btnIngresar_MouseLeave(object sender, EventArgs e)
        {
            btnIngresar.BackColor = SystemColors.Control; // Vuelve al color original
        }

        //PEGAR EN EL FORMULARIO frmLogin

        //Lista que contendrá los botones del teclado numérico
        /*List<Button> botones = new List<Button>();

        //Método que genera los números aleatorios en los botones del teclado
        private void GenerarNumeros()
        {
            //Se asignan los botones físicos del formulario a la lista 'botones'
            botones = new List<Button> { button1, button2, button3, button4, button5, button6, button7, button8, button9, button10 };

            //Se crea una lista con los números del 0 al 9
            List<int> numAleatorios = Enumerable.Range(0, 10).ToList();

            //Se crea una instancia de la clase Random para generar números aleatorios
            Random random = new Random();

            //Se mezclan los números aleatoriamente
            numAleatorios = numAleatorios.OrderBy(n => random.Next()).ToList();

            //Se asigna un número aleatorio a cada botón
            for (int i = 0; i < botones.Count; i++)
            {
                botones[i].Text = numAleatorios[i].ToString(); //Establece el texto del botón
            }

            //Se asocia el evento de clic de cada botón
            foreach (Button btn in botones)
            {
                btn.Click += BotonNumerico_Click; //Cuando se hace clic en el botón, se llama al metodo 'BotonNumerico_Click'
            }
        }

        //Metodo con el evento clic para los botones numéricos
        private void BotonNumerico_Click(object sender, EventArgs e)
        {
            //Se obtiene el botón que fue clicado
            Button btn = sender as Button;

            //Se agrega el texto del botón (el número) al cuadro de texto 'txtClave'
            txtClave.Text += btn.Text;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            GenerarNumeros(); //Genera los números aleatorios en los botones al iniciar el formulario
        }

        //Evento para limpiar todo el contenido del cuadro de texto 'txtClave'
        private void btnLimpiar_Click(object sender, EventArgs e)
        {
            txtClave.Clear(); // Borra todo el contenido del cuadro de texto
        }

        //Evento para borrar el último carácter ingresado en 'txtClave'
        private void btnBorrar_Click(object sender, EventArgs e)
        {
            if (txtClave.Text.Length > 0)
            {
                //Elimina el último carácter del cuadro de texto
                txtClave.Text = txtClave.Text.Substring(0, txtClave.Text.Length - 1);
            }
        }*/





        /*private void frmLogin_Load(object sender, EventArgs e)
        {
            //txtClave.UseSystemPasswordChar = true;
            GenerarTecladoNumerico();
        }

        private void GenerarTecladoNumerico()
        {
            panelTeclado.Controls.Clear(); // Limpiar panel antes de crear botones

            List<int> numeros = Enumerable.Range(0, 10).ToList();
            Random rng = new Random();
            numeros = numeros.OrderBy(n => rng.Next()).ToList();

            int anchoBoton = 50;
            int altoBoton = 50;
            int espaciado = 10;
            int columnas = 3;

            for (int i = 0; i < numeros.Count; i++)
            {
                Button btn = new Button();
                btn.Text = numeros[i].ToString();
                btn.Width = anchoBoton;
                btn.Height = altoBoton;
                btn.Font = new Font("Segoe UI", 12, FontStyle.Bold);
                btn.Tag = numeros[i]; // Guardamos el número como dato asociado

                // Posicionar el botón dentro del panel
                int fila = i / columnas;
                int columna = i % columnas;
                btn.Left = columna * (anchoBoton + espaciado);
                btn.Top = fila * (altoBoton + espaciado);

                btn.Click += BotonNumerico_Click;
                panelTeclado.Controls.Add(btn);
            }
        }

        private void BotonNumerico_Click(object sender, EventArgs e)
        {
            Button btn = sender as Button;
            txtClave.Text += btn.Text;
        }

        private void button1_Click(object sender, EventArgs e)
        {
            //txtClave.Clear();
            if (txtClave.Text.Length > 0)
                txtClave.Text = txtClave.Text.Substring(0, txtClave.Text.Length - 1);
        }*/
    }
}
