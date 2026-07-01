using HotelLosPatitos.Abstracciones.Modelos.Reservacion;

namespace HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.AgregarReservacion
{
	public interface IAgregarReservacionLN
	{
		bool Agregar(ReservacionDto laReservacionAGuardar);
	}
}
