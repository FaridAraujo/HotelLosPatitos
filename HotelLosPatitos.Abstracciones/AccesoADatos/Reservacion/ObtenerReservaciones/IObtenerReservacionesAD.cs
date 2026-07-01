using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using System.Collections.Generic;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.ObtenerReservaciones
{
	public interface IObtenerReservacionesAD
	{
		List<ReservacionDto> Obtener(int idHabitacion);
	}
}
