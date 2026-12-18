# BlindSpot

### Urban Impact & Accessibility Management

> Una ciudad accesible empieza antes de construirla.

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![React](https://img.shields.io/badge/React-Frontend-61DAFB)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-17-4169E1)
![Architecture](https://img.shields.io/badge/Architecture-Clean-blue)
![Docker](https://img.shields.io/badge/Docker-Compose-2496ED)
![OR-Tools](https://img.shields.io/badge/Optimization-CP--SAT-green)
![CI](../../actions/workflows/ci.yml/badge.svg)
![Status](https://img.shields.io/badge/Status-Functional_MVP-success)

---

## 1. Acerca del producto

BlindSpot es una plataforma de planificación urbana preventiva destinada a municipalidades y gobiernos locales.

Permite anticipar, medir y reducir el impacto de las obras públicas sobre la accesibilidad peatonal mediante grafos, simulación computacional y optimización matemática.

## 2. El problema

Una intervención urbana puede parecer aceptable de manera aislada, pero su ejecución simultánea con otras obras puede interrumpir recorridos esenciales hacia hospitales, farmacias, escuelas y otros establecimientos.

BlindSpot permite analizar estas consecuencias antes de ejecutar las intervenciones, transformando una gestión reactiva en una planificación preventiva.

## 3. Funcionalidades

- Dashboard territorial.
- Cartografía interactiva basada en OpenStreetMap.
- Red peatonal representada mediante grafos.
- Perfiles de movilidad diferenciados.
- Creación de escenarios de intervención urbana.
- Simulación temporal de cierres peatonales.
- Indicadores cuantitativos de accesibilidad.
- Detección de segmentos críticos.
- Optimización matemática de cronogramas.
- Comparación entre planificación original y optimizada.
- Autenticación JWT.
- Autorización basada en roles.
- Visualización tabular complementaria al mapa.

## 4. Innovación técnica

La tecnología diferencial seleccionada es Google OR-Tools CP-SAT.

El motor de optimización evalúa combinaciones temporales de obras y busca reducir la pérdida acumulada de conectividad peatonal.

La optimización conserva las intervenciones y sus duraciones dentro del horizonte temporal definido.

Los destinos esenciales reciben una ponderación superior.

Una solución factible no implica necesariamente que el óptimo global haya sido demostrado.

### Resultado experimental de optimización

En un escenario controlado con dos intervenciones simultáneas,
tres perfiles de movilidad y un horizonte de siete días,
BlindSpot obtuvo:

- Costo ponderado original: 100.
- Costo ponderado optimizado: 88.
- Reducción del impacto: 12%.
- Optimalidad matemática confirmada por CP-SAT.
- Conservación de todas las intervenciones y sus duraciones.

[Consultar evidencia de la demostración](docs/delivery/demo/demo-report.md).

## 5. Indicador ARI

Accessibility Retention Index.

**ARI = Pares accesibles conservados / Pares inicialmente accesibles x 100**

El indicador representa la proporción de relaciones origen-destino accesibles que se mantienen durante una intervención.

Si no existen pares inicialmente accesibles, el indicador no resulta aplicable.

ARI no representa el porcentaje de ciudadanos accesibles.

## 6. Modos de análisis

| Modo | Comportamiento |
|---|---|
| Verified | Utiliza conexiones cuya accesibilidad se encuentra confirmada |
| Exploratory | Considera conexiones con información incompleta, excluyendo barreras conocidas |

Los resultados exploratorios no certifican la accesibilidad física de la infraestructura.

## 7. Arquitectura

BlindSpot utiliza Clean Architecture para separar las reglas de negocio de los detalles tecnológicos.

```mermaid
flowchart TD
    F[React + TypeScript] --> P[ASP.NET Core Web API]
    P --> A[Application - CQRS / MediatR]
    A --> D[Domain - Business Rules]
    I[Infrastructure] --> A
    I --> D
    P -. Dependency Injection .-> I
    I --> DB[(PostgreSQL)]
    I --> O[Google OR-Tools CP-SAT]
```

## 8. Stack tecnológico

| Componente | Tecnología |
|---|---|
| Backend | C# / .NET 10 |
| API | ASP.NET Core Web API |
| Arquitectura | Clean Architecture |
| Persistencia | PostgreSQL 17 |
| ORM | Entity Framework Core |
| CQRS | MediatR |
| Validaciones | FluentValidation |
| Frontend | React / TypeScript |
| Estilos | Tailwind CSS |
| Cartografía | Leaflet / OpenStreetMap |
| Algoritmo de recorridos | Dijkstra |
| Optimización | Google OR-Tools CP-SAT |
| Testing | xUnit |
| Contrato API | OpenAPI 3.1 |
| Integración continua | GitHub Actions |
| Despliegue | Docker Compose / NGINX |

## 9. Instalación rápida en Windows

### Requisitos

- Git.
- Docker Desktop con Docker Compose.
- PowerShell.
- Conexión a Internet para descargar imágenes y dependencias.

No es necesario instalar Visual Studio, Node.js ni el SDK de .NET directamente en el equipo.

### Instalación

```powershell
git clone https://github.com/PerazzoCamila2am/BlindSpot.git
cd BlindSpot


powershell.exe -ExecutionPolicy Bypass -File .\setup.ps1
```

El instalador genera credenciales y claves criptográficas específicas para cada instalación nueva.

Guardar de manera segura las contraseñas mostradas en la consola.

La aplicación estará disponible en:

**http://localhost:8080**

### Detener la aplicación

```powershell
powershell.exe -ExecutionPolicy Bypass -File .\stop.ps1
```

Los datos se conservan en un volumen persistente de PostgreSQL.

## 10. Usuarios y permisos

| Rol | Consultas | Planificación | Simulación | Optimización |
|---|---|---|---|---|
| Administrator | Sí | Sí | Sí | Sí |
| Planner | Sí | Sí | Sí | Sí |
| Viewer | Sí | No | No | No |

## 11. Datos de demostración

BlindSpot incorpora dos redes principales:

- Rosario Centro - Demo: red sintética con atributos conocidos.
- Rosario Centro - OpenStreetMap V2: red basada en datos geográficos reales.

La red sintética facilita la demostración controlada de las reglas de negocio y del motor de optimización.

La red OSM incluye 116 nodos, 131 conexiones y 16 destinos,
enriquecidos mediante fuentes municipales y de OpenStreetMap.

La modalidad de planificación utiliza valores de referencia
cuando faltan atributos físicos de accesibilidad.

[Consultar demostración funcional sobre Rosario](docs/delivery/demo/rosario-osm-demo.md).

## 12. Rendimiento

Resultados del benchmark local ejecutado mediante Docker Compose.

| Operación | Tiempo promedio |
|---|---:|
| Consultar zonas | 7.69 ms |
| Consultar perfiles | 8.60 ms |
| Consultar escenarios | 28.44 ms |
| Consultar red Demo | 7.66 ms |
| Consultar red OSM V2 | 15.37 ms |
| Simulación Demo | 35.86 ms |
| Simulación OSM V2 | 192.79 ms |
| Optimización Demo | 115.94 ms |
| Optimización OSM V2 | 483.76 ms |

**46 solicitudes medidas, 46 exitosas y 0 fallidas.**

Estos resultados corresponden a un escenario de prueba acotado y no constituyen una garantía de escalabilidad productiva.

## 13. Calidad y seguridad

**176 pruebas automatizadas aprobadas, 0 fallidas y 0 omitidas.**

| Proyecto | Pruebas aprobadas |
|---|---:|
| Domain.Tests | 118 |
| Application.Tests | 4 |
| Architecture.Tests | 8 |
| Integration.Tests | 46 |
| Total | 176 |

- Pruebas unitarias de dominio y aplicación.
- Pruebas de dependencias arquitectónicas.
- Pruebas de integración HTTP y PostgreSQL.
- Integración continua mediante GitHub Actions.
- Autenticación JWT.
- Hashing de contraseñas.
- Autorización basada en roles.
- Rate limiting.
- Manejo global de excepciones.
- Validación de solicitudes mediante FluentValidation.
- Respuestas de error mediante ProblemDetails.
- Auditoría OWASP API Security Top 10.
- Auditoría de dependencias.
- Evaluación automatizada de accesibilidad digital.

Las auditorías de dependencias realizadas no detectaron vulnerabilidades conocidas en los paquetes .NET ni en las dependencias de producción npm analizadas.

## 14. Accesibilidad digital

BlindSpot incorpora etiquetas accesibles, indicadores de foco, navegación mediante teclado y representaciones tabulares complementarias a la cartografía.

La auditoría inicial de Lighthouse sobre la pantalla de acceso obtuvo una puntuación de 95/100.

Posteriormente se implementaron mejoras en el tamaño de los controles interactivos.

El objetivo de accesibilidad es WCAG 2.2 AA, sin afirmar una certificación integral de cumplimiento.

## 15. Documentación

- [Contrato OpenAPI](docs/api/openapi.yaml)
- [Decisiones de arquitectura](docs/adr/)
- [Documentación del producto](docs/product/)
- [Arquitectura técnica](docs/architecture/)
- [Investigación](docs/research/)
- [Evaluación de rendimiento](docs/quality/performance-report.md)
- [Informe de pruebas automatizadas](docs/quality/final-test-report.md)
- [Plan de evolución ejecutivo](docs/delivery/evolution-plan.md)
- [Auditoría de seguridad](docs/quality/owasp-security-audit.md)
- [Auditoría de accesibilidad](docs/quality/accessibility-audit.md)
- [Gestión Scrum](docs/scrum/)
- [X-Factor y análisis competitivo](docs/delivery/x-factor.md)
- [Roadmap de evolución](docs/delivery/product-roadmap.md)

## 16. Metodología

El desarrollo utiliza prácticas de Scrum y Extreme Programming.

- Product Backlog.
- Sprints.
- Historias de usuario.
- Criterios de aceptación.
- GitHub Issues.
- GitHub Projects.
- Pruebas automatizadas.
- Refactorización.
- Integración continua.
- Decisiones arquitectónicas documentadas mediante ADRs.

## 17. Modelo de negocio

Business to Government (B2G).

El producto propone licencias institucionales para municipalidades y gobiernos locales.

### Usuarios principales

- Responsables de obras públicas.
- Planificadores urbanos.
- Inspectores municipales.
- Ingenieros civiles.
- Responsables de movilidad y accesibilidad.

### Beneficiarios

- Personas con movilidad reducida.
- Usuarios de sillas de ruedas.
- Adultos mayores.
- Personas con lesiones temporales.
- Familias con cochecitos de bebé.
- Ciudadanía en general.

La validación comercial y la adopción institucional forman parte de la evolución futura del producto.

## 18. Limitaciones

- MVP académico de una sola institución.
- Cobertura geográfica limitada.
- Datos de accesibilidad incompletos.
- Optimización acotada a ocho intervenciones por escenario.
- Horizonte máximo de simulación de 90 días.
- Sin certificación independiente de accesibilidad física.
- Sin validación de escalabilidad para una ciudad completa.
- Despliegue local no destinado a exposición pública directa.

Los resultados constituyen herramientas de apoyo a la planificación y no reemplazan las evaluaciones profesionales.

## 19. Fuentes geográficas

Datos cartográficos: OpenStreetMap contributors.

https://www.openstreetmap.org/copyright

## 20. Contexto académico

**Trabajo Práctico Final**

- Universidad Abierta Interamericana (UAI).
- Ingeniería en Sistemas.
- Metodologías y Desarrollos Web.
- Asignatura T123-41.
- Autora: Camila Perazzo.
- Año: 2026.

---

**BlindSpot — Una ciudad accesible empieza antes de construirla.**





