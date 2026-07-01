using HotelLosPatitos.Abstracciones.Modelos.Habitacion;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.AgregarHabitacion
{
	public interface IAgregarHabitacionAD
	{
		int AgregarHabitacion(HabitacionDto laHabitacion);
	}
}
