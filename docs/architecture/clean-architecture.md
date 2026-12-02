\# BlindSpot — Clean Architecture



\## Diagrama de componentes



```mermaid

flowchart TD

&#x20;   Client\["Frontend - React / TypeScript"]



&#x20;   subgraph Backend\["BlindSpot Backend"]

&#x20;       Presentation\["Presentation

&#x20;       ASP.NET Core Web API"]



&#x20;       Application\["Application

&#x20;       CQRS / MediatR / Use Cases"]



&#x20;       Domain\["Domain

&#x20;       Entities / Business Rules"]



&#x20;       Infrastructure\["Infrastructure

&#x20;       Persistence / External Adapters"]

&#x20;   end



&#x20;   Database\[("PostgreSQL")]

&#x20;   Solver\["OR-Tools CP-SAT"]



&#x20;   Client -->|HTTP / JSON| Presentation

&#x20;   Presentation --> Application

&#x20;   Application --> Domain



&#x20;   Infrastructure --> Application

&#x20;   Infrastructure --> Domain



&#x20;   Presentation -.->|Composition Root| Infrastructure



&#x20;   Infrastructure --> Database

&#x20;   Infrastructure --> Solver



&#x20;   style Domain fill:#0f766e,color:#ffffff

&#x20;   style Application fill:#1d4ed8,color:#ffffff

&#x20;   style Infrastructure fill:#475569,color:#ffffff

&#x20;   style Presentation fill:#7c3aed,color:#ffffff

&#x20;   style Client fill:#0891b2,color:#ffffff

```



\## Reglas de dependencia



\- Domain no depende de otras capas.

\- Application depende de Domain.

\- Infrastructure depende de Application y Domain.

\- Presentation depende de Application.

\- Presentation referencia Infrastructure para configurar

&#x20; las dependencias del sistema.

\- Los controllers no acceden directamente a PostgreSQL.

\- Las implementaciones tecnológicas permanecen fuera de Domain.



\## Estado de implementación



La estructura inicial de proyectos se encuentra en desarrollo.



Los componentes tecnológicos representados corresponden

a la arquitectura objetivo. Su aparición en el diagrama

no implica que todos estén actualmente implementados.



\## Verificación



Las referencias directas entre proyectos se verifican

mediante BlindSpot.Architecture.Tests.

