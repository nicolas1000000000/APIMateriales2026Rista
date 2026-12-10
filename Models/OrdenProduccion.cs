using System.ComponentModel.DataAnnotations;

namespace APIMateriales2026Rista.Models
{
    public class OrdenProduccion
    {
        [Key]
        public int OrdenProduccionID { get; set; }

        public string NumeroOrden { get; set; } = "";

        public int ProductoID { get; set; }

        public int Cantidad { get; set; }

        public DateTime FechaFabricacion { get; set; }

        public DateTime FechaCreacion { get; set; } = DateTime.Now;

        public decimal CostoTotal { get; set; }

        public string Estado { get; set; } = "Pendiente";

        public Producto? Producto { get; set; }

        public ICollection<DetalleOrdenProduccion> Detalles { get; set; }
            = new List<DetalleOrdenProduccion>();
    }
}