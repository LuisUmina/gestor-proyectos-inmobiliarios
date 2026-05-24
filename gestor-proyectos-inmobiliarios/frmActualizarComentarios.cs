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
    public partial class frmActualizarComentarios : Form
    {
        CControladora inmobiliaria = new CControladora();
        public frmActualizarComentarios()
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
                fila.SubItems.Add(proyecto.Comentario);
                lstProyecto.Items.Add(fila);
            }

        }

        private void frmActualizarComentarios_Load(object sender, EventArgs e)
        {
            mostrar(CControladora.proyectos);
        }

        private void btnActualizar_Click(object sender, EventArgs e)
        {
            inmobiliaria.ActulalizarComentarioDeProyecto(lstProyecto.SelectedItems[0].Text, textBox1.Text);
            mostrar(CControladora.proyectos);
        }
    }
}
