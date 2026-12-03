# BlindSpot — Development Log

Registro cronológico del proceso de desarrollo.

## Día 1 — Inicio del proyecto

### Actividades completadas

- Análisis de la consigna del trabajo práctico final.
- Evaluación de alternativas de proyectos.
- Selección de BlindSpot.
- Definición preliminar del problema.
- Definición del modelo de negocio B2G.
- Identificación de usuarios y beneficiarios.
- Selección preliminar del stack tecnológico.
- Elaboración del plan maestro.
- Preparación del entorno de desarrollo.
- Instalación de Visual Studio 2026.
- Configuración de WSL 2.
- Instalación y verificación de Docker Desktop.
- Creación del repositorio GitHub.
- Creación de la estructura inicial.
- Redacción del README inicial.
- Redacción de la visión del producto.

### Decisiones tomadas

- El cliente principal serán las municipalidades.
- La arquitectura será Clean Architecture.
- El backend utilizará .NET 10.
- La persistencia utilizará PostgreSQL.
- El frontend utilizará React y TypeScript.
- La innovación técnica propuesta será OR-Tools CP-SAT.

### Riesgos identificados

- Disponibilidad de datos geográficos verificables.
- Complejidad del modelo de optimización.
- Alcance limitado por el plazo académico.
- Necesidad de validar la diferenciación del producto.

### Próximas actividades

- Investigación formal del problema.
- Análisis de antecedentes y soluciones existentes.
- Definición de requerimientos.
- Creación del Product Backlog.
- Configuración de Clean Architecture.
- Configuración de integración continua.

## Día 1 — Investigación y fundamentación

### Actividades completadas

- Investigación de fuentes oficiales municipales.
- Identificación de antecedentes científicos.
- Documentación de la problemática de accesibilidad urbana.
- Análisis inicial del procedimiento de permisos de obra.
- Redacción del Problem Statement.
- Creación del registro de referencias.
- Identificación formal de stakeholders.
- Identificación preliminar de antecedentes comerciales.

### Decisiones tomadas

- Mantener el modelo de negocio B2G.
- Concentrar el MVP en usuarios municipales.
- Priorizar la conectividad peatonal accesible.
- Proponer un indicador de conservación de accesibilidad.
- Excluir la gestión legal de permisos del MVP.

### Riesgos y limitaciones

- No se ha validado comercialmente el producto.
- Existen herramientas de coordinación de obras que
  requieren un análisis competitivo más profundo.
- Los datos municipales disponibles pueden estar
  desactualizados o incompletos.
- El índice de accesibilidad requiere una definición
  matemática formal.

### Próximas actividades

- Definición de requerimientos funcionales.
- Definición de requerimientos no funcionales.
- Modelado de reglas de negocio.
- Creación del Product Backlog.
- Configuración de Clean Architecture.
- Configuración de integración continua.

## Hito M1 — Configuración de la arquitectura

### Actividades completadas

- Definición de requerimientos funcionales y no funcionales.
- Documentación de reglas de negocio.
- Identificación de casos de uso.
- Configuración de GitHub Projects.
- Creación de 30 Issues.
- Organización de dos sprints y cuatro milestones.
- Creación de la solución .NET 10.
- Configuración de Clean Architecture.
- Creación de cuatro proyectos de pruebas xUnit.
- Implementación de ocho pruebas arquitectónicas.
- Configuración de estándares de código.
- Documentación del ADR-001.
- Creación del diagrama Mermaid.
- Configuración de GitHub Actions.
- Verificación de compilación y pruebas automatizadas.
- Integración del primer Pull Request.

### Decisiones arquitectónicas

- Monolito organizado mediante Clean Architecture.
- Controllers delgados para la exposición HTTP.
- Organización de Application por funcionalidades.
- Dependencias orientadas hacia las capas internas.
- Validación automatizada de referencias entre proyectos.
- Desarrollo mediante ramas y Pull Requests.

### Próximas actividades

- Validación técnica de OR-Tools.
- Modelado de infraestructura peatonal.
- Implementación de reglas de negocio mediante TDD.
- Configuración de PostgreSQL y Entity Framework Core.
## Final quality checkpoint - 2026-12-03

- Automated tests: 176 passed, 0 failed, 0 skipped.
- Performance benchmark: 46 successful requests.
- Docker Compose deployment validated.
- PostgreSQL migrations validated.
- Geographic initialization implemented.
- JWT authentication and role-based authorization implemented.
- OWASP security assessment documented.
- Dependency audits completed.
- OpenAPI contract updated.
- Swagger UI integrated.
- Competitive technical analysis documented.
- Three-month evolution roadmap documented.

The functional MVP enters its final release preparation stage.

Remaining activities:

- Final accessibility verification.
- Scrum backlog reconciliation.
- Main branch integration.
- Release creation.
- Video pitch.
- Academic submission and oral defense.

