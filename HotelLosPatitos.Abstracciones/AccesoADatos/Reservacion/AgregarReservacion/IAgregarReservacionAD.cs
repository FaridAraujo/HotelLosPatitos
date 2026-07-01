using HotelLosPatitos.Abstracciones.Modelos.Reservacion;

namespace HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.AgregarReservacion
{
	public interface IAgregarReservacionAD
	{
		int AgregarReservacion(ReservacionDto laReservacion);
	}
}
