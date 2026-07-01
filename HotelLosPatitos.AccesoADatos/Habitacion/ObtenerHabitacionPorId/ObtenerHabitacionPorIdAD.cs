using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.ObtenerHabitacionPorId;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using System.Linq;

namespace HotelLosPatitos.AccesoADatos.Habitacion.ObtenerHabitacionPorId
{
	public class ObtenerHabitacionPorIdAD : IObtenerHabitacionPorIdAD
	{
		Contexto _elContexto;

		public ObtenerHabitacionPorIdAD()
		{
			_elContexto = new Contexto();
		}

		public HabitacionDto Obtener(int id)
		{
			HabitacionDto laHabitacionEnBaseDeDatos = (from laHabitacion in _elContexto.Habitaciones
													   where laHabitacion.Id == id
													   select new HabitacionDto
													   {
														   Id = laHabitacion.Id,
														   CodigoDeHabitacion = laHabitacion.CodigoDeHabitacion,
														   NombreDeHabitacion = laHabitacion.NombreDeHabitacion,
														   CantidadDeHuespedesPermitidos = laHabitacion.CantidadDeHuespedesPermitidos,
														   CantidadDeCamas = laHabitacion.CantidadDeCamas,
														   CantidadDeBanos = laHabitacion.CantidadDeBanos,
														   Ubicacion = laHabitacion.Ubicacion,
														   EncargadoDeLimpieza = laHabitacion.EncargadoDeLimpieza,
														   TipoDeHabitacion = laHabitacion.TipoDeHabitacion,
														   CostoDeLimpieza = laHabitacion.CostoDeLimpieza,
														   CostoDeReserva = laHabitacion.CostoDeReserva,
														   FechaDeRegistro = laHabitacion.FechaDeRegistro,
														   FechaDeModificacion = laHabitacion.FechaDeModificacion,
														   Estado = laHabitacion.Estado
													   }).FirstOrDefault();
			return laHabitacionEnBaseDeDatos;
		}
	}
}
