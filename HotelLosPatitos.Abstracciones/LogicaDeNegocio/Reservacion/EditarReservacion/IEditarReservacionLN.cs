using HotelLosPatitos.Abstracciones.Modelos.Reservacion;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.EditarReservacion
{
	public interface IEditarReservacionLN
	{
		bool Editar(ReservacionDto laReservacionAEditar);
	}
}
