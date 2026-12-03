# BlindSpot - X-Factor y diferenciacion competitiva

## Propuesta diferencial

BlindSpot transforma la accesibilidad peatonal en una variable
cuantificable para la planificacion preventiva de obras publicas.

Su objetivo no es solamente informar sobre las barreras existentes,
sino anticipar las barreras que podrian generarse por decisiones
de planificacion urbana.

## Analisis competitivo

| Solucion | Enfoque principal |
|---|---|
| Wheelmap | Identificacion y clasificacion de lugares accesibles |
| AccessMap | Recorridos peatonales personalizados |
| Causeway one.network | Coordinacion de obras y cierres viales |
| BlindSpot | Simulacion y optimizacion preventiva de accesibilidad peatonal |

## Capacidades diferenciales

| Capacidad | BlindSpot |
|---|---|
| Red peatonal mediante grafos | Implementada |
| Perfiles diferenciados de movilidad | Implementada |
| Simulacion de cierres simultaneos | Implementada |
| Analisis temporal de intervenciones | Implementada |
| Indicador de retencion de accesibilidad | Implementada |
| Ponderacion de destinos esenciales | Implementada |
| Deteccion de segmentos criticos | Implementada |
| Optimizacion mediante CP-SAT | Implementada |
| Comparacion original y optimizada | Implementada |
| Cartografia de una zona real de Rosario | Implementada |

## X-Factor

La capacidad de identificar y reducir preventivamente la perdida
de conectividad peatonal causada por obras urbanas simultaneas.

BlindSpot combina:

1. Representacion territorial mediante grafos.
2. Evaluacion de perfiles de movilidad.
3. Algoritmo Dijkstra.
4. Simulacion temporal.
5. Indicador ARI.
6. Optimizacion matematica CP-SAT.

La innovacion tecnologica seleccionada para el trabajo academico
es Google OR-Tools CP-SAT.

## Ejemplo de aplicacion

Una municipalidad necesita realizar dos intervenciones sobre
veredas cercanas a un centro de salud.

Cada intervencion puede ser aceptable individualmente, pero
su ejecucion simultanea podria eliminar recorridos alternativos.

BlindSpot permite:

- Representar ambas intervenciones.
- Simular el cronograma original.
- Identificar relaciones origen-destino afectadas.
- Medir el impacto mediante indicadores.
- Buscar fechas alternativas.
- Comparar la planificacion propuesta con la original.

La decision final permanece bajo responsabilidad municipal.

## Ventaja competitiva propuesta

Incorporar la accesibilidad peatonal como criterio de decision
antes de aprobar y ejecutar intervenciones urbanas.

## Modelo comercial

Business to Government (B2G).

Licenciamiento institucional anual para municipalidades
y gobiernos locales.

Servicios complementarios futuros:

- Incorporacion de datos territoriales.
- Integracion con sistemas municipales.
- Capacitacion de equipos tecnicos.
- Soporte y mantenimiento.

## Validacion pendiente

La diferenciacion se fundamenta en las funcionalidades publicas
consultadas de las soluciones comparadas.

No se afirma que BlindSpot sea la unica plataforma del mundo
con estas capacidades.

La disposicion de pago, la demanda municipal y la viabilidad
comercial requieren entrevistas y pruebas piloto.

## Referencias

Consultadas el 3 de diciembre de 2026.

- Wheelmap:
  https://news.wheelmap.org/en/mapping/

- AccessMap - University of Washington:
  https://tcat.cs.washington.edu/accessmap/

- Causeway one.network:
  https://us.one.network/product-group/plan-coordinate/

- Google OR-Tools:
  https://developers.google.com/optimization/cp/

## Conclusion

BlindSpot propone evolucionar desde una gestion reactiva
de las barreras urbanas hacia una planificacion preventiva,
cuantificable y optimizable.

## Comparacion tecnica y trade-offs

### Estrategias alternativas

| Alternativa | Ventaja | Desventaja |
|---|---|---|
| Mapa colaborativo de accesibilidad | Permite conocer barreras reportadas | No resuelve por si mismo problemas de optimizacion temporal |
| Motor de rutas accesibles | Facilita desplazamientos personalizados | Requiere datos confiables y actualizados |
| Coordinacion de obras mediante calendarios | Facilita la organizacion operativa | No garantiza conservar la conectividad peatonal |
| BlindSpot con grafos y CP-SAT | Permite evaluar y optimizar cierres simultaneos | Requiere modelado territorial y tiene mayor costo computacional |

### Decisiones tecnicas internas

| Decision | Beneficio | Costo o limitacion |
|---|---|---|
| Dijkstra | Obtiene recorridos minimos sobre grafos con pesos positivos | Debe ejecutarse repetidamente para diferentes condiciones |
| CP-SAT | Permite modelar restricciones y buscar soluciones optimas | El espacio de soluciones crece con las intervenciones |
| Precalculo de combinaciones | Simplifica el modelo de optimizacion | Requiere evaluar hasta 2^n combinaciones |
| Horizonte temporal discreto | Facilita la simulacion diaria | No representa cierres por horas |
| Datos OSM | Reduce el costo inicial de incorporacion geografica | No garantiza atributos de accesibilidad completos |
| Clean Architecture | Facilita pruebas y separacion de responsabilidades | Introduce mayor estructura inicial |
| PostgreSQL | Persistencia consistente y transaccional | Requiere administrar infraestructura de datos |

### Alcance de la optimizacion

Con ocho intervenciones existen hasta 256 subconjuntos
de intervenciones activas.

El limite del MVP controla el costo de precalcular
las combinaciones de cierres.

La busqueda CP-SAT puede producir una solucion factible
sin demostrar necesariamente el optimo global.

### Evaluacion critica

El enfoque de BlindSpot resulta adecuado cuando se necesita
anticipar el impacto combinado de intervenciones urbanas.

No sustituye aplicaciones de navegacion individual ni sistemas
municipales completos de gestion de obras.

Su principal fortaleza es la incorporacion de la conectividad
peatonal como objetivo de optimizacion.

Su principal limitacion es la dependencia de datos territoriales
confiables y el crecimiento del costo computacional.

