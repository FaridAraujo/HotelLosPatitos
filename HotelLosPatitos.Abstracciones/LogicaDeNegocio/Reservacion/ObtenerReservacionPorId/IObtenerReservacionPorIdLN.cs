using HotelLosPatitos.Abstracciones.Modelos.Reservacion;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.ObtenerReservacionPorId
{
	public interface IObtenerReservacionPorIdLN
	{
		ReservacionDto Obtener(int id);
	}
}
