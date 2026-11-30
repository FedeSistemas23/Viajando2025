using System;
using System.Collections.Generic;
using System.Drawing;
using System.Linq;
using System.Windows.Forms;
using CapaNegocio;
using CapaNegocio.CN_Localidades;
using CapaNegocio.CN_Usuario;
using CapaServicios;
using CapaSesion;


namespace interfazPpal.Frm_Usuarios
{
    public partial class frm_AltaUsuario : Form
    {
        bool editarUsuario = false;

        
        CN_Nuevo_Usuario nuevousuario=new CN_Nuevo_Usuario();
        CN_Alta_Usuario alta_Usuario=new CN_Alta_Usuario();
        List<CN_Nuevo_Usuario> listaUsuariosCS = new List<CN_Nuevo_Usuario>();
        CN_MostrarDatosUsuario usuario = new CN_MostrarDatosUsuario();
     
        CN_ObtenerEstadosUsuario MostrarEstado = new CN_ObtenerEstadosUsuario();
        CN_EditarDatosUsuario editarUsuarioCN = new CN_EditarDatosUsuario();

        CN_TraerProvincias traerProvincias = new CN_TraerProvincias();
        CN_TraerLocalidades localidadesCN = new CN_TraerLocalidades();
        CN_TraerPartidos traerPartidos = new CN_TraerPartidos();

        List<CS_Localidades> listaLocalidadesCN = new List<CS_Localidades>();
        List<CS_Partidos> Listapartidos = new List<CS_Partidos>();
        List<CS_Provincias> listaProvincias = new List<CS_Provincias>();


        public frm_AltaUsuario()
        {
            InitializeComponent();
        }

        private void frm_AltaUsuario_Load(object sender, EventArgs e)
        {

            MostrarEstado.TraerEstadosCN();
            DGV_datosUsuario.RowHeadersVisible = false;
           
            //se usa para los filtros
            listaUsuariosCS = usuario.mostrarUsuarios();
            DGV_datosUsuario.DataSource = null;
            DGV_datosUsuario.DataSource=usuario.mostrarUsuarios();



            CargarEstadosEnComboBox();
            CargarLocalidades();
            cargarProvincias();
            CargarCmbPartido();

            var listaFiltrada = listaUsuariosCS.Select(u => new
            {
                u.Username,
                u.Nombre,
                u.Apellidos,
                u.Email,
                u.TipoDocumento,
                u.NumDocumento,
                u.Telefono,
                u.Celular,
                u.Provincia,
                u.Partido,
                u.Localidad,
                u.Calle,
                u.NumCalle,
                u.Comision,
                u.Estado
            }).ToList();

            DGV_datosUsuario.DataSource = listaFiltrada;

        }

        public void muestraDatos()
        {
            var listaFiltrada = listaUsuariosCS.Select(u => new
            {
                u.Username,
                u.Nombre,
                u.Apellidos,
                u.Email,
                u.TipoDocumento,
                u.NumDocumento,
                u.Telefono,
                u.Celular,
                u.Comision,
                u.Estado
            }).ToList();

            DGV_datosUsuario.DataSource = listaFiltrada;
        }

        public void cargarProvincias()
        {
            listaProvincias = traerProvincias.traerProvinciasCN();
            cmbProvincia.DataSource = listaProvincias;
            cmbProvincia.DisplayMember = "Provincia";
            cmbProvincia.ValueMember = "Id_Provincia";
        }


        private void comboBox3_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbProvincia.SelectedItem is CS_Provincias provincia)
            {

                var provinciasFiltradas = Listapartidos.ToList()
                    .Where(l => l.Id_Provincia == provincia.Id_Provincia)
                    .ToList();

                cmbPartido.DataSource = provinciasFiltradas;
                cmbPartido.DisplayMember = "Partido";
                // cmbLocalidades.ValueMember = "Id_Localidad ";
            }
        }


        string filtroActual = "";
        private void FiltrarUsuarios()
        {
            string texto = txtInput.Text.ToLower();

            var resultado = listaUsuariosCS.AsEnumerable();

            switch (filtroActual)
            {
                case "Nombre":
                    resultado = resultado.Where(u => u.Nombre.ToLower().Contains(texto));
                    break;
                case "Apellidos":
                    resultado = resultado.Where(u => u.Apellidos.ToLower().Contains(texto));
                    break;
                case "Localidad":
                    resultado = resultado.Where(u => u.Localidad.ToLower().Contains(texto));
                    break;
                case "Partido":
                    resultado = resultado.Where(u => u.Partido.ToLower().Contains(texto));
                    break;

            }

        }

        private void tabControl1_SelectedIndexChanged(object sender, EventArgs e)
        {
            DGV_datosUsuario.DataSource = null;
            DGV_datosUsuario.Rows.Clear();
        }

        public void CN_CargarControles(bool editarUsuario)
        {

            //sacar este if 
            if (editarUsuario)
            {

                try
                {
                    if (DGV_datosUsuario.CurrentRow != null)
                    {
                        txtUsuario.Text = DGV_datosUsuario.CurrentRow.Cells["Username"].Value.ToString();
                        txtNombre.Text = DGV_datosUsuario.CurrentRow.Cells["Nombre"].Value.ToString();
                        txt_Apellido.Text = DGV_datosUsuario.CurrentRow.Cells["Apellidos"].Value.ToString();
                        txtEmail.Text = DGV_datosUsuario.CurrentRow.Cells["Email"].Value.ToString();
                        // txtTipoDocumento.Text = DGV_datosUsuario.CurrentRow.Cells["TipoDocumento"].Value.ToString();
                        //txtNumeroDocumento.Text = DGV_datosUsuario.CurrentRow.Cells["NumDocumento"].Value.ToString();
                        //txtTelefono.Text = DGV_datosUsuario.CurrentRow.Cells["Telefono"].Value.ToString();
                        txtCelular.Text = DGV_datosUsuario.CurrentRow.Cells["Celular"].Value.ToString();
                        /* cmbProvincia.Text = DGV_datosUsuario.CurrentRow.Cells["Provincia"].Value.ToString();
                         cmbPartido.Text = DGV_datosUsuario.CurrentRow.Cells["Partido"].Value.ToString();
                         cmbLocalidades.Text = DGV_datosUsuario.CurrentRow.Cells["Localidad"].Value.ToString();
                         txtCalle.Text = DGV_datosUsuario.CurrentRow.Cells["Calle"].Value.ToString();
                         txtNumeroCalle.Text = DGV_datosUsuario.CurrentRow.Cells["NumCalle"].Value.ToString();

                         npdComision.Value = Convert.ToDecimal(DGV_datosUsuario.CurrentRow.Cells["Comision"].Value);// DGV_datosUsuario.CurrentRow.Cells["Comision"].Value.ToString();
                         cmbEstado.Text = DGV_datosUsuario.CurrentRow.Cells["Estado"].Value.ToString();*/
                    }

                }
                catch (Exception ex)
                {
                    MessageBox.Show("!ERROR ALCARGAR DATOS DEL DVG-USUARIO " + ex.Message.ToString());
                }
            }
        }

        private void button3_Click(object sender, EventArgs e)
        {
            editarUsuario = true;
            CN_CargarControles(editarUsuario);

        }
       
        // debe haber un  formulario para cambiar contraseña desde l

        // METODOS PARA CARGAR LOS COMBO BOX DEL FORMULARIO

        private void CargarEstadosEnComboBox()
        {
            try
            {
                CN_EstadosUsuario datos = new CN_EstadosUsuario();
                List<CS_EstadosUsuario> estados = new List<CS_EstadosUsuario>();
                //CD_ObtenerEstadoUsuario traerDatos = new CD_ObtenerEstadoUsuario();

                //estados = traerDatos.ObtenerEstadosCD();
                cmbEstado.DataSource = estados;
                cmbEstado.DisplayMember = "Nombre";
                cmbEstado.ValueMember = "Id";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Error al cargar el estado de usuario: " + ex.Message);
            }
        }


        //Carga las localidades en el combo box
        public void CargarLocalidades()
        {
            try
            {
                listaLocalidadesCN = localidadesCN.TraerLocalidadesCN().ToList();
                cmbLocalidades.DataSource = listaLocalidadesCN;
                cmbLocalidades.DisplayMember = "Localidad";
                cmbLocalidades.ValueMember = "Id_Localidad";
                cmbLocalidades.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                Console.WriteLine("ERROR AL CAGAR EL COMBO-BOX :CARGAR LOCALIDADES" + ex.Message.ToString());

            }

        }

        public void CargarCmbPartido()
        {
            Listapartidos = traerPartidos.TraerPartidosCN().ToList();
            cmbPartido.DataSource = Listapartidos.ToList();
            cmbPartido.DisplayMember = "Partido";
            cmbPartido.ValueMember = "Id_Partido";
        }
        private void cmbPartido_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (cmbPartido.SelectedItem is CS_Partidos partido)
            {
                var localidadesFiltradas = listaLocalidadesCN.ToList()
                    .Where(l => l.Id_Partido == partido.Id_Partido)
                    .ToList();

                cmbLocalidades.DataSource = localidadesFiltradas;
                cmbLocalidades.DisplayMember = "Localidad";
                //  cmbLocalidades.ValueMember = "Id_Localidad ";
            }
        }


        private void DGV_datosUsuario_CellContentDoubleClick_1(object sender, DataGridViewCellEventArgs e)
        {
            editarUsuario = true;
            CN_CargarControles(editarUsuario);
        }


        private void btn_Guardar_Click(object sender, EventArgs e)
        {
            CS_LimpiarFormularios limpiar = new CS_LimpiarFormularios();

           // editarUsuario = false;
          
                try
                { //     ALTA DE USUARIO
                    if (editarUsuario == false)
                    {

                       // CN_Alta_Usuario AltaUsuario = new CN_Alta_Usuario();
                        
                        string pass = Aleatorios.Armar();
                        string concatenados = pass + txtUsuario.Text;

                        ArmarMail.Preparar(txtUsuario.Text, txtEmail.Text, pass);
                        string hasheo = Seguridad.SHA256(concatenados);

                    // modificar la bd y el codigo para que contenga todos los valores
                        CN_Nuevo_Usuario NuevoUsuario = new CN_Nuevo_Usuario()
                        {
                            Username = txtUsuario.Text,
                            password = hasheo,
                            Digito = CreaDigitoVerificador.Calcular(hasheo),
                            Nombre = txtNombre.Text,
                            Email = txtEmail.Text,
                            Apellidos = txt_Apellido.Text,
                            TipoDocumento = txtTipoDocumento.Text,
                            NumDocumento = txtNumeroDocumento.Text,
                            Telefono = txtTelefono.Text,
                            Celular = txtCelular.Text,
                            Provincia=cmbProvincia.Text,
                            Partido=cmbPartido.Text,
                            Localidad=cmbLocalidades.Text,
                        };

                        NuevoUsuario.Provincia = cmbProvincia.DisplayMember;
                        NuevoUsuario.Localidad = cmbLocalidades.DisplayMember;

                      alta_Usuario.AñadirAtributos(NuevoUsuario);
                        listaUsuariosCS.Add(NuevoUsuario);
                        muestraDatos();
                        limpiar.Limpiar(panelForm);

                        MessageBox.Show("Se ha enviado la 1° contraseña al E-mail.");
                        txtUsuario.Focus();
                    }//  EDITAR USUARIO
                    else if (editarUsuario == true)
                    {
                        CN_Nuevo_Usuario UsuarioEditar = new CN_Nuevo_Usuario
                        {
                            Username = txtUsuario.Text,
                            Nombre = txtNombre.Text,
                            Apellidos = txt_Apellido.Text,
                            Email = txtEmail.Text,
                            Telefono = txtTelefono.Text,
                            Celular = txtCelular.Text
                        };
                        editarUsuarioCN.editarDatosUsuarioCN(UsuarioEditar);
                        listaUsuariosCS.Add(UsuarioEditar);
                        DGV_datosUsuario.DataSource = null;
                        muestraDatos();
                        MessageBox.Show("Usuario editado con exito");
                        limpiar.Limpiar(panelForm);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error al guardar los datos: " + ex.Message);
                }
        }
    }
}
