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
    public partial class frmCliente : Form
    {
        CControladora inmobiliaria = new CControladora();
        public frmCliente()
        {
            InitializeComponent();
            mostrar(CControladora.proyectos);
        }

        private void mostrar(List<CProyectoInmobiliario> lista)
        {
            lstMostrarProyectos.Items.Clear();

            foreach (CProyectoInmobiliario proyecto in lista)
            {
                ListViewItem fila = new ListViewItem(proyecto.Codigo);
                fila.SubItems.Add(proyecto.NombrePropietario);
                fila.SubItems.Add(proyecto.MovilPropietario);
                lstMostrarProyectos.Items.Add(fila);
            }

        }

        private void btnRegistrarCliente_Click(object sender, EventArgs e)
        {
            //VERIFICAR QUE LOS CAMPOS ESTEN COMPLETOS
            if(txtNombreCliente.Text == "" || txtDNICliente.Text == "" || txtEmailCliente.Text == "" || txtMovilCliente.Text == "" || txtComentarioCliente.Text == "")
            {
                MessageBox.Show("Ingrese todos los campos requeridos", "Falta de Informacion", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //VERIFICAR QUE NO EXISTAN DIFERENTES CLIENTES CON EL MISMO DNI
            if(inmobiliaria.ExisteEsteCliente(txtDNICliente.Text, txtNombreCliente.Text))
            {
                MessageBox.Show("Ya hay un cliente registrado con ese DNI", "Coincidencia de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //VERIFICAR QUE EL MISMO CLIENTE NO ESTE REGISTRADO EN EL MISMO PROYECTO
            if(inmobiliaria.ExisteClienteEnProyecto(txtDNICliente.Text, lstMostrarProyectos.SelectedItems[0].Text))
            {
                MessageBox.Show("El cliente ya esta registrado", "Coincidencia de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //VERIFICAR QUE SELECCIONO UN O MAS PROYECTOS A AGREGAR EL CLIENTE
            if(lstMostrarProyectos.SelectedItems.Count == 0)
            {
                MessageBox.Show("Seleccione el/los proyectos donde desea agregar el cliente", "Falta de Datos", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                return;
            }

            //CREAR NUEVO CLIENTE
            CCliente nuevo = new CCliente();
            nuevo.Nombre = txtNombreCliente.Text;
            nuevo.DNI = txtDNICliente.Text;
            nuevo.Email = txtEmailCliente.Text;
            nuevo.Movil = txtMovilCliente.Text;
            nuevo.Comentario = txtComentarioCliente.Text;

            //AGREGAR AL NUEVO CLIENTE
            for(int i = 0; i < lstMostrarProyectos.SelectedItems.Count; i++)
            {
                inmobiliaria.AgregarClienteSegunProyecto(nuevo, lstMostrarProyectos.SelectedItems[i].Text);
                MessageBox.Show("Se agrego el cliente al proyecto con codigo" + lstMostrarProyectos.SelectedItems[i].Text);
            }
        }
    }
}
