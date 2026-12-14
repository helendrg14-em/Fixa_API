# FIXA API — Revisión del integrador | Fern-IR

Fecha local: 14/12/2026 (America/La_Paz).
Rama local: `fix/fern-ir-integrador`. Repositorio: https://github.com/helendrg14-em/Fixa_API.git.

## 1. Estado inicial, alcance y base Git

- La carpeta original `C:/Users/kevin/Downloads/fix/API/Fixa_API-main` era una extracción sin
  Git propio. El Git del directorio superior pertenecía a FIXA_back y no se modificó.
  El ZIP oficial `Fixa_API-main.zip` tiene comentario Git
  `9937e4ec6f04e1341e6a32d9b766776f6609a9cf`; sus 158 archivos coinciden byte por byte
  con la carpeta original. GitHub confirmó ese HEAD de `main` al inicio y al cierre.
- El clon local de `feature/swagger-publico` es superficial y no contiene el objeto main.
  `git fetch origin --prune` falla con código 128: `Could not resolve host: github.com`.
  La apertura de Git GUI no se completó porque expiró la aprobación de la aplicación.
- La copia aislada está en `C:/workspace/Fixa_API_Fern_IR`. La rama `base-local-9937e4e` y
  commit técnico raíz `75c5721890a49edbfd38647c20026f42a5fd1` importan la instantánea oficial.
  **No son una contribución ni deben publicarse.** Solo se reaplican los commits posteriores
  sobre el origin/main real. No hay un ref genuino local origin/main.
- Autor Git local: `Fern-IR`, `227506465+Fern-IR@users.noreply.github.com`. Correo verificado
  en el clon existente y commit GitHub `41bf52308246d9caa18af34d3e2fcdd31c7239f5` asociado
  a Fern-IR (ID 227506465). No se cambió configuración global. GitHub CLI no está instalado;
  el conector GitHub usa otra cuenta, sin permisos de escritura. No se utilizó esa cuenta
  para publicar.

### Contexto contrastado

- `Formato Proyecto .xlsx`, hojas Perfil y Requerimientos, Product Backlog v1.1 (25/10/2026,
  aprobación documental pendiente): R01, R03–R15, RNF01–RNF10, restricciones y roles.
  Referencia principal por instrucción del equipo.
- `FIXA2.0.docx`: diagnóstico PESTEL, alcance de tres tipos de incidencias. `FIXA_RF_RNF_v1.2.docx`:
  RF/RNF, plazo, seguridad, roles y trazabilidad. `DiagramaCasodeUso (2).mdj`: actores,
  21 casos de uso y relaciones. Hay asociaciones gráficas de administrador con validación
  que contradicen "no cierra casos"; prevalece RNF03/R11.
- `Correcciones de la API FIXA.pdf`, `FIXA_Informe_Correcciones_API.pdf`, los planes
  `FIXA_Prompt_Codex_Plan_Commits.md` y `FIXA_Prompt_Codex_Plan_Commits.docx`, y
  `FIXA_Tareas_Otro_Integrante.docx` se leyeron, desde Biblioteca cuando correspondía.
  Rúbrica Integrador Back end: ocho criterios visibles (80 puntos), 100 posibles.
- README de los tres proyectos, contratos, migraciones y fuentes relevantes revisados.
  No apareció un ERS v2.0 independiente ni diagramas de clases/estados/DER adicionales en
  la carpeta indicada; se verificaron EF y máquina de estados del código. No existía
  AGENTS.md en la extracción; se respetaron las instrucciones de la conversación.
- FIXA Back: ZIP `7ce4d255a775fde6ecf80d58b559602a28ce64f6`; FIXA App: ZIP
  `ca50c59fab59597f1b1d2716e62f40a79ac01529`. Ambas carpetas coincidían con los ZIP;
  no se editaron.

Los cambios recientes de main incluyen foto del caso cercano (`6ed7169`), eliminación
lógica de reportes, auditoría y reorganización. La rama feature/swagger-publico tiene
un commit propio de Fern-IR (`41bf523`), 7 detrás de main y 1 delante: sus atributos
Swagger públicos no se repiten. F09 añade validación de configuración y pruebas CORS
sobre main, más allá de los métodos ya propuestos en esa rama.

## 2. Hallazgos y correcciones

Base: ASP.NET Core .NET 10, EF Core, Npgsql/PostGIS, 20 entidades, DTOs y una máquina
de estados explícita. Se corrigieron identidad y rol JWT obsoleto, decisiones omitidas,
mapeo 409, gestión/consultas extensas, CORS, valores técnicos y configuración inválida.
Se amplió la cobertura de permisos, persistencia, concurrencia y estados. Hallazgos
adicionales justificados: cierre sin evidencia o autoaprobación tras ascenso, fotos huérfanas
cuando falla una carga o inserción conocida, recuperación de clave si se elimina
concurrentemente un reporte, NaN en coordenadas y enumeraciones combinadas que Enum.TryParse
aceptaba. No se reconstruyó arquitectura ni se crearon roles, estados, entidades o rutas.

## 3. Patrones y responsabilidades conservados

| Patrón | Implementación y responsabilidad |
|---|---|
| Singleton | ServicioAutenticacion recibe configuración al inicio; VerificadorClave singleton usa Options y hash de relleno |
| Factory Method | CreadorCategoria y subclases Bache/Alumbrado/Residuos; categorías reconocidas activas |
| Builder | ReporteBuilder por solicitud, transacción y validación/compensación |
| Adapter | CloudinaryAdapter, FirebaseAdapter, MailgunAdapter a través de interfaces |
| Facade | GestorCasos Scoped coordina permisos, cambios, historial, plazos y avisos |
| Strategy | PlazoAtencion, estrategias horas corridas y días hábiles según meta |
| Chain of Responsibility | Eslabones validan reporte/apoyo antes de guardar |
| Template Method | AccionDelVecino verifica código/clave y ejecuta la acción |

GestorCuadrillas, ConsultaDuplicados y ConsultaCasosCercanos son Scoped y utilizan el
DbContext de la petición. DTOs, rutas, métodos HTTP y nombres JSON se conservan. No se
replican reglas en PHP. Los cambios de respuesta intencionados son validaciones y errores
controlados 400/401/403/409/422 y restricciones de privacidad/integridad.

## 4. Reglas de negocio conservadas

- Ciudadano sin cuenta, tres categorías y tipos, fotografía y GPS para registro normal,
  código único/clave bcrypt, idempotencia y apoyo con radio de BD.
- Administrador, supervisor, técnico. Supervisor de su unidad, técnico de su cuadrilla
  (Laravel puede dejar unidad_id del técnico nulo). Administrador conserva los permisos
  actuales de casos/revisiones, sin cerrar. Operador no habilitado.
- Máquina de estados, prioridad manual del supervisor, metas por categoría/prioridad,
  programación, intervención, evidencia, validación y reapertura. No hay fusiones automáticas.
- Revisión y conformidad disponibles hasta 15 días, máximo tres fotos y turnos Mañana/Tarde.
  El catálogo y tipos públicos no ofrecen categorías desactivadas; filtros históricos
  de indicadores conservan categorías conocidas.
- Borrado lógico de casos/reportes e historial inmutable. La cuadrilla se elimina físicamente
  solo si no tiene técnicos ni programaciones; su tabla no tiene columna de baja lógica.
- PostGIS parametrizado, radio configurable, foto y DTO públicos; no se sugieren casos
  de otra unidad ni se publican casos eliminados.

## 5. Configuración, entidades y base de datos

Options validadas antes de migrar: página 20, cercanos 10, notificaciones 200, indicadores
30/366 días, mapa 5000; Login 5/1 min, Consulta 30/1, Mapa 60/1, Registro y Panel 10/10;
JWT 15 minutos por defecto, BCrypt institucional 12 y ciudadano 10; reglas y turnos fijos
hasta coordinar cambios de clientes. README lista claves, límites, variables de entorno,
ejecución y reversión. No se guarda clave de firma en appsettings.

Modelo EF: 20 entidades: catálogos/unidades, distritos, entidades externas, categorías, metas,
feriados, cuadrillas; usuarios; casos, reportes, fotos, contador; programaciones, derivaciones,
intervenciones, evidencias, historial, solicitudes de revisión; notificaciones y plantillas.
Se comprobaron claves, FK principales restrictivas, índices únicos, geometry(Point,4326),
SQL con filtro lógico, ST_Contains, script idempotente y HasPendingModelChanges() == false
sin conectar a BD. No cambian migraciones.

Laravel es dueño de cuadrillas. No se observó unicidad global equivalente en su migración
ni schema de pruebas. La API serializa sus altas/ediciones/bajas por unidad (FOR UPDATE
y Read Committed), devuelve 409 y conserva comparación exacta. La propuesta de migración,
preconsulta de duplicados y reversión están en
[COORDINACION_UNICIDAD_CUADRILLAS.md](COORDINACION_UNICIDAD_CUADRILLAS.md).
No se consultó la colación ni duplicados de producción y no se duplicó DDL.

Para fotos no persistidas cuya operación falla antes de confirmar se realiza compensación.
Si el resultado de un commit es indeterminado por pérdida de conexión, no se borra una
foto que pudiera estar persistida. Los fallos de limpieza quedan en el log.

## 6. Compatibilidad estática con los clientes

### FIXA Back (Laravel/Filament)

TokenPanel.php firma HS256 con sub, role, unique_name, iat/nbf/exp y 15 minutos.
La API verifica firma y expiración, un identificador válido y el rol vigente en BD; rechaza
roles múltiples u obsoletos. No se exige issuer/audience porque los dos emisores vigentes
no los incorporan: cambiar requiere coordinación. ClienteFixaApi.php consulta Auth::user
y genera JWT por petición; config/session.php establece lifetime 15 minutos de inactividad
por defecto. No se añadió renovación. Es verificación de código, no del .env activo ni
de la sesión desplegada.

ClienteFixaApi.php manda decisiones booleanas explícitas y consume title/errors; 409 de
cuadrillas es compatible con su manejo general de 4xx. Las acciones y contratos se conservan.
README Laravel documenta administrador en revisiones, supervisor exclusivo para cierre y
registro asistido por administrador. No se modifica el permiso discutido de revisar hasta
decisión del equipo. UsuarioResource deja unidad_id del técnico nulo cuando su rol no es
supervisor: se conserva el aislamiento por cuadrilla, no se exige artificialmente unidad_id.

### FIXA App (Flutter)

api_repositorio.dart conserva registro multipart, apoyo, tipos, seguimiento con código/clave,
mapa/cercanos (casoId, estado, tipo, distanciaMetros, vecinosQueReportaron, desde, foto),
conformidad/revisión y PATCH dispositivo. notificaciones_fcm.dart limita el token a 255,
alineado con DTO. borrador_reporte.dart conserva idempotencia 24 horas, sin envío automático
offline. Pendientes exclusivos del cliente:

1. `lib/data/mis_reportes.dart`: guardar() deja la credencial antigua si el código ya existe.
   Si el reintento devuelve una clave nueva, reemplazar por código en la escritura serializada,
   conservando metadatos y usando la nueva en seguimiento/FCM. Revisar recuperarComprobante(),
   que prioriza la versión guardada. Probar same-code/new-key, persistencia y seguimiento.
2. `lib/features/seguimiento/conformidad.dart` registra false antes de pedir motivo. Si se
   cancela el diálogo o falla el POST, `detalle_screen.dart` oculta el bloque al no ser
   conformidad null. Separar la acción de pedir revisión del registro de conformidad: continuar
   disponible dentro del plazo con caso cerrado y sin solicitud pendiente; reintentar sin
   reconfirmar. Probar cancelación, error, nuevo intento y reapertura.
3. `lib/features/reportar/paso_categoria.dart` usa un tipo de respaldo por código si falla
   la consulta de tipos. Puede no ser un tipo válido de alumbrado/residuos. Esperar tipos
   autorizados o permitir recargar antes de enviar; no flexibilizar el Factory Method.

No se ejecutó Flutter ni Filament contra la API; la compatibilidad es estática. No se editó
ni publicó ninguno de esos repositorios.

## 7. Evidencias reales

Windows, .NET SDK 10.0.302, Release. Antes de modificar, compilación de API base sin
advertencias/errores y 11 casos unitarios aprobados. El restore completo estuvo inicialmente
bloqueado por Microsoft.AspNetCore.TestHost 10.0.14 ausente. Se descargó después el paquete
exacto de NuGet Gallery, sin cambiar dependencias, SHA-256
`07E8C546D7D85A44599480A859D6D7F55CE70B6D6AE5251CF47E1ED6BF57E973`.
NuGet verificó firmas Microsoft/NuGet.org con salida 0 en modo offline; la revocación de
certificados no se pudo comprobar por falta de red/CRL local.

| Comprobación | Base original | Rama revisada |
|---|---:|---:|
| Restore offline de solución (caché y paquete oficial) | Correcto, repetido sobre snapshot | Correcto |
| Build Release Fixa.slnx | 0 errores / 0 advertencias | 0 errores / 0 advertencias |
| Casos descubiertos por xUnit | 130 | 290 |
| Casos unitarios independientes (suite real) | 11/11 | 119/119 |
| Casos de integración descubiertos | 119 | 171 |
| Ejecución completa final | — | 119 aprobados, 171 bloqueados por fixture, total 290; exit 1 |

La compilación completa retrospectiva de la base se hizo en un worktree separado del snapshot
exacto. Durante cada paquete se ejecutó build de API y xUnit aislado usando sus mismos archivos
de tests unitarios; recuperado TestHost, se compiló y ejecutó el filtro en el proyecto real.
No se eliminó ninguna prueba preexistente. Las 171 fallas de la ejecución completa tienen
el mismo mensaje de inicialización `Define FIXA_PRUEBAS_DB con una instancia descartable de
PostgreSQL/PostGIS`: **sus aserciones HTTP/BD no se ejecutaron**. Docker no respondió tras
solicitar su inicio por CLI y lanzar Docker Desktop; no se usó una conexión activa, User
Secrets ni Supabase. El fixture ahora exige variable explícita y no usa secretos de la API.
Integración de PostgreSQL/PostGIS, concurrencia real, persistencia y endpoints siguen pendientes.

`dotnet list Fixa.slnx package --vulnerable --include-transitive --no-restore` devolvió exit 1
por no resolver api.nuget.org. Se usó NuGetAudit=false solo en el comando de restore offline
y nunca en csproj ni CI. No se puede afirmar ausencia de vulnerabilidades. El workflow
.github/workflows/ci.yml permanece intacto: push a main y PR hacia main, sin despliegue
por push de rama personal. No se creó PR ni se desplegó.

Evidencias locales `C:/workspace/FixaEvidencias`: BASE-restore.log, BASE-build.log,
BASE-unitarias.trx, BASE-test-list.log, FINAL-restore.log, FINAL-build.log,
FINAL-unitarias.trx, FINAL-test-list.log, FINAL-completa.trx, FINAL-completa.log,
FINAL-audit.log, TestHost-firma.log, y logs/TRX F01–F15/X01–X04.
Se verificó git diff --check sin errores, no se detectaron patrones de secretos reales
en líneas añadidas, ni cambios en workflows, migraciones o componentes reservados.
No se versionan dependencias, binarios ni datos de la base.

## 8. Historial de contribuciones

Todos los commits siguientes son locales con autor Fern-IR. El acumulado unitario indica
las pruebas aprobadas inmediatamente tras cada paquete; todas sus compilaciones de API
pasaron. Las regresiones de integración se compilaron con la solución completa al final,
pero quedaron bloqueadas por la instancia de prueba.

| ID | SHA local (completo) | Autor | Mensaje | Archivos | Corrección | Criterio | Unitarias |
|---|---|---|---|---:|---|---|---:|
| F01 | `313d08fa87043e2a840d47a053cd1128bc4d518f` | Fern-IR | fix: validar identidad de los tokens jwt | 7 | Identidad única y cuenta activa; 401/403 | JWT, validación | 25/25 |
| F02 | `9f002dab61bdd6300dc1a2b155cd6e008ae3f9fc` | Fern-IR | fix: verificar el rol vigente del funcionario | 4 | Rol actual único; unidad vigente | JWT, roles | 33/33 |
| F03 | `da085f70e32a315a714598e5fafbacb17140a689` | Fern-IR | fix: exigir decisiones explicitas en los casos | 4 | Aprobar/Aceptar obligatorios | DTOs, endpoints | 41/41 |
| F04 | `1cf933fb7478e2a4c35073274016baa2d7bf0fff` | Fern-IR | fix: controlar conflictos de unicidad | 5 | 409 específico y seguro | Validación | 50/50 |
| F05 | `e88b6076c881795582bfca892f00f257371645f3` | Fern-IR | refactor: separar la gestion de cuadrillas | 4 | GestorCuadrillas Scoped | Organización, endpoints | 50/50 |
| F06 | `f55c2fe324c10c7508dd642fa49ee71405b4ad7e` | Fern-IR | fix: proteger la unicidad de cuadrillas por unidad | 3 | Bloqueo por unidad; migración Laravel pendiente | EF, validación | 50/50 |
| F07 | `0d4ed3edb28e7da841a6d37e74d67cb4f841d58a` | Fern-IR | refactor: separar consulta de duplicados del panel | 4 | ConsultaDuplicados Scoped; misma unidad | Organización, roles | 50/50 |
| F08 | `9aeb8122fc4ed9049b70dbc7798944eeb8cd7fad` | Fern-IR | refactor: separar consulta publica de casos cercanos | 4 | ConsultaCasosCercanos Scoped; privacidad/foto | Organización, endpoints | 50/50 |
| F09 | `de3b6a6d0d162c124caa91d24d8ca058ff1f8fe3` | Fern-IR | fix: completar los metodos http de cors | 5 | Cinco métodos CORS, orígenes explícitos | Endpoints, validación | 57/57 |
| F10 | `b9849f221215bf5a19286f3e4b4c637d17ae7bee` | Fern-IR | refactor: centralizar parametros de paginacion | 9 | Options de paginación y periodos | Configuración, endpoints | 66/66 |
| F11 | `2419855175293fce601ef642264b166645ab2e1a` | Fern-IR | refactor: configurar los limites de peticiones | 5 | Cinco políticas; 429 por usuario/IP | Validación, seguridad | 73/73 |
| F12 | `793f3135c1fdda3f5f9e181238e83c01b004bf40` | Fern-IR | refactor: centralizar opciones de autenticacion | 16 | JWT y BCrypt configurados | JWT | 81/81 |
| F13 | `4dfd2f20ea694dfb1079f1d7acf31b29578c7057` | Fern-IR | refactor: ordenar configuracion de reglas y turnos | 17 | 15 días/3 fotos/turnos/categorías activas | Reglas, DTOs | 88/88 |
| F14 | `db595079d178e0dab396d3e8b5be5a4b336134fd` | Fern-IR | test: reforzar permisos y transiciones de casos | 2 | Matriz y regresiones de permisos | Roles, endpoints | 90/90 |
| X01 | `2accefa6f79ee36200b3aebb650b063c7884cfb9` | Fern-IR | fix: proteger la validacion y el cierre de casos | 2 | Cierre con evidencia; no validar trabajo propio | Roles, validación | 90/90 |
| F15 | `1d131d3cac2e45fecfc67c192f03145a92313268` | Fern-IR | test: comprobar persistencia e idempotencia | 3 | Modelo, snapshot, concurrencia y fixture seguro | EF, endpoints | 94/94 |
| X02 | `3150c51d7deb6815fd41896e0ea2f9794f026d04` | Fern-IR | fix: controlar reintentos y descartar fotos no persistidas | 11 | Idempotencia y compensación de fotos | Persistencia, validación | 97/97 |
| X03 | `ff52216c2ac61a6544bd5fdb2df32cd2c1c66791` | Fern-IR | fix: validar coordenadas finitas de los reportes | 6 | Coordenadas finitas | Validación, endpoints | 108/108 |
| X04 | `ff4f9b074eb3e562f95e59eb3b84a6fdca1a5430` | Fern-IR | fix: rechazar valores combinados de los catalogos | 3 | Rechazo de enums combinados | Validación, estados | 119/119 |
| F16 | Ver git log al confirmar este informe | Fern-IR | docs: documentar configuracion y evidencias del integrador | 2 | README e informe | Documentación | 119/119 última verificación |

### Archivos exactos por commit

**F01 · 313d08fa8704 · 7 archivos**
- `Fixa.Api.Tests/Infraestructura/FabricaApi.cs`
- `Fixa.Api.Tests/Permisos/IdentidadJwtPruebas.cs`
- `Fixa.Api.Tests/Unitarias/IdentidadJwtUnitarias.cs`
- `Fixa.Api/Modelos/Errores.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Seguridad/ManejadorErrores.cs`
- `Fixa.Api/Servicios/Auth/ServicioAutenticacion.cs`

**F02 · 9f002dab61bd · 4 archivos**
- `Fixa.Api.Tests/Permisos/IdentidadJwtPruebas.cs`
- `Fixa.Api.Tests/Unitarias/RolJwtUnitarias.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Servicios/Auth/ServicioAutenticacion.cs`

**F03 · da085f70e32a · 4 archivos**
- `Fixa.Api.Tests/Cierre/DecisionesExplicitasPruebas.cs`
- `Fixa.Api.Tests/Unitarias/DecisionesExplicitasUnitarias.cs`
- `Fixa.Api/Controladores/Panel/CasosController.cs`
- `Fixa.Api/Dtos/CasosDtos.cs`

**F04 · 1cf933fb7478 · 5 archivos**
- `Fixa.Api.Tests/Permisos/CuadrillasConflictoPruebas.cs`
- `Fixa.Api.Tests/Unitarias/ManejadorErroresUnitarias.cs`
- `Fixa.Api/Controladores/Panel/CuadrillasController.cs`
- `Fixa.Api/Modelos/Errores.cs`
- `Fixa.Api/Seguridad/ManejadorErrores.cs`

**F05 · e88b6076c881 · 4 archivos**
- `Fixa.Api.Tests/Permisos/CuadrillasPruebas.cs`
- `Fixa.Api/Controladores/Panel/CuadrillasController.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Servicios/Cuadrillas/GestorCuadrillas.cs`

**F06 · f55c2fe324c1 · 3 archivos**
- `Fixa.Api.Tests/Permisos/CuadrillasConflictoPruebas.cs`
- `Fixa.Api/Servicios/Cuadrillas/GestorCuadrillas.cs`
- `docs/COORDINACION_UNICIDAD_CUADRILLAS.md`

**F07 · 0d4ed3edb28e · 4 archivos**
- `Fixa.Api.Tests/Estados/DuplicadosPruebas.cs`
- `Fixa.Api/Controladores/Panel/CasosController.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Servicios/Casos/ConsultaDuplicados.cs`

**F08 · 9aeb8122fc4e · 4 archivos**
- `Fixa.Api.Tests/Vecino/ConsultaCasosCercanosPruebas.cs`
- `Fixa.Api/Controladores/Publico/CasosPublicoController.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Servicios/Reportes/ConsultaCasosCercanos.cs`

**F09 · de3b6a6d0d16 · 5 archivos**
- `Fixa.Api.Tests/Permisos/CorsPruebas.cs`
- `Fixa.Api.Tests/Unitarias/CorsUnitarias.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Seguridad/CorsFixa.cs`
- `Fixa.Api/appsettings.json`

**F10 · b9849f221215 · 9 archivos**
- `Fixa.Api.Tests/Indicadores/IndicadoresPruebas.cs`
- `Fixa.Api.Tests/Unitarias/PaginacionUnitarias.cs`
- `Fixa.Api/Configuracion/PaginacionOptions.cs`
- `Fixa.Api/Controladores/Panel/CasosController.cs`
- `Fixa.Api/Controladores/Panel/NotificacionesController.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Servicios/Indicadores/ConsultaIndicadores.cs`
- `Fixa.Api/Servicios/Reportes/ConsultaCasosCercanos.cs`
- `Fixa.Api/appsettings.json`

**F11 · 241985517529 · 5 archivos**
- `Fixa.Api.Tests/Unitarias/LimitesUnitarias.cs`
- `Fixa.Api/Configuracion/LimitesOptions.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Seguridad/Limites.cs`
- `Fixa.Api/appsettings.json`

**F12 · 793f3135c1fd · 16 archivos**
- `Fixa.Api.Tests/Infraestructura/EntornoPruebas.cs`
- `Fixa.Api.Tests/Unitarias/ConfiguracionAuthUnitarias.cs`
- `Fixa.Api/Configuracion/JwtOptions.cs`
- `Fixa.Api/Configuracion/SeguridadOptions.cs`
- `Fixa.Api/Controladores/Panel/PanelReportesController.cs`
- `Fixa.Api/Controladores/Publico/CasosPublicoController.cs`
- `Fixa.Api/Controladores/Publico/ReportesController.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Seguridad/VerificadorClave.cs`
- `Fixa.Api/Servicios/Auth/ServicioAutenticacion.cs`
- `Fixa.Api/Servicios/Reportes/AccionesVecino/AccionDelVecino.cs`
- `Fixa.Api/Servicios/Reportes/AccionesVecino/Acciones.cs`
- `Fixa.Api/Servicios/Reportes/CodigoSeguimiento.cs`
- `Fixa.Api/Servicios/Reportes/RegistroApoyo.cs`
- `Fixa.Api/Servicios/Reportes/ReporteBuilder.cs`
- `Fixa.Api/appsettings.json`

**F13 · 4dfd2f20ea69 · 17 archivos**
- `Fixa.Api.Tests/Registro/CategoriasDisponiblesPruebas.cs`
- `Fixa.Api.Tests/Unitarias/ReglasUnitarias.cs`
- `Fixa.Api/Configuracion/CuadrillasOptions.cs`
- `Fixa.Api/Configuracion/ReglasOptions.cs`
- `Fixa.Api/Controladores/Panel/CasosController.cs`
- `Fixa.Api/Controladores/Panel/PanelReportesController.cs`
- `Fixa.Api/Controladores/Publico/CategoriasPublicoController.cs`
- `Fixa.Api/Controladores/Publico/ReportesController.cs`
- `Fixa.Api/Program.cs`
- `Fixa.Api/Servicios/Casos/GestorCasos.cs`
- `Fixa.Api/Servicios/Cuadrillas/GestorCuadrillas.cs`
- `Fixa.Api/Servicios/Fotos/ValidadorFoto.cs`
- `Fixa.Api/Servicios/Indicadores/ConsultaIndicadores.cs`
- `Fixa.Api/Servicios/Reportes/AccionesVecino/Acciones.cs`
- `Fixa.Api/Servicios/Reportes/Categorias/CategoriasDisponibles.cs`
- `Fixa.Api/Servicios/Reportes/ReporteBuilder.cs`
- `Fixa.Api/appsettings.json`

**F14 · db595079d178 · 2 archivos**
- `Fixa.Api.Tests/Permisos/TransicionesPermisosPruebas.cs`
- `Fixa.Api.Tests/Unitarias/MatrizTransicionesUnitarias.cs`

**X01 · 2accefa6f79e · 2 archivos**
- `Fixa.Api.Tests/Cierre/CierreProtegidoPruebas.cs`
- `Fixa.Api/Servicios/Casos/GestorCasos.cs`

**F15 · 1d131d3cac2e · 3 archivos**
- `Fixa.Api.Tests/Infraestructura/EntornoPruebas.cs`
- `Fixa.Api.Tests/Registro/PersistenciaIdempotenciaPruebas.cs`
- `Fixa.Api.Tests/Unitarias/ModeloPersistenciaUnitarias.cs`

**X02 · 3150c51d7deb · 11 archivos**
- `Fixa.Api.Tests/Infraestructura/FotosFalsas.cs`
- `Fixa.Api.Tests/Registro/PersistenciaIdempotenciaPruebas.cs`
- `Fixa.Api.Tests/Unitarias/CargaFotosUnitarias.cs`
- `Fixa.Api/Controladores/Panel/PanelReportesController.cs`
- `Fixa.Api/Controladores/Publico/ReportesController.cs`
- `Fixa.Api/Servicios/Casos/GestorCasos.cs`
- `Fixa.Api/Servicios/Fotos/CargaFotos.cs`
- `Fixa.Api/Servicios/Reportes/CodigoSeguimiento.cs`
- `Fixa.Api/Servicios/Reportes/RegistroApoyo.cs`
- `Fixa.Api/Servicios/Reportes/ReporteBuilder.cs`
- `Fixa.Api/Servicios/ServiciosExternos.cs`

**X03 · ff52216c2ac6 · 6 archivos**
- `Fixa.Api.Tests/Registro/RegistroReportesPruebas.cs`
- `Fixa.Api.Tests/Unitarias/CoordenadasUnitarias.cs`
- `Fixa.Api/Modelos/Coordenadas.cs`
- `Fixa.Api/Servicios/Reportes/Categorias/CreadorCategoria.cs`
- `Fixa.Api/Servicios/Reportes/ConsultaCasosCercanos.cs`
- `Fixa.Api/Servicios/Reportes/RegistroApoyo.cs`

**X04 · ff4f9b074eb3 · 3 archivos**
- `Fixa.Api.Tests/Permisos/TransicionesPermisosPruebas.cs`
- `Fixa.Api.Tests/Unitarias/ValoresBdUnitarias.cs`
- `Fixa.Api/Modelos/ValoresBd.cs`

**F16:** `README.md` y `docs/REVISION_INTEGRADOR_FERN_IR.md`. El SHA propio se registra tras confirmar el commit, sin referencia circular falsa.


## 9. Evaluación de la rúbrica (80 puntos visibles, no 100)

El informe previo estimaba 65/80 de forma orientativa. Esta revisión mejora los criterios
asignados, pero una calificación final comprobada exige evidencias HTTP/BD y Swagger integrado.
Como potencial condicionado a que las pruebas externas pasen, se estima 72,5/80 (90,6% de
los puntos visibles). No equivale a resultado certificado ni a 72,5/100. Se utiliza la escala
Excelente 100%, Bueno 75%, Regular 50%; no se inventan los otros 20 puntos.

| Criterio | Máx. | Potencial condicionado | Verificación disponible / pendiente |
|---|---:|---:|---|
| Organización y estructura | 10 | 7,5 | Servicios/consultas separados, capas compiladas; E01 reservado |
| Modelos y relaciones EF Core | 10 | 7,5 | Modelo 20 entidades, FK, índices, SQL PostGIS y snapshot; BD y restricción global pendientes |
| Funcionalidad de endpoints | 15 | 15 | Rutas/contratos conservados, HTTP compilado; falta ejecutar integración |
| Implementación de DTOs | 10 | 10 | Decisiones validadas con MVC real y JSON conservado; integración pendiente |
| Autenticación JWT | 15 | 15 | Firma, expiración, identificador/rol probados unitariamente; falta login HTTP con BD |
| Autorización por roles | 10 | 10 | Matriz, claims, restricciones de servicios; falta probar tres perfiles por HTTP |
| Validación y errores | 5 | 5 | ProblemDetails, 409, 401/403, CORS, 429 y entradas inválidas probados como componentes; BD concurrente pendiente |
| Swagger | 5 | 2,5 | UI y registro base; E02/E03 reservados |
| Total visible | 80 | 72,5 | Condicionado, no calificación final certificada |

Calidad técnica del código: **9/10 provisional** por cambios localizados, patrones
preservados, compilación limpia y 119 pruebas aprobadas. Puntuación final plenamente
comprobada: no certificable con las limitaciones descritas. El 100% de las unitarias
ejecutadas aprobó; no equivale al 100% de la suite completa.

## 10. Tareas reservadas y decisiones del equipo

- E01 `refactor: separar gestion de plantillas de notificacion`. PlantillasNotificacionController
  permanece sin refactorizar; el manejador compartido reconoce el conflicto del índice.
- E02 `fix: documentar autenticacion por operacion en swagger`. TokenEnOpenApi y su registro
  permanecen sin refactorizar.
- E03 `docs: completar contratos y respuestas de endpoints publicos`. No se añadieron
  EndpointSummary/ProducesResponseType públicos; coordinar feature/swagger-publico y
  conservar autoría previa.

Pendientes: confirmar permisos de administrador sobre revisión/cambios de casos (API y
README Laravel los permiten; ACT-01, RF-11 y UML discrepan). Cierre exclusivo del supervisor
se mantiene. Registro asistido extra por administrador aunque el operador es futuro:
alinear ERS/diagramas sin crear perfil. No introducir prioridad inicial automática de RF
anterior frente al flujo vigente de confirmación del supervisor. Alinear Sanctum/PHP del Excel
con JWT de C# y el modelo vigente. Coordinar migración global de cuadrillas y los tres
ajustes Flutter. Obtener ERS/diagramas aprobados que falten, verificar sesión real y
ejecutar integración completa. No se cambiaron reglas ante discrepancias no resueltas.

## 11. Publicación y continuidad segura

No se ejecutó push: terminal sin resolución DNS, conector con cuenta distinta de Fern-IR
y sin escritura; la rama local nace del snapshot oficial, sin objeto Git main.
La búsqueda GitHub de fix/fern-ir-integrador no devolvió rama remota y main sigue en 9937e4e.
No se modificó main, no se creó PR, no se fusionó ni desplegó. El propietario gestionará PR.

La serie Git de parches transporta exclusivamente commits de contribución. En un clon
auténtico y con Git Bash autenticado como Fern-IR:

```bash
git clone https://github.com/helendrg14-em/Fixa_API.git Fixa_API_Integrador
cd Fixa_API_Integrador
git fetch origin --prune
git rev-parse origin/main
git config user.name Fern-IR
git config user.email 227506465+Fern-IR@users.noreply.github.com
git switch -c fix/fern-ir-integrador origin/main
git am --3way /c/workspace/FIXA_Parches_Fern_IR/*.patch
```

Confirmar primero que la base es 9937e4e y no existe la rama. Si main avanzó, revisar los
cambios nuevos y resolver sin sobrescribir trabajo ajeno; si la rama existe, crear variante.
Ejecutar las pruebas descartables y auditoría del README y verificar identidad Fern-IR.
Cuando esas verificaciones y acceso estén disponibles, `git push -u origin fix/fern-ir-integrador`.
Nunca hacer push a main, force push, merge ni PR desde esta tarea. Los SHA cambian al
reaplicar por el padre auténtico/committer, con mensajes y autores preservados.
