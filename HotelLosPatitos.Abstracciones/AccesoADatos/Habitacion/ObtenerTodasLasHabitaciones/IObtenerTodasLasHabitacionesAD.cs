using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using System.Collections.Generic;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerTodasLasHabitaciones
{
	public interface IObtenerTodasLasHabitacionesAD
	{
		List<HabitacionDto> Obtener();
	}
}
