using Amazon.APIGateway;
using Amazon.CognitoIdentityProvider;
using Amazon.DynamoDBv2;
using Amazon.KeyManagementService;
using Amazon.Lambda.Serialization.SystemTextJson;
using Amazon.S3;
using Amazon.SecretsManager;
using Microsoft.AspNetCore.Routing.Constraints;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi;
using Npgsql;
using Scalar.AspNetCore;
using System.Security.Claims;
using TanatosAPI.Business;
using TanatosAPI.Endpoints;
using TanatosAPI.Helpers;
using TanatosAPI.Interfaces.Business;
using TanatosAPI.Interfaces.Helpers;
using TanatosAPI.Interfaces.Repositories;
using TanatosAPI.Interfaces.UseCases;
using TanatosAPI.Repositories;
using TanatosAPI.UseCases;

WebApplicationBuilder builder = WebApplication.CreateSlimBuilder(args);

builder.Services.ConfigureHttpJsonOptions(options =>
{
    options.SerializerOptions.TypeInfoResolverChain.Insert(0, AppJsonSerializerContext.Default);
	options.SerializerOptions.MaxDepth = 128;
});

builder.Services.Configure<RouteOptions>(options => {
    options.SetParameterPolicy<RegexInlineRouteConstraint>("regex");
});

builder.Services.AddAWSLambdaHosting(LambdaEventSource.HttpApi, new SourceGeneratorLambdaJsonSerializer<AppJsonSerializerContext>());

builder.Services.AddEndpointsApiExplorer();
builder.Services.AddOpenApi(c => {
	c.AddDocumentTransformer((document, context, cancellationToken) => {
		document.Info = new() {
			Title = "API Tánatos - Minimal API AoT",
			Version = "v1"
		};

		document.Components ??= new();
		document.Components.SecuritySchemes = new Dictionary<string, IOpenApiSecurityScheme> {
			["Bearer"] = new OpenApiSecurityScheme {
				Type = SecuritySchemeType.Http,
				Scheme = "bearer",
				BearerFormat = "JWT",
				In = ParameterLocation.Header,
				Name = "Authorization",
				Description = "JWT Authorization header usando el esquema Bearer. Ejemplo: \"Bearer eyJhbGciOi...\"",
			}
		};

		return Task.CompletedTask;
	});
});

#region Singleton AWS Services
builder.Services.AddSingleton<IAmazonSecretsManager>(sp => {
    AmazonSecretsManagerConfig config = new() {
        ConnectTimeout = TimeSpan.FromSeconds(5),
        Timeout = TimeSpan.FromSeconds(25)
    };
    return new AmazonSecretsManagerClient(config);
});
builder.Services.AddSingleton<IAmazonAPIGateway>(sp => {
	AmazonAPIGatewayConfig config = new() {
		ConnectTimeout = TimeSpan.FromSeconds(5),
		Timeout = TimeSpan.FromSeconds(25)
	};
	return new AmazonAPIGatewayClient(config);
});
builder.Services.AddSingleton<IAmazonCognitoIdentityProvider>(sp => {
	AmazonCognitoIdentityProviderConfig config = new() {
		ConnectTimeout = TimeSpan.FromSeconds(5),
		Timeout = TimeSpan.FromSeconds(25)
	};
	return new AmazonCognitoIdentityProviderClient(config);
});
builder.Services.AddSingleton<IAmazonS3>(sp => {
	AmazonS3Config config = new() {
		ConnectTimeout = TimeSpan.FromSeconds(5),
		Timeout = TimeSpan.FromSeconds(25)
	};
	return new AmazonS3Client(config);
});
builder.Services.AddSingleton<IAmazonDynamoDB>(sp => {
    AmazonDynamoDBConfig config = new() {
        ConnectTimeout = TimeSpan.FromSeconds(5),
        Timeout = TimeSpan.FromSeconds(25)
    };
    return new AmazonDynamoDBClient(config);
});
builder.Services.AddSingleton<IAmazonKeyManagementService>(sp => {
	AmazonKeyManagementServiceConfig config = new() {
		ConnectTimeout = TimeSpan.FromSeconds(5),
		Timeout = TimeSpan.FromSeconds(25)
	};
	return new AmazonKeyManagementServiceClient(config);
});
#endregion

#region Singleton Helpers
builder.Services.AddSingleton<IFileHelper, FileHelper>();
builder.Services.AddSingleton<IVariableEntornoHelper, VariableEntornoHelper>();
builder.Services.AddSingleton<ISecretManagerHelper, SecretManagerHelper>();
builder.Services.AddSingleton<IApiKeyHelper, ApiKeyHelper>();
builder.Services.AddHttpClient<ICognitoHttpClient, HttpClientWrapper>((serviceProvider, httpClient) => {
	IVariableEntornoHelper variableEntorno = serviceProvider.GetRequiredService<IVariableEntornoHelper>();
	string cognitoBaseUrl = variableEntorno.Obtener("COGNITO_BASE_URL").TrimEnd('/') + '/';
	httpClient.BaseAddress = new Uri(cognitoBaseUrl);
});
builder.Services.AddHttpClient<IHermesHttpClient, HttpClientWrapper>((serviceProvider, httpClient) => {
	IVariableEntornoHelper variableEntorno = serviceProvider.GetRequiredService<IVariableEntornoHelper>();
	IApiKeyHelper apiKeyHelper = serviceProvider.GetRequiredService<IApiKeyHelper>();
	string hermesBaseUrl = variableEntorno.Obtener("HERMES_API_URL").TrimEnd('/') + '/';
	string hermesApiKey = apiKeyHelper.ObtenerApiKey(variableEntorno.Obtener("HERMES_API_KEY_ID")).GetAwaiter().GetResult();
	httpClient.DefaultRequestHeaders.Add("x-api-key", hermesApiKey);
	httpClient.BaseAddress = new Uri(hermesBaseUrl);
});
builder.Services.AddHttpClient<IKairosHttpClient, HttpClientWrapper>((serviceProvider, httpClient) => {
	IVariableEntornoHelper variableEntorno = serviceProvider.GetRequiredService<IVariableEntornoHelper>();
	IApiKeyHelper apiKeyHelper = serviceProvider.GetRequiredService<IApiKeyHelper>();
	string kairosBaseUrl = variableEntorno.Obtener("KAIROS_API_URL").TrimEnd('/') + '/';
	string kairosApiKey = apiKeyHelper.ObtenerApiKey(variableEntorno.Obtener("KAIROS_API_KEY_ID")).GetAwaiter().GetResult();
	httpClient.DefaultRequestHeaders.Add("x-api-key", kairosApiKey);
	httpClient.BaseAddress = new Uri(kairosBaseUrl);
});
builder.Services.AddHttpClient<IFlowHttpClient, HttpClientWrapper>((serviceProvider, httpClient) => {
	IVariableEntornoHelper variableEntorno = serviceProvider.GetRequiredService<IVariableEntornoHelper>();
	string flowBaseUrl = variableEntorno.Obtener("FLOW_API_URL").TrimEnd('/') + '/';
	httpClient.BaseAddress = new Uri(flowBaseUrl);
});
builder.Services.AddHttpClient<IGoogleCredentialHttpClient, HttpClientWrapper>((serviceProvider, httpClient) => {
	IVariableEntornoHelper variableEntorno = serviceProvider.GetRequiredService<IVariableEntornoHelper>();
	string credentialBaseUrl = variableEntorno.Obtener("GOOGLE_OAUTH2_API_URL").TrimEnd('/') + '/';
	httpClient.BaseAddress = new Uri(credentialBaseUrl);
});
builder.Services.AddHttpClient<IGoogleRecaptchaHttpClient, HttpClientWrapper>((serviceProvider, httpClient) => {
	IVariableEntornoHelper variableEntorno = serviceProvider.GetRequiredService<IVariableEntornoHelper>();
	string recaptchaBaseUrl = variableEntorno.Obtener("GOOGLE_RECAPTCHA_API_URL").TrimEnd('/') + '/';
	httpClient.BaseAddress = new Uri(recaptchaBaseUrl);
});
builder.Services.AddScoped<ICognitoHelper, CognitoHelper>();
builder.Services.AddScoped<IHermesHelper, HermesHelper>();
builder.Services.AddScoped<IKairosHelper, KairosHelper>();
builder.Services.AddScoped<IFlowHelper, FlowHelper>();
builder.Services.AddScoped<IGoogleRecaptchaHelper, GoogleRecaptchaHelper>();
builder.Services.AddSingleton<IConnectionStringHelper, ConnectionStringHelper>();
builder.Services.AddSingleton(serviceProvider => {
	IConnectionStringHelper connectionString = serviceProvider.GetRequiredService<IConnectionStringHelper>();
    string connString = connectionString.Obtener().GetAwaiter().GetResult();
    NpgsqlConnectionStringBuilder stringBuilder = new(connString) {
        MaxPoolSize = 5
    };
	return new NpgsqlDataSourceBuilder(stringBuilder.ToString()).Build();
});
builder.Services.AddSingleton<IDatabaseConnectionHelper, DatabaseConnectionHelper>();
builder.Services.AddSingleton<IHtmlRenderer, HtmlRenderer>();
builder.Services.AddSingleton<IS3Helper, S3Helper>();
builder.Services.AddSingleton<IDateTimeProvider, DateTimeProvider>();
builder.Services.AddSingleton<IRateLimiter, DynamoRateLimiter>();
builder.Services.AddSingleton<IKMSHelper, KMSHelper>();
#endregion

#region Singleton DAO
builder.Services.AddScoped<ICategoriaNormaDao, CategoriaNormaDao>();
builder.Services.AddScoped<IDestinatarioNotificacionDao, DestinatarioNotificacionDao>();
builder.Services.AddScoped<IInscripcionTemplateDao, InscripcionTemplateDao>();
builder.Services.AddScoped<ITemplateDao, TemplateDao>();
builder.Services.AddScoped<ITemplateNormaDao, TemplateNormaDao>();
builder.Services.AddScoped<ITemplateNormaFiscalizadorDao, TemplateNormaFiscalizadorDao>();
builder.Services.AddScoped<ITemplateNormaNotificacionDao, TemplateNormaNotificacionDao>();
builder.Services.AddScoped<ITemplateActividadDao, TemplateActividadDao>();
builder.Services.AddScoped<ITipoFiscalizadorDao, TipoFiscalizadorDao>();
builder.Services.AddScoped<ITipoPeriodicidadDao, TipoPeriodicidadDao>();
builder.Services.AddScoped<ITipoReceptorNotificacionDao, TipoReceptorNotificacionDao>();
builder.Services.AddScoped<ITipoUnidadTiempoDao, TipoUnidadTiempoDao>();
builder.Services.AddScoped<ITipoRubroDao, TipoRubroDao>();
builder.Services.AddScoped<ITipoActividadDao, TipoActividadDao>();
builder.Services.AddScoped<INegocioDao, NegocioDao>();
builder.Services.AddScoped<INormaSuscritaDao, NormaSuscritaDao>();
builder.Services.AddScoped<IFiscalizadorNormaSuscritaDao, FiscalizadorNormaSuscritaDao>();
builder.Services.AddScoped<INotificacionNormaSuscritaDao, NotificacionNormaSuscritaDao>();
builder.Services.AddScoped<IHistorialNormaSuscritaDao, HistorialNormaSuscritaDao>();
builder.Services.AddScoped<IHistorialNotificacionDao, HistorialNotificacionDao>();
builder.Services.AddScoped<IDocumentoAdjuntoDao, DocumentoAdjuntoDao>();
builder.Services.AddScoped<IMensajeDao, MensajeDao>();
builder.Services.AddScoped<IPlanDao, PlanDao>();
builder.Services.AddScoped<ISuscripcionDao, SuscripcionDao>();
builder.Services.AddScoped<IEventoPagoDao, EventoPagoDao>();
builder.Services.AddScoped<IPagoDao, PagoDao>();
builder.Services.AddScoped<IUsuarioDao, UsuarioDao>();
builder.Services.AddScoped<ICargoDao, CargoDao>();
builder.Services.AddScoped<IEmpleadoDao, EmpleadoDao>();
builder.Services.AddScoped<IPreguntaFrecuenteDao, PreguntaFrecuenteDao>();
builder.Services.AddScoped<IVideoTutorialDao, VideoTutorialDao>();
builder.Services.AddScoped<IEvaluacionDao, EvaluacionDao>();
builder.Services.AddScoped<ITipoProcesoAutomaticoDao, TipoProcesoAutomaticoDao>();
builder.Services.AddScoped<IProcesoAutomaticoDao, ProcesoAutomaticoDao>();
builder.Services.AddScoped<INormaSuscritaProcesoNotificacionDao, NormaSuscritaProcesoNotificacionDao>();
builder.Services.AddScoped<IModeloCanvasDao, ModeloCanvasDao>();
builder.Services.AddScoped<IAccesoDao, AccesoDao>();
builder.Services.AddScoped<IRecursoDao, RecursoDao>();
builder.Services.AddScoped<IPermisoDao, PermisoDao>();
builder.Services.AddScoped<IAccesoDestinatarioDao, AccesoDestinatarioDao>();
builder.Services.AddScoped<IWhatsappUsuarioDao, WhatsappUsuarioDao>();
builder.Services.AddScoped<ITipoCuentaFinancieraDao, TipoCuentaFinancieraDao>();
builder.Services.AddScoped<ICuentaFinancieraDao, CuentaFinancieraDao>();
builder.Services.AddScoped<ICategoriaFinancieraDao, CategoriaFinancieraDao>();
builder.Services.AddScoped<IMovimientoFinancieroDao, MovimientoFinancieroDao>();
builder.Services.AddScoped<ITipoContactoDao, TipoContactoDao>();
builder.Services.AddScoped<ITipoInteraccionDao, TipoInteraccionDao>();
builder.Services.AddScoped<IClienteDao, ClienteDao>();
builder.Services.AddScoped<IContactoDao, ContactoDao>();
builder.Services.AddScoped<IInteraccionDao, InteraccionDao>();
builder.Services.AddScoped<ITareaDao, TareaDao>();
#endregion

#region Singleton BCP
builder.Services.AddScoped<INormaSuscritaBcp, NormaSuscritaBcp>();
builder.Services.AddScoped<IHistorialNormaSuscritaBcp, HistorialNormaSuscritaBcp>();
builder.Services.AddScoped<IFiscalizadorNormaSuscritaBcp, FiscalizadorNormaSuscritaBcp>();
builder.Services.AddScoped<INotificacionNormaSuscritaBcp, NotificacionNormaSuscritaBcp>();
builder.Services.AddScoped<IDestinatarioNotificacionBcp, DestinatarioNotificacionBcp>();
builder.Services.AddScoped<IDocumentoAdjuntoBcp, DocumentoAdjuntoBcp>();
builder.Services.AddScoped<IMensajeBcp, MensajeBcp>();
builder.Services.AddScoped<ISuscripcionBcp, SuscripcionBcp>();
builder.Services.AddScoped<ITemplateNormaBcp, TemplateNormaBcp>();
builder.Services.AddScoped<INegocioBcp, NegocioBcp>();
builder.Services.AddScoped<IUsuarioBcp, UsuarioBcp>();
builder.Services.AddScoped<IHistorialNotificacionBcp, HistorialNotificacionBcp>();
builder.Services.AddScoped<ICargoBcp, CargoBcp>();
builder.Services.AddScoped<IEmpleadoBcp, EmpleadoBcp>();
builder.Services.AddScoped<ICategoriaNormaBcp, CategoriaNormaBcp>();
builder.Services.AddScoped<IPreguntaFrecuenteBcp, PreguntaFrecuenteBcp>();
builder.Services.AddScoped<IVideoTutorialBcp, VideoTutorialBcp>();
builder.Services.AddScoped<IPlanBcp, PlanBcp>();
builder.Services.AddScoped<IEventoPagoBcp, EventoPagoBcp>();
builder.Services.AddScoped<IPagoBcp, PagoBcp>();
builder.Services.AddScoped<IEvaluacionBcp, EvaluacionBcp>();
builder.Services.AddScoped<ITipoPeriodicidadBcp, TipoPeriodicidadBcp>();
builder.Services.AddScoped<ITemplateNormaNotificacionBcp, TemplateNormaNotificacionBcp>();
builder.Services.AddScoped<ITemplateNormaFiscalizadorBcp, TemplateNormaFiscalizadorBcp>();
builder.Services.AddScoped<ITipoUnidadTiempoBcp, TipoUnidadTiempoBcp>();
builder.Services.AddScoped<ITipoFiscalizadorBcp, TipoFiscalizadorBcp>();
builder.Services.AddScoped<ITemplateBcp, TemplateBcp>();
builder.Services.AddScoped<ITipoProcesoAutomaticoBcp, TipoProcesoAutomaticoBcp>();
builder.Services.AddScoped<IProcesoAutomaticoBcp, ProcesoAutomaticoBcp>();
builder.Services.AddScoped<INormaSuscritaProcesoNotificacionBcp, NormaSuscritaProcesoNotificacionBcp>();
builder.Services.AddScoped<ITipoActividadBcp, TipoActividadBcp>();
builder.Services.AddScoped<ITipoRubroBcp, TipoRubroBcp>();
builder.Services.AddScoped<IModeloCanvasBcp, ModeloCanvasBcp>();
builder.Services.AddScoped<IAccesoBcp, AccesoBcp>();
builder.Services.AddScoped<IRecursoBcp, RecursoBcp>();
builder.Services.AddScoped<IPermisoBcp, PermisoBcp>();
builder.Services.AddScoped<IAccesoDestinatarioBcp, AccesoDestinatarioBcp>();
builder.Services.AddScoped<ITipoReceptorNotificacionBcp, TipoReceptorNotificacionBcp>();
builder.Services.AddScoped<IWhatsappUsuarioBcp, WhatsappUsuarioBcp>();
builder.Services.AddScoped<ITipoCuentaFinancieraBcp, TipoCuentaFinancieraBcp>();
builder.Services.AddScoped<ICuentaFinancieraBcp, CuentaFinancieraBcp>();
builder.Services.AddScoped<ICategoriaFinancieraBcp, CategoriaFinancieraBcp>();
builder.Services.AddScoped<IMovimientoFinancieroBcp, MovimientoFinancieroBcp>();
builder.Services.AddScoped<ITipoContactoBcp, TipoContactoBcp>();
builder.Services.AddScoped<ITipoInteraccionBcp, TipoInteraccionBcp>();
builder.Services.AddScoped<IClienteBcp, ClienteBcp>();
builder.Services.AddScoped<IContactoBcp, ContactoBcp>();
builder.Services.AddScoped<IInteraccionBcp, InteraccionBcp>();
builder.Services.AddScoped<ITareaBcp, TareaBcp>();
#endregion

#region Singleton UseCases
builder.Services.AddScoped<DocumentoAdjuntoUseCase>();
builder.Services.AddScoped<DestinatarioNotificacionUseCase>();
builder.Services.AddScoped<AuthUseCase>();
builder.Services.AddScoped<CargoUseCase>();
builder.Services.AddScoped<CategoriaNormaUseCase>();
builder.Services.AddScoped<PreguntaFrecuenteUseCase>();
builder.Services.AddScoped<VideoTutorialUseCase>();
builder.Services.AddScoped<SuscripcionUseCase>();
builder.Services.AddScoped<NegocioUseCase>();
builder.Services.AddScoped<NormaSuscritaUseCase>();
builder.Services.AddScoped<NotificacionUseCase>();
builder.Services.AddScoped<EvaluacionUseCase>();
builder.Services.AddScoped<TipoPeriodicidadUseCase>();
builder.Services.AddScoped<TemplateNormaUseCase>();
builder.Services.AddScoped<INotificacionNormaSuscritaUseCase, NotificacionNormaSuscritaUseCase>();
builder.Services.AddScoped<IHistorialNormaSuscritaUseCase, HistorialNormaSuscritaUseCase>();
builder.Services.AddScoped<TipoUnidadTiempoUseCase>();
builder.Services.AddScoped<TipoProcesoAutomaticoUseCase>();
builder.Services.AddScoped<INormaSuscritaProcesoNotificacionUseCase, NormaSuscritaProcesoNotificacionUseCase>();
builder.Services.AddScoped<PerfilUseCase>();
builder.Services.AddScoped<ProcesoAutomaticoUseCase>();
builder.Services.AddScoped<ModeloCanvasUseCase>();
builder.Services.AddScoped<IAccesoUseCase, AccesoUseCase>();
builder.Services.AddScoped<IAccesoDestinatarioUseCase, AccesoDestinatarioUseCase>();
builder.Services.AddScoped<UsuarioUseCase>();
builder.Services.AddScoped<IWhatsappUsuarioUseCase, WhatsappUsuarioUseCase>();
builder.Services.AddScoped<TipoCuentaFinancieraUseCase>();
builder.Services.AddScoped<CuentaFinancieraUseCase>();
builder.Services.AddScoped<CategoriaFinancieraUseCase>();
builder.Services.AddScoped<MovimientoFinancieroUseCase>();
builder.Services.AddScoped<TipoContactoUseCase>();
builder.Services.AddScoped<TipoInteraccionUseCase>();
builder.Services.AddScoped<ClienteUseCase>();
builder.Services.AddScoped<ContactoUseCase>();
builder.Services.AddScoped<InteraccionUseCase>();
builder.Services.AddScoped<TareaUseCase>();
#endregion

string cognitoRegion;
string cognitoBaseUrl;
string cognitoUserPoolId;
if (builder.Environment.IsDevelopment()) {
	cognitoRegion = builder.Configuration[$"VariableEntorno:COGNITO_REGION"] ?? throw new InvalidOperationException($"Debes agregar el atributo VariableEntorno > COGNITO_REGION en el archivo appsettings.Development.json para ejecutar localmente.");
	cognitoBaseUrl = builder.Configuration[$"VariableEntorno:COGNITO_BASE_URL"] ?? throw new InvalidOperationException($"Debes agregar el atributo VariableEntorno > COGNITO_BASE_URL en el archivo appsettings.Development.json para ejecutar localmente.");
	cognitoUserPoolId = builder.Configuration[$"VariableEntorno:COGNITO_USER_POOL_ID"] ?? throw new InvalidOperationException($"Debes agregar el atributo VariableEntorno > COGNITO_USER_POOL_ID en el archivo appsettings.Development.json para ejecutar localmente.");
} else {
	cognitoRegion = Environment.GetEnvironmentVariable("COGNITO_REGION") ?? throw new InvalidOperationException($"No se ha configurado la variable de entorno COGNITO_REGION.");
	cognitoBaseUrl = Environment.GetEnvironmentVariable("COGNITO_BASE_URL") ?? throw new InvalidOperationException($"No se ha configurado la variable de entorno COGNITO_BASE_URL.");
	cognitoUserPoolId = Environment.GetEnvironmentVariable("COGNITO_USER_POOL_ID") ?? throw new InvalidOperationException($"No se ha configurado la variable de entorno COGNITO_USER_POOL_ID.");
}

builder.Services
	.AddAuthentication("Bearer")
	.AddJwtBearer("Bearer", options => {
		options.Authority = cognitoBaseUrl;
		options.MetadataAddress = $"https://cognito-idp.{cognitoRegion}.amazonaws.com/{cognitoUserPoolId}/.well-known/openid-configuration";
		options.SaveToken = true;
		options.TokenValidationParameters = new TokenValidationParameters {
			ValidateIssuer = true,
			ValidIssuer = cognitoBaseUrl,
			ValidateAudience = false,
			NameClaimType = ClaimTypes.NameIdentifier,
			RoleClaimType = ClaimTypes.Role,
		};
		options.Events = new Microsoft.AspNetCore.Authentication.JwtBearer.JwtBearerEvents {
			OnTokenValidated = context => {
				if (context.Principal!.Identity is not ClaimsIdentity identity) {
					return Task.CompletedTask;
				}

				// Se reescriben los claims de cognito:groups...
				List<Claim> groupClaims = [.. identity.FindAll("cognito:groups")];
				foreach (Claim claim in groupClaims) {
					identity.AddClaim(new Claim(ClaimTypes.Role, claim.Value));
					identity.RemoveClaim(claim);
				}

				// Se desglosan los claims de scopes...
				List<Claim> scopeClaims = [.. identity.FindAll("scope")];
                List<string> scopes = [.. scopeClaims.SelectMany(c => c.Value.Split(' ', StringSplitOptions.RemoveEmptyEntries)).Distinct(StringComparer.OrdinalIgnoreCase)];
				foreach (Claim claim in scopeClaims) {
                    identity.RemoveClaim(claim);
                }
				foreach(string scope in scopes) {
                    identity.AddClaim(new Claim("scope", scope));
                }

				return Task.CompletedTask;
			}
		};
	});

builder.Services.AddAuthorizationBuilder()
	.AddPolicy("Perfil.Read.Self",			policy => policy.RequireScopeOrAnyRole("api/perfil.read.self"))
	.AddPolicy("Perfil.Write.Self",			policy => policy.RequireScopeOrAnyRole("api/perfil.write.self"))
	.AddPolicy("Obligaciones.Read.Self",	policy => policy.RequireScopeOrAnyRole("api/obligaciones.read.self"))
	.AddPolicy("Obligaciones.Write.Self",	policy => policy.RequireScopeOrAnyRole("api/obligaciones.write.self"))
	.AddPolicy("Negocios.Read.Self",		policy => policy.RequireScopeOrAnyRole("api/negocios.read.self"))
	.AddPolicy("Negocios.Write.Self",		policy => policy.RequireScopeOrAnyRole("api/negocios.write.self"))
	.AddPolicy("Vencimientos.Read.Self",	policy => policy.RequireScopeOrAnyRole("api/vencimientos.read.self"))
	.AddPolicy("Vencimientos.Write.Self",	policy => policy.RequireScopeOrAnyRole("api/vencimientos.write.self"))
	.AddPolicy("Suscripciones.Read.Self",	policy => policy.RequireScopeOrAnyRole("api/suscripciones.read.self"))
	.AddPolicy("Suscripciones.Write.Self",	policy => policy.RequireScopeOrAnyRole("api/suscripciones.write.self"))
	.AddPolicy("Documentos.Read.Self",		policy => policy.RequireScopeOrAnyRole("api/documentos.read.self"))
	.AddPolicy("Documentos.Write.Self",		policy => policy.RequireScopeOrAnyRole("api/documentos.write.self"))
	.AddPolicy("Finanzas.Read.Self",		policy => policy.RequireScopeOrAnyRole("api/finanzas.read.self"))
	.AddPolicy("Finanzas.Write.Self",		policy => policy.RequireScopeOrAnyRole("api/finanzas.write.self"))
	.AddPolicy("Clientes.Read.Self",		policy => policy.RequireScopeOrAnyRole("api/clientes.read.self"))
	.AddPolicy("Clientes.Write.Self",		policy => policy.RequireScopeOrAnyRole("api/clientes.write.self"))
	.AddPolicy("Templates.Read.Public",		policy => policy.RequireScopeOrAnyRole("api/templates.read.public"))
	.AddPolicy("Sistema.Read.Public",		policy => policy.RequireScopeOrAnyRole("api/sistema.read.public"))
	.AddPolicy("Perfil.Read.All",			policy => policy.RequireScopeOrAnyRole("api/perfil.read.all", "Admin"))
	.AddPolicy("Perfil.Write.All",			policy => policy.RequireScopeOrAnyRole("api/perfil.write.all", "Admin"))
	.AddPolicy("Obligaciones.Read.All",		policy => policy.RequireScopeOrAnyRole("api/obligaciones.read.all", "Admin"))
	.AddPolicy("Obligaciones.Write.All",	policy => policy.RequireScopeOrAnyRole("api/obligaciones.write.all", "Admin"))
	.AddPolicy("Negocios.Read.All",			policy => policy.RequireScopeOrAnyRole("api/negocios.read.all", "Admin"))
	.AddPolicy("Negocios.Write.All",		policy => policy.RequireScopeOrAnyRole("api/negocios.write.all", "Admin"))
	.AddPolicy("Vencimientos.Read.All",		policy => policy.RequireScopeOrAnyRole("api/vencimientos.read.all", "Admin"))
	.AddPolicy("Vencimientos.Write.All",	policy => policy.RequireScopeOrAnyRole("api/vencimientos.write.all", "Admin"))
	.AddPolicy("Templates.Read.All",		policy => policy.RequireScopeOrAnyRole("api/templates.read.all", "Admin"))
	.AddPolicy("Templates.Write.All",		policy => policy.RequireScopeOrAnyRole("api/templates.write.all", "Admin"))
	.AddPolicy("Sistema.Read.All",			policy => policy.RequireScopeOrAnyRole("api/sistema.read.all", "Admin"))
	.AddPolicy("Sistema.Write.All",			policy => policy.RequireScopeOrAnyRole("api/sistema.write.all", "Admin"))
	.AddPolicy("Suscripciones.Read.All",	policy => policy.RequireScopeOrAnyRole("api/suscripciones.read.all", "Admin"))
	.AddPolicy("Suscripciones.Write.All",	policy => policy.RequireScopeOrAnyRole("api/suscripciones.write.all", "Admin"))
	.AddPolicy("Documentos.Read.All",		policy => policy.RequireScopeOrAnyRole("api/documentos.read.all", "Admin"))
	.AddPolicy("Documentos.Write.All",		policy => policy.RequireScopeOrAnyRole("api/documentos.write.all", "Admin"))
	.AddPolicy("Finanzas.Read.All",			policy => policy.RequireScopeOrAnyRole("api/finanzas.read.all", "Admin"))
	.AddPolicy("Finanzas.Write.All",		policy => policy.RequireScopeOrAnyRole("api/finanzas.write.all", "Admin"))
	.AddPolicy("Clientes.Read.All",			policy => policy.RequireScopeOrAnyRole("api/clientes.read.all", "Admin"))
	.AddPolicy("Clientes.Write.All",		policy => policy.RequireScopeOrAnyRole("api/clientes.write.all", "Admin"));



WebApplication app = builder.Build();

if (app.Environment.IsDevelopment()) {
    app.MapOpenApi();
	app.MapScalarApiReference();
}

app.UseAuthentication();
app.UseAuthorization();
if (!app.Environment.IsDevelopment()) {
	app.UseMiddleware<RateLimitMiddleware>();
}

app.MapCategoriaNormaEndpoints();
app.MapTipoFiscalizadorEndpoints();
app.MapTipoPeriodicidadEndpoints();
app.MapTipoReceptorNotificacionEndpoints();
app.MapTipoUnidadTiempoEndpoints();
app.MapTipoRubroEndpoints();
app.MapTipoActividadEndpoints();
app.MapAuthEndpoints();
app.MapTemplateEndpoints();
app.MapDestinatarioNotificacionEndpoints();
app.MapNegocioEndpoints();
app.MapNormaSuscritaEndpoints();
app.MapInscripcionTemplateEndpoints();
app.MapDocumentoAdjuntoEndpoints();
app.MapMensajeEndpoints();
app.MapWhatsappEndpoints();
app.MapPlanEndpoints();
app.MapSuscripcionEndpoints();
app.MapCargoEndpoints();
app.MapEmpleadoEndpoints();
app.MapPerfilEndpoints();
app.MapPreguntaFrecuenteEndpoints();
app.MapVideoTutorialEndpoints();
app.MapFlowEndpoints();
app.MapEvaluacionEndpoints();
app.MapTipoProcesoAutomaticoEndpoints();
app.MapProcesoAutomaticoEndpoints();
app.MapModeloCanvasEndpoints();
app.MapTipoCuentaFinancieraEndpoints();
app.MapCuentaFinancieraEndpoints();
app.MapCategoriaFinancieraEndpoints();
app.MapMovimientoFinancieroEndpoints();
app.MapTipoContactoEndpoints();
app.MapTipoInteraccionEndpoints();
app.MapClienteEndpoints();
app.MapContactoEndpoints();
app.MapInteraccionEndpoints();
app.MapTareaEndpoints();

await app.RunAsync();

