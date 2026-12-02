\# ADR-001 — Adopción de Clean Architecture



\## Estado



Aceptado.



\## Fecha



01/12/2026.



\## Contexto



BlindSpot es una plataforma de planificación urbana preventiva que requiere implementar reglas de accesibilidad peatonal, simulaciones de intervenciones y optimización matemática de cronogramas.



El sistema debe permitir evolucionar sus mecanismos de persistencia, fuentes de información geográfica, interfaces de usuario y algoritmos de optimización sin comprometer las reglas fundamentales del negocio.



La complejidad del dominio requiere una arquitectura que facilite el mantenimiento, las pruebas automatizadas y la separación de responsabilidades.



Asimismo, el trabajo práctico final establece Clean Architecture como requisito obligatorio.



\## Decisión



Se adopta Clean Architecture mediante un monolito modular organizado en cuatro proyectos principales:



\- BlindSpot.Domain.

\- BlindSpot.Application.

\- BlindSpot.Infrastructure.

\- BlindSpot.Presentation.



Se incorporan cuatro proyectos de pruebas:



\- BlindSpot.Domain.Tests.

\- BlindSpot.Application.Tests.

\- BlindSpot.Integration.Tests.

\- BlindSpot.Architecture.Tests.



\## Responsabilidades de las capas



\### Domain



Contiene las entidades, objetos de valor, invariantes y reglas fundamentales del negocio.



No depende de frameworks de persistencia, servicios externos ni otras capas de la aplicación.



\### Application



Contiene los casos de uso, Commands, Queries, Handlers y contratos necesarios para coordinar las operaciones del sistema.



Depende de Domain.



\### Infrastructure



Implementa los contratos definidos por las capas internas.



Contendrá la persistencia mediante Entity Framework Core y PostgreSQL, la integración con fuentes geográficas y el adaptador del motor de optimización matemática.



\### Presentation



Expone las funcionalidades mediante una API REST desarrollada con ASP.NET Core.



Contiene los controllers, la configuración HTTP y el punto de composición de dependencias.



Los controllers no deberán acceder directamente a DbContext ni a implementaciones concretas de repositorios.



\## Alternativas consideradas



\### Arquitectura tradicional de tres capas



Presenta una estructura inicial más sencilla, pero puede favorecer el acoplamiento entre la lógica de negocio y la persistencia si las dependencias no se controlan adecuadamente.



\### Arquitectura basada en microservicios



Permite desplegar componentes independientemente, pero introduce complejidad operativa, comunicación distribuida y dificultades adicionales de consistencia.



No se considera proporcional al alcance del MVP.



\### Aplicación monolítica sin separación explícita



Reduce el esfuerzo inicial de configuración, pero dificulta el aislamiento de reglas de negocio, las pruebas y la evolución tecnológica.



\## Consecuencias positivas



\- Independencia de las reglas de negocio respecto de la infraestructura.

\- Mayor facilidad para implementar TDD.

\- Separación de responsabilidades.

\- Posibilidad de sustituir tecnologías mediante adaptadores.

\- Mayor mantenibilidad.

\- Dependencias explícitas.

\- Facilidad para evolucionar el sistema.



\## Consecuencias negativas



\- Mayor cantidad inicial de proyectos y archivos.

\- Necesidad de definir interfaces y contratos.

\- Mayor esfuerzo inicial de configuración.

\- Posible sobreingeniería si se incorporan abstracciones innecesarias.



\## Trade-offs



Se acepta una mayor complejidad estructural inicial a cambio de reducir el acoplamiento y facilitar la evolución del dominio.



Se evita introducir microservicios y mecanismos distribuidos que no aporten valor suficiente al MVP.



\## Relación con los contenidos de la asignatura



Esta decisión representa una reinterpretación de MDA y MIDAS mediante la separación entre los modelos independientes de la plataforma y sus implementaciones tecnológicas.



También aplica los principios SOLID, especialmente la inversión de dependencias, y facilita prácticas de Extreme Programming como TDD y refactorización.



\## Verificación



El cumplimiento de las referencias directas entre proyectos será comprobado mediante pruebas automatizadas en BlindSpot.Architecture.Tests.



Las restricciones de acceso desde los controllers deberán verificarse mediante revisión de código y pruebas arquitectónicas adicionales cuando corresponda.



La solución deberá compilar y ejecutar sus pruebas mediante integración continua.



\## Referencias internas



\- docs/product/non-functional-requirements.md

\- docs/product/business-rules.md

\- docs/architecture/clean-architecture.md

