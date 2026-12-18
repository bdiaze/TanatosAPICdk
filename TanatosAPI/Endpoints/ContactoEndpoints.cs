using Amazon.Lambda.Core;
using Microsoft.AspNetCore.Mvc;
using System.Diagnostics;
using System.Security.Claims;
using TanatosAPI.Entities.Models;
using TanatosAPI.Entities.Others.Cliente;
using TanatosAPI.Entities.Others.Contacto;
using TanatosAPI.Exceptions;
using TanatosAPI.Helpers;
using TanatosAPI.UseCases;

namespace TanatosAPI.Endpoints {
	public static class ContactoEndpoints {
		public static void MapContactoEndpoints(this IEndpointRouteBuilder routes) {
			RouteGroupBuilder group = routes.MapGroup("/Contacto");
			group.MapObtenerVigentesPorCliente();
			group.MapCrearEndpoint();
			group.MapActualizarEndpoint();
			group.MapEliminarEndpoint();
		}

		private static void MapObtenerVigentesPorCliente(this IEndpointRouteBuilder routes) {
			routes.MapGet("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, IHostEnvironment environment, ClaimsPrincipal user, ContactoUseCase contactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					List<Contacto> items = await contactoUseCase.ObtenerPorCliente(sub, idNegocio, idCliente);
					List<SalContacto> retorno = [.. items.Select(i => new SalContacto() {
						Id = i.Id,
						IdTipoContacto = i.TipoContacto?.Id,
						NombreTipoContacto = i.TipoContacto?.Nombre,
						Valor = i.Valor,
						Principal = i.Principal,
					})];

					LambdaLogger.Log(
						$"[GET] - [Contacto] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de los contactos vigentes - Cant. Registros: {retorno.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [Contacto] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [Contacto] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener los contactos vigentes. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Sistema.Read.Public");
		}

		private static void MapCrearEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPost("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, EntContactoCrear entrada, IHostEnvironment environment, ClaimsPrincipal user, ContactoUseCase contactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Contacto nuevo = await contactoUseCase.Crear(
						sub,
						idNegocio,
						idCliente, 
						entrada.IdTipoContacto,
						entrada.Valor,
						entrada.Principal
					);

					SalContacto retorno = new() {
						Id = nuevo.Id,
						IdTipoContacto = nuevo.TipoContacto?.Id,
						NombreTipoContacto = nuevo.TipoContacto?.Nombre,
						Valor = nuevo.Valor,
						Principal = nuevo.Principal
					};

					LambdaLogger.Log(
						$"[POST] - [Contacto] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Creación exitosa del contacto - ID: {retorno.Id}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[POST] - [Contacto] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[POST] - [Contacto] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la creación del contacto. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self", "Sistema.Read.Public");
		}

		private static void MapActualizarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPut("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, EntContactoActualizar entrada, IHostEnvironment environment, ClaimsPrincipal user, ContactoUseCase contactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Contacto existente = await contactoUseCase.Actualizar(
						sub,
						idNegocio,
						idCliente,
						entrada.Id,
						entrada.IdTipoContacto,
						entrada.Valor,
						entrada.Principal
					);

					SalContacto retorno = new() {
						Id = existente.Id,
						IdTipoContacto = existente.TipoContacto?.Id,
						NombreTipoContacto = existente.TipoContacto?.Nombre,
						Valor = existente.Valor,
						Principal = existente.Principal
					};

					LambdaLogger.Log(
						$"[PUT] - [Contacto] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Actualización exitosa del contacto - ID: {entrada.Id}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[PUT] - [Contacto] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[PUT] - [Contacto] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la actualización del contacto - ID: {entrada.Id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self", "Sistema.Read.Public");
		}

		private static void MapEliminarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapDelete("/{idNegocio}/{idCliente}/{idContacto}", async (long idNegocio, long idCliente, long idContacto, IHostEnvironment environment, ClaimsPrincipal user, ContactoUseCase contactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					await contactoUseCase.Eliminar(sub, idNegocio, idCliente, idContacto);

					LambdaLogger.Log(
						$"[DELETE] - [Contacto] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Eliminación exitosa del contacto - ID: {idContacto}.");
					return Results.Ok();
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Contacto] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Contacto] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la eliminación del contacto - ID: {idContacto}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Write.Self");
		}
	}
}
