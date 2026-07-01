using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.ObtenerReservaciones;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.ObtenerReservaciones;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using HotelLosPatitos.AccesoADatos.Reservacion.ObtenerReservaciones;
using System.Collections.Generic;
using System.Linq;

namespace HotelLosPatitos.LogicaDeNegocio.Reservacion.ObtenerReservaciones
{
	public class ObtenerReservacionesLN : IObtenerReservacionesLN
	{
		IObtenerReservacionesAD _obtenerReservacionesAD;

		public ObtenerReservacionesLN()
		{
			_obtenerReservacionesAD = new ObtenerReservacionesAD();
		}

		public List<ReservacionDto> Obtener(int idHabitacion)
		{
			List<ReservacionDto> laListaDeReservaciones = _obtenerReservacionesAD.Obtener(idHabitacion);
			laListaDeReservaciones = laListaDeReservaciones.OrderBy(laReservacion => laReservacion.FechaDeRegistro).ToList();
			return laListaDeReservaciones;
		}
	}
}
