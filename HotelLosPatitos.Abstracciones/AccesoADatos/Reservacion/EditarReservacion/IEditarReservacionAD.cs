using HotelLosPatitos.Abstracciones.Modelos.Reservacion;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.EditarReservacion
{
	public interface IEditarReservacionAD
	{
		int Editar(ReservacionDto laReservacionParaEditar);
	}
}
