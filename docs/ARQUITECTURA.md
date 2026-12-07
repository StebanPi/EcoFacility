# Arquitectura y diagrama de clases

```mermaid
classDiagram
    class Instalacion { +int Id +string Nombre +string Ubicacion +string Tipo }
    class Zona { +int Id +int InstalacionId +string Nombre +double X,Y,Ancho,Alto +int Capacidad +AreaM2 }
    class Dispositivo { +int Id +int ZonaId +string Estado +double ConsumoWatts }
    class Lectura { +int Id +int DispositivoId +DateTime FechaHora +double KwhConsumidos +decimal CostoEstimado }
    class Alerta { +Severidad Severidad +int DispositivoId +int ZonaId +string Mensaje }

    Instalacion "1" --> "*" Zona
    Zona "1" --> "*" Dispositivo
    Dispositivo "1" --> "*" Lectura

    class Repository~T,E~ { +Add +Update +Delete +GetById +Commit }
    class DataStore~T~ { +LoadAll +SaveAll }
    Repository --> DataStore
    Repository <|-- RepositoryInstalacion
    Repository <|-- RepositoryZona
    Repository <|-- RepositoryDispositivo
    Repository <|-- RepositoryLectura

    class ColaAlertas { +Encolar +TryDesencolar +Snapshot }
    class ColaEventos~T~

    class AlertaService { +Evaluar +Precargar }
    class MonitorTiempoReal { +Start +StopAsync +ForzarPico }
    class HistoricoService { +OrdenarPorFecha +PrimerIndiceDesde +ClasificarPorNivel }
    class ProcesadorHistoricos { +ProcesarAsync +GenerarAsync }
    class DashboardService { +Calcular }
    class PlanAhorroService { +Calcular }

    MonitorTiempoReal --> ColaEventos
    MonitorTiempoReal --> AlertaService
    AlertaService --> ColaAlertas
    PlanAhorroService --> Optimizador
    class ModeloConsumo { +Potencia +Gradiente +EnergiaKwh +DensidadEspacial }
    class Integrales { +Simpson +Doble +Triple +Superficie }
    class Optimizador { +DistribuirAhorro }
    class CampoFlujo { +Divergencia +FlujoPorFrontera }
    ModeloConsumo --> Integrales
    CampoFlujo --> Integrales
```

## Flujo del monitor en tiempo real

```mermaid
flowchart LR
    S[Sensores simulados<br/>Task productor] --> Q[(ColaEventos FIFO)]
    Q --> P[Task consumidor<br/>lotes de 200]
    P --> R[(RepositoryLectura<br/>Commit por lote)]
    P --> A{AlertaService<br/>ratio vs promedio}
    A -->|≥1.5x| H[(ColaAlertas heap)]
    P --> U[UI vía BeginInvoke]
    H --> U
```
