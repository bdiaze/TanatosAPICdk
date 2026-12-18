using Npgsql;
using TanatosAPI.Entities.Models;
using TanatosAPI.Exceptions;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;
using TanatosAPI.Repositories;

namespace TanatosAPI.Business {
	public class ContactoBcp(IDateTimeProvider dateTimeProvider, IContactoDao contactoDao) : IContactoBcp {
		public bool EstaVigente(Contacto? item) {
			return item != null && item.Vigencia;
		}

		public bool PerteneceCliente(Contacto item, long idCliente) {
			return item.IdCliente == idCliente;
		}

		public List<Contacto> FiltrarVigentes(List<Contacto> items) {
			return [.. items.Where(c => EstaVigente(c))];
		}

		public async Task<Contacto?> Obtener(long id, bool filtrarVigente = false, bool validarVigencia = false, long? validarIdCliente = null, NpgsqlTransaction? transaction = null) {
			Contacto? item = (await contactoDao.Obtener([id], transaction)).FirstOrDefault();
			if (validarVigencia && !EstaVigente(item)) throw new ErrorValidacion(TipoErrorValidacion.NoVigente, "El contacto no existe o no está vigente", "El contacto es inválido.");
			if (item != null) {
				if (validarIdCliente != null && !PerteneceCliente(item, validarIdCliente.Value)) throw new ErrorValidacion(TipoErrorValidacion.NoPertenece, "El contacto no pertenece al cliente", "El contacto es inválido.");
			}

			// Se aplican los filtros...
			if (filtrarVigente && !EstaVigente(item)) return null;
			return item;
		}

		public async Task<List<Contacto>> ObtenerPorCliente(HashSet<long> idsClientes, bool filtrarVigente = false, NpgsqlTransaction? transaction = null) {
			List<Contacto> items = await contactoDao.ObtenerPorCliente(idsClientes, transaction);
			if (filtrarVigente) items = FiltrarVigentes(items);
			return items;
		}

		public async Task<Contacto> Crear(long idCliente, long idTipoContacto, string valor, bool principal, NpgsqlTransaction? transaction = null) {
			Contacto nuevo = new() {
				Id = 0,
				IdCliente = idCliente,
				IdTipoContacto = idTipoContacto,
				Valor = valor,
				Principal = principal,
				FechaCreacion = dateTimeProvider.UtcNow,
				FechaEliminacion = null,
				Vigencia = true
			};
			nuevo.Id = await contactoDao.Insertar(nuevo, transaction);
			return nuevo;
		}

		public async Task Actualizar(Contacto item, NpgsqlTransaction? transaction = null) {
			await contactoDao.Actualizar(item, transaction);
		}

		public async Task Eliminar(Contacto item, NpgsqlTransaction? transaction = null) {
			if (EstaVigente(item)) {
				item.FechaEliminacion = dateTimeProvider.UtcNow;
				item.Vigencia = false;
				await contactoDao.Actualizar(item, transaction);
			}
		}
	}
}
