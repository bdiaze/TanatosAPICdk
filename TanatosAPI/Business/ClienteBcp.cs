using Npgsql;
using System.Transactions;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;
using TanatosAPI.Repositories;

namespace TanatosAPI.Business {
	public class ClienteBcp(IDateTimeProvider dateTimeProvider, IClienteDao clienteDao) : IClienteBcp {
		public bool EstaVigente(Cliente? item) {
			return item != null && item.Vigencia;
		}

		public bool Pertenece(Cliente item, string sub) {
			return item.Sub == sub;
		}

		public bool PerteneceNegocio(Cliente item, long idNegocio) {
			return item.IdNegocio == idNegocio;
		}

		public bool PerteneceClientePadre(Cliente item, long idClientePadre) {
			return item.IdClientePadre == idClientePadre;
		}

		public List<Cliente> FiltrarVigentes(List<Cliente> items) {
			return [.. items.Where(c => EstaVigente(c))];
		}

		public async Task<Cliente?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, string? validarSub = null, long? validarIdNegocio = null, long? validarIdClientePadre = null, bool forUpdate = false, NpgsqlTransaction? transaction = null) {
			Cliente? item = (await clienteDao.Obtener([id], forUpdate, transaction)).FirstOrDefault();
			if (validarVigencia && !EstaVigente(item)) throw new ErrorValidacion(TipoErrorValidacion.NoVigente, "El cliente no existe o no está vigente", "El cliente es inválido.");
			if (item != null) {
				if (validarSub != null && !Pertenece(item, validarSub)) throw new ErrorValidacion(TipoErrorValidacion.NoPertenece, "El cliente no pertenece al usuario", "El cliente es inválido.");
				if (validarIdNegocio != null && !PerteneceNegocio(item, validarIdNegocio.Value)) throw new ErrorValidacion(TipoErrorValidacion.NoPertenece, "El cliente no pertenece al negocio", "El cliente es inválido.");
				if (validarIdClientePadre != null && !PerteneceClientePadre(item, validarIdClientePadre.Value)) throw new ErrorValidacion(TipoErrorValidacion.NoPertenece, "El cliente no pertenece al cliente padre", "El cliente es inválido.");
			}

			// Se aplican los filtros...
			if (filtrarVigente && !EstaVigente(item)) return null;
			return item;
		}

		public async Task<List<Cliente>> ObtenerConPaginacion(string sub, long idNegocio, short tipoCliente, long? idClientePadre = null, bool? vigencia = true, long? primerId = null, int? cantidad = 50, string? busqueda = null, NpgsqlTransaction? transaction = null) {
			return await clienteDao.ObtenerConPaginacion(sub, idNegocio, tipoCliente, idClientePadre, vigencia, primerId, cantidad, busqueda, transaction);
		}

		public async Task<Cliente> Crear(string sub, long idNegocio, short tipoPersona, short tipoCliente, string? rut, string nombre, long? idClientePadre, string? observacion, NpgsqlTransaction? transaction = null) {
			Cliente nuevo = new() {
				Id = 0,
				Sub = sub,
				IdNegocio = idNegocio,
				TipoPersona = tipoPersona,
				TipoCliente = tipoCliente,
				Rut = rut,
				Nombre = nombre,
				IdClientePadre = idClientePadre,
				Observacion = observacion,
				FechaCreacion = dateTimeProvider.UtcNow,
				FechaEliminacion = null,
				Vigencia = true
			};
			nuevo.Id = await clienteDao.Insertar(nuevo, transaction);
			return nuevo;
		}

		public async Task Actualizar(Cliente item, NpgsqlTransaction? transaction = null) {
			await clienteDao.Actualizar(item, transaction);
		}

		public async Task Eliminar(Cliente item, NpgsqlTransaction? transaction = null) {
			if (EstaVigente(item)) {
				item.FechaEliminacion = dateTimeProvider.UtcNow;
				item.Vigencia = false;
				await clienteDao.Actualizar(item, transaction);
			}
		}
	}
}
