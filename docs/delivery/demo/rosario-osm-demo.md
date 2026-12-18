# Demostración funcional — Rosario Centro

## Red urbana

- 116 nodos peatonales.
- 131 conexiones.
- 16 destinos urbanos, de los cuales 10 son esenciales.
- 3 perfiles de movilidad.
- Cartografía de OpenStreetMap y datos municipales de Rosario.

## Escenario analizado

Dos reparaciones de veredas en Corrientes y San Luis,
programadas simultáneamente para el 19 y 20 de diciembre
de 2026.

Se utilizaron 10 nodos de origen, 16 destinos y tres
perfiles de movilidad.

## Resultados observados

| Indicador | Original | Optimizado |
|---|---:|---:|
| ARI en días críticos (movilidad reducida) | 26,58 % | 100 % |
| Pares perdidos por día (movilidad reducida) | 116 | 0 |
| Costo ponderado acumulado | 1512 | 0 |
| Cantidad de intervenciones | 2 | 2 |
| Duración de cada intervención | 2 días | 2 días |

Google OR-Tools CP-SAT confirmó la optimalidad de la solución.

La optimización reprogramó una intervención y evitó
696 pérdidas de pares-día, incluidas 408 correspondientes
a destinos esenciales.

## Análisis de puntos críticos

En la prueba realizada se analizaron 131 conexiones,
identificando una conexión crítica y 71 conexiones
cuyo cierre generaría desvíos adicionales.

## Alcance y limitaciones

La cartografía corresponde a una zona real de Rosario.
Los atributos físicos faltantes se complementan mediante
valores de referencia en la modalidad de planificación.

Los valores de referencia no representan mediciones de campo.
Los resultados corresponden al escenario y los orígenes
seleccionados, no a la totalidad de la ciudad.
