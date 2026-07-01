using HotelLosPatitos.Abstracciones.Modelos.Habitacion;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.AgregarHabitacion
{
	public interface IAgregarHabitacionLN
	{
		bool Agregar(HabitacionDto laHabitacionAGuardar);
	}
}
