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
    public partial class frmMain : Form
    {
        public frmMain()
        {
            InitializeComponent();
        }

        private void proyectoInmobiliarioToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProyectoInmobiliario form = new frmProyectoInmobiliario();
            form.Show();
        }

        private void clienteToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmCliente form = new frmCliente();
            form.Show();
        }

        private void listarProyectosPorFiltrosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmListarProyectosPorFiltros form = new frmListarProyectosPorFiltros();
            form.Show();
        }

        private void proyectosVendidosConSumaPreciosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmProyectosVendidosConSumaPrecios form = new frmProyectosVendidosConSumaPrecios();
            form.Show();
        }

        private void actualizarComentariosToolStripMenuItem_Click(object sender, EventArgs e)
        {
            frmActualizarComentarios form = new frmActualizarComentarios();
            form.Show();
        }
    }
}
