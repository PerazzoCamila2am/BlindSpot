# BlindSpot

### Urban Impact & Accessibility Management

> Una ciudad accesible empieza antes de construirla.

![.NET](https://img.shields.io/badge/.NET-10-512BD4)
![C%23](https://img.shields.io/badge/C%23-Backend-239120)
![React](https://img.shields.io/badge/React-Frontend-61DAFB)
![TypeScript](https://img.shields.io/badge/TypeScript-Language-3178C6)
![PostgreSQL](https://img.shields.io/badge/PostgreSQL-Database-4169E1)
![Docker](https://img.shields.io/badge/Docker-Containers-2496ED)
![Architecture](https://img.shields.io/badge/Architecture-Clean-blue)
![Status](https://img.shields.io/badge/Status-In_Development-orange)

---

## Acerca de BlindSpot

BlindSpot es una plataforma de planificación urbana preventiva
destinada a municipalidades y gobiernos locales.

Su propósito es anticipar, medir y reducir el impacto de las
intervenciones urbanas sobre la accesibilidad peatonal mediante
simulación computacional y optimización matemática.

La plataforma permite analizar escenarios de obras públicas,
detectar conflictos entre intervenciones e identificar
planificaciones alternativas que reduzcan las barreras de
accesibilidad.

## El problema

Las intervenciones sobre el espacio público pueden generar
barreras de movilidad que no fueron contempladas durante
su planificación.

Una obra individual puede resultar aceptable, mientras que
su ejecución simultánea con otras intervenciones puede
interrumpir recorridos peatonales esenciales.

Estas situaciones pueden afectar especialmente a personas
con movilidad reducida, adultos mayores, usuarios de sillas
de ruedas y personas con lesiones temporales.

BlindSpot busca transformar la gestión reactiva de estos
problemas en una estrategia de planificación preventiva.

## Propuesta de valor

BlindSpot propone incorporar la accesibilidad peatonal
como una variable fundamental en la toma de decisiones
municipales.

La plataforma busca permitir:

- Simular intervenciones urbanas antes de ejecutarlas.
- Evaluar el impacto sobre distintos perfiles de movilidad.
- Identificar destinos que pierden conectividad peatonal.
- Detectar conflictos entre obras simultáneas.
- Identificar puntos críticos de infraestructura.
- Optimizar cronogramas de intervención.
- Comparar escenarios mediante indicadores cuantificables.

## Modelo de negocio

BlindSpot se plantea bajo un modelo Business to Government
(B2G), mediante licencias institucionales destinadas a
municipalidades y gobiernos locales.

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

## Innovación técnica

La innovación técnica propuesta consiste en la utilización de
Google OR-Tools CP-SAT como motor de optimización matemática
para la planificación de intervenciones urbanas.

El sistema buscará alternativas de planificación que minimicen
la pérdida de accesibilidad, respetando las restricciones
temporales y operativas de las obras.

La infraestructura peatonal será representada mediante grafos,
permitiendo analizar conectividad, recorridos alternativos
y vulnerabilidades de la red.

## Funcionalidades previstas para el MVP

- Visualización de una red peatonal urbana.
- Selección de perfiles de movilidad.
- Registro de intervenciones urbanas.
- Creación de escenarios de simulación.
- Análisis de impacto sobre la accesibilidad.
- Detección de conflictos entre intervenciones.
- Optimización matemática de cronogramas.
- Comparación de escenarios originales y optimizados.

## Stack tecnológico propuesto

| Componente | Tecnología |
|---|---|
| Backend | C# / .NET 10 |
| API | ASP.NET Core Web API |
| Arquitectura | Clean Architecture |
| Persistencia | PostgreSQL |
| ORM | Entity Framework Core |
| CQRS | MediatR |
| Validaciones | FluentValidation |
| Frontend | React + TypeScript |
| Estilos | Tailwind CSS |
| Mapas | Leaflet + OpenStreetMap |
| Optimización | Google OR-Tools CP-SAT |
| Testing | xUnit |
| API Documentation | OpenAPI 3.1 |
| CI | GitHub Actions |
| Contenedores | Docker Compose |

## Arquitectura

El proyecto adoptará Clean Architecture, separando las
reglas de negocio de los detalles tecnológicos.

```mermaid
flowchart TD
    F[Frontend] --> P[Presentation]
    P --> A[Application]
    A --> D[Domain]
    I[Infrastructure] --> A
    I --> D
    P -. Configuración de dependencias .-> I
```

## Estructura del repositorio

```text
BlindSpot/
├── src/
├── tests/
├── frontend/
├── data/
├── docs/
│   ├── product/
│   ├── research/
│   ├── architecture/
│   ├── adr/
│   ├── api/
│   ├── security/
│   ├── testing/
│   ├── scrum/
│   └── delivery/
└── .github/
    └── workflows/
```

## Metodología de desarrollo

BlindSpot adoptará prácticas de Scrum y Extreme Programming:

- Product Backlog.
- Desarrollo iterativo mediante sprints.
- Historias de usuario y criterios de aceptación.
- Test Driven Development (TDD).
- Integración continua.
- Refactorización.
- Documentación de decisiones arquitectónicas mediante ADRs.

## Seguridad y accesibilidad

El proyecto contemplará los riesgos definidos por
OWASP API Security Top 10, así como principios de
usabilidad y accesibilidad digital.

Los resultados de BlindSpot constituirán herramientas de
apoyo a la planificación y no reemplazarán las evaluaciones
profesionales ni las autorizaciones administrativas.

## Instalación

El proyecto se encuentra actualmente en desarrollo.

Las instrucciones de instalación y ejecución mediante
Docker Compose se incorporarán a medida que se complete
la implementación.

## Estado del proyecto

Actualmente en etapa inicial de investigación, planificación
y diseño arquitectónico.

## Contexto académico

Trabajo Práctico Final

- Universidad Abierta Interamericana (UAI).
- Ingeniería en Sistemas.
- Metodologías y Desarrollos Web.
- Asignatura T123-41.
- Año 2026.

---

**BlindSpot — Una ciudad accesible empieza antes de construirla.**