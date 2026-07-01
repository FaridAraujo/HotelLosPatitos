using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.AgregarReservacion;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using HotelLosPatitos.AccesoADatos.Entidades;

namespace HotelLosPatitos.AccesoADatos.Reservacion.AgregarReservacion
{
	public class AgregarReservacionAD : IAgregarReservacionAD
	{
		Contexto _elContexto;

		public AgregarReservacionAD()
		{
			_elContexto = new Contexto();
		}

		public int AgregarReservacion(ReservacionDto laReservacion)
		{
			ReservacionEntidad reservacionAGuardar = ConvertirObjetoEntidad(laReservacion);
			_elContexto.Reservaciones.Add(reservacionAGuardar);
			int cantidadDeRegistrosAlmacenados = _elContexto.SaveChanges();
			return cantidadDeRegistrosAlmacenados;
		}

		private ReservacionEntidad ConvertirObjetoEntidad(ReservacionDto laReservacion)
		{
			return new ReservacionEntidad
			{
				NombreDeLaPersona = laReservacion.NombreDeLaPersona,
				Identificacion = laReservacion.Identificacion,
				Telefono = laReservacion.Telefono,
				Correo = laReservacion.Correo,
				FechaNacimiento = laReservacion.FechaNacimiento.Value,
				Direccion = laReservacion.Direccion,
				MontoTotal = laReservacion.MontoTotal,
				FechaInicioReserva = laReservacion.FechaInicioReserva.Value,
				FechaFinReserva = laReservacion.FechaFinReserva.Value,
				FechaDeRegistro = laReservacion.FechaDeRegistro,
				IdHabitacion = laReservacion.IdHabitacion
			};
		}
	}
}
