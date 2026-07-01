using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using System.Collections.Generic;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerTodasLasHabitaciones
{
	public interface IObtenerTodasLasHabitacionesLN
	{
		List<HabitacionDto> Obtener();
	}
}
