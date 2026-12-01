using Amazon.Lambda.Core;
using System.Diagnostics;
using TanatosAPI.Entities.Models;
using TanatosAPI.Entities.Others.TipoContacto;
using TanatosAPI.Exceptions;
using TanatosAPI.UseCases;

namespace TanatosAPI.Endpoints {
	public static class TipoContactoEndpoints {
		public static void MapTipoContactoEndpoints(this IEndpointRouteBuilder routes) {
			RouteGroupBuilder group = routes.MapGroup("/TipoContacto");
			group.MapObtenerVigentes();
			group.MapObtenerTodos();
			group.MapCrear();
			group.MapActualizar();
			group.MapEliminar();
		}

		private static void MapObtenerVigentes(this IEndpointRouteBuilder routes) {
			routes.MapGet("/Vigentes", async (IHostEnvironment environment, TipoContactoUseCase tipoContactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					List<TipoContacto> vigentes = await tipoContactoUseCase.ObtenerVigentes();
					List<SalTipoContacto> retorno = [.. vigentes.Select(v => new SalTipoContacto() {
						Id = v.Id,
						Nombre = v.Nombre,
						RegexValidacion = v.RegexValidacion
					})];

					LambdaLogger.Log(
						$"[GET] - [TipoContacto] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de los tipos de contactos vigentes - Cant. Registros: {retorno.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoContacto] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoContacto] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener los tipos de contactos vigentes. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.Public");
		}

		private static void MapObtenerTodos(this IEndpointRouteBuilder routes) {
			routes.MapGet("/", async (IHostEnvironment environment, TipoContactoUseCase tipoContactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					List<TipoContacto> retorno = await tipoContactoUseCase.ObtenerTodos();

					LambdaLogger.Log(
						$"[GET] - [TipoContacto] - [ObtenerTodos] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de los tipos de contactos - Cant. Registros: {retorno.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoContacto] - [ObtenerTodos] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [TipoContacto] - [ObtenerTodos] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener los tipos de contactos. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.All");
		}

		private static void MapCrear(this IEndpointRouteBuilder routes) {
			routes.MapPost("/", async (TipoContacto entrada, IHostEnvironment environment, TipoContactoUseCase tipoContactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					TipoContacto nuevo = await tipoContactoUseCase.Crear(entrada.Id, entrada.Nombre, entrada.RegexValidacion, entrada.Vigencia);

					LambdaLogger.Log(
						$"[POST] - [TipoContacto] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Creación exitosa del tipo de contacto - ID: {entrada.Id}.");
					return Results.Ok(nuevo);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[POST] - [TipoContacto] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[POST] - [TipoContacto] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la creación del tipo de contacto - ID: {entrada.Id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.All", "Sistema.Write.All");
		}

		private static void MapActualizar(this IEndpointRouteBuilder routes) {
			routes.MapPut("/", async (TipoContacto entrada, IHostEnvironment environment, TipoContactoUseCase tipoContactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					TipoContacto existente = await tipoContactoUseCase.Actualizar(entrada.Id, entrada.Nombre, entrada.RegexValidacion, entrada.Vigencia);

					LambdaLogger.Log(
						$"[PUT] - [TipoContacto] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Actualización exitosa del tipo de contacto - ID: {entrada.Id}.");
					return Results.Ok(existente);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[PUT] - [TipoContacto] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[PUT] - [TipoContacto] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la actualización del tipo de contacto - ID: {entrada.Id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Read.All", "Sistema.Write.All");
		}

		private static void MapEliminar(this IEndpointRouteBuilder routes) {
			routes.MapDelete("/{id}", async (long id, IHostEnvironment environment, TipoContactoUseCase tipoContactoUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					await tipoContactoUseCase.Eliminar(id);

					LambdaLogger.Log(
						$"[DELETE] - [TipoContacto] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Eliminación exitosa del tipo de contacto - ID: {id}.");
					return Results.Ok();
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[DELETE] - [TipoContacto] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[DELETE] - [TipoContacto] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la eliminación del tipo de contacto - ID: {id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Sistema.Write.All");
		}
	}
}
