# EcoFacility — Consumo energético de laboratorios de cómputo

Aplicación de escritorio (C# / .NET 8 / Windows Forms) para registrar, analizar y simular el consumo
energético por instalaciones y zonas, detectar patrones y apoyar decisiones de eficiencia y sostenibilidad.

## Cómo ejecutar
1. Abrir `ProyectoIntegrador.sln` en Visual Studio 2022 (carga de trabajo *Desarrollo de escritorio con .NET*).
2. Establecer `ProyectoIntegrador` como proyecto de inicio y ejecutar (F5).
3. En el menú principal pulsar **Cargar datos de demostración** (con el sistema vacío): crea 2 instalaciones,
   7 zonas, 27 dispositivos y, opcionalmente, 30 días de histórico.
4. Pruebas: *Ver ▸ Explorador de pruebas ▸ Ejecutar todo* (xUnit).

Los datos se guardan en `Data/` junto al ejecutable (archivos de texto separados por `;`) y la bitácora en `Data/log.txt`.

## Módulos y dónde está cada requisito

| Módulo solicitado | Pantalla | Código principal |
|---|---|---|
| Registro de instalaciones, zonas, dispositivos/sensores y lecturas | Registro, Simulación de lecturas | `Clases/`, `Infraestructure/`, `Persistence/` |
| Colas de eventos y alertas priorizadas | Monitor en tiempo real y alertas | `Estructuras/ColaEventos.cs`, `Estructuras/ColaAlertas.cs` (heap), `Services/AlertaService.cs`, `Services/MonitorTiempoReal.cs` |
| Búsqueda, ordenamiento y clasificación de históricos | Históricos | `Services/HistoricoService.cs` (Merge Sort propio, búsqueda binaria), `Services/BenchmarkService.cs` |
| Cálculo multivariable | Modelo matemático y optimización | `Matematica/` (gradiente, Lagrange, integrales doble/triple/superficie, campo de flujo) |
| Dashboard de consumo, costo, eficiencia y metas | Dashboard | `Services/DashboardService.cs`, `Controles/GraficoSimple.cs` |
| Procesamiento asíncrono, persistencia y excepciones | Históricos, Monitor | `Services/ProcesadorHistoricos.cs`, `Persistence/DataStore.cs`, `Tools/Logger.cs`, `Program.cs` |

## Estructuras de datos (RAP-02)

| Estructura | Uso | Complejidad |
|---|---|---|
| Heap / `PriorityQueue` (`ColaAlertas`) | Alertas por severidad y antigüedad | encolar/desencolar O(log n) |
| Cola FIFO (`ColaEventos<T>`) | Lecturas entre sensores simulados y procesador | O(1) |
| Diccionarios | Consumo por zona/dispositivo, agrupaciones | O(1) promedio |
| Arrays/listas ordenadas | Históricos: Merge Sort propio y búsqueda binaria por fecha | O(n log n), O(log n) |

Ver `docs/ARQUITECTURA.md` (diagrama de clases) y `docs/MODELO_MATEMATICO.md` (fórmulas).

## Arquitectura por capas
`Formularios` (UI) → `Services` (lógica) → `Infraestructure` (repositorios con reglas de integridad) →
`Persistence` (archivos, escritura atómica) · `Clases` (dominio) · `Contracts` (interfaces) · `Estructuras` · `Matematica` · `Tools`.

## Decisiones de diseño
- **Integridad:** no se puede crear una zona sin instalación, ni borrar instalaciones con zonas o zonas con dispositivos (`ReglaNegocioException`).
- **Robustez:** líneas corruptas se omiten y se registran; el guardado escribe a un temporal y reemplaza; un manejador global muestra errores sin cerrar la aplicación.
- **Concurrencia:** el monitor usa productor/consumidor con `Task`; la UI se actualiza con `BeginInvoke`. Los formularios se abren de forma modal, de modo que solo uno escribe archivos a la vez.
- **Compatibilidad:** `zonas.txt` antiguo (4 campos) se sigue leyendo; la geometría usa valores por defecto.

## Acceso y medidores (novedades)
- **Acceso:** la primera vez se configura la cuenta del **Administrador**; después el **login** es obligatorio al iniciar y cualquier persona puede **registrarse** como usuario. Las contraseñas se guardan con sal y PBKDF2-SHA256 (`Tools/Seguridad.cs`), nunca en texto plano. Solo el administrador abre **Configuración**.
- **Medidor (`Clases/Medidor.cs`):** hay uno por zona (`MED-001`, ...). Se crea automáticamente al crear una zona. Detecta consumo según las lecturas de los dispositivos de la zona en una ventana de minutos configurable.
- **Configuración:** módulo para definir zonas/espacios y administrar sus medidores.
- Archivos nuevos en `Data/`: `usuarios.txt`, `medidores.txt`.
