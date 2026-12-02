\# BlindSpot — OR-Tools Proof of Concept



\## Objetivo



Evaluar la viabilidad técnica de Google OR-Tools CP-SAT como motor de optimización matemática para la planificación de intervenciones urbanas.



\## Tecnología evaluada



\- Google OR-Tools.

\- Versión: 9.15.6755.

\- Solver: CP-SAT.

\- Lenguaje: C#.

\- Framework: .NET 10.

\- Capa de implementación: Infrastructure.



\## Problema experimental



Se plantea una red peatonal simplificada con dos caminos alternativos hacia un destino esencial.



Cada camino requiere una intervención urbana temporal.



La ejecución simultánea de ambas intervenciones provocaría la pérdida de conectividad hacia dicho destino.



\## Datos del problema



| Variable | Valor |

|---|---|

| Duración de la intervención A | 3 días |

| Duración de la intervención B | 2 días |

| Horizonte inicial | 7 días |

| Superposición | No permitida |



\## Modelo matemático



\### Variables de decisión



\- Fecha de inicio de la intervención A.

\- Fecha de finalización de la intervención A.

\- Fecha de inicio de la intervención B.

\- Fecha de finalización de la intervención B.



\### Restricciones



\- Las intervenciones deben respetar su duración.

\- Las intervenciones deben finalizar dentro del horizonte.

\- Las intervenciones no pueden ejecutarse simultáneamente.

\- Ambas intervenciones deben realizarse.



\### Función objetivo



Minimizar la fecha de finalización de la última intervención.



\## Resultados esperados



| Escenario | Resultado esperado |

|---|---|

| Horizonte de 7 días | Solución óptima de 5 días |

| Horizonte de 5 días | Solución óptima de 5 días |

| Horizonte inferior a 5 días | Problema infactible |

| Horizonte no positivo | Entrada inválida |



\## Estrategia de validación



Se implementaron pruebas automatizadas mediante xUnit para verificar la duración de las intervenciones, el cumplimiento de las restricciones, la optimalidad del cronograma y el tratamiento de entradas inválidas.



Los resultados efectivos se verificarán mediante la ejecución local y la integración continua.



\## Limitaciones



La prueba de concepto utiliza un escenario simplificado con datos hipotéticos.



Todavía no incorpora una red peatonal georreferenciada, múltiples perfiles de movilidad ni indicadores de accesibilidad.



La función objetivo definitiva deberá minimizar la pérdida acumulada de accesibilidad, en lugar de limitarse a minimizar el tiempo total de ejecución.



\## Conclusión



La prueba de concepto permitirá evaluar la compatibilidad técnica de OR-Tools con el stack seleccionado y reducir el riesgo asociado a la implementación del optimizador definitivo.



La validación completa queda condicionada a los resultados de las pruebas en Windows, Linux y Docker.

