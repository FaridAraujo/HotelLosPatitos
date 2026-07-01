using HotelLosPatitos.Abstracciones.Modelos.Habitacion;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.EditarHabitacion
{
	public interface IEditarHabitacionAD
	{
		int Editar(HabitacionDto laHabitacionParaEditar);
	}
}
