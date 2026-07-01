using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.ObtenerReservacionPorId;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.ObtenerReservacionPorId;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using HotelLosPatitos.AccesoADatos.Reservacion.ObtenerReservacionPorId;

namespace HotelLosPatitos.LogicaDeNegocio.Reservacion.ObtenerReservacionPorId
{
	public class ObtenerReservacionPorIdLN : IObtenerReservacionPorIdLN
	{
		IObtenerReservacionPorIdAD _obtenerReservacionPorIdAD;

		public ObtenerReservacionPorIdLN()
		{
			_obtenerReservacionPorIdAD = new ObtenerReservacionPorIdAD();
		}

		public ReservacionDto Obtener(int id)
		{
			ReservacionDto laReservacion = _obtenerReservacionPorIdAD.Obtener(id);
			return laReservacion;
		}
	}
}
