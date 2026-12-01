using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace HorariosDesktop
{
    internal class Solicitud
    {
        public long id { get; set; }
        public String nombre_completo { get; set; }
        public String fechas { get; set; }
        public String estado { get; set; }
        public String motivo { get; set; }
    }
}
