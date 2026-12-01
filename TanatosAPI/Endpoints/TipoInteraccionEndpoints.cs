using Amazon.Lambda.Core;
using System.Diagnostics;
using TanatosAPI.Entities.Models;
using TanatosAPI.Entities.Others.TipoInteraccion;
using TanatosAPI.Exceptions;
using TanatosAPI.UseCases;

namespace TanatosAPI.Endpoints {
	public static class TipoInteraccionEndpoints {
		public static void MapTipoInteraccionEndpoints(this IEndpointRouteBuilder routes) {
			RouteGroupBuilder group = routes.MapGroup("/TipoInteraccion");
			group.MapObtenerVigentes();
			group.MapObtenerTodos();
			group.MapCrear();
			group.MapActualizar();
			group.MapEliminar();
		}

		private static void MapObtenerVigentes(this IEndpointRouteBuilder routes) {
			routes.MapGet("/Vigentes", async (IHostEnvironment environment, TipoInteraccionUseCase tipoInteraccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					List<TipoInteraccion> vigentes = await tipoInteraccionUseCase.ObtenerVigentes();
					List<SalTipoInteraccion> retorno = [.. vigentes.Select(v => new SalTipoInteraccion() {
						Id = v.Id,
						Nombre = v.Nombre,
					})];

					LambdaLogger.Log(
						$"[GET] - [TipoInteraccion] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de los tipos de interacciones vigentes - Cant. Registros: {retorno.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoInteraccion] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoInteraccion] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener los tipos de interacciones vigentes. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.Public");
		}

		private static void MapObtenerTodos(this IEndpointRouteBuilder routes) {
			routes.MapGet("/", async (IHostEnvironment environment, TipoInteraccionUseCase tipoInteraccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					List<TipoInteraccion> retorno = await tipoInteraccionUseCase.ObtenerTodos();

					LambdaLogger.Log(
						$"[GET] - [TipoInteraccion] - [ObtenerTodos] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de los tipos de interacciones - Cant. Registros: {retorno.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoInteraccion] - [ObtenerTodos] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoInteraccion] - [ObtenerTodos] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener los tipos de interacciones. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.All");
		}

		private static void MapCrear(this IEndpointRouteBuilder routes) {
			routes.MapPost("/", async (TipoInteraccion entrada, IHostEnvironment environment, TipoInteraccionUseCase tipoInteraccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					TipoInteraccion nuevo = await tipoInteraccionUseCase.Crear(entrada.Id, entrada.Nombre, entrada.Vigencia);

					LambdaLogger.Log(
						$"[POST] - [TipoInteraccion] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Creación exitosa del tipo de interacción - ID: {entrada.Id}.");
					return Results.Ok(nuevo);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[POST] - [TipoInteraccion] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[POST] - [TipoInteraccion] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la creación del tipo de interacción - ID: {entrada.Id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.All", "Sistema.Write.All");
		}

		private static void MapActualizar(this IEndpointRouteBuilder routes) {
			routes.MapPut("/", async (TipoInteraccion entrada, IHostEnvironment environment, TipoInteraccionUseCase tipoInteraccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					TipoInteraccion existente = await tipoInteraccionUseCase.Actualizar(entrada.Id, entrada.Nombre, entrada.Vigencia);

					LambdaLogger.Log(
						$"[PUT] - [TipoInteraccion] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Actualización exitosa del tipo de interacción - ID: {entrada.Id}.");
					return Results.Ok(existente);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[PUT] - [TipoInteraccion] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[PUT] - [TipoInteraccion] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la actualización del tipo de interacción - ID: {entrada.Id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.All", "Sistema.Write.All");
		}

		private static void MapEliminar(this IEndpointRouteBuilder routes) {
			routes.MapDelete("/{id}", async (long id, IHostEnvironment environment, TipoInteraccionUseCase tipoInteraccionUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					await tipoInteraccionUseCase.Eliminar(id);

					LambdaLogger.Log(
						$"[DELETE] - [TipoInteraccion] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Eliminación exitosa del tipo de interacción - ID: {id}.");
					return Results.Ok();
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[DELETE] - [TipoInteraccion] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[DELETE] - [TipoInteraccion] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la eliminación del tipo de interacción - ID: {id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Write.All");
		}
	}
}
