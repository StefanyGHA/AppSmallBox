using System.ComponentModel.DataAnnotations;

namespace AppSmallBox.Models
{
	public class Cliente
	{
		[Key]
		[Display(Name = "Cliente ID")]
		public int ClienteId { get; set; }

		[Required]
		[Display(Name = "Cliente ID")]

		public string Nombre { get; set; }

		public string Email { get; set; }

		public string Paquete { get; set; }

		public decimal Precio { get; set; }

		public string Departamento { get; set; }

		public string Envio { get; set; }

		[Display(Name = "Fecha Envio")]

		public DateTime FechaEnvio { get; set; }
	}
}
