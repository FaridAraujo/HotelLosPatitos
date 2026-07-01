using HotelLosPatitos.Abstracciones.AccesoADatos.Habitacion.AgregarHabitacion;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.General.Fechas;
using HotelLosPatitos.Abstracciones.LogicaDeNegocio.Habitacion.AgregarHabitacion;
using HotelLosPatitos.Abstracciones.Modelos.Habitacion;
using HotelLosPatitos.AccesoADatos.Habitacion.AgregarHabitacion;
using HotelLosPatitos.LogicaDeNegocio.General.Fechas;

namespace HotelLosPatitos.LogicaDeNegocio.Habitacion.AgregarHabitacion
{
	public class AgregarHabitacionLN : IAgregarHabitacionLN
	{
		IAgregarHabitacionAD _agregarHabitacionAD;
		IFechasLN _fechas;

		public AgregarHabitacionLN()
		{
			_agregarHabitacionAD = new AgregarHabitacionAD();
			_fechas = new FechasLN();
		}

		public bool Agregar(HabitacionDto laHabitacionAGuardar)
		{
			laHabitacionAGuardar.Estado = true;
			laHabitacionAGuardar.FechaDeRegistro = _fechas.ObtenerFechaActual();
			int cantidadDeDatosAlmacenados = _agregarHabitacionAD.AgregarHabitacion(laHabitacionAGuardar);
			return cantidadDeDatosAlmacenados > 0;
		}
	}
}
