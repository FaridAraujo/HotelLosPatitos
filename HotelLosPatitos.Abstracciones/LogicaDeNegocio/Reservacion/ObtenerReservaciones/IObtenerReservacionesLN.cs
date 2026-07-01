using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using System.Collections.Generic;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.ObtenerReservaciones
{
	public interface IObtenerReservacionesLN
	{
		List<ReservacionDto> Obtener(int idHabitacion);
	}
}
