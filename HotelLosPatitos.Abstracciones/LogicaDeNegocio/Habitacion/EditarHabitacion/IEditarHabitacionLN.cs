using HotelLosPatitos.Abstracciones.Modelos.Habitacion;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.EditarHabitacion
{
	public interface IEditarHabitacionLN
	{
		bool Editar(HabitacionDto laHabitacionAEditar);
	}
}
