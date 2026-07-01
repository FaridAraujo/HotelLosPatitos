using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerTodasLasHabitaciones;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.AgregarReservacion;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.ObtenerReservacionPorId;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using HotelLosPatitos.LogicaDeNegocio.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.LogicaDeNegocio.Habitacion.ObtenerTodasLasHabitaciones;
using HotelLosPatitos.LogicaDeNegocio.Reservacion.AgregarReservacion;
using HotelLosPatitos.LogicaDeNegocio.Reservacion.ObtenerReservacionPorId;
using System.Collections.Generic;
using System.Linq;
using System.Web.Mvc;

namespace HotelLosPatitos.UI.Controllers
{
	public class ReservaController : Controller
	{
		private IObtenerTodasLasHabitacionesLN _obtenerTodasLasHabitacionesLN;
		private IObtenerHabitacionPorIdLN _obtenerHabitacionPorIdLN;
		private IAgregarReservacionLN _agregarReservacionLN;
		private IObtenerReservacionPorIdLN _obtenerReservacionPorIdLN;

		public ReservaController()
		{
			_obtenerTodasLasHabitacionesLN = new ObtenerTodasLasHabitacionesLN();
			_obtenerHabitacionPorIdLN = new ObtenerHabitacionPorIdLN();
			_agregarReservacionLN = new AgregarReservacionLN();
			_obtenerReservacionPorIdLN = new ObtenerReservacionPorIdLN();
		}

		// GET: Reserva
		public ActionResult ObtenerHabitacionesDisponibles()
		{
			List<HabitacionDto> laListaDeHabitaciones = _obtenerTodasLasHabitacionesLN.Obtener();
			laListaDeHabitaciones = laListaDeHabitaciones.Where(laHabitacion => laHabitacion.Estado == true).ToList();
			return View(laListaDeHabitaciones);
		}

		// GET: Reserva/BuscarReservacion
		public ActionResult BuscarReservacion(int idReservacion)
		{
			ReservacionDto laReservacion = _obtenerReservacionPorIdLN.Obtener(idReservacion);
			if (laReservacion == null)
			{
				TempData["MensajeNoEncontrado"] = "Estimado usuario, no se ha encontrado la reservación, favor realice una.";
				return RedirectToAction("ObtenerHabitacionesDisponibles");
			}
			return View(laReservacion);
		}

		// GET: Reserva/Reservar/5
		public ActionResult Reservar(int idHabitacion)
		{
			HabitacionDto laHabitacion = _obtenerHabitacionPorIdLN.Obtener(idHabitacion);
			ReservacionDto laReservacion = new ReservacionDto();
			laReservacion.IdHabitacion = laHabitacion.Id;
			return View(laReservacion);
		}

		// POST: Reserva/Reservar
		[HttpPost]
		public ActionResult Reservar(ReservacionDto laReservacionAGuardar)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					return View(laReservacionAGuardar);
				}
				if (laReservacionAGuardar.FechaFinReserva <= laReservacionAGuardar.FechaInicioReserva)
				{
					ModelState.AddModelError("FechaFinReserva", "La fecha de fin debe ser posterior a la fecha de inicio.");
					return View(laReservacionAGuardar);
				}
				bool seAgrego = _agregarReservacionLN.Agregar(laReservacionAGuardar);
				if (seAgrego)
				{
					return RedirectToAction("ObtenerHabitacionesDisponibles");
				}
				else
				{
					return View(laReservacionAGuardar);
				}
			}
			catch
			{
				return View(laReservacionAGuardar);
			}
		}
	}
}
