using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
namespace gestor_proyectos_inmobiliarios

{
    class CProyectoInmobiliario
    {
        public String Codigo { get; set; }
        public String NombrePropietario { get; set; }
        public String MovilPropietario { get; set; }
        public String Estado { get; set; }
        public int CantidadHabitaciones { get; set; }
        public int CantidadEstacionamientos { get; set; }
        public String CuentaDeposito { get; set; }
        public double Metraje { get; set; }
        public double Precio { get; set; }
        public String Distrito { get; set; }
        public String Descripcion { get; set; }
        public String Comentario { get; set; }
        public List<CCliente> Clientes { get; set; }

        public CProyectoInmobiliario()
        {
            Clientes = new List<CCliente>();
        }
    }
}
