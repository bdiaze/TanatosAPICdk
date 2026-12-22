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
	public static class ClienteEndpoints {
		public static void MapClienteEndpoints(this IEndpointRouteBuilder routes) {
			RouteGroupBuilder group = routes.MapGroup("/Cliente");
			group.MapObtenerVigentes();
			group.MapObtenerPorId();
			group.MapObtenerVigentesPorCliente();
			group.MapCrearEndpoint();
			group.MapActualizarEndpoint();
			group.MapEliminarEndpoint();
		}

		private static void MapObtenerVigentes(this IEndpointRouteBuilder routes) {
			routes.MapGet("/{idNegocio}", async (long idNegocio, [FromQuery] long? primerId, [FromQuery] string? busqueda, IHostEnvironment environment, ClaimsPrincipal user, ClienteUseCase clienteUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					(List<Cliente> items, long? siguienteId) = await clienteUseCase.ObtenerConPaginacion(sub, idNegocio, tipoCliente: 1 /* Cliente */, idClientePadre: null, primerId, busqueda);
					SalClienteObtenerPorPaginacion retorno = new() { 
						Items = [.. items.Select(i => {
							return new SalCliente() {
								Id = i.Id,
								TipoPersona = i.TipoPersona,
								Rut = i.Rut,
								Nombre = i.Nombre,
								Observacion = i.Observacion,
								Contactos = [.. i.Contactos?.Select(c => new SalContacto() {
                                    Id = c.Id,
                                    IdTipoContacto = c.TipoContacto?.Id,
									NombreTipoContacto = c.TipoContacto?.Nombre,
									Valor = c.Valor,
									Principal = c.Principal,
                                }) ?? []],
								UltimaInteraccion = i.UltimaInteraccion
							};
						})],
						SiguienteId = siguienteId
					};

					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de los clientes vigentes - Cant. Registros: {retorno.Items.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerVigentes] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener los clientes vigentes. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self");
		}

		private static void MapObtenerPorId(this IEndpointRouteBuilder routes) {
			routes.MapGet("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, IHostEnvironment environment, ClaimsPrincipal user, ClienteUseCase clienteUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Cliente cliente = await clienteUseCase.Obtener(sub, idNegocio, idCliente);
					SalCliente retorno = new() {
						Id = cliente.Id,
						TipoPersona = cliente.TipoPersona,
						Rut = cliente.Rut,
						Nombre = cliente.Nombre,
						Observacion = cliente.Observacion,
						Contactos = [.. cliente.Contactos?.Select(c => new SalContacto() {
							Id = c.Id,
							IdTipoContacto = c.TipoContacto?.Id,
							NombreTipoContacto = c.TipoContacto?.Nombre,
							Valor = c.Valor,
							Principal = c.Principal,
						}) ?? []],
						UltimaInteraccion = cliente.UltimaInteraccion
					};

					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerPorId] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa del cliente por ID: {idCliente}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerPorId] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerPorId] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener el cliente por ID: {idCliente}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self");
		}

		private static void MapObtenerVigentesPorCliente(this IEndpointRouteBuilder routes) {
			routes.MapGet("/{idNegocio}/{idClientePadre}/ObtenerSubclientes", async (long idNegocio, long idClientePadre, [FromQuery] long? primerId, [FromQuery] string? busqueda, IHostEnvironment environment, ClaimsPrincipal user, ClienteUseCase clienteUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					(List<Cliente> items, long? siguienteId) = await clienteUseCase.ObtenerConPaginacion(sub, idNegocio, tipoCliente: 2 /* Subcliente */, idClientePadre: idClientePadre, primerId, busqueda);
					SalClienteObtenerPorPaginacion retorno = new() {
						Items = [.. items.Select(i => {
							return new SalCliente() {
								Id = i.Id,
								TipoPersona = i.TipoPersona,
								Rut = i.Rut,
								Nombre = i.Nombre,
								Observacion = i.Observacion,
                                Contactos = [.. i.Contactos?.Select(c => new SalContacto() {
                                    Id = c.Id,
                                    IdTipoContacto = c.TipoContacto?.Id,
                                    NombreTipoContacto = c.TipoContacto?.Nombre,
                                    Valor = c.Valor,
                                    Principal = c.Principal,
                                }) ?? []],
								UltimaInteraccion = i.UltimaInteraccion
							};
						})],
						SiguienteId = siguienteId
					};

					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Obtención exitosa de los subclientes vigentes - Cant. Registros: {retorno.Items.Count}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[GET] - [Cliente] - [ObtenerVigentesPorCliente] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error al obtener los subclientes vigentes. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self");
		}

		private static void MapCrearEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPost("/{idNegocio}", async (long idNegocio, EntClienteCrear entrada, IHostEnvironment environment, ClaimsPrincipal user, ClienteUseCase clienteUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Cliente nuevo = await clienteUseCase.Crear(
						sub,
						idNegocio,
						entrada.TipoPersona,
						entrada.TipoCliente,
						entrada.Rut,
						entrada.Nombre,
						entrada.IdClientePadre,
						entrada.Observacion
					);

					SalCliente retorno = new() {
						Id = nuevo.Id,
						TipoPersona = nuevo.TipoPersona,
						Rut = nuevo.Rut,
						Nombre = nuevo.Nombre,
						Observacion = nuevo.Observacion,
                        Contactos = [.. nuevo.Contactos?.Select(c => new SalContacto() {
							Id = c.Id,
							IdTipoContacto = c.TipoContacto?.Id,
							NombreTipoContacto = c.TipoContacto?.Nombre,
							Valor = c.Valor,
							Principal = c.Principal,
						}) ?? []],
						UltimaInteraccion = nuevo.UltimaInteraccion
					};

					LambdaLogger.Log(
						$"[POST] - [Cliente] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Creación exitosa del cliente - ID: {retorno.Id}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[POST] - [Cliente] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[POST] - [Cliente] - [Crear] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la creación del cliente. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self");
		}

		private static void MapActualizarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapPut("/{idNegocio}", async (long idNegocio, EntClienteActualizar entrada, IHostEnvironment environment, ClaimsPrincipal user, ClienteUseCase clienteUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					Cliente existente = await clienteUseCase.Actualizar(
						sub,
						idNegocio,
						entrada.Id,
						entrada.TipoPersona,
						entrada.Rut,
						entrada.Nombre,
						entrada.Observacion
					);

					SalCliente retorno = new() {
						Id = existente.Id,
						TipoPersona = existente.TipoPersona,
						Rut = existente.Rut,
						Nombre = existente.Nombre,
						Observacion = existente.Observacion,
                        Contactos = [.. existente.Contactos?.Select(c => new SalContacto() {
                            Id = c.Id,
                            IdTipoContacto = c.TipoContacto?.Id,
                            NombreTipoContacto = c.TipoContacto?.Nombre,
                            Valor = c.Valor,
                            Principal = c.Principal,
                        }) ?? []],
						UltimaInteraccion = existente.UltimaInteraccion
					};

					LambdaLogger.Log(
						$"[PUT] - [Cliente] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Actualización exitosa del cliente - ID: {entrada.Id}.");
					return Results.Ok(retorno);
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[PUT] - [Cliente] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[PUT] - [Cliente] - [Actualizar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la actualización del cliente - ID: {entrada.Id}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Read.Self", "Clientes.Write.Self");
		}

		private static void MapEliminarEndpoint(this IEndpointRouteBuilder routes) {
			routes.MapDelete("/{idNegocio}/{idCliente}", async (long idNegocio, long idCliente, IHostEnvironment environment, ClaimsPrincipal user, ClienteUseCase clienteUseCase) => {
				Stopwatch stopwatch = Stopwatch.StartNew();

				try {
					string sub = user.Identity?.Name ?? throw new InvalidOperationException(Constant.CONST_SIN_INFO_USUARIO);

					await clienteUseCase.Eliminar(sub, idNegocio, idCliente);

					LambdaLogger.Log(
						$"[DELETE] - [Cliente] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status200OK}] - " +
						$"Eliminación exitosa del cliente - ID: {idCliente}.");
					return Results.Ok();
				} catch (ErrorValidacion ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Cliente] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status400BadRequest}] - " +
						$"Ocurrió un error de validación. {ex}");
					return Results.BadRequest(ex.MensajeGenerico);
				} catch (Exception ex) {
					LambdaLogger.Log(
						$"[DELETE] - [Cliente] - [Eliminar] - [{stopwatch.ElapsedMilliseconds} ms] - [{StatusCodes.Status500InternalServerError}] - " +
						$"Ocurrió un error en la eliminación del cliente - ID: {idCliente}. {ex}");
					return Results.Problem($"Ocurrió un error al procesar su solicitud. {(!environment.IsProduction() ? ex : "")}");
				}
			}).RequireAuthorization("Clientes.Write.Self");
		}
	}
}
