using HotelLosPatitos.Abstracciones.Modelos.Habitacion;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerHabitacionPorId
{
	public interface IObtenerHabitacionPorIdLN
	{
		HabitacionDto Obtener(int id);
	}
}
