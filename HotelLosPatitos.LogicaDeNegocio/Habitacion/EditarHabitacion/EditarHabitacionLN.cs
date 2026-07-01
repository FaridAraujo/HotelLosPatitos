using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.EditarHabitacion;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.General.Fechas;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.EditarHabitacion;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.AccesoADatos.Habitacion.EditarHabitacion;
using HotelLosPatitos.LogicaDeNegocio.General.Fechas;

namespace HotelLosPatitos.LogicaDeNegocio.Habitacion.EditarHabitacion
{
	public class EditarHabitacionLN : IEditarHabitacionLN
	{
		IEditarHabitacionAD _editarHabitacionAD;
		IFechasLN _fechasLN;

		public EditarHabitacionLN()
		{
			_editarHabitacionAD = new EditarHabitacionAD();
			_fechasLN = new FechasLN();
		}

		public bool Editar(HabitacionDto laHabitacionAEditar)
		{
			laHabitacionAEditar.FechaDeModificacion = _fechasLN.ObtenerFechaActual();
			int cantidadDeDatosAlmacenados = _editarHabitacionAD.Editar(laHabitacionAEditar);
			return cantidadDeDatosAlmacenados > 0;
		}
	}
}
