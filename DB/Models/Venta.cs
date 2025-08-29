using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations.Schema;
using System.ComponentModel.DataAnnotations;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DB.Models
{
    public class Venta
    {
        [Key]
        [DatabaseGenerated(DatabaseGeneratedOption.Identity)]
        public int VentaID { get; set; }
        public int Factura { get; set; }
        public DateTime Fecha { get; set; }
        public decimal Total { get; set; }
        //Relaciones
        public int ClienteID { get; set; }

        public virtual Cliente? Cliente { get; set; }
        public virtual ICollection<DetalleVenta> DetalleVenta { get; set; }
    }
}
