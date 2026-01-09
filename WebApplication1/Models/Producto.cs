using System.ComponentModel.DataAnnotations;

namespace WebApplication1.Models
{
    public class Producto
    {
        public int PROId {  get; set; }
        public string PRONombre {  get; set; }
        public double PROPrecio {  get; set; }
        public int PROStock {  get; set; }

	}
}
