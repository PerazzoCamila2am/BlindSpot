# ADR-005 — Optimización mediante programación por restricciones

## Estado

Aceptado e implementado.

## Contexto

BlindSpot debe generar cronogramas alternativos para intervenciones urbanas, considerando restricciones temporales, operativas y de accesibilidad peatonal.

El problema requiere evaluar combinaciones de fechas de inicio sin modificar arbitrariamente la duración de las intervenciones ni eliminar obras necesarias.

A medida que aumenta la cantidad de intervenciones, crece el espacio de soluciones posibles.

## Decisión

Se adopta Google OR-Tools CP-SAT como única tecnología de innovación no estándar del proyecto.

La biblioteca se integra exclusivamente dentro de Infrastructure.

Application define los contratos necesarios para solicitar optimizaciones, mientras que Domain conserva las reglas fundamentales del negocio.

## Alternativas consideradas

### Búsqueda exhaustiva

Permite evaluar todas las combinaciones posibles y encontrar soluciones óptimas en escenarios pequeños.

Su principal limitación es el crecimiento combinatorio del espacio de búsqueda.

### Algoritmos voraces

Permiten construir soluciones rápidamente mediante decisiones locales.

Sin embargo, no garantizan encontrar una solución globalmente óptima.

### Inteligencia artificial generativa

Podría sugerir alternativas de planificación, pero no proporciona por sí sola garantías matemáticas de cumplimiento de restricciones u optimalidad.

### Google OR-Tools CP-SAT

Permite representar variables enteras, intervalos temporales, restricciones y funciones objetivo dentro de un modelo matemático explícito.

Puede distinguir soluciones óptimas, factibles, infactibles y estados de resolución inconclusos.

## Consecuencias positivas

- Modelado explícito de restricciones.

- Capacidad de optimización matemática.

- Verificación del cumplimiento de condiciones obligatorias.

- Posibilidad de demostrar optimalidad cuando el solver la establece.

- Separación entre las reglas del negocio y el motor tecnológico.

- Resultados verificables mediante pruebas automatizadas.

## Consecuencias negativas

- Mayor complejidad de modelado.

- Dependencia de una biblioteca externa.

- Necesidad de verificar compatibilidad de componentes nativos.

- Tiempo de resolución potencialmente elevado.

- Necesidad de establecer límites de procesamiento.

## Trade-offs

Se acepta una mayor complejidad técnica a cambio de obtener soluciones sujetas a restricciones matemáticas explícitas.

Para controlar el consumo de recursos, el MVP limitará la cantidad de intervenciones y el horizonte temporal de cada escenario.

El solver tendrá un límite de tiempo configurable.

Una solución factible no será presentada como óptima salvo que dicho estado sea confirmado por el motor.

## Estrategia de implementación

El motor de grafos calculará las consecuencias de las combinaciones de cierres.

Los resultados serán utilizados para construir la función objetivo del problema de optimización.

OR-Tools buscará cronogramas que minimicen la pérdida acumulada de accesibilidad respetando las restricciones establecidas.

## Validación

Se utilizarán pruebas automatizadas para comprobar:

- Compatibilidad con .NET 10.

- Cumplimiento de restricciones.

- Conservación de la duración de las intervenciones.

- Tratamiento de problemas infactibles.

- Ejecución en Windows y Linux.

- Compatibilidad con Docker.

## Referencias

- Google OR-Tools: https://developers.google.com/optimization

- docs/research/ortools-proof-of-concept.md

- docs/product/business-rules.md

- docs/adr/ADR-001-clean-architecture.md




## Implementación definitiva

El motor CP-SAT se encuentra implementado en Infrastructure,
mediante CpSatScheduleOptimizer.

Application define el contrato IScheduleOptimizer,
evitando dependencias directas del dominio respecto de OR-Tools.

### Restricciones del MVP

- Máximo de ocho intervenciones por optimización.
- Horizonte temporal máximo de 90 días.
- Duración de cada intervención conservada.
- Todas las intervenciones deben permanecer en el cronograma.
- Hasta 256 combinaciones de intervenciones activas.
- Tiempo máximo configurable del solver de 30 segundos.
- Ponderación triple de pérdidas asociadas a destinos esenciales.

Las restricciones de cuadrillas, dependencias entre obras
y ventanas temporales individuales se reservan para versiones
posteriores.

### Función objetivo

Minimizar la pérdida acumulada de conectividad peatonal
durante el horizonte de planificación.

El sistema distingue entre soluciones factibles y óptimas.

### Evidencia técnica

- Ejecución local en Windows.
- Ejecución mediante contenedores Docker Linux.
- Integración continua en GitHub Actions.
- Pruebas automatizadas del motor de optimización.
- Comparación entre cronogramas originales y optimizados.
- Benchmark de rendimiento documentado.

### Riesgos residuales

El crecimiento combinatorio limita la escalabilidad del MVP.

El tiempo máximo del solver no incluye necesariamente
el procesamiento previo de los datos territoriales.

Los resultados dependen de la calidad de la información
geográfica y de accesibilidad disponible.

