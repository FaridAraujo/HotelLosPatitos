using System;
using System.ComponentModel.DataAnnotations;

namespace HotelLosPatitos.Abstracciones.Modelos.Reservacion
{
	public class ReservacionDto
	{
		public int Id { get; set; }

		[Display(Name = "Nombre de la persona")]
		[Required]
		[MinLength(1)]
		public string NombreDeLaPersona { get; set; }

		[Display(Name = "Identificación")]
		[Required]
		[MinLength(1)]
		public string Identificacion { get; set; }

		[Display(Name = "Teléfono")]
		[Required]
		[MinLength(8)]
		public string Telefono { get; set; }

		[Display(Name = "Correo")]
		[Required]
		[EmailAddress]
		public string Correo { get; set; }

		[Display(Name = "Fecha de nacimiento")]
		[Required]
		[DataType(DataType.Date)]
		public DateTime? FechaNacimiento { get; set; }

		[Display(Name = "Dirección")]
		[Required]
		[MinLength(1)]
		public string Direccion { get; set; }

		[Display(Name = "Monto total")]
		public decimal MontoTotal { get; set; }

		[Display(Name = "Fecha inicio de reserva")]
		[Required]
		[DataType(DataType.Date)]
		public DateTime? FechaInicioReserva { get; set; }

		[Display(Name = "Fecha fin de reserva")]
		[Required]
		[DataType(DataType.Date)]
		public DateTime? FechaFinReserva { get; set; }

		[Display(Name = "Fecha de registro")]
		public DateTime FechaDeRegistro { get; set; }

		public int IdHabitacion { get; set; }
	}
}
