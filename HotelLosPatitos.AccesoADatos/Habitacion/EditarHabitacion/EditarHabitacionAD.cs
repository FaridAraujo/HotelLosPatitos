using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.EditarHabitacion;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using System.Linq;

namespace HotelLosPatitos.AccesoADatos.Habitacion.EditarHabitacion
{
	public class EditarHabitacionAD : IEditarHabitacionAD
	{
		Contexto _elContexto;

		public EditarHabitacionAD()
		{
			_elContexto = new Contexto();
		}

		public int Editar(HabitacionDto laHabitacionParaEditar)
		{
			Entidades.HabitacionEntidad laHabitacionEnBaseDeDatos = _elContexto.Habitaciones
				.Where(laHabitacionBuscada => laHabitacionBuscada.Id == laHabitacionParaEditar.Id)
				.FirstOrDefault();

			if (laHabitacionEnBaseDeDatos != null)
			{
				laHabitacionEnBaseDeDatos.CantidadDeHuespedesPermitidos = laHabitacionParaEditar.CantidadDeHuespedesPermitidos;
				laHabitacionEnBaseDeDatos.CantidadDeCamas = laHabitacionParaEditar.CantidadDeCamas;
				laHabitacionEnBaseDeDatos.EncargadoDeLimpieza = laHabitacionParaEditar.EncargadoDeLimpieza;
				laHabitacionEnBaseDeDatos.TipoDeHabitacion = laHabitacionParaEditar.TipoDeHabitacion;
				laHabitacionEnBaseDeDatos.CostoDeLimpieza = laHabitacionParaEditar.CostoDeLimpieza;
				laHabitacionEnBaseDeDatos.CostoDeReserva = laHabitacionParaEditar.CostoDeReserva;
				laHabitacionEnBaseDeDatos.FechaDeModificacion = laHabitacionParaEditar.FechaDeModificacion;
				laHabitacionEnBaseDeDatos.Estado = laHabitacionParaEditar.Estado;
				return _elContexto.SaveChanges();
			}
			else
			{
				return 0;
			}
		}
	}
}
