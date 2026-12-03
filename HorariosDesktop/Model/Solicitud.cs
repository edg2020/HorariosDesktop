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
        public String profesor { get; set; }
        public DateTime fecha_solicitud { get; set; }
        public List<DateTime> fechas { get; set; }
        public String estado { get; set; }
        public String motivo { get; set; }
    }
}
