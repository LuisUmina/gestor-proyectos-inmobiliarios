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
    public partial class frmListarProyectosPorFiltros : Form
    {
        CControladora inmobiliaria = new CControladora();
        public frmListarProyectosPorFiltros()
        {
            InitializeComponent();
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

        private void btnBuscar_Click(object sender, EventArgs e)
        {
            if(cbDistrito.Text != "" && txtCantHabitaciones.Text == "" && txtMetraje.Text == "")
            {
                mostrar(inmobiliaria.ListarProyectosLibres(cbDistrito.Text, -1, -1));
            } 
            else if (cbDistrito.Text != "" && txtCantHabitaciones.Text != "" && txtMetraje.Text == "")
            {
                mostrar(inmobiliaria.ListarProyectosLibres(cbDistrito.Text,-1 , int.Parse(txtCantHabitaciones.Text)));
            }
            else if (cbDistrito.Text != "" && txtCantHabitaciones.Text == "" && txtMetraje.Text != "")
            {
                mostrar(inmobiliaria.ListarProyectosLibres(cbDistrito.Text, double.Parse(txtMetraje.Text), -1));
            }
            else if (cbDistrito.Text != "" && txtCantHabitaciones.Text != "" && txtMetraje.Text != "")
            {
                mostrar(inmobiliaria.ListarProyectosLibres(cbDistrito.Text, double.Parse(txtMetraje.Text), int.Parse(txtCantHabitaciones.Text)));
            }
        }
    }
}
