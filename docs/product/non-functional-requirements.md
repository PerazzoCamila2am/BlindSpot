# BlindSpot — Non-Functional Requirements

**Versión:** 1.0

## RNF-001 — Arquitectura

El sistema deberá respetar los principios de Clean Architecture, separando Domain, Application, Infrastructure y Presentation.

El dominio no deberá depender de frameworks, bases de datos ni servicios externos.

## RNF-002 — Mantenibilidad

El código deberá aplicar principios SOLID, separación de responsabilidades, convenciones de nomenclatura y mecanismos de inyección de dependencias.

## RNF-003 — Seguridad

La API deberá considerar los riesgos establecidos por OWASP API Security Top 10.

Las entradas deberán validarse y los recursos deberán protegerse según el alcance de autorización definido para el MVP.

Los secretos y credenciales no deberán almacenarse en el repositorio.

## RNF-004 — Rendimiento

Para el escenario piloto se establecen los siguientes objetivos iniciales:

- Consultas convencionales de API: menos de 500 ms.
- Simulación de accesibilidad: menos de 2 segundos.
- Optimización de cronogramas: límite inicial de 10 segundos.

Los objetivos deberán verificarse mediante pruebas reproducibles, documentando el entorno de ejecución.

## RNF-005 — Escalabilidad

La arquitectura deberá permitir incorporar nuevas zonas urbanas, perfiles de movilidad y destinos sin modificar las reglas fundamentales del dominio.

El motor deberá establecer límites de procesamiento para evitar un consumo excesivo de recursos.

## RNF-006 — Accesibilidad digital

La interfaz tendrá como objetivo cumplir los criterios aplicables de WCAG 2.2 nivel AA.

Deberá contemplar:

- Navegación mediante teclado.
- Contraste suficiente.
- Etiquetas accesibles.
- Indicadores independientes del color.
- Alternativas textuales a la información cartográfica.
- Mensajes de error comprensibles.

No se declarará conformidad completa sin una evaluación correspondiente.

## RNF-007 — Usabilidad

Los usuarios deberán poder crear escenarios, ejecutar simulaciones e interpretar resultados mediante una interfaz comprensible.

La aplicación deberá comunicar los estados de procesamiento, éxito, error e incertidumbre.

## RNF-008 — Integridad de datos

El sistema deberá garantizar la consistencia de las relaciones entre zonas, nodos, conexiones, destinos, escenarios e intervenciones.

No deberán permitirse referencias a elementos inexistentes.

## RNF-009 — Testabilidad

Las reglas de negocio deberán poder probarse de manera independiente de la infraestructura.

Se utilizará xUnit y se incorporarán pruebas unitarias de dominio y Application, además de pruebas de integración sobre los flujos críticos.

## RNF-010 — Observabilidad

El sistema deberá implementar logging estructurado y mecanismos que permitan identificar errores y operaciones relevantes.

Los registros no deberán exponer credenciales ni información sensible.

## RNF-011 — Interoperabilidad

La comunicación entre el frontend y el backend deberá realizarse mediante una API REST stateless, utilizando JSON y contratos documentados mediante OpenAPI 3.1.

## RNF-012 — Portabilidad

La aplicación deberá poder ejecutarse mediante Docker Compose sin requerir la instalación manual de cada dependencia.

## RNF-013 — Reproducibilidad

Las simulaciones deberán producir resultados consistentes para una misma versión de la red, los mismos perfiles y las mismas intervenciones.

Las optimizaciones deberán registrar las restricciones, el estado de resolución y los resultados obtenidos.

## RNF-014 — Localización

La interfaz inicial estará disponible en español.

La API deberá contemplar mecanismos de localización para los mensajes destinados al usuario.

El código fuente utilizará nomenclatura en inglés.

## RNF-015 — Calidad del contrato HTTP

Los errores de la API deberán representarse mediante ProblemDetails y utilizar códigos de estado HTTP adecuados.

## RNF-016 — Integración continua

Cada push deberá ejecutar automáticamente el proceso de compilación y las pruebas automatizadas mediante GitHub Actions.

## RNF-017 — Transparencia

Los resultados deberán distinguir entre información verificada, información incompleta y escenarios hipotéticos.

BlindSpot no deberá presentar sus análisis como certificaciones oficiales de accesibilidad o seguridad urbana.

## Consideraciones

Los objetivos cuantitativos establecidos son metas iniciales de ingeniería y deberán revisarse según los resultados de las pruebas.