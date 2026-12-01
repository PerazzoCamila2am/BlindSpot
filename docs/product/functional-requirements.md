# BlindSpot — Functional Requirements

**Versión:** 1.0  
**Estado:** Definición inicial  
**Proyecto:** BlindSpot

## 1. Gestión de infraestructura urbana

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-001 | El sistema deberá permitir consultar las zonas urbanas disponibles. | Must |
| RF-002 | El sistema deberá representar la infraestructura peatonal mediante nodos y conexiones georreferenciadas. | Must |
| RF-003 | El sistema deberá visualizar la red peatonal sobre un mapa interactivo. | Must |
| RF-004 | El sistema deberá almacenar los atributos de accesibilidad de cada conexión. | Must |
| RF-005 | El sistema deberá identificar destinos de interés y su ubicación dentro de la red. | Must |
| RF-006 | El sistema deberá registrar la procedencia y el estado de verificación de los datos urbanos. | Must |

## 2. Perfiles de movilidad

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-007 | El sistema deberá disponer de perfiles de movilidad diferenciados. | Must |
| RF-008 | Cada perfil deberá establecer restricciones de circulación específicas. | Must |
| RF-009 | El sistema deberá determinar qué conexiones pueden utilizarse según el perfil seleccionado. | Must |

## 3. Gestión de escenarios e intervenciones

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-010 | El usuario deberá poder crear un escenario de intervención urbana. | Must |
| RF-011 | El usuario deberá poder seleccionar las conexiones afectadas por una intervención. | Must |
| RF-012 | El usuario deberá poder establecer la duración y las fechas previstas de una intervención. | Must |
| RF-013 | Un escenario deberá admitir múltiples intervenciones. | Must |
| RF-014 | El sistema deberá permitir guardar y consultar escenarios. | Must |

## 4. Simulación de impacto

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-015 | El sistema deberá calcular la conectividad de la red antes de una intervención. | Must |
| RF-016 | El sistema deberá simular los cierres de conexiones durante las intervenciones. | Must |
| RF-017 | El sistema deberá identificar los destinos que dejan de ser alcanzables. | Must |
| RF-018 | El sistema deberá calcular recorridos alternativos cuando existan. | Must |
| RF-019 | El sistema deberá detectar incrementos en las distancias de circulación. | Must |
| RF-020 | El sistema deberá calcular el índice de conservación de accesibilidad por perfil. | Must |
| RF-021 | El sistema deberá detectar conflictos generados por intervenciones simultáneas. | Must |
| RF-022 | El sistema deberá identificar el impacto sobre destinos esenciales. | Must |
| RF-023 | El usuario deberá poder consultar los resultados de una simulación. | Must |

## 5. Optimización de intervenciones

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-024 | El sistema deberá permitir establecer restricciones temporales de planificación. | Must |
| RF-025 | El sistema deberá buscar cronogramas alternativos mediante programación por restricciones. | Must |
| RF-026 | El sistema deberá minimizar la pérdida de accesibilidad durante las intervenciones. | Must |
| RF-027 | El sistema deberá respetar la duración y las restricciones de cada obra. | Must |
| RF-028 | El sistema deberá informar cuando no exista una solución factible. | Must |
| RF-029 | El sistema deberá comparar el cronograma original con el resultado optimizado. | Must |
| RF-030 | El sistema deberá informar el estado de resolución del motor de optimización. | Must |

## 6. Detección de puntos críticos

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-031 | El sistema debería identificar conexiones cuya interrupción provoque pérdidas significativas de accesibilidad. | Should |
| RF-032 | El sistema debería generar un ranking de vulnerabilidad de la infraestructura. | Should |
| RF-033 | El sistema debería explicar los motivos de criticidad de cada conexión. | Should |

## 7. Visualización de resultados

| ID | Requerimiento | Prioridad |
|---|---|---|
| RF-034 | El sistema deberá visualizar el estado de las conexiones sobre el mapa. | Must |
| RF-035 | El sistema deberá mostrar indicadores comparativos de accesibilidad. | Must |
| RF-036 | El sistema debería permitir visualizar la evolución temporal de las intervenciones. | Should |
| RF-037 | El sistema debería permitir exportar informes técnicos. | Could |

## 8. Clasificación MoSCoW

- Must: funcionalidad indispensable para el MVP.
- Should: funcionalidad importante, sujeta al plazo.
- Could: funcionalidad complementaria.
- Won't: funcionalidad excluida de la versión actual.

## 9. Exclusiones

No se contempla para esta versión:

- Gestión legal de permisos municipales.
- Portal de empresas constructoras.
- Portal ciudadano.
- Facturación.
- Aplicación móvil.
- Integración con expedientes municipales.
- Cobertura integral de una ciudad.
- Monitoreo de obras en tiempo real.