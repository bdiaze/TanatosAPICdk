using Amazon.Lambda.Core;
using System.Diagnostics;
using System.Security.Claims;
using TanatosAPI.Entities.Models;
using TanatosAPI.Entities.Others.Contacto;
using TanatosAPI.Entities.Others.Tarea;
using TanatosAPI.Exceptions;
using TanatosAPI.Helpers;
using TanatosAPI.UseCases;

namespace TanatosAPI.Endpoints {
	public static class TareaEndpoints {
		public static void MapTareaEndpoints(this IEndpointRouteBuilder routes) {
			RouteGroupBuilder group = routes.MapGroup("/Tarea");
			group.MapObtenerVigentesPorCliente();
			group.MapCrearEndpoint();
			group.MapActualizarEndpoint();
			group.MapCompletarEndpoint();
			group.MapEliminarEndpoint();
		}

		private static void MapObtenerVigentesPorCliente(this IEndpointRouteBuilder routes) {
			routes.MapGet("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, IHostEnvironment environment, ClaimsPrincipal user, TareaUseCase tareaUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					List<Tarea> items = await tareaUseCase.ObtenerPorCliente(sub, idNegocio, idCliente);
					List<SalTarea> retorno = [.. items.Select(i => new SalTarea() {
						Id = i.Id,
						Descripcion = i.Descripcion,
						FechaVencimiento = i.FechaVencimiento,
						Estado = i.Estado,
						FechaCompletitud = i.FechaCompletitud
					})];

					LambdaLogger.Log(
						$"[GET] - [Tarea] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de las tareas vigentes - Cant. Registros: {retorno.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [Tarea] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [Tarea] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener las tareas vigentes. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self");
		}

		private static void MapCrearEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPost("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, EntTareaCrear entrada, IHostEnvironment environment, ClaimsPrincipal user, TareaUseCase tareaUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Tarea nuevo = await tareaUseCase.Crear(sub, idNegocio, idCliente, entrada.Descripcion, entrada.FechaVencimiento);

					SalTarea retorno = new() {
						Id = nuevo.Id,
						Descripcion = nuevo.Descripcion,
						FechaVencimiento = nuevo.FechaVencimiento,
						Estado = nuevo.Estado,
						FechaCompletitud = nuevo.FechaCompletitud
					};

					LambdaLogger.Log(
						$"[POST] - [Tarea] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Creación exitosa de la tarea - ID: {retorno.Id}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[POST] - [Tarea] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[POST] - [Tarea] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la creación de la tarea. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self");
		}

		private static void MapActualizarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPut("/{idNegocio}/{idCliente}/{idTarea}", async (long idNegocio, long idCliente, long idTarea, EntTareaActualizar entrada, IHostEnvironment environment, ClaimsPrincipal user, TareaUseCase tareaUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Tarea existente = await tareaUseCase.Actualizar(
						sub,
						idNegocio,
						idCliente,
						idTarea,
						entrada.Descripcion,
						entrada.FechaVencimiento
					);

					SalTarea retorno = new() {
						Id = existente.Id,
						Descripcion = existente.Descripcion,
						FechaVencimiento = existente.FechaVencimiento,
						Estado = existente.Estado,
						FechaCompletitud = existente.FechaCompletitud
					};

					LambdaLogger.Log(
						$"[PUT] - [Tarea] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Actualización exitosa de la tarea - ID: {idTarea}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[PUT] - [Tarea] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[PUT] - [Tarea] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la actualización de la tarea - ID: {idTarea}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self");
		}

		private static void MapCompletarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPut("/{idNegocio}/{idCliente}/{idTarea}/Completar", async (long idNegocio, long idCliente, long idTarea, IHostEnvironment environment, ClaimsPrincipal user, TareaUseCase tareaUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Tarea existente = await tareaUseCase.Completar(
						sub,
						idNegocio,
						idCliente,
						idTarea
					);

					SalTarea retorno = new() {
						Id = existente.Id,
						Descripcion = existente.Descripcion,
						FechaVencimiento = existente.FechaVencimiento,
						Estado = existente.Estado,
						FechaCompletitud = existente.FechaCompletitud
					};

					LambdaLogger.Log(
						$"[PUT] - [Tarea] - [Completar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Se completa exitosamente la tarea - ID: {idTarea}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[PUT] - [Tarea] - [Completar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[PUT] - [Tarea] - [Completar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al completar la tarea - ID: {idTarea}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self");
		}

		private static void MapEliminarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapDelete("/{idNegocio}/{idCliente}/{idTarea}", async (long idNegocio, long idCliente, long idTarea, IHostEnvironment environment, ClaimsPrincipal user, TareaUseCase tareaUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					await tareaUseCase.Eliminar(sub, idNegocio, idCliente, idTarea);

					LambdaLogger.Log(
						$"[DELETE] - [Tarea] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Eliminación exitosa de la tarea - ID: {idTarea}.");
					return Results.Ok();
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Tarea] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Tarea] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la eliminación de la tarea - ID: {idTarea}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Write.Self");
		}
	}
}
