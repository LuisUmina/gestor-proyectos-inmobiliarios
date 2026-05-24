using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace gestor_proyectos_inmobiliarios
{
    class CControladora
    {
        public static List<CProyectoInmobiliario> proyectos = new List<CProyectoInmobiliario>();

        public CControladora()
        {
           
        }

        //METODOS

        //-> Agregar nuevo proyecto
        public void AgregarProyecto(CProyectoInmobiliario nuevo)
        {
            proyectos.Add(nuevo);
        }

        //-> Agregar cliente a proyecto
        public void AgregarClienteSegunProyecto(CCliente nuevo, String code)
        {
            CProyectoInmobiliario buscar = proyectos.Find(a => a.Codigo.Equals(code));
            buscar.Clientes.Add(nuevo);
        }

        //-> Verificar si el proyecto existe
        public bool ExisteProyectoInmobiliario(String code)
        {
            return proyectos.Exists(a => a.Codigo.Equals(code));
        }

        //-> Verificar si el cliente existe en el mismo proyecto
        public bool ExisteClienteEnProyecto(String codeCliente, String codeProyecto)
        {
            CProyectoInmobiliario buscarProyecto = proyectos.Find(a => a.Codigo.Equals(codeProyecto));

            return buscarProyecto.Clientes.Exists(a => a.DNI.Equals(codeCliente));
        }

        //-> El DNI es único por lo que no se debe permitir tener dos o más clientes con el mismo DNI. (pero el cliente si puede estar en diferentes proyectos)
        public bool ExisteEsteCliente(String _DNI, String _Nombre)
        {
            foreach(CProyectoInmobiliario proyecto in proyectos)
            {
                bool verificar = proyecto.Clientes.Exists(a => (a.DNI.Equals(_DNI) && a.Nombre != _Nombre));
                if (verificar)
                {
                    return true;
                }
            }
            return false;
        }

        //-> Listar proyectos LIBRES segun DISTRITO y (opcional: metraje - cant habitaciones)
        public List<CProyectoInmobiliario> ListarProyectosLibres(String _distrito, double _metraje, int _cantHabitaciones) //(Obligatorio, defecto:-1, defecto:-1)
        {
            List<CProyectoInmobiliario> tempProyectos = new List<CProyectoInmobiliario>();

            foreach(CProyectoInmobiliario proyecto in proyectos)
            {
                if(_distrito != "" && _metraje == -1 && _cantHabitaciones == -1)
                {
                    if (proyecto.Distrito == _distrito && proyecto.Estado == "Libre")
                        tempProyectos.Add(proyecto);
                }
                else if(_distrito != "" && _metraje != -1 && _cantHabitaciones == -1)
                {
                    if (proyecto.Distrito == _distrito && proyecto.Metraje == _metraje && proyecto.Estado == "Libre")
                        tempProyectos.Add(proyecto);
                }
                else if (_distrito != "" && _metraje == -1 && _cantHabitaciones != -1)
                {
                    if (proyecto.Distrito == _distrito && proyecto.CantidadHabitaciones == _cantHabitaciones && proyecto.Estado == "Libre")
                        tempProyectos.Add(proyecto);
                }
                else if (_distrito != "" && _metraje != -1 && _cantHabitaciones != -1)
                {
                    if (proyecto.Distrito == _distrito && proyecto.Metraje == _metraje && proyecto.CantidadHabitaciones == _cantHabitaciones && proyecto.Estado == "Libre")
                        tempProyectos.Add(proyecto);
                }

            }
            return tempProyectos;
        }

        //-> Listar proyectos VENDIDOS (luego indicar la suma de sus precios)
        public List<CProyectoInmobiliario> RetornarProyectosVendidos()
        {
            return proyectos.FindAll(a => a.Estado.Equals("Firmado")).ToList();
        }

        //-> Actualizar comentarios de un proyecto
        public void ActulalizarComentarioDeProyecto(String codeProyecto, String nuevoComentario)
        {
            CProyectoInmobiliario buscar = proyectos.Find(a => a.Codigo.Equals(codeProyecto));

            buscar.Comentario = nuevoComentario; //VERIFICAR
        }
    }
}
