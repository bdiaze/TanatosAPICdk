using Microsoft.EntityFrameworkCore;
using TanatosAPI.Business;
using TanatosAPI.Entities.Models;

namespace TanatosAPI.Design.Contexts {
    // Solo usar el context para migrations del modelo de base de datos
    public class TanatosDbContext : DbContext {
		public TanatosDbContext(DbContextOptions<TanatosDbContext> options) : base(options) { }

        protected override void OnModelCreating(ModelBuilder modelBuilder) {
            modelBuilder.Entity<InscripcionTemplate>(entity => {
                entity.HasKey(o => new { o.Sub, o.IdNegocio, o.IdTemplate });
                entity.HasIndex(o => new { o.IdTemplate });
                entity.ToTable(o => o.HasComment("Tabla que contiene los templates a los que un usuario está inscrito."));
                entity.Property(o => o.Sub).HasComment("Usuario al que está asociada la inscripción.");
                entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio del usuario.");
                entity.Property(o => o.IdTemplate).HasComment("Identificador del template al que está inscrito el usuario.");
                entity.Property(o => o.FechaActivacion).HasComment("Fecha en que se activa la inscripción.");
                entity.Property(o => o.FechaDesactivacion).HasComment("Fecha en que se desactiva la inscripción.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia de la inscripción.");

                entity
                    .HasOne(o => o.Template)
                    .WithMany(c => c.InscripcionesTemplate)
                    .HasForeignKey(o => o.IdTemplate)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.Negocio)
                    .WithMany(c => c.InscripcionesTemplates)
                    .HasForeignKey(o => o.IdNegocio)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Template>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene los templates de normas a inscribirse."));
                entity.Property(o => o.Id).HasComment("Identificador del template.");
                entity.Property(o => o.IdTemplatePadre).HasComment("Identificador del template padre.");
                entity.Property(o => o.Nombre).HasComment("Nombre del template.");
                entity.Property(o => o.Descripcion).HasComment("Descripcion del template.");
                entity.Property(o => o.RequierePlanEmpresa).HasComment("Indicador de si el template requiere de que el usuario tenga plan Empresa.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del template.");

                entity
                    .HasOne(o => o.TemplatePadre)
                    .WithMany(c => c.TemplatesHijos)
                    .HasForeignKey(o => o.IdTemplatePadre)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TemplateNorma>(entity => {
                entity.HasKey(o => new { o.IdTemplate, o.IdNorma });
                entity.ToTable(o => o.HasComment("Tabla que contiene las normas asociadas a un template."));
                entity.Property(o => o.IdTemplate).HasComment("Identificador del template al que pertenece la norma.");
                entity.Property(o => o.IdNorma).HasComment("Identificador de la norma asociada al template.");
                entity.Property(o => o.Nombre).HasComment("Nombre de la norma.");
                entity.Property(o => o.Descripcion).HasComment("Descripcion de la norma.");
                entity.Property(o => o.IdTipoPeriodicidad).HasComment("Identificador del tipo de periodicidad asociado a la norma.");
                entity.Property(o => o.Multa).HasComment("Multa de no cumplir con la norma");
                entity.Property(o => o.IdCategoriaNorma).HasComment("Identificador de la categoría a la que pertenece la norma.");
                entity.Property(o => o.CronActivacionAutomatica).HasComment("Cron que define el próximo vencimiento de la obligación al momento de la inscripción.");
				entity.Property(o => o.DiasActivacionAutomatica).HasComment("Días que define el próximo vencimiento de la obligación al momento de la inscripción.");

				entity
                    .HasOne(o => o.Template)
                    .WithMany(c => c.TemplateNormas)
                    .HasForeignKey(o => o.IdTemplate)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoPeriodicidad)
                    .WithMany(c => c.TemplateNormas)
                    .HasForeignKey(o => o.IdTipoPeriodicidad)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.CategoriaNorma)
                    .WithMany(c => c.TemplateNormas)
                    .HasForeignKey(o => o.IdCategoriaNorma)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TemplateNormaFiscalizador>(entity => {
                entity.HasKey(o => new { o.IdTemplate, o.IdNorma, o.IdTipoFiscalizador });
                entity.HasIndex(o => new { o.IdTipoFiscalizador });
                entity.ToTable(o => o.HasComment("Tabla que contiene la relación entre un template norma y un fiscalizador."));
                entity.Property(o => o.IdTemplate).HasComment("Identificador del template al que pertenece la norma.");
                entity.Property(o => o.IdNorma).HasComment("Identificador de la norma asociada al template.");
                entity.Property(o => o.IdTipoFiscalizador).HasComment("Identificador del tipo de fiscalizador.");

                entity
                    .HasOne(o => o.TemplateNorma)
                    .WithMany(c => c.TemplateNormaFiscalizadores)
                    .HasForeignKey(o => new { o.IdTemplate, o.IdNorma })
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoFiscalizador)
                    .WithMany(c => c.TemplateNormasFiscalizador)
                    .HasForeignKey(o => o.IdTipoFiscalizador)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TemplateNormaNotificacion>(entity => {
                entity.HasKey(o => new { o.IdTemplate, o.IdNorma, o.IdTipoUnidadTiempoAntelacion, o.CantAntelacion });
                entity.HasIndex(o => new { o.IdTipoUnidadTiempoAntelacion });
                entity.ToTable(o => o.HasComment("Tabla que contiene las notificaciones asociadas a una template norma."));
                entity.Property(o => o.IdTemplate).HasComment("Identificador del template al que pertenece la norma.");
                entity.Property(o => o.IdNorma).HasComment("Identificador de la norma asociada al template.");
                entity.Property(o => o.IdTipoUnidadTiempoAntelacion).HasComment("Identificador del tipo de unidad de tiempo a usar para la notificación.");
                entity.Property(o => o.CantAntelacion).HasComment("Cantidad de unidades de tiempo a usar para la notificación.");

                entity
                    .HasOne(o => o.TemplateNorma)
                    .WithMany(c => c.TemplateNormaNotificaciones)
                    .HasForeignKey(o => new { o.IdTemplate, o.IdNorma })
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoUnidadTiempoAntelacion)
                    .WithMany(c => c.TemplateNormasNotificacion)
                    .HasForeignKey(o => o.IdTipoUnidadTiempoAntelacion)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DestinatarioNotificacion>(entity => {
                entity.HasIndex(o => new { o.Sub, o.IdNegocio, o.IdEmpleado });
                entity.HasIndex(o => new { o.IdTipoReceptor });
                entity.HasIndex(o => new { o.CodigoValidacion }).IsUnique();
                entity.ToTable(o => o.HasComment("Tabla que contiene los destinatarios de las notificaciones de un usuario."));
                entity.Property(o => o.Id).HasComment("Identificador del destinatario de notificación.");
                entity.Property(o => o.Sub).HasComment("Usuario al que pertenece el destinatario de notificación.");
                entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio del usuario.");
                entity.Property(o => o.IdEmpleado).HasComment("Identificador del empleado al que pertenece el destino.");
                entity.Property(o => o.IdTipoReceptor).HasComment("Identificador del tipo de receptor asociado al destinatario.");
                entity.Property(o => o.Alias).HasComment("Alias del destinatario.");
                entity.Property(o => o.Destino).HasComment("Destino de la notificación. Puede ser un correo o un número de Whatsapp.");
                entity.Property(o => o.CodigoValidacion).HasComment("Código generado para validar que el destinatario se suscribe a la notificación.");
                entity.Property(o => o.FechaCaducidadCodigoValidacion).HasComment("Fecha en que caduca el código de validación.");
                entity.Property(o => o.FechaValidacion).HasComment("Fecha en que se validó el destinatario.");
                entity.Property(o => o.Validado).HasComment("Identifica si el destinatario ya fue validado.");
                entity.Property(o => o.HermesIdMensaje).HasComment("ID del mensaje en Hermes.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el destinatario.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el destinatario.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del destinatario.");
                
                entity
                    .Property(x => x.FechaCaducidadCodigoValidacion)
                    .HasDefaultValueSql($"NOW() + INTERVAL '{DestinatarioNotificacionBcp.HORAS_CADUCIDAD_CODIGO_VALIDACION} hours'");


                entity
                    .HasOne(o => o.Negocio)
                    .WithMany(c => c.DestinatariosNotificaciones)
                    .HasForeignKey(o => o.IdNegocio)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.Empleado)
                    .WithMany(c => c.DestinatariosNotificaciones)
                    .HasForeignKey(o => o.IdEmpleado)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoReceptorNotificacion)
                    .WithMany(c => c.DestinatariosNotificaciones)
                    .HasForeignKey(o => o.IdTipoReceptor)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<NormaSuscrita>(entity => {
                entity.HasIndex(o => new { o.Sub, o.IdNegocio });
                entity.ToTable(o => o.HasComment("Tabla que contiene las normas a las que está suscrita un negocio del usuario."));
                entity.Property(o => o.Id).HasComment("Identificador de la norma suscrita.");
                entity.Property(o => o.Sub).HasComment("Usuario al que pertenece la norma suscrita.");
                entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio del usuario.");
                entity.Property(o => o.IdTemplate).HasComment("Identificador del template al que pertenece la norma suscrita.");
                entity.Property(o => o.IdNorma).HasComment("Identificador del template norma al que pertenece la norma suscrita.");
                entity.Property(o => o.Nombre).HasComment("Nombre de la norma.");
                entity.Property(o => o.Descripcion).HasComment("Descripcion de la norma.");
                entity.Property(o => o.IdTipoPeriodicidad).HasComment("Identificador del tipo de periodicidad asociado a la norma.");
                entity.Property(o => o.Multa).HasComment("Multa de no cumplir con la norma.");
                entity.Property(o => o.IdCategoriaNorma).HasComment("Identificador de la categoría a la que pertenece la norma.");
                entity.Property(o => o.IdCargo).HasComment("Identificador del cargo responsable de la norma.");
                entity.Property(o => o.OrdenVisual).HasComment("Orden en que se deben presentar las normas.");
                entity.Property(o => o.Editable).HasComment("Indicador de si es editable la norma.");
                entity.Property(o => o.FechaActivacion).HasComment("Fecha en que se activó el cumplimiento de la norma.");
                entity.Property(o => o.FechaDesactivacion).HasComment("Fecha en que se desactivó el cumplimiento de la norma.");
                entity.Property(o => o.Activado).HasComment("Estado de activación de la norma.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la norma.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la norma.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia de la norma.");

                entity
                    .HasOne(o => o.Negocio)
                    .WithMany(o => o.NormasSuscritas)
                    .HasForeignKey(o => o.IdNegocio)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.CategoriaNorma)
                    .WithMany(o => o.NormasSuscritas)
                    .HasForeignKey(o => o.IdCategoriaNorma)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoPeriodicidad)
                    .WithMany(o => o.NormasSuscritas)
                    .HasForeignKey(o => o.IdTipoPeriodicidad)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TemplateNorma)
                    .WithMany(o => o.NormasSuscritas)
                    .HasForeignKey(o => new { o.IdTemplate, o.IdNorma })
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.Cargo)
                    .WithMany(o => o.NormasSuscritas)
                    .HasForeignKey(o => o.IdCargo)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<FiscalizadorNormaSuscrita>(entity => {
                entity.HasIndex(o => new { o.IdNormaSuscrita, o.Vigencia });
                entity.ToTable(o => o.HasComment("Tabla que contiene los fiscalizadores asociados a una norma suscrita."));
                entity.Property(o => o.Id).HasComment("Identificador del fiscalizador asociado a una norma suscrita.");
                entity.Property(o => o.IdNormaSuscrita).HasComment("Identificador de la norma suscrita.");
                entity.Property(o => o.IdTipoFiscalizador).HasComment("Identificador del fiscalizador asociado.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó al fiscalizador asociado.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó al fiscalizador asociado.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del fiscalizador asociado.");

                entity
                    .HasOne(o => o.NormaSuscrita)
                    .WithMany(o => o.FiscalizadoresNormaSuscrita)
                    .HasForeignKey(o => o.IdNormaSuscrita)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoFiscalizador)
                    .WithMany(o => o.FiscalizadoresNormaSuscrita)
                    .HasForeignKey(o => o.IdTipoFiscalizador)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<NotificacionNormaSuscrita>(entity => {
                entity.HasIndex(o => new { o.IdNormaSuscrita, o.Vigencia });
                entity.ToTable(o => o.HasComment("Tabla que contiene las notificaciones asociados a una norma suscrita."));
                entity.Property(o => o.Id).HasComment("Identificador de la notificación asociada a una norma suscrita.");
                entity.Property(o => o.IdNormaSuscrita).HasComment("Identificador de la norma suscrita.");
                entity.Property(o => o.IdTipoUnidadTiempoAntelacion).HasComment("Identificador del tipo de unidad de tiempo a usar para la notificación.");
                entity.Property(o => o.CantAntelacion).HasComment("Cantidad de unidades de tiempo a usar para la notificación.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la notificación asociada.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la notificación asociada.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia de la notificación asociada.");

                entity
                    .HasOne(o => o.NormaSuscrita)
                    .WithMany(o => o.NotificacionesNormaSuscrita)
                    .HasForeignKey(o => o.IdNormaSuscrita)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoUnidadTiempo)
                    .WithMany(o => o.NotificacionesNormaSuscrita)
                    .HasForeignKey(o => o.IdTipoUnidadTiempoAntelacion)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HistorialNormaSuscrita>(entity => {
                entity.HasIndex(o => new { o.IdNormaSuscrita, o.FechaVencimiento });
                entity.HasIndex(o => new { o.FechaVencimiento });
                entity.ToTable(o => o.HasComment("Tabla que contiene el historial de ejecución de una norma suscrita."));
                entity.Property(o => o.Id).HasComment("Identificador del historial de ejecución de una norma suscrita.");
                entity.Property(o => o.IdNormaSuscrita).HasComment("Identificador de la norma suscrita.");
                entity.Property(o => o.FechaVencimiento).HasComment("Fecha en que vencerá la ejecución de la norma suscrita");
                entity.Property(o => o.FechaCompletitud).HasComment("Fecha en que se completó la ejecución de la norma suscrita.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el registro.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el registro.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del registro.");

                entity
                    .HasOne(o => o.NormaSuscrita)
                    .WithMany(o => o.HistorialesNormaSuscrita)
                    .HasForeignKey(o => o.IdNormaSuscrita)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TipoActividad>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene las actividades que puede hacer un negocio."));
                entity.Property(o => o.Id).HasComment("Identificador de la actividad.");
                entity.Property(o => o.IdTipoRubro).HasComment("Identificador del rubro al que pertenece la actividad.");
                entity.Property(o => o.Nombre).HasComment("Nombre de la actividad.");
                entity.Property(o => o.Descripcion).HasComment("Descripción de la actividad.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia de la actividad.");

                entity
                    .HasOne(o => o.TipoRubro)
                    .WithMany(o => o.TiposActividades)
                    .HasForeignKey(o => o.IdTipoRubro)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Negocio>(entity => {
                entity.HasIndex(o => new { o.Sub, o.Nombre });
                entity.ToTable(o => o.HasComment("Tabla que contiene los negocios de un usuario."));
                entity.Property(o => o.Id).HasComment("Identificador del negocio.");
                entity.Property(o => o.Sub).HasComment("Usuario al que pertenece el negocio.");
                entity.Property(o => o.Nombre).HasComment("Nombre del negocio.");
                entity.Property(o => o.Direccion).HasComment("Dirección del negocio.");
                entity.Property(o => o.IdTipoActividad).HasComment("Identificador de la actividad que efectúa el negocio.");
				entity.Property(o => o.Mision).HasComment("Misión o propósito central del negocio.");
				entity.Property(o => o.Vision).HasComment("Visión o aspiraciones del negocio.");
				entity.Property(o => o.Valores).HasComment("Valores o ideales con los que se identifica el negocio.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el negocio.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el negocio.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del negocio.");

                entity
                    .HasOne(o => o.TipoActividad)
                    .WithMany(o => o.Negocios)
                    .HasForeignKey(o => o.IdTipoActividad)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<TemplateActividad>(entity => {
                entity.HasKey(o => new { o.IdTemplate, o.IdTipoActividad });
                entity.ToTable(o => o.HasComment("Tabla que contiene la recomendación de templates según tipo de actividad de un negocio."));
                entity.Property(o => o.IdTemplate).HasComment("Identificador del template.");
                entity.Property(o => o.IdTipoActividad).HasComment("Identificador del tipo de actividad del negocio.");

                entity
                    .HasOne(o => o.Template)
                    .WithMany(o => o.TemplateActividades)
                    .HasForeignKey(o => o.IdTemplate)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.TipoActividad)
                    .WithMany(o => o.TemplatesActividad)
                    .HasForeignKey(o => o.IdTipoActividad)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<HistorialNotificacion>(entity => {
                entity.HasIndex(o => new { o.CodigoAcceso }).IsUnique();
                entity.ToTable(o => o.HasComment("Tabla que contiene el historial de notificaciones de una norma suscrita."));
                entity.Property(o => o.Id).HasComment("Identificador del historial de notificación de una norma suscrita.");
                entity.Property(o => o.IdHistorialNormaSuscrita).HasComment("Identificador del historial de ejecución de una norma suscrita.");
                entity.Property(o => o.IdDestinatarioNotificacion).HasComment("Identificador del destinatario de la notificación.");
                entity.Property(o => o.IdTipoUnidadTiempoAntelacion).HasComment("Identificador del tipo de unidad de tiempo correspondiente a la notificación.");
                entity.Property(o => o.CantAntelacion).HasComment("Cantidad de unidades de tiempo correspondientes a la notificación.");
                entity.Property(o => o.FechaProgramacion).HasComment("Fecha en que se programó el envío de la notificación.");
                entity.Property(o => o.FechaEjecucion).HasComment("Fecha en que se ejecutó el envío de la notificación.");
                entity.Property(o => o.Estado).HasComment("Estado de la notificación - 0: Pendiente - 1: Enviado - 2: Omitido.");
                entity.Property(o => o.Observacion).HasComment("Observación relacionada a la notificación.");
                entity.Property(o => o.CodigoAcceso).HasComment("Código generado para acceder al vencimiento desde la notificación.");
                entity.Property(o => o.FechaCaducidadCodigoAcceso).HasComment("Fecha en que caduca el código de acceso.");
                entity.Property(o => o.HermesIdMensaje).HasComment("ID del mensaje en Hermes.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el registro.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el registro.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del registro.");

                entity
                    .HasOne(o => o.DestinatarioNotificacion)
                    .WithMany(o => o.HistorialNotificaciones)
                    .HasForeignKey(o => o.IdDestinatarioNotificacion)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.HistorialNormaSuscrita)
                    .WithMany(o => o.HistorialNotificaciones)
                    .HasForeignKey(o => o.IdHistorialNormaSuscrita)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<DocumentoAdjunto>(entity => {
                entity.HasIndex(o => new { o.BucketName, o.BucketKey });
                entity.ToTable(o => o.HasComment("Tabla que contiene la metadata de los documentos adjuntos asociados al historial de ejecución de una norma suscrita."));
                entity.Property(o => o.Id).HasComment("Identificador del documento adjunto.");
				entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio al que pertenece el documento.");
				entity.Property(o => o.IdHistorialNormaSuscrita).HasComment("Identificador del vencimiento asociado al documento.");
				entity.Property(o => o.IdMovimientoFinanciero).HasComment("Identificador del movimiento financiero asociado al documento.");
				entity.Property(o => o.IdCliente).HasComment("Identificador del cliente asociado al documento.");
				entity.Property(o => o.BucketName).HasComment("Nombre del bucket donde está almacenado el documento.");
                entity.Property(o => o.BucketKey).HasComment("Identificador del objeto dentro del bucket.");
                entity.Property(o => o.NombreArchivo).HasComment("Nombre original del archivo.");
                entity.Property(o => o.MimeEsperado).HasComment("Mime esperado del archivo.");
                entity.Property(o => o.TamannoEsperado).HasComment("Tamaño esperado del archivo en bytes.");
                entity.Property(o => o.MimeReal).HasComment("Mime real del archivo.");
                entity.Property(o => o.TamannoReal).HasComment("Tamaño real del archivo en bytes.");
                entity.Property(o => o.EstadoSubida).HasComment("Estado de subida del documento adjunto. 0: Generada URL prefirmada para PUT - 1: Documento recepcionado.");
                entity.Property(o => o.FechaEmisionUrlPrefirmadaPut).HasComment("Fecha en que se emitió la URL prefirmada para método PUT.");
                entity.Property(o => o.FechaConfirmacionSubida).HasComment("Fecha en que se confirmó la subida del archivo.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el registro.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el registro.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del registro.");

                entity
                    .HasOne(o => o.HistorialNormaSuscrita)
                    .WithMany(o => o.DocumentosAdjuntos)
                    .HasForeignKey(o => o.IdHistorialNormaSuscrita)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(o => o.MovimientoFinanciero)
					.WithMany(o => o.DocumentosAdjuntos)
					.HasForeignKey(o => o.IdMovimientoFinanciero)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.Cliente)
					.WithMany(o => o.DocumentosAdjuntos)
					.HasForeignKey(o => o.IdCliente)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.Negocio)
					.WithMany(o => o.DocumentosAdjuntos)
					.HasForeignKey(o => o.IdNegocio)
					.OnDelete(DeleteBehavior.Restrict);
			});

            modelBuilder.Entity<Suscripcion>(entity => {
                entity.HasIndex(o => new { o.Sub });
                entity.HasIndex(o => new { o.FlowSubscriptionId }).IsUnique();
                entity.ToTable(o => o.HasComment("Tabla que contiene las suscripciones de los usuarios."));
                entity.Property(o => o.Id).HasComment("Identificador de la suscripción.");
                entity.Property(o => o.Sub).HasComment("Usuario al que pertenece la suscripción.");
                entity.Property(o => o.IdPlan).HasComment("Identificador del plan al que el usuario está suscrito.");
                entity.Property(o => o.FechaInicio).HasComment("Fecha en que se inició la suscripción.");
                entity.Property(o => o.FechaExpiracion).HasComment("Fecha en que expira la suscripción.");
				entity.Property(o => o.FechaProximoCobro).HasComment("Fecha del próximo cobro de la suscripción.");
				entity.Property(o => o.FechaCancelacion).HasComment("Fecha en que se cancela la suscripción.");
                entity.Property(o => o.Estado).HasComment("Estado de la suscripción. 1: Activa - 2: Cancelada - 3: Expirada - 4: Pago Pendiente.");
                entity.Property(o => o.FlowCustomerId).HasComment("ID del cliente en la plataforma Flow.");
                entity.Property(o => o.FlowSubscriptionId).HasComment("ID de la suscripción en la plataforma Flow.");
				entity.Property(o => o.FechaNotificacion).HasComment("Fecha en que se notifica contratación del plan.");
				entity.Property(o => o.HermesIdMensaje).HasComment("ID del mensaje en Hermes asociado a la notificación de contratación.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la suscripción.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la suscripción.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia de la suscripción.");

                entity
                    .HasOne(o => o.Plan)
                    .WithMany(o => o.Suscripciones)
                    .HasForeignKey(o => o.IdPlan)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Pago>(entity => {
                entity.HasIndex(o => new { o.Sub });
                entity.HasIndex(o => new { o.FlowSubscriptionId, o.FlowInvoiceId }).IsUnique();
                entity.ToTable(o => o.HasComment("Tabla que contiene los pagos de los usuarios."));
                entity.Property(o => o.Id).HasComment("Identificador del pago.");
                entity.Property(o => o.Sub).HasComment("Usuario al que pertenece el pago.");
                entity.Property(o => o.IdSuscripcion).HasComment("Identificador de la suscripción a la que pertenece el pago.");
                entity.Property(o => o.Monto).HasComment("Monto del pago efectuado.");
                entity.Property(o => o.Moneda).HasComment("Moneda en que se efectuó el pago.");
                entity.Property(o => o.FechaPago).HasComment("Fecha en que se efectuó el pago.");
                entity.Property(o => o.Estado).HasComment("Estado del pago. 0: Pendiente - 1: Pagado - 2: Fallido - 3: Reembolsado.");
                entity.Property(o => o.FlowSubscriptionId).HasComment("ID de la suscripción en la plataforma Flow.");
                entity.Property(o => o.FlowInvoiceId).HasComment("ID del invoice en la plataforma Flow.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el pago.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el pago.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del pago.");

                entity
                    .HasOne(o => o.Suscripcion)
                    .WithMany(o => o.Pagos)
                    .HasForeignKey(o => o.IdSuscripcion)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<EventoPago>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene los eventos de pagos recepcionados."));
                entity.Property(o => o.Id).HasComment("Identificador del evento de pago.");
                entity.Property(o => o.Proveedor).HasComment("Proveedor que informa el evento de pago.");
                entity.Property(o => o.Evento).HasComment("Tipo de evento.");
                entity.Property(o => o.Payload).HasComment("Payload del evento recepcionado desde el proveedor.");
                entity.Property(o => o.Procesado).HasComment("Indicador de si evento fue procesado.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el evento de pago.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el evento de pago.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del evento de pago.");
            });

            modelBuilder.Entity<CategoriaNorma>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene las categorías de las normas"));
                entity.Property(o => o.Id).HasComment("Identificador de la categoría.");
                entity.Property(o => o.Nombre).HasComment("Nombre de la categoría.");
                entity.Property(o => o.NombreCorto).HasComment("Nombre corto de la categoría.");
                entity.Property(o => o.Descripcion).HasComment("Descripción de la categoría.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia de la categoría.");
            });

            modelBuilder.Entity<Cargo>(entity => {
                entity.HasIndex(o => new { o.Sub, o.IdNegocio });
                entity.ToTable(o => o.HasComment("Tabla que contiene los cargos asociados a un negocio."));
                entity.Property(o => o.Id).HasComment("Identificador del cargo.");
                entity.Property(o => o.Sub).HasComment("Usuario al que pertenece el cargo.");
                entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio del usuario.");
                entity.Property(o => o.Nombre).HasComment("Nombre del cargo.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el cargo.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el cargo.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del cargo.");
                entity
                    .HasOne(o => o.Negocio)
                    .WithMany(o => o.Cargos)
                    .HasForeignKey(o => o.IdNegocio)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Empleado>(entity => {
                entity.HasIndex(o => new { o.Sub, o.IdNegocio });
                entity.ToTable(o => o.HasComment("Tabla que contiene los empleados asociados a un negocio."));
                entity.Property(o => o.Id).HasComment("Identificador del empleado.");
                entity.Property(o => o.Sub).HasComment("Usuario al que pertenece el empleado.");
                entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio del usuario.");
                entity.Property(o => o.Nombre).HasComment("Nombre del empleado.");
                entity.Property(o => o.IdCargo).HasComment("Identificador del cargo del empleado.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el empleado.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el empleado.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del empleado.");

                entity
                    .HasOne(o => o.Negocio)
                    .WithMany(o => o.Empleados)
                    .HasForeignKey(o => o.IdNegocio)
                    .OnDelete(DeleteBehavior.Restrict);
                entity
                    .HasOne(o => o.Cargo)
                    .WithMany(o => o.Empleados)
                    .HasForeignKey(o => o.IdCargo)
                    .OnDelete(DeleteBehavior.Restrict);
            });

            modelBuilder.Entity<Mensaje>(entity => {
                entity.HasIndex(o => new { o.Sub });
                entity.HasIndex(o => new { o.Correo });
                entity.HasIndex(o => new { o.FechaCreacion });
                entity.ToTable(o => o.HasComment("Tabla que contiene los mensajes ingresados por formulario de contacto."));
                entity.Property(o => o.Id).HasComment("Identificador de la notificación asociada a una norma suscrita.");
                entity.Property(o => o.Sub).HasComment("Usuario que ingresó el mensaje.");
                entity.Property(o => o.Nombre).HasComment("Nombre del usuario que ingresó el mensaje.");
                entity.Property(o => o.Correo).HasComment("Correo electrónico del usuario que ingresó el mensaje.");
                entity.Property(o => o.Contenido).HasComment("Contenido del mensaje.");
                entity.Property(o => o.HermesIdMensaje).HasComment("ID del mensaje en Hermes.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el mensaje.");
            });

            modelBuilder.Entity<Plan>(entity => {
                entity.HasIndex(o => new { o.FlowPlanId }).IsUnique();
                entity.ToTable(o => o.HasComment("Tabla que contiene los planes de suscripción."));
                entity.Property(o => o.Id).HasComment("Identificador del plan.");
                entity.Property(o => o.Nombre).HasComment("Nombre del plan.");
                entity.Property(o => o.Precio).HasComment("Precio del plan.");
                entity.Property(o => o.DuracionMeses).HasComment("Duración del plan en meses.");
                entity.Property(o => o.SuscripcionUnica).HasComment("Indicador de si el plan solo permite una suscripción única por usuario.");
                entity.Property(o => o.FlowPlanId).HasComment("ID del plan en la plataforma Flow.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del plan.");
            });

            modelBuilder.Entity<TipoFiscalizador>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de fiscalizadores de las normas."));
                entity.Property(o => o.Id).HasComment("Identificador del tipo de fiscalizador.");
                entity.Property(o => o.Nombre).HasComment("Nombre del tipo de fiscalizador.");
                entity.Property(o => o.NombreCorto).HasComment("Nombre corto del tipo de fiscalizador.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del tipo de fiscalizador.");
            });

            modelBuilder.Entity<TipoPeriodicidad>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de periodicidad."));
                entity.Property(o => o.Id).HasComment("Identificador del tipo de periodicidad.");
                entity.Property(o => o.Nombre).HasComment("Nombre del tipo de periodicidad.");
                entity.Property(o => o.Descripcion).HasComment("Descripción del tipo de periodicidad.");
                entity.Property(o => o.Cron).HasComment("Cron del tipo de periodicidad.");
				entity.Property(o => o.FrecuenciaDias).HasComment("Frecuencia en días del tipo de periodicidad.");
				entity.Property(o => o.DeltaDias).HasComment("Delta en días de la periodicidad.");
                entity.Property(o => o.DeltaMeses).HasComment("Delta en meses de la periodicidad.");
                entity.Property(o => o.DeltaAnnos).HasComment("Delta en años de la periodicidad.");
				entity.Property(o => o.Orden).HasComment("Orden visual de la periodicidad.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del tipo de periodicidad.");
            });

            modelBuilder.Entity<TipoReceptorNotificacion>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de receptores de notificación."));
                entity.Property(o => o.Id).HasComment("Identificador del tipo de receptor de notificación.");
                entity.Property(o => o.Nombre).HasComment("Nombre del tipo de receptor de notificación.");
                entity.Property(o => o.RegexValidacion).HasComment("Regex para validar el tipo de receptor.");
                entity.Property(o => o.RequierePlanEmpresa).HasComment("Indicador de si el tipo de receptor requiere de que el usuario tenga plan Empresa.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del tipo de receptor de notificación.");
            });

            modelBuilder.Entity<TipoRubro>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene los rubros a los que puede pertenecer un negocio."));
                entity.Property(o => o.Id).HasComment("Identificador del rubro.");
                entity.Property(o => o.Nombre).HasComment("Nombre del rubro.");
                entity.Property(o => o.Descripcion).HasComment("Descripción del rubro.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del rubro.");
            });

            modelBuilder.Entity<TipoUnidadTiempo>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de unidades de tiempo."));
                entity.Property(o => o.Id).HasComment("Identificador del tipo de unidad de tiempo.");
                entity.Property(o => o.Nombre).HasComment("Nombre del tipo de unidad de tiempo.");
                entity.Property(o => o.NombrePlural).HasComment("Nombre plural del tipo de unidad de tiempo.");
                entity.Property(o => o.CantSegundos).HasComment("Cantidad de segundos que representan a la unidad de tiempo.");
                entity.Property(o => o.CantMinutos).HasComment("Cantidad de minutos que representan a la unidad de tiempo.");
                entity.Property(o => o.CantHoras).HasComment("Cantidad de horas que representan a la unidad de tiempo.");
                entity.Property(o => o.CantDias).HasComment("Cantidad de días que representan a la unidad de tiempo.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia del tipo de unidad de tiempo.");
            });

            modelBuilder.Entity<Usuario>(entity => {
                entity.HasIndex(o => new { o.FlowCustomerId }).IsUnique();
				entity.HasIndex(o => new { o.UserName }).IsUnique();
				entity.ToTable(o => o.HasComment("Tabla que contiene la información del usuario."));
                entity.Property(o => o.Sub).HasComment("Identificador del usuario.");
				entity.Property(o => o.UserName).HasComment("User name del usuario.");
				entity.Property(o => o.FlowCustomerId).HasComment("ID del cliente en Flow.");
                entity.Property(o => o.Nombre).HasComment("Nombre del usuario.");
                entity.Property(o => o.Apellido).HasComment("Apellido del usuario.");
                entity.Property(o => o.CorreoElectronico).HasComment("Correo electrónico del usuario.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha de creación del usuario.");
			});

			modelBuilder.Entity<PreguntaFrecuente>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene las preguntas frecuentes con sus respectivas respuestas."));
				entity.Property(o => o.Id).HasComment("Identificador de la pregunta frecuente.");
				entity.Property(o => o.Pregunta).HasComment("Título de la pregunta frecuente.");
				entity.Property(o => o.Respuesta).HasComment("Respuesta a la pregunta frecuente.");
				entity.Property(o => o.Habilitado).HasComment("Indicador de si la pregunta frecuente está habilitada.");
				entity.Property(o => o.Orden).HasComment("Orden en que se presenta la pregunta frecuente.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la pregunta frecuente.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la pregunta frecuente.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia de la pregunta frecuente.");
			});

			modelBuilder.Entity<VideoTutorial>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los videos tutoriales."));
				entity.Property(o => o.Id).HasComment("Identificador del video tutorial.");
				entity.Property(o => o.Titulo).HasComment("Título del video tutorial.");
				entity.Property(o => o.Descripcion).HasComment("Descripción del video tutorial.");
				entity.Property(o => o.Url).HasComment("URL del video tutorial.");
				entity.Property(o => o.Habilitado).HasComment("Indicador de si el video tutorial está habilitado.");
				entity.Property(o => o.Orden).HasComment("Orden en que se presenta el video tutorial.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el video tutorial.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el video tutorial.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del video tutorial.");
			});

            modelBuilder.Entity<Evaluacion>(entity => {
				entity.HasIndex(o => o.FechaCreacion);
				entity.ToTable(o => o.HasComment("Tabla que contiene las evaluaciones emitidas por los usuarios."));
				entity.Property(o => o.Id).HasComment("Identificador de la evaluación.");
				entity.Property(o => o.Sub).HasComment("Identificador del usuario quien emitió la evaluación.");
				entity.Property(o => o.Puntaje).HasComment("Puntaje que dejó el usuario.");
				entity.Property(o => o.Comentario).HasComment("Comentario que dejó el usuario.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se emitió la evaluación.");
			});

			modelBuilder.Entity<TipoProcesoAutomatico>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de procesos automáticos."));
				entity.Property(o => o.Id).HasComment("Identificador del tipo de proceso automático.");
				entity.Property(o => o.Nombre).HasComment("Nombre del tipo de proceso automático.");
				entity.Property(o => o.Descripcion).HasComment("Descripción del tipo de proceso automático.");
				entity.Property(o => o.Habilitado).HasComment("Indicador de si el tipo de proceso automático está habilitado.");
				entity.Property(o => o.Orden).HasComment("Orden en que se presenta el tipo de proceso automático.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el tipo de proceso automático.");
			});

			modelBuilder.Entity<ProcesoAutomatico>(entity => {
				entity.HasIndex(o => o.Nombre);
				entity.ToTable(o => o.HasComment("Tabla que contiene los procesos automáticos."));
				entity.Property(o => o.Id).HasComment("Identificador del proceso automático.");
				entity.Property(o => o.IdTipoProcesoAutomatico).HasComment("Identificador del tipo de proceso automático.");
				entity.Property(o => o.IdProcesoKairos).HasComment("Identificador del proceso en Kairos.");
				entity.Property(o => o.IdCalendarizacionKairos).HasComment("Identificador de la calendarización en Kairos.");
				entity.Property(o => o.Nombre).HasComment("Nombre del proceso automático.");
				entity.Property(o => o.ArnRol).HasComment("ARN del rol con permisos de ejecución del proceso automático.");
				entity.Property(o => o.ArnProceso).HasComment("ARN del proceso automático.");
				entity.Property(o => o.Parametros).HasComment("Parámetros requeridos por el proceso automático.");
				entity.Property(o => o.Cron).HasComment("Cron de ejecución del proceso automático.");
				entity.Property(o => o.FrecuenciaDias).HasComment("Frecuencia en días en que se ejecuta el proceso automático.");
				entity.Property(o => o.InicioEjecucionUtc).HasComment("Fecha en que inicia las ejecuciones del proceso automático.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el proceso automático.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el proceso automático.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del proceso automático.");

				entity
					.HasOne(o => o.TipoProcesoAutomatico)
					.WithMany(o => o.ProcesosAutomaticos)
					.HasForeignKey(o => o.IdTipoProcesoAutomatico)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<NormaSuscritaProcesoNotificacion>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene las relaciones entre normas suscritas y procesos de notificación."));
				entity.Property(o => o.Id).HasComment("Identificador de la relación.");
				entity.Property(o => o.IdNormaSuscrita).HasComment("Identificador de la norma suscrita.");
				entity.Property(o => o.IdProcesoAutomatico).HasComment("Identificador del proceso de notificación.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la relación.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la relación.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia de la relación.");

				entity
					.HasOne(o => o.NormaSuscrita)
					.WithMany(o => o.NormaSuscritaProcesosNotificaciones)
					.HasForeignKey(o => o.IdNormaSuscrita)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.ProcesoAutomatico)
					.WithMany(o => o.NormaSuscritaProcesoNotificacion)
					.HasForeignKey(o => o.IdProcesoAutomatico)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<ModeloCanvas>(entity => {
				entity.HasIndex(o => new { o.Sub, o.IdNegocio });
				entity.ToTable(o => o.HasComment("Tabla que contiene los modelos Canvas asociados al negocio del usuario."));
				entity.Property(o => o.Id).HasComment("Identificador del modelo Canvas.");
				entity.Property(o => o.Sub).HasComment("Usuario al que pertenece el modelo Canvas.");
				entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio del usuario.");
				entity.Property(o => o.SociosClave).HasComment("Corresponde a los aliados estratégicos, proveedores o socios comerciales que te ayudan a optimizar recursos o mitigar riesgos.");
				entity.Property(o => o.ActividadesClave).HasComment("Corresponde a las acciones más importantes que debes ejecutar para operar, como producción, desarrollo de software, resolución de problemas, etc.");
				entity.Property(o => o.RecursosClave).HasComment("Corresponde a los activos indispensables para que el negocio funcione, como humanos, tecnológicos, físicos o financieros.");
				entity.Property(o => o.PropuestaValor).HasComment("Identifica el problema o necesidad que resuelve tu producto o servicio, qué lo hace diferente de la competencia.");
				entity.Property(o => o.RelacionesClientes).HasComment("Identifica el tipo de interacción que tendrás con los clientes, como asistencia personalizada, autoservicio automatizado, o a través de comunidades.");
				entity.Property(o => o.Canales).HasComment("Identifica cómo vas a entregar tu propuesta de valor a los clientess, mediante tiendas físicas, plataformas digitales o aplicaciones móviles.");
				entity.Property(o => o.SegmentosClientes).HasComment("Identifica quiénes son tus clientes objetivos, definiendo características demográficas, sociales y comportamientos específicos.");
				entity.Property(o => o.EstructuraCostos).HasComment("Corresponde a todos los gastos e inversiones necesarios para mantener el negocio en marcha.");
				entity.Property(o => o.FuentesIngresos).HasComment("Identifica cómo va a ganar dinero el negocio, define estrategias de precios y los métodos de pago disponibles.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el modelo Canvas.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el modelo Canvas.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del modelo Canvas.");

				entity
					.HasOne(o => o.Negocio)
					.WithMany(o => o.ModelosCanvas)
					.HasForeignKey(o => o.IdNegocio)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<Acceso>(entity => {
				entity.HasIndex(o => new { o.HashCodigo }).IsUnique();
				entity.ToTable(o => o.HasComment("Tabla que contiene los accesos delegados a recursos de usuarios."));
				entity.Property(o => o.Id).HasComment("Identificador del acceso.");
				entity.Property(o => o.HashCodigo).HasComment("Hash SHA256 del código de acceso.");
				entity.Property(o => o.FechaExpiracion).HasComment("Fecha de expiración del acceso.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el acceso.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el acceso.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del acceso.");
			});

			modelBuilder.Entity<Recurso>(entity => {
				entity.HasIndex(o => new { o.Tipo, o.IdInterno });
				entity.ToTable(o => o.HasComment("Tabla que contiene los recursos de usuarios a los que se le ha delegado acceso."));
				entity.Property(o => o.Id).HasComment("Identificador del recurso.");
				entity.Property(o => o.Tipo).HasComment("Tipo de recurso. Por ejemplo, norma suscrita, historial_norma_suscrita, documento_adjunto.");
				entity.Property(o => o.IdInterno).HasComment("Identificador interno del recurso, por lo general es una referencia al ID de la tabla asociada al tipo de recurso.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el recurso.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el recurso.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del recurso.");
			});

			modelBuilder.Entity<Permiso>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los permisos que tiene un acceso sobre determinado recurso."));
				entity.Property(o => o.Id).HasComment("Identificador del permiso.");
				entity.Property(o => o.IdAcceso).HasComment("Identificador del acceso asociado al permiso.");
				entity.Property(o => o.IdRecurso).HasComment("Identificador del recurso asociado al permiso.");
				entity.Property(o => o.Accion).HasComment("Acción permitida por el acceso sobre el recurso. Por ejemplo, leer, completar, descargar, etc.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el permiso.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el permiso.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del permiso.");

				entity
					.HasOne(o => o.Acceso)
					.WithMany(o => o.Permisos)
					.HasForeignKey(o => o.IdAcceso)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.Recurso)
					.WithMany(o => o.Permisos)
					.HasForeignKey(o => o.IdRecurso)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<AccesoDestinatario>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los accesos asociados a un destinatario de notificación."));
				entity.Property(o => o.Id).HasComment("Identificador de la relación.");
				entity.Property(o => o.IdAcceso).HasComment("Identificador del acceso.");
				entity.Property(o => o.IdDestinatarioNotificacion).HasComment("Identificador del destinatario de notificación.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la relación.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la relación.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia de la relación.");

				entity
					.HasOne(o => o.Acceso)
					.WithMany(o => o.AccesoDestinatarios)
					.HasForeignKey(o => o.IdAcceso)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.DestinatarioNotificacion)
					.WithMany(o => o.AccesosDestinatario)
					.HasForeignKey(o => o.IdDestinatarioNotificacion)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<WhatsappUsuario>(entity => {
				entity.HasIndex(o => new { o.Sub });
				entity.ToTable(o => o.HasComment("Tabla que contiene números de Whatsapp asociados a un usuario."));
				entity.Property(o => o.Id).HasComment("Identificador del número de Whatsapp.");
				entity.Property(o => o.Sub).HasComment("Usuario al que pertenece el número de Whatsapp.");
				entity.Property(o => o.Whatsapp).HasComment("Número de Whatsapp.");
				entity.Property(o => o.IdAccesoValidacion).HasComment("Identificador del acceso generado para la validación.");
				entity.Property(o => o.FechaValidacion).HasComment("Fecha en que se validó el número de Whatsapp.");
				entity.Property(o => o.Validado).HasComment("Indicador de si el número de Whatsapp fue validado.");
				entity.Property(o => o.HermesIdMensaje).HasComment("ID del mensaje en Hermes asociado a la notificación para validación.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el número de Whatsapp.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el número de Whatsapp.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del número de Whatsapp.");

				entity
					.HasOne(o => o.Acceso)
					.WithMany(o => o.WhatsappsUsuario)
					.HasForeignKey(o => o.IdAccesoValidacion)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<TipoCuentaFinanciera>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de cuentas financieras."));
				entity.Property(o => o.Id).HasComment("Identificador del tipo de cuenta financiera.");
				entity.Property(o => o.Nombre).HasComment("Nombre del tipo de cuenta financiera.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del tipo de cuenta financiera.");
			});

			modelBuilder.Entity<CuentaFinanciera>(entity => {
				entity.HasIndex(o => new { o.Sub, o.IdNegocio });
				entity.ToTable(o => o.HasComment("Tabla que contiene las cuentas financieras de un usuario."));
				entity.Property(o => o.Id).HasComment("Identificador de la cuenta financiera.");
				entity.Property(o => o.Sub).HasComment("Identificador del usuario al que pertenece la cuenta financiera.");
				entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio al que pertenece la cuenta financiera.");
				entity.Property(o => o.Nombre).HasComment("Nombre de la cuenta financiera.");
				entity.Property(o => o.IdTipoCuentaFinanciera).HasComment("Identificador del tipo de cuenta financiera.");
				entity.Property(o => o.SaldoInicial).HasComment("Saldo inicial que tenía la cuenta.");
				entity.Property(o => o.FechaSaldoInicial).HasComment("Fecha en que se registra el saldo inicial.");
				entity.Property(o => o.SaldoActual).HasComment("Saldo actual que tiene la cuenta.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la cuenta financiera.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la cuenta financiera.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia de la cuenta financiera.");

				entity
					.HasOne(o => o.TipoCuentaFinanciera)
					.WithMany(o => o.CuentasFinancieras)
					.HasForeignKey(o => o.IdTipoCuentaFinanciera)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.Negocio)
					.WithMany(o => o.CuentasFinancieras)
					.HasForeignKey(o => o.IdNegocio)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<CategoriaFinanciera>(entity => {
				entity.HasIndex(o => new { o.Sub, o.IdNegocio });
				entity.ToTable(o => o.HasComment("Tabla que contiene las categorías financieras de un usuario."));
				entity.Property(o => o.Id).HasComment("Identificador de la categoría financiera.");
				entity.Property(o => o.Sub).HasComment("Identificador del usuario al que pertenece la categoría financiera.");
				entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio al que pertenece la categoría financiera.");
				entity.Property(o => o.Nombre).HasComment("Nombre de la categoría financiera.");
				entity.Property(o => o.TipoMovimiento).HasComment("Tipo de movimiento permitido por la categoría financiera - 1: Ingreso - 2: Gasto - 3: Ambos.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la categoría financiera.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la categoría financiera.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia de la categoría financiera.");

				entity
					.HasOne(o => o.Negocio)
					.WithMany(o => o.CategoriasFinancieras)
					.HasForeignKey(o => o.IdNegocio)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<MovimientoFinanciero>(entity => {
				entity.HasIndex(o => new { o.IdCuentaFinanciera, o.FechaMovimiento, o.Id });
				entity.ToTable(o => o.HasComment("Tabla que contiene los movimientos de una cuenta financiera."));
				entity.Property(o => o.Id).HasComment("Identificador del movimiento financiero.");
				entity.Property(o => o.IdCuentaFinanciera).HasComment("Identificador de la cuenta financiera a la que pertenece el movimiento.");
				entity.Property(o => o.IdCategoriaFinanciera).HasComment("Identificador de la categoría financiera a la que pertenece el movimiento.");
				entity.Property(o => o.TipoMovimiento).HasComment("Tipo de movimiento - 1: Ingreso - 2: Gasto.");
				entity.Property(o => o.Monto).HasComment("Monto del movimiento.");
				entity.Property(o => o.Saldo).HasComment("Saldo resultante del movimiento.");
				entity.Property(o => o.FechaMovimiento).HasComment("Fecha en que se lleva a cabo el movimiento.");
				entity.Property(o => o.Descripcion).HasComment("Descripción del movimiento.");
				entity.Property(o => o.Estado).HasComment("Estado del movimiento - 0: Preliminar - 1: Confirmado.").HasDefaultValue(1);
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el movimiento.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el movimiento.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del movimiento.");

				entity
					.HasOne(o => o.CuentaFinanciera)
					.WithMany(o => o.MovimientosFinancieros)
					.HasForeignKey(o => o.IdCuentaFinanciera)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.CategoriaFinanciera)
					.WithMany(o => o.MovimientosFinancieros)
					.HasForeignKey(o => o.IdCategoriaFinanciera)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<TipoContacto>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de contactos."));
				entity.Property(o => o.Id).HasComment("Identificador del tipo de contacto.");
				entity.Property(o => o.Nombre).HasComment("Nombre del tipo de contacto.");
				entity.Property(o => o.RegexValidacion).HasComment("Regex para validar el tipo de contacto.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del tipo de contacto.");
			});

			modelBuilder.Entity<TipoInteraccion>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los tipos de interacciones."));
				entity.Property(o => o.Id).HasComment("Identificador del tipo de interacción.");
				entity.Property(o => o.Nombre).HasComment("Nombre del tipo de interacción.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del tipo de interacción.");
			});

			modelBuilder.Entity<Cliente>(entity => {
				entity.HasIndex(o => new { o.Sub, o.IdNegocio, o.TipoCliente });
				entity.ToTable(o => o.HasComment("Tabla que contiene los clientes pertenecientes a un usuario."));
				entity.Property(o => o.Id).HasComment("Identificador del cliente.");
				entity.Property(o => o.Sub).HasComment("Identificador del usuario al que pertenece el cliente.");
				entity.Property(o => o.IdNegocio).HasComment("Identificador del negocio al que pertenece el cliente.");
				entity.Property(o => o.TipoPersona).HasComment("Tipo de persona a la que corresponde el cliente. 1: Persona natural - 2: Persona jurídica.");
				entity.Property(o => o.TipoCliente).HasComment("Tipo de cliente. 1: Cliente - 2: Subcliente.");
				entity.Property(o => o.Rut).HasComment("RUT del cliente.");
				entity.Property(o => o.Nombre).HasComment("Nombre del cliente.");
				entity.Property(o => o.IdClientePadre).HasComment("Identificador del cliente padre.");
				entity.Property(o => o.Observacion).HasComment("Observación relacionada con el cliente.");
				entity.Property(o => o.UltimaInteraccion).HasComment("Fecha en la que se efectuó la última interacción con el cliente.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el cliente.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el cliente.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del cliente.");

				entity
					.HasOne(o => o.Negocio)
					.WithMany(o => o.Clientes)
					.HasForeignKey(o => o.IdNegocio)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.ClientePadre)
					.WithMany(o => o.ClientesHijos)
					.HasForeignKey(o => o.IdClientePadre)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<Contacto>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene los datos de contacto pertenecientes a un cliente."));
				entity.Property(o => o.Id).HasComment("Identificador del contacto.");
				entity.Property(o => o.IdCliente).HasComment("Identificador del cliente al que pertenece el contacto.");
				entity.Property(o => o.IdTipoContacto).HasComment("Identificador del tipo de contacto.");
				entity.Property(o => o.Valor).HasComment("Valor del dato de contacto.");
				entity.Property(o => o.Principal).HasComment("Identifica si es un contacto principal.").HasDefaultValue(false);
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó el contacto.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó el contacto.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia del contacto.");

				entity
					.HasOne(o => o.Cliente)
					.WithMany(o => o.Contactos)
					.HasForeignKey(o => o.IdCliente)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.TipoContacto)
					.WithMany(o => o.Contactos)
					.HasForeignKey(o => o.IdTipoContacto)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<Interaccion>(entity => {
                entity.ToTable(o => o.HasComment("Tabla que contiene las interacciones que se han tenido con un cliente."));
                entity.Property(o => o.Id).HasComment("Identificador de la interacción.");
                entity.Property(o => o.IdCliente).HasComment("Identificador del cliente al que pertenece la interacción.");
                entity.Property(o => o.IdClienteRelacionado).HasComment("Identificador del subcliente relacionado con la interacción.");
                entity.Property(o => o.IdContactoRelacionado).HasComment("Identificador del contacto relacionado con la interacción.");
                entity.Property(o => o.IdTipoInteraccion).HasComment("Identificador del tipo de interacción.");
                entity.Property(o => o.FechaInteraccion).HasComment("Fecha en que se llevó a cabo la interacción.");
                entity.Property(o => o.Detalle).HasComment("Detalle de la interacción.");
                entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la interacción.");
                entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la interacción.");
                entity.Property(o => o.Vigencia).HasComment("Vigencia de la interacción.");

                entity
                    .HasOne(o => o.Cliente)
                    .WithMany(o => o.Interacciones)
                    .HasForeignKey(o => o.IdCliente)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(o => o.ClienteRelacionado)
                    .WithMany(o => o.InteraccionesRelacionadas)
                    .HasForeignKey(o => o.IdClienteRelacionado)
                    .OnDelete(DeleteBehavior.Restrict);

                entity
                    .HasOne(o => o.ContactoRelacionado)
                    .WithMany(o => o.InteraccionesRelacionadas)
                    .HasForeignKey(o => o.IdContactoRelacionado)
					.OnDelete(DeleteBehavior.Restrict);

				entity
					.HasOne(o => o.TipoInteraccion)
					.WithMany(o => o.Interacciones)
					.HasForeignKey(o => o.IdTipoInteraccion)
					.OnDelete(DeleteBehavior.Restrict);
			});

			modelBuilder.Entity<Tarea>(entity => {
				entity.ToTable(o => o.HasComment("Tabla que contiene las tareas relacionadas con un cliente."));
				entity.Property(o => o.Id).HasComment("Identificador de la tarea.");
				entity.Property(o => o.IdCliente).HasComment("Identificador del cliente relacionado con la tarea.");
				entity.Property(o => o.Descripcion).HasComment("Descripción de la tarea.");
				entity.Property(o => o.FechaVencimiento).HasComment("Fecha en que vence la tarea");
				entity.Property(o => o.Estado).HasComment("Estado de la tarea. 0: Pendiente - 1: Completada - 2: Cancelada.");
				entity.Property(o => o.FechaCompletitud).HasComment("Fecha en que se completó la tarea.");
				entity.Property(o => o.FechaCreacion).HasComment("Fecha en que se creó la tarea.");
				entity.Property(o => o.FechaEliminacion).HasComment("Fecha en que se eliminó la tarea.");
				entity.Property(o => o.Vigencia).HasComment("Vigencia de la tarea.");

				entity
					.HasOne(o => o.Cliente)
					.WithMany(o => o.Tareas)
					.HasForeignKey(o => o.IdCliente)
					.OnDelete(DeleteBehavior.Restrict);
			});
		}

        public DbSet<TipoReceptorNotificacion> TiposReceptoresNotificaciones { get; set; }

        public DbSet<DestinatarioNotificacion> DestinatariosNotificaciones { get; set; }

        public DbSet<CategoriaNorma> CategoriasNormas { get; set; }

        public DbSet<TipoFiscalizador> TiposFiscalizadores { get; set; }

        public DbSet<TipoPeriodicidad> TiposPeriodicidades { get; set; }

        public DbSet<TipoUnidadTiempo> TiposUnidadesTiempo { get; set; }

        public DbSet<InscripcionTemplate> InscripcionesTemplates { get; set; }

        public DbSet<Template> Templates { get; set; }

        public DbSet<TemplateNorma> TemplatesNormas { get; set; }

        public DbSet<TemplateNormaFiscalizador> TemplatesNormasFiscalizadores { get; set; }

        public DbSet<TemplateNormaNotificacion> TemplatesNormasNotificaciones { get; set; }

        public DbSet<Negocio> Negocios { get; set; }

        public DbSet<NormaSuscrita> NormasSuscritas { get; set; }

        public DbSet<FiscalizadorNormaSuscrita> FiscalizadoresNormasSuscritas { get; set; }

        public DbSet<NotificacionNormaSuscrita> NotificacionesNormasSuscritas { get; set; }

        public DbSet<HistorialNormaSuscrita> HistorialesNormasSuscritas { get; set; }

        public DbSet<HistorialNotificacion> HistorialNotificaciones { get; set; }

        public DbSet<TipoRubro> TiposRubros { get; set; }

        public DbSet<TipoActividad> TiposActividades { get; set; }

		public DbSet<TemplateActividad> TemplatesActividades  { get; set; }

        public DbSet<DocumentoAdjunto> DocumentosAdjuntos { get; set; }

        public DbSet<Mensaje> Mensajes { get; set; }

        public DbSet<Plan> Planes { get; set; }

        public DbSet<Suscripcion> Suscripciones { get; set; }

        public DbSet<Pago> Pagos { get; set; }

        public DbSet<EventoPago> EventosPagos { get; set; }

        public DbSet<Usuario> Usuarios { get; set; }

        public DbSet<Cargo> Cargos { get; set; }

		public DbSet<Empleado> Empleados { get; set; }

        public DbSet<PreguntaFrecuente> PreguntasFrecuentes { get; set; }

        public DbSet<VideoTutorial> VideosTutoriales { get; set; }

        public DbSet<Evaluacion> Evaluaciones { get; set; }

        public DbSet<TipoProcesoAutomatico> TiposProcesosAutomaticos { get; set; }
        
        public DbSet<ProcesoAutomatico> ProcesosAutomaticos { get; set; }
        
        public DbSet<NormaSuscritaProcesoNotificacion> NormaSuscritaProcesosNotificaciones { get; set; }

        public DbSet<ModeloCanvas> ModelosCanvas { get; set; }

        public DbSet<Acceso> Accesos { get; set; }

		public DbSet<Recurso> Recursos { get; set; }

		public DbSet<Permiso> AccesosRecursos { get; set; }

		public DbSet<AccesoDestinatario> AccesosDestinatarios { get; set; }

        public DbSet<WhatsappUsuario> WhatsappsUsuarios { get; set; }

        public DbSet<TipoCuentaFinanciera> TiposCuentasFinancieras { get; set; }

		public DbSet<CuentaFinanciera> CuentasFinancieras { get; set; }

		public DbSet<CategoriaFinanciera> CategoriasFinancieras { get; set; }

		public DbSet<MovimientoFinanciero> MovimientosFinancieros { get; set; }

		public DbSet<TipoContacto> TiposContactos { get; set; }

		public DbSet<TipoInteraccion> TiposInteracciones { get; set; }

		public DbSet<Cliente> Clientes { get; set; }

		public DbSet<Contacto> Contactos { get; set; }

		public DbSet<Interaccion> Interacciones { get; set; }

		public DbSet<Tarea> Tareas { get; set; }
	}
}
