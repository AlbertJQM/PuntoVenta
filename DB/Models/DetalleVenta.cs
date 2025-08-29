using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Text.Json.Serialization;
using System.Threading.Tasks;

namespace DB.Models
{
    public class DetalleVenta
    {
        public int DetalleVentaID { get; set; }
        public int Cantidad { get; set; }
        public decimal Subtotal { get; set; }
        //Relaciones
        public int ProductoID { get; set; }
        public int VentaID { get; set; }
        public virtual Producto ?Producto { get; set; }
        [JsonIgnore]
        public virtual Venta ?Venta { get; set; }
    }
}
