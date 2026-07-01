using HotelLosPatitos.Abstracciones.AccesoADatos.Reservacion.AgregarReservacion;
using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.General.Fechas;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.AgregarReservacion;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using HotelLosPatitos.AccesoADatos.Reservacion.AgregarReservacion;
using HotelLosPatitos.AccesoADatos.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.LogicaDeNegocio.General.Fechas;
using System;

namespace HotelLosPatitos.LogicaDeNegocio.Reservacion.AgregarReservacion
{
	public class AgregarReservacionLN : IAgregarReservacionLN
	{
		IAgregarReservacionAD _agregarReservacionAD;
		IObtenerHabitacionPorIdAD _obtenerHabitacionPorIdAD;
		IFechasLN _fechas;

		public AgregarReservacionLN()
		{
			_agregarReservacionAD = new AgregarReservacionAD();
			_obtenerHabitacionPorIdAD = new ObtenerHabitacionPorIdAD();
			_fechas = new FechasLN();
		}

		public bool Agregar(ReservacionDto laReservacionAGuardar)
		{
			HabitacionDto laHabitacion = _obtenerHabitacionPorIdAD.Obtener(laReservacionAGuardar.IdHabitacion);
			int cantidadDiasReserva = (int)(laReservacionAGuardar.FechaFinReserva.Value - laReservacionAGuardar.FechaInicioReserva.Value).TotalDays;
			laReservacionAGuardar.MontoTotal = (cantidadDiasReserva * laHabitacion.CostoDeReserva) + laHabitacion.CostoDeLimpieza;
			laReservacionAGuardar.FechaDeRegistro = _fechas.ObtenerFechaActual();
			int cantidadDeDatosAlmacenados = _agregarReservacionAD.AgregarReservacion(laReservacionAGuardar);
			return cantidadDeDatosAlmacenados > 0;
		}
	}
}
