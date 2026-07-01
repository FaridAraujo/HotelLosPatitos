using HotelLosPatitos.Abstracciones.LogicaDeNegocio.General.Fechas;
using System;
using System.Configuration;

namespace HotelLosPatitos.LogicaDeNegocio.General.Fechas
{
	public class FechasLN : IFechasLN
	{
		public DateTime ObtenerFechaActual()
		{
			int zonaHoraria = int.Parse(ConfigurationManager.AppSettings["ZonaHoraria"]);
			return DateTime.UtcNow.AddHours(zonaHoraria);
		}
	}
}

