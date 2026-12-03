# BlindSpot - Product Evolution Roadmap

## Horizonte

Tres meses de evolucion posteriores al MVP academico.

Duracion: 12 semanas.
Equipo: 5 integrantes.
Metodologia: Scrum y practicas XP.
Sprints: 6, de dos semanas cada uno.

## Equipo

| Rol | Responsabilidad principal |
|---|---|
| Product Owner / Analyst | Requisitos, usuarios y validacion municipal |
| Backend Developer | API, arquitectura y persistencia |
| Optimization / GIS Developer | Cartografia y optimizacion matematica |
| Frontend Developer | Interfaz, experiencia y accesibilidad |
| QA / DevOps Engineer | Testing, seguridad y despliegue |

## Roadmap

| Sprint | Semanas | Objetivo | Entregable |
|---|---|---|---|
| 1 | 1-2 | Validacion institucional y calidad territorial | Requisitos municipales y protocolo de relevamiento |
| 2 | 3-4 | Seguridad y multiinstitucion | Aislamiento de datos y gestion de usuarios |
| 3 | 5-6 | Gestion avanzada de intervenciones | Restricciones operativas y ventanas temporales |
| 4 | 7-8 | Optimizacion y escalabilidad | Motor ampliado y pruebas de carga |
| 5 | 9-10 | Integracion municipal y experiencia de usuario | Importacion de obras, reportes y auditoria |
| 6 | 11-12 | Piloto institucional | Despliegue controlado y evaluacion con usuarios |

## Mes 1 - Consolidacion institucional

- Entrevistas con potenciales usuarios municipales.
- Relevamiento de procesos de aprobacion de obras.
- Validacion de atributos de accesibilidad.
- Gestion de usuarios.
- Aislamiento de instituciones.
- Despliegue seguro mediante HTTPS.

## Mes 2 - Evolucion funcional

- Fechas obligatorias de intervencion.
- Restricciones de cuadrillas.
- Ventanas temporales permitidas.
- Dependencias entre obras.
- Priorizacion de intervenciones.
- Optimizacion sobre redes de mayor escala.
- Pruebas concurrentes.

## Mes 3 - Piloto operativo

- Integracion con datos municipales.
- Importacion de intervenciones.
- Exportacion de informes.
- Historial de decisiones.
- Evaluacion de accesibilidad digital.
- Capacitacion de usuarios.
- Implementacion piloto en una zona acordada.

## Indicadores de exito propuestos

| Indicador | Objetivo |
|---|---|
| Disponibilidad del piloto | 99.5% durante el periodo acordado |
| Aislamiento institucional | Sin accesos cruzados en pruebas |
| Vulnerabilidades criticas conocidas | 0 sin resolver al liberar |
| Conservacion de accesibilidad | Optimizada con respecto al escenario original |
| Calidad territorial | Medida y documentada |
| Experiencia de usuario | Validada con usuarios municipales |

## Riesgos

| Riesgo | Mitigacion |
|---|---|
| Datos territoriales incompletos | Relevamiento y clasificacion de incertidumbre |
| Falta de adopcion municipal | Entrevistas y piloto temprano |
| Problemas de escalabilidad | Pruebas de carga y optimizacion de algoritmos |
| Restricciones operativas complejas | Modelado incremental y validacion |
| Incidentes de seguridad | Aislamiento, auditoria y monitoreo |
| Resultados malinterpretados | Indicadores explicables y capacitacion |

## Resultado esperado

Una version piloto institucional preparada para validar
el impacto operativo y comercial del producto.

Los objetivos representan una propuesta de evolucion,
no funcionalidades implementadas ni compromisos comerciales.

## Cronograma visual

```mermaid
gantt
    title BlindSpot - Roadmap de 12 semanas
    dateFormat YYYY-MM-DD
    axisFormat %d/%m

    section Mes 1
    Validacion institucional     :s1, 2027-01-04, 14d
    Seguridad y multiinstitucion :s2, after s1, 14d

    section Mes 2
    Gestion de intervenciones    :s3, after s2, 14d
    Optimizacion y escalabilidad :s4, after s3, 14d

    section Mes 3
    Integracion municipal        :s5, after s4, 14d
    Piloto institucional         :s6, after s5, 14d
```

Las fechas son ilustrativas y no constituyen un compromiso
de inicio del desarrollo.
