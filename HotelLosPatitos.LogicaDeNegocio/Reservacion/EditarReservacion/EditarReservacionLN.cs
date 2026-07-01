using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.EditarReservacion;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.EditarReservacion;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using HotelLosPatitos.AccesoADatos.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.AccesoADatos.Reservacion.EditarReservacion;

namespace HotelLosPatitos.LogicaDeNegocio.Reservacion.EditarReservacion
{
	public class EditarReservacionLN : IEditarReservacionLN
	{
		IEditarReservacionAD _editarReservacionAD;
		IObtenerHabitacionPorIdAD _obtenerHabitacionPorIdAD;

		public EditarReservacionLN()
		{
			_editarReservacionAD = new EditarReservacionAD();
			_obtenerHabitacionPorIdAD = new ObtenerHabitacionPorIdAD();
		}

		public bool Editar(ReservacionDto laReservacionAEditar)
		{
			HabitacionDto laHabitacion = _obtenerHabitacionPorIdAD.Obtener(laReservacionAEditar.IdHabitacion);
			int cantidadDiasReserva = (int)(laReservacionAEditar.FechaFinReserva.Value - laReservacionAEditar.FechaInicioReserva.Value).TotalDays;
			laReservacionAEditar.MontoTotal = (cantidadDiasReserva * laHabitacion.CostoDeReserva) + laHabitacion.CostoDeLimpieza;
			int cantidadDeRegistrosActualizados = _editarReservacionAD.Editar(laReservacionAEditar);
			return cantidadDeRegistrosActualizados > 0;
		}
	}
}
