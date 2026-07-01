using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.AgregarHabitacion;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.AccesoADatos.Entidades;

namespace HotelLosPatitos.AccesoADatos.Habitacion.AgregarHabitacion
{
	public class AgregarHabitacionAD : IAgregarHabitacionAD
	{
		Contexto _elContexto;

		public AgregarHabitacionAD()
		{
			_elContexto = new Contexto();
		}

		public int AgregarHabitacion(HabitacionDto laHabitacion)
		{
			HabitacionEntidad habitacionAGuardar = ConvertirObjetoEntidad(laHabitacion);
			_elContexto.Habitaciones.Add(habitacionAGuardar);
			int cantidadDeRegistrosAlmacenados = _elContexto.SaveChanges();
			return cantidadDeRegistrosAlmacenados;
		}

		private HabitacionEntidad ConvertirObjetoEntidad(HabitacionDto laHabitacion)
		{
			return new HabitacionEntidad
			{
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
				Estado = laHabitacion.Estado
			};
		}
	}
}
