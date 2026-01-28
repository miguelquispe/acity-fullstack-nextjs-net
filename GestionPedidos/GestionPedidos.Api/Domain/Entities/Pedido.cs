
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using System;

namespace GestionPedidos.Api.Domain.Entities
{
	public class Pedido
	{
		public int Id { get; set; }

		[Required]
		[StringLength(50)]
		public string NumeroPedido { get; set; }

		[Required]
		[StringLength(150)]
		public string Cliente { get; set; }

		[Required]
		public DateTime Fecha { get; set; }

		[Required]
		[Column(TypeName = "decimal(10,2)")]
		public decimal Total { get; set; }

		[Required]
		[StringLength(50)]
		public string Estado { get; set; }
	}
}
