using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.AgregarHabitacion;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.EditarHabitacion;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.ObtenerTodasLasHabitaciones;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.LogicaDeNegocio.Habitacion.AgregarHabitacion;
using HotelLosPatitos.LogicaDeNegocio.Habitacion.EditarHabitacion;
using HotelLosPatitos.LogicaDeNegocio.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.LogicaDeNegocio.Habitacion.ObtenerTodasLasHabitaciones;
using System.Collections.Generic;
using System.Web.Mvc;

namespace HotelLosPatitos.UI.Controllers
{
	public class HabitacionController : Controller
	{
		private IObtenerTodasLasHabitacionesLN _obtenerTodasLasHabitacionesLN;
		private IObtenerHabitacionPorIdLN _obtenerHabitacionPorIdLN;
		private IAgregarHabitacionLN _agregarHabitacionLN;
		private IEditarHabitacionLN _editarHabitacionLN;

		public HabitacionController()
		{
			_obtenerTodasLasHabitacionesLN = new ObtenerTodasLasHabitacionesLN();
			_obtenerHabitacionPorIdLN = new ObtenerHabitacionPorIdLN();
			_agregarHabitacionLN = new AgregarHabitacionLN();
			_editarHabitacionLN = new EditarHabitacionLN();
		}

		// GET: Habitacion
		public ActionResult ObtenerTodasLasHabitaciones()
		{
			List<HabitacionDto> laListaDeHabitaciones = _obtenerTodasLasHabitacionesLN.Obtener();
			return View(laListaDeHabitaciones);
		}

		// GET: Habitacion/Registrar
		public ActionResult RegistrarHabitacion()
		{
			return View();
		}

		// POST: Habitacion/Registrar
		[HttpPost]
		public ActionResult RegistrarHabitacion(HabitacionDto laHabitacionAGuardar)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					return View(laHabitacionAGuardar);
				}
				bool seAgrego = _agregarHabitacionLN.Agregar(laHabitacionAGuardar);
				if (seAgrego)
				{
					return RedirectToAction("ObtenerTodasLasHabitaciones");
				}
				else
				{
					return View(laHabitacionAGuardar);
				}
			}
			catch
			{
				return View(laHabitacionAGuardar);
			}
		}

		// GET: Habitacion/Editar/5
		public ActionResult EditarHabitacion(int id)
		{
			HabitacionDto laHabitacion = _obtenerHabitacionPorIdLN.Obtener(id);
			return View(laHabitacion);
		}

		// POST: Habitacion/Editar/5
		[HttpPost]
		public ActionResult EditarHabitacion(int id, HabitacionDto laHabitacionParaActualizar)
		{
			try
			{
				if (!ModelState.IsValid)
				{
					return View(laHabitacionParaActualizar);
				}
				bool seActualizo = _editarHabitacionLN.Editar(laHabitacionParaActualizar);
				if (seActualizo)
				{
					return RedirectToAction("ObtenerTodasLasHabitaciones");
				}
				return View(laHabitacionParaActualizar);
			}
			catch
			{
				return View(laHabitacionParaActualizar);
			}
		}
	}
}
