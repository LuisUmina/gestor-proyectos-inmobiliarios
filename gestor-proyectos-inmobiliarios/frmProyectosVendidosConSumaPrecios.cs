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
    public partial class frmProyectosVendidosConSumaPrecios : Form
    {
        CControladora inmobiliaria = new CControladora();
        public frmProyectosVendidosConSumaPrecios()
        {
            InitializeComponent();
        }

        private void frmProyectosVendidosConSumaPrecios_Load(object sender, EventArgs e)
        {

            listView1.Items.Clear();

            foreach (CProyectoInmobiliario proyecto in inmobiliaria.RetornarProyectosVendidos())
            {
                ListViewItem fila = new ListViewItem(proyecto.Codigo);
                fila.SubItems.Add(proyecto.NombrePropietario);

                fila.SubItems.Add(proyecto.Precio.ToString());
                listView1.Items.Add(fila);
            }

            double suma = 0.0;

            foreach(CProyectoInmobiliario proyecto in inmobiliaria.RetornarProyectosVendidos())
            {
                suma += proyecto.Precio;
            }

            lblSuma.Text = suma.ToString();
        }
    }
}
