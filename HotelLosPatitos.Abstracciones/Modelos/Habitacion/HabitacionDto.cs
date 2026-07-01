using System;
using System.ComponentModel.DataAnnotations;

namespace HotelLosPatitos.Abstracciones.Modelos.Habitacion
{
	public class HabitacionDto
	{
		public int Id { get; set; }

		[Display(Name = "Código de habitación")]
		[Required]
		[MinLength(1)]
		public string CodigoDeHabitacion { get; set; }

		[Display(Name = "Nombre de habitación")]
		[Required]
		[MinLength(1)]
		public string NombreDeHabitacion { get; set; }

		[Display(Name = "Cantidad de huéspedes permitidos")]
		[Required]
		[Range(1, int.MaxValue, ErrorMessage = "Debe ser mayor a 0")]
		public int CantidadDeHuespedesPermitidos { get; set; }

		[Display(Name = "Cantidad de camas")]
		[Required]
		public int CantidadDeCamas { get; set; }

		[Display(Name = "Cantidad de baños")]
		[Required]
		public int CantidadDeBanos { get; set; }

		[Display(Name = "Ubicación")]
		[Required]
		[MinLength(1)]
		public string Ubicacion { get; set; }

		[Display(Name = "Encargado de limpieza")]
		[Required]
		[MinLength(1)]
		public string EncargadoDeLimpieza { get; set; }

		[Display(Name = "Tipo de habitación")]
		[Required]
		public int TipoDeHabitacion { get; set; }

		[Display(Name = "Costo de limpieza")]
		[Required]
		[Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0")]
		public decimal CostoDeLimpieza { get; set; }

		[Display(Name = "Costo de reserva")]
		[Required]
		[Range(0.01, double.MaxValue, ErrorMessage = "Debe ser mayor a 0")]
		public decimal CostoDeReserva { get; set; }

		[Display(Name = "Fecha de registro")]
		public DateTime FechaDeRegistro { get; set; }

		[Display(Name = "Fecha de modificación")]
		public DateTime? FechaDeModificacion { get; set; }

		[Display(Name = "Estado")]
		public bool Estado { get; set; }
	}
}
