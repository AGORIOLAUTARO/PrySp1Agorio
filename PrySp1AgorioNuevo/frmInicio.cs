namespace PrySp1AgorioNuevo
{
    public partial class frmInicio : Form
    {
        public frmInicio()
        {
            InitializeComponent();

        }
        private int Intentos = 0;
        //Contador pra validar la cantidad de intentos del usuario

        private void frmInicio_Load(object sender, EventArgs e)
        {
            txtUsuario.Enabled = true;      // Usuario habilitado
            txtContraseña.Enabled = false;  // Contraseña deshabilitada
            cmbModulo.Enabled = false;      // Combo deshabilitado
            btnAceptar.Enabled = false;
        }

        private void btnAceptar_Click(object sender, EventArgs e)
        {
            {
                //El boton te lleva de un formulario a otro, primero validando que los datos son correctos
                // && operador logico AND
                // || operador logico OR 

                if (txtUsuario.Text == "Adm" && txtContraseña.Text == "1@" && (cmbModulo.SelectedIndex == 0 || cmbModulo.SelectedIndex == 2 || cmbModulo.SelectedIndex == 3))
                {
                    Intentos = 0;
                    //para crear una ventana del formulario que se indica
                    // Modal significa que si no se cierra la otra ventana no se puede continuar
                    frmInicio frminicio = new frmInicio();
                    frminicio.ShowDialog();
                }
                else if (txtUsuario.Text == "Alvaro" && txtContraseña.Text == "*2b" && cmbModulo.SelectedIndex == 1)
                {
                    Intentos = 0;
                    frmBienvenida frmBienvenida = new frmBienvenida();
                    frmBienvenida.ShowDialog();
                }
                else if (txtUsuario.Text == "Mario" && txtContraseña.Text == "*@3c" && (cmbModulo.SelectedIndex == 0 || cmbModulo.SelectedIndex == 3))
                {
                    Intentos = 0;
                    frmBienvenida frmBienvenida = new frmBienvenida();
                    frmBienvenida.ShowDialog();

                }
                else if (txtUsuario.Text == "Federico" && txtContraseña.Text == "*@#4d" && (cmbModulo.SelectedIndex == 0 || cmbModulo.SelectedIndex == 1 || cmbModulo.SelectedIndex == 2 || cmbModulo.SelectedIndex == 3))
                {
                    Intentos = 0;
                    frmBienvenida frmBienvenida = new frmBienvenida();
                    frmBienvenida.ShowDialog();
                }
                else
                {
                    MessageBox.Show("Usuario y/o contraseña incorrectos para el módulo seleccionado");
                    Intentos++;
                    if (Intentos == 3)
                    {
                        this.Close(); //cierra el formulario
                    }
                }
            }
            //para crear una ventana del formulario que se indica
            // Modal significa que si no se cierra la otra ventana no se puede continuar
            frmInicio frmInicio = new frmInicio();
            frmInicio.ShowDialog();
        }

        private void btnCancelar_Click(object sender, EventArgs e)
        {
            txtUsuario.Text = "";
            txtContraseña.Text = "";
            //Borra los elementos de la lista
            //cmbModulo.Items.Clear();

            cmbModulo.SelectedIndex = -1;
        }
        private void txtUsuario_TextChanged(object sender, EventArgs e)
        {
            txtContraseña.Enabled = txtUsuario.Text != "";
        }

        private void txtContraseña_TextChanged(object sender, EventArgs e)
        {
            cmbModulo.Enabled = txtContraseña.Text != "";
            if (txtContraseña.Text == "")
            {
                cmbModulo.SelectedIndex = -1;
            }
        }
        private void cmbModulo_SelectedIndexChanged(object sender, EventArgs e)
        {
            btnAceptar.Enabled = cmbModulo.SelectedIndex != -1;
        }
        private void cmbModuloselectedTextChanged(object sender, EventArgs e)
        {
            // Reutiliza tu método existente
            cmbModulo_SelectedIndexChanged(sender, e);
        }

        private void btnAceptar_Click_1(object sender, EventArgs e)
        {
            this.Hide();
            using (var frm = new frmBienvenida())
            {
                frm.ShowDialog();
            }
            // si querés que después de cerrar la bienvenida vuelvas al login:
            // this.Show();

            // si querés cerrar la app al cerrar la bienvenida (no volver al login):
            this.Close();
        }
    }
}




