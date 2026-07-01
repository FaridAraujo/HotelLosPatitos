using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.AccesoADatos.Habitacion.ObtenerHabitacionPorId;

namespace HotelLosPatitos.LogicaDeNegocio.Habitacion.ObtenerHabitacionPorId
{
	public class ObtenerHabitacionPorIdLN : IObtenerHabitacionPorIdLN
	{
		IObtenerHabitacionPorIdAD _obtenerHabitacionPorIdAD;

		public ObtenerHabitacionPorIdLN()
		{
			_obtenerHabitacionPorIdAD = new ObtenerHabitacionPorIdAD();
		}

		public HabitacionDto Obtener(int id)
		{
			HabitacionDto laHabitacion = _obtenerHabitacionPorIdAD.Obtener(id);
			return laHabitacion;
		}
	}
}
