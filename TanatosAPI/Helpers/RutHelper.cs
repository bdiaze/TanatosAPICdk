using System.Text.RegularExpressions;

namespace TanatosAPI.Helpers {
	public static class RutHelper {
		public static bool RutValido(string rut) {
			if (string.IsNullOrWhiteSpace(rut)) return false;

			rut = Regex.Replace(rut.ToUpper(), @"[^0-9K]", "", RegexOptions.NonBacktracking);

			if (rut.Length < 2) return false;

			string rutNumerico = rut[..^1];
			char digitoVerificador = rut[^1];

			if (!long.TryParse(rutNumerico, out long numero) || numero == 0) return false;

			int suma = 0;
			int multiplicador = 2;
			for (int i = rutNumerico.Length - 1; i >= 0; i--) {
				suma += int.Parse(rutNumerico[i].ToString()) * multiplicador;
				multiplicador++;
				if (multiplicador > 7) multiplicador = 2;
			}

			int resultado = 11 - (suma % 11);

			char digitoCalculado = resultado switch { 
				11 => '0',
				10 => 'K',
				_ => char.Parse(resultado.ToString())
			};

			return digitoVerificador == digitoCalculado;
		}
	}
}
