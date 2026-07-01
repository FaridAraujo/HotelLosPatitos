using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerTodasLasHabitaciones;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerTodasLasHabitaciones;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.AccesoADatos.Habitacion.ObtenerTodasLasHabitaciones;
using System.Collections.Generic;
using System.Linq;

namespace HotelLosPatitos.LogicaDeNegocio.Habitacion.ObtenerTodasLasHabitaciones
{
	public class ObtenerTodasLasHabitacionesLN : IObtenerTodasLasHabitacionesLN
	{
		IObtenerTodasLasHabitacionesAD _obtenerTodasLasHabitacionesAD;

		public ObtenerTodasLasHabitacionesLN()
		{
			_obtenerTodasLasHabitacionesAD = new ObtenerTodasLasHabitacionesAD();
		}

		public List<HabitacionDto> Obtener()
		{
			List<HabitacionDto> laListaDeHabitaciones = _obtenerTodasLasHabitacionesAD.Obtener();
			laListaDeHabitaciones = laListaDeHabitaciones.OrderBy(laHabitacion => laHabitacion.NombreDeHabitacion).ToList();
			return laListaDeHabitaciones;
		}
	}
}
