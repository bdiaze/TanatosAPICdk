using Amazon.Lambda.Core;
using System.Diagnostics;
using System.Security.Claims;
using TanatosAPI.Entities.Models;
using TanatosAPI.Entities.Others.Contacto;
using TanatosAPI.Entities.Others.Interaccion;
using TanatosAPI.Exceptions;
using TanatosAPI.Helpers;
using TanatosAPI.UseCases;

namespace TanatosAPI.Endpoints {
	public static class InteraccionEndpoints {
		public static void MapInteraccionEndpoints(this IEndpointRouteBuilder routes) {
			RouteGroupBuilder group = routes.MapGroup("/Interaccion");
			group.MapObtenerVigentesPorCliente();
			group.MapCrearEndpoint();
			group.MapActualizarEndpoint();
			group.MapEliminarEndpoint();
		}

		private static void MapObtenerVigentesPorCliente(this IEndpointRouteBuilder routes) {
			routes.MapGet("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, IHostEnvironment environment, ClaimsPrincipal user, InteraccionUseCase interaccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					List<Interaccion> items = await interaccionUseCase.ObtenerPorCliente(sub, idNegocio, idCliente);
					List<SalInteraccion> retorno = [.. items.Select(i => new SalInteraccion() {
						Id = i.Id,
						IdClienteRelacionado = i.ClienteRelacionado?.Id,
						NombreClienteRelacionado = i.ClienteRelacionado?.Nombre,
						IdContactoRelacionado = i.ContactoRelacionado?.Id,
						ValorContactoRelacionado = i.ContactoRelacionado?.Valor,
						IdTipoContactoContactoRelacionado = i.ContactoRelacionado?.TipoContacto?.Id,
						NombreTipoContactoContactoRelacionado = i.ContactoRelacionado?.TipoContacto?.Nombre,
						IdTipoInteraccion = i.TipoInteraccion?.Id,
						NombreTipoInteraccion = i.TipoInteraccion?.Nombre,
						FechaInteraccion = i.FechaInteraccion,
						Detalle = i.Detalle
					})];

					LambdaLogger.Log(
						$"[GET] - [Interaccion] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de las interacciones vigentes - Cant. Registros: {retorno.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [Interaccion] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [Interaccion] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener las interacciones vigentes. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Sistema.Read.Public");
		}

		private static void MapCrearEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPost("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, EntInteraccionCrear entrada, IHostEnvironment environment, ClaimsPrincipal user, InteraccionUseCase interaccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Interaccion nuevo = await interaccionUseCase.Crear(
						sub,
						idNegocio,
						idCliente,
						entrada.IdClienteRelacionado,
						entrada.IdContactoRelacionado,
						entrada.IdTipoInteraccion,
						entrada.FechaInteraccion,
						entrada.Detalle
					);

					SalInteraccion retorno = new() {
						Id = nuevo.Id,
						IdClienteRelacionado = nuevo.ClienteRelacionado?.Id,
						NombreClienteRelacionado = nuevo.ClienteRelacionado?.Nombre,
						IdContactoRelacionado = nuevo.ContactoRelacionado?.Id,
						ValorContactoRelacionado = nuevo.ContactoRelacionado?.Valor,
						IdTipoContactoContactoRelacionado = nuevo.ContactoRelacionado?.TipoContacto?.Id,
						NombreTipoContactoContactoRelacionado = nuevo.ContactoRelacionado?.TipoContacto?.Nombre,
						IdTipoInteraccion = nuevo.TipoInteraccion?.Id,
						NombreTipoInteraccion = nuevo.TipoInteraccion?.Nombre,
						FechaInteraccion = nuevo.FechaInteraccion,
						Detalle = nuevo.Detalle
					};

					LambdaLogger.Log(
						$"[POST] - [Interaccion] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Creación exitosa de la interacción - ID: {retorno.Id}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[POST] - [Interaccion] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[POST] - [Interaccion] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la creación de la interacción. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self", "Sistema.Read.Public");
		}

		private static void MapActualizarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPut("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, EntInteraccionActualizar entrada, IHostEnvironment environment, ClaimsPrincipal user, InteraccionUseCase interaccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Interaccion existente = await interaccionUseCase.Actualizar(
						sub,
						idNegocio,
						idCliente,
						entrada.Id,
						entrada.IdClienteRelacionado,
						entrada.IdContactoRelacionado,
						entrada.IdTipoInteraccion,
						entrada.FechaInteraccion,
						entrada.Detalle
					);

					SalInteraccion retorno = new() {
						Id = existente.Id,
						IdClienteRelacionado = existente.ClienteRelacionado?.Id,
						NombreClienteRelacionado = existente.ClienteRelacionado?.Nombre,
						IdContactoRelacionado = existente.ContactoRelacionado?.Id,
						ValorContactoRelacionado = existente.ContactoRelacionado?.Valor,
						IdTipoContactoContactoRelacionado = existente.ContactoRelacionado?.TipoContacto?.Id,
						NombreTipoContactoContactoRelacionado = existente.ContactoRelacionado?.TipoContacto?.Nombre,
						IdTipoInteraccion = existente.TipoInteraccion?.Id,
						NombreTipoInteraccion = existente.TipoInteraccion?.Nombre,
						FechaInteraccion = existente.FechaInteraccion,
						Detalle = existente.Detalle
					};

					LambdaLogger.Log(
						$"[PUT] - [Interaccion] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Actualización exitosa de la interacción - ID: {entrada.Id}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[PUT] - [Interaccion] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[PUT] - [Interaccion] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la actualización de la interacción - ID: {entrada.Id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self", "Sistema.Read.Public");
		}

		private static void MapEliminarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapDelete("/{idNegocio}/{idCliente}/{idInteraccion}", async (long idNegocio, long idCliente, long idInteraccion, IHostEnvironment environment, ClaimsPrincipal user, InteraccionUseCase interaccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					await interaccionUseCase.Eliminar(sub, idNegocio, idCliente, idInteraccion);

					LambdaLogger.Log(
						$"[DELETE] - [Interaccion] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Eliminación exitosa de la interacción - ID: {idInteraccion}.");
					return Results.Ok();
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Interaccion] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Interaccion] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la eliminación de la interacción - ID: {idInteraccion}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Write.Self");
		}
	}
}
