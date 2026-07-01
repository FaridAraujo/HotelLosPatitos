using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.ObtenerReservaciones;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using System.Collections.Generic;
using System.Linq;

namespace HotelLosPatitos.AccesoADatos.Reservacion.ObtenerReservaciones
{
	public class ObtenerReservacionesAD : IObtenerReservacionesAD
	{
		Contexto _elContexto;

		public ObtenerReservacionesAD()
		{
			_elContexto = new Contexto();
		}

		public List<ReservacionDto> Obtener(int idHabitacion)
		{
			List<ReservacionDto> laListaDeReservaciones = (from laReservacionEnBaseDeDatos in _elContexto.Reservaciones
														   where idHabitacion == 0 || laReservacionEnBaseDeDatos.IdHabitacion == idHabitacion
														   select new ReservacionDto
														   {
															   Id = laReservacionEnBaseDeDatos.Id,
															   NombreDeLaPersona = laReservacionEnBaseDeDatos.NombreDeLaPersona,
															   Identificacion = laReservacionEnBaseDeDatos.Identificacion,
															   Telefono = laReservacionEnBaseDeDatos.Telefono,
															   Correo = laReservacionEnBaseDeDatos.Correo,
															   FechaNacimiento = laReservacionEnBaseDeDatos.FechaNacimiento,
															   Direccion = laReservacionEnBaseDeDatos.Direccion,
															   MontoTotal = laReservacionEnBaseDeDatos.MontoTotal,
															   FechaInicioReserva = laReservacionEnBaseDeDatos.FechaInicioReserva,
															   FechaFinReserva = laReservacionEnBaseDeDatos.FechaFinReserva,
															   FechaDeRegistro = laReservacionEnBaseDeDatos.FechaDeRegistro,
															   IdHabitacion = laReservacionEnBaseDeDatos.IdHabitacion
														   }).ToList();
			return laListaDeReservaciones;
		}
	}
}
