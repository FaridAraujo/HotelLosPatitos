using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.EditarReservacion;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using System.Linq;

namespace HotelLosPatitos.AccesoADatos.Reservacion.EditarReservacion
{
	public class EditarReservacionAD : IEditarReservacionAD
	{
		Contexto _elContexto;

		public EditarReservacionAD()
		{
			_elContexto = new Contexto();
		}

		public int Editar(ReservacionDto laReservacionParaEditar)
		{
			Entidades.ReservacionEntidad laReservacionEnBaseDeDatos = _elContexto.Reservaciones.Where(laReservacion => laReservacion.Id == laReservacionParaEditar.Id).FirstOrDefault();
			laReservacionEnBaseDeDatos.NombreDeLaPersona = laReservacionParaEditar.NombreDeLaPersona;
			laReservacionEnBaseDeDatos.Identificacion = laReservacionParaEditar.Identificacion;
			laReservacionEnBaseDeDatos.Telefono = laReservacionParaEditar.Telefono;
			laReservacionEnBaseDeDatos.Correo = laReservacionParaEditar.Correo;
			laReservacionEnBaseDeDatos.FechaNacimiento = laReservacionParaEditar.FechaNacimiento.Value;
			laReservacionEnBaseDeDatos.Direccion = laReservacionParaEditar.Direccion;
			laReservacionEnBaseDeDatos.MontoTotal = laReservacionParaEditar.MontoTotal;
			laReservacionEnBaseDeDatos.FechaInicioReserva = laReservacionParaEditar.FechaInicioReserva.Value;
			laReservacionEnBaseDeDatos.FechaFinReserva = laReservacionParaEditar.FechaFinReserva.Value;
			int cantidadDeRegistrosActualizados = _elContexto.SaveChanges();
			return cantidadDeRegistrosActualizados;
		}
	}
}
