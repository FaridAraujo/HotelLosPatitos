using HotelLosPatitos.Abstracciones.Modelos.Habitacion;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerHabitacionPorId
{
	public interface IObtenerHabitacionPorIdAD
	{
		HabitacionDto Obtener(int id);
	}
}
