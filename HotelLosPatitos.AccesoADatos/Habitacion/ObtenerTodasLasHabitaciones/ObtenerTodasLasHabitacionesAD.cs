using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerTodasLasHabitaciones;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using System.Collections.Generic;
using System.Linq;

namespace HotelLosPatitos.AccesoADatos.Habitacion.ObtenerTodasLasHabitaciones
{
	public class ObtenerTodasLasHabitacionesAD : IObtenerTodasLasHabitacionesAD
	{
		Contexto _elContexto;

		public ObtenerTodasLasHabitacionesAD()
		{
			_elContexto = new Contexto();
		}

		public List<HabitacionDto> Obtener()
		{
			List<HabitacionDto> laListaDeHabitaciones = (from laHabitacionEnBaseDeDatos in _elContexto.Habitaciones
														 select new HabitacionDto
														 {
															 Id = laHabitacionEnBaseDeDatos.Id,
															 CodigoDeHabitacion = laHabitacionEnBaseDeDatos.CodigoDeHabitacion,
															 NombreDeHabitacion = laHabitacionEnBaseDeDatos.NombreDeHabitacion,
															 CantidadDeHuespedesPermitidos = laHabitacionEnBaseDeDatos.CantidadDeHuespedesPermitidos,
															 CantidadDeCamas = laHabitacionEnBaseDeDatos.CantidadDeCamas,
															 CantidadDeBanos = laHabitacionEnBaseDeDatos.CantidadDeBanos,
															 Ubicacion = laHabitacionEnBaseDeDatos.Ubicacion,
															 EncargadoDeLimpieza = laHabitacionEnBaseDeDatos.EncargadoDeLimpieza,
															 TipoDeHabitacion = laHabitacionEnBaseDeDatos.TipoDeHabitacion,
															 CostoDeLimpieza = laHabitacionEnBaseDeDatos.CostoDeLimpieza,
															 CostoDeReserva = laHabitacionEnBaseDeDatos.CostoDeReserva,
															 FechaDeRegistro = laHabitacionEnBaseDeDatos.FechaDeRegistro,
															 FechaDeModificacion = laHabitacionEnBaseDeDatos.FechaDeModificacion,
															 Estado = laHabitacionEnBaseDeDatos.Estado
														 }).ToList();
			return laListaDeHabitaciones;
		}
	}
}
