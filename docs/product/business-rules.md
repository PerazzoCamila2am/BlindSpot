# BlindSpot — Business Rules

**Versión:** 1.0

## Infraestructura urbana

### RN-001 — Pertenencia a una zona

Todo nodo, conexión y destino deberá pertenecer a una zona urbana existente.

### RN-002 — Integridad de conexiones

Toda conexión deberá vincular dos nodos diferentes pertenecientes a la misma zona.

### RN-003 — Distancia válida

La distancia de una conexión deberá ser estrictamente positiva.

### RN-004 — Ubicación de destinos

Todo destino deberá estar asociado a un nodo válido de la red peatonal.

### RN-005 — Datos de accesibilidad

Los atributos desconocidos no deberán interpretarse automáticamente como condiciones favorables.

El sistema deberá distinguir entre conexiones compatibles, incompatibles y de compatibilidad indeterminada.

## Perfiles de movilidad

### RN-006 — Compatibilidad

Una conexión será compatible con un perfil cuando cumpla todas las restricciones relevantes de dicho perfil.

### RN-007 — Independencia de perfiles

La accesibilidad deberá evaluarse de manera independiente para cada perfil de movilidad.

Una conexión puede resultar compatible con un perfil e incompatible con otro.

### RN-008 — Política conservadora

Las conexiones cuya compatibilidad sea indeterminada no formarán parte de los recorridos confirmados como compatibles dentro del MVP.

Los resultados deberán advertir sobre la existencia de información incompleta.

## Intervenciones urbanas

### RN-009 — Duración

Una intervención deberá tener una duración mayor o igual a un día.

### RN-010 — Intervalo temporal

La fecha de finalización exclusiva de una intervención se calculará sumando su duración a la fecha de inicio.

Una intervención estará activa durante el intervalo:

Inicio <= fecha evaluada < finalización.

### RN-011 — Conexiones afectadas

Toda intervención deberá afectar al menos una conexión existente.

### RN-012 — Cierre temporal

Una conexión afectada por una intervención activa no podrá utilizarse durante el período de cierre.

### RN-013 — Intervenciones simultáneas

Un escenario podrá contener varias intervenciones activas durante un mismo período.

El análisis deberá considerar la unión de todas las conexiones bloqueadas.

## Simulación

### RN-014 — Escenario base

Antes de evaluar una intervención, el sistema deberá calcular la conectividad inicial de la red.

### RN-015 — Alcanzabilidad

Un destino será alcanzable desde un origen cuando exista al menos un recorrido compuesto exclusivamente por conexiones compatibles y disponibles.

### RN-016 — Recorrido de menor distancia

Cuando existan varios recorridos compatibles, el sistema podrá utilizar el algoritmo Dijkstra para calcular el recorrido de menor distancia.

### RN-017 — Pérdida de accesibilidad

Existirá una pérdida de accesibilidad cuando un par origen-destino alcanzable en el escenario base deje de ser alcanzable durante una intervención.

### RN-018 — Índice ARI

El Accessibility Retention Index representará el porcentaje de pares origen-destino inicialmente alcanzables que permanecen alcanzables durante una intervención.

ARI = pares accesibles conservados / pares accesibles iniciales × 100.

### RN-019 — Ausencia de accesibilidad inicial

Cuando no existan pares accesibles en el escenario base, el ARI deberá informarse como no aplicable.

No deberá producirse una división por cero.

### RN-020 — Destinos esenciales

El sistema deberá distinguir destinos esenciales de destinos convencionales.

La clasificación será configurable.

### RN-021 — Conflicto entre intervenciones

Existirá un conflicto combinado cuando la ejecución simultánea de dos o más intervenciones genere pérdidas de accesibilidad adicionales respecto de sus efectos individuales.

### RN-022 — Aumento de distancia

El sistema deberá identificar cuándo un destino permanece alcanzable, pero requiere un recorrido de mayor distancia.

Esta variación deberá informarse independientemente de la pérdida de conectividad.

## Optimización

### RN-023 — Duración invariable

El motor de optimización no podrá modificar la duración de una intervención.

### RN-024 — Restricciones temporales

Las intervenciones deberán respetar sus fechas mínimas de inicio y sus fechas máximas de finalización.

### RN-025 — Restricciones operativas

Cuando existan límites de simultaneidad, el cronograma deberá respetarlos.

### RN-026 — Función objetivo

El motor deberá minimizar la pérdida acumulada de accesibilidad durante el horizonte de planificación, considerando los perfiles y la prioridad de los destinos.

### RN-027 — Conservación de intervenciones

El optimizador no podrá eliminar intervenciones para mejorar artificialmente los resultados.

### RN-028 — Solución infactible

Cuando las restricciones no permitan construir un cronograma válido, el sistema deberá informar que el problema no tiene una solución factible.

### RN-029 — Estado de optimización

El sistema deberá distinguir entre solución óptima, solución factible, problema infactible y otros estados de resolución.

Una solución factible no deberá presentarse como óptima sin evidencia del solver.

### RN-030 — Comparación de escenarios

Los escenarios original y optimizado deberán evaluarse utilizando la misma red, perfiles, destinos y horizonte temporal.

## Transparencia

### RN-031 — Naturaleza de los resultados

Los resultados constituyen estimaciones computacionales basadas en los datos y restricciones disponibles.

No representan certificaciones oficiales de accesibilidad.

### RN-032 — Responsabilidad administrativa

Las decisiones y autorizaciones municipales permanecerán bajo responsabilidad de los organismos competentes.

### RN-033 — Trazabilidad

Toda simulación deberá identificar el escenario y la versión de los datos utilizados.