using HotelLosPatitos.AccesoADatos.Entidades;
using System.Data.Entity;

namespace HotelLosPatitos.AccesoADatos
{
	public class Contexto : DbContext
	{
		public Contexto()
		{
		}

		public DbSet<HabitacionEntidad> Habitaciones { get; set; }
		public DbSet<ReservacionEntidad> Reservaciones { get; set; }
	}
}

