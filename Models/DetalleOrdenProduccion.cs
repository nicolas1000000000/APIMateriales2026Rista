using System.ComponentModel.DataAnnotations;

namespace APIMateriales2026Rista.Models
{
    public class DetalleOrdenProduccion
    {
        [Key]
        public int DetalleOrdenProduccionID { get; set; }

        public int OrdenProduccionID { get; set; }

        public int MaterialID { get; set; }

        public string DescripcionMaterial { get; set; } = "";

        public decimal CantidadPorUnidad { get; set; }

        public decimal CantidadNecesaria { get; set; }

        public decimal PrecioUnitario { get; set; }

        public decimal Subtotal { get; set; }

        public OrdenProduccion? OrdenProduccion { get; set; }

        public Material? Material { get; set; }
    }
}