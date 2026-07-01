using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.EditarReservacion;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.ObtenerReservacionPorId;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Reservacion.ObtenerReservaciones;
using HotelLosPatitos.Abstracciones.Modelos.Reservacion;
using HotelLosPatitos.LogicaDeNegocio.Reservacion.EditarReservacion;
using HotelLosPatitos.LogicaDeNegocio.Reservacion.ObtenerReservacionPorId;
using HotelLosPatitos.LogicaDeNegocio.Reservacion.ObtenerReservaciones;
using System.Collections.Generic;
using System.Web.Mvc;

namespace HotelLosPatitos.UI.Controllers
{
	public class ReservaAdminController : Controller
	{
		private IObtenerReservacionesLN _obtenerReservacionesLN;
		private IObtenerReservacionPorIdLN _obtenerReservacionPorIdLN;
		private IEditarReservacionLN _editarReservacionLN;

		public ReservaAdminController()
		{
			_obtenerReservacionesLN = new ObtenerReservacionesLN();
			_obtenerReservacionPorIdLN = new ObtenerReservacionPorIdLN();
			_editarReservacionLN = new EditarReservacionLN();
		}

		// GET: ReservaAdmin/VerReservas/5
		public ActionResult VerReservas(int idHabitacion)
		{
			List<ReservacionDto> laListaDeReservaciones = _obtenerReservacionesLN.Obtener(idHabitacion);
			return View(laListaDeReservaciones);
		}

		// GET: ReservaAdmin/EditarReservacion/5
		public ActionResult EditarReservacion(int id)
		{
			ReservacionDto laReservacion = _obtenerReservacionPorIdLN.Obtener(id);
			return View(laReservacion);
		}

		// POST: ReservaAdmin/EditarReservacion/5
		[HttpPost]
		public ActionResult EditarReservacion(int id, ReservacionDto laReservacionParaActualizar)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					return View(laReservacionParaActualizar);
				}
				if (laReservacionParaActualizar.FechaFinReserva <= laReservacionParaActualizar.FechaInicioReserva)
				{
					ModelState.AddModelError("FechaFinReserva", "La fecha de fin debe ser posterior a la fecha de inicio.");
					return View(laReservacionParaActualizar);
				}
				bool seActualizo = _editarReservacionLN.Editar(laReservacionParaActualizar);
				if (seActualizo)
				{
					return RedirectToAction("VerReservas", new { idHabitacion = laReservacionParaActualizar.IdHabitacion });
				}
				return View(laReservacionParaActualizar);
			}
			catch
			{
				return View(laReservacionParaActualizar);
			}
		}
	}
}
