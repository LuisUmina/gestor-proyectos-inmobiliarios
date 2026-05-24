using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace gestor_proyectos_inmobiliarios
{
    public partial class frmProyectoInmobiliario : Form
    {
        CControladora inmobiliaria = new CControladora();
        public frmProyectoInmobiliario()
        {
            InitializeComponent();
            //MOSTRAR EN LISTVIEW
            mostrar(CControladora.proyectos);
        }

        private void mostrar(List<CProyectoInmobiliario> lista)
        {
            lstProyecto.Items.Clear();

            foreach (CProyectoInmobiliario proyecto in lista)
            {
                ListViewItem fila = new ListViewItem(proyecto.Codigo);
                fila.SubItems.Add(proyecto.NombrePropietario);
                fila.SubItems.Add(proyecto.MovilPropietario);
                fila.SubItems.Add(proyecto.Estado);
                fila.SubItems.Add(proyecto.CantidadHabitaciones.ToString());
                fila.SubItems.Add(proyecto.CantidadEstacionamientos.ToString());
                fila.SubItems.Add(proyecto.CuentaDeposito);
                fila.SubItems.Add(proyecto.Metraje.ToString());
                fila.SubItems.Add(proyecto.Precio.ToString());
                fila.SubItems.Add(proyecto.Distrito);
                fila.SubItems.Add(proyecto.Descripcion);
                fila.SubItems.Add(proyecto.Comentario);
                lstProyecto.Items.Add(fila);
            }

        }


        private void frmProyectoInmobiliario_Load(object sender, EventArgs e)
        {
            //MOSTRAR EN LISTVIEW
            mostrar(CControladora.proyectos);
        }
        private void btnRegistrarProyecto_Click(object sender, EventArgs e)
        {
            //VERIFICAR QUE LOS CAMPOS ESTEN LLENOS
            if(txtCodigoProyecto.Text == "" || txtNombrePropietarioProyecto.Text == "" || txtMovilPropietarioProyecto.Text == "" || cbEstadoProyecto.Text == "" || txtCantHabitacionesProyecto.Text == "" || txtCantEstacionamientosProyecto.Text == "" || txtCuentaDeposito.Text == "" || txtMetrajeProyecto.Text == "" || txtPrecioProyecto.Text == "" || cbDistritoProyecto.Text == "" || txtDescripcionProyecto.Text == "" || txtComentarioProyecto.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos requeridos", "Falta de Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //VERIFICAR SI EL PROYECTO EXISTE
            if (inmobiliaria.ExisteProyectoInmobiliario(txtCodigoProyecto.Text))
            {
                MessageBox.Show("Este proyecto ya esta registrado", "Coincidencia de datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //CREAR NUEVO OBJETO
            CProyectoInmobiliario nuevo = new CProyectoInmobiliario();
            nuevo.Codigo = txtCodigoProyecto.Text;
            nuevo.NombrePropietario = txtNombrePropietarioProyecto.Text;
            nuevo.MovilPropietario = txtMovilPropietarioProyecto.Text;
            nuevo.Estado = cbEstadoProyecto.Text;
            nuevo.CantidadHabitaciones = int.Parse(txtCantHabitacionesProyecto.Text);
            nuevo.CantidadEstacionamientos = int.Parse(txtCantEstacionamientosProyecto.Text);
            nuevo.CuentaDeposito = txtCuentaDeposito.Text;
            nuevo.Metraje = double.Parse(txtMetrajeProyecto.Text);
            nuevo.Precio = double.Parse(txtPrecioProyecto.Text);
            nuevo.Distrito = cbDistritoProyecto.Text;
            nuevo.Descripcion = txtDescripcionProyecto.Text;
            nuevo.Comentario = txtComentarioProyecto.Text;

            //AGREGAR EL NUEVO PROYECTO A LA LISTA
            inmobiliaria.AgregarProyecto(nuevo);

            //MOSTRAR EN LISTVIEW
            mostrar(CControladora.proyectos);
        }

    }
}
