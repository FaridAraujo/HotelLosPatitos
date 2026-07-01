using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.ObtenerReservacionPorId;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using System.Linq;

namespace HotelLosPatitos.AccesoADatos.Reservacion.ObtenerReservacionPorId
{
	public class ObtenerReservacionPorIdAD : IObtenerReservacionPorIdAD
	{
		Contexto _elContexto;

		public ObtenerReservacionPorIdAD()
		{
			_elContexto = new Contexto();
		}

		public ReservacionDto Obtener(int id)
		{
			ReservacionDto laReservacionEnBaseDeDatos = (from laReservacion in _elContexto.Reservaciones
														 where laReservacion.Id == id
														 select new ReservacionDto
														 {
															 Id = laReservacion.Id,
															 NombreDeLaPersona = laReservacion.NombreDeLaPersona,
															 Identificacion = laReservacion.Identificacion,
															 Telefono = laReservacion.Telefono,
															 Correo = laReservacion.Correo,
															 FechaNacimiento = laReservacion.FechaNacimiento,
															 Direccion = laReservacion.Direccion,
															 MontoTotal = laReservacion.MontoTotal,
															 FechaInicioReserva = laReservacion.FechaInicioReserva,
															 FechaFinReserva = laReservacion.FechaFinReserva,
															 FechaDeRegistro = laReservacion.FechaDeRegistro,
															 IdHabitacion = laReservacion.IdHabitacion
														 }).FirstOrDefault();
			return laReservacionEnBaseDeDatos;
		}
	}
}
