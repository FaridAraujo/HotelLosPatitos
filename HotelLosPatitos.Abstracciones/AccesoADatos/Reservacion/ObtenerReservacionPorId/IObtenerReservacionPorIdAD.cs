using HotelLosPatitos.Abstracciones.Modelos.Reservacion;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.ObtenerReservacionPorId
{
	public interface IObtenerReservacionPorIdAD
	{
		ReservacionDto Obtener(int id);
	}
}
