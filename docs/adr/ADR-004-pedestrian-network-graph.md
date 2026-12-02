\# ADR-004 — Representación de infraestructura peatonal mediante grafos



\## Estado



Aceptado.



\## Contexto



BlindSpot necesita representar la infraestructura urbana y evaluar cómo las intervenciones afectan la conectividad peatonal según diferentes perfiles de movilidad.



\## Decisión



Representar la infraestructura mediante un grafo ponderado y bidireccional.



Los nodos representan puntos geográficos y las aristas representan conexiones peatonales con atributos físicos y una distancia asociada.



Los destinos estarán vinculados a nodos existentes.



La entidad PedestrianNetwork garantizará la integridad de los elementos pertenecientes a una misma zona urbana.



\## Alternativas consideradas



\- Representación mediante coordenadas independientes.

\- Representación mediante grillas espaciales.

\- Utilización de motores externos de navegación.



\## Justificación



Los grafos permiten analizar conectividad, calcular recorridos alternativos y simular la eliminación temporal de conexiones.



Además, permiten implementar algoritmos independientes de proveedores cartográficos.



\## Consecuencias positivas



\- Independencia tecnológica.

\- Compatibilidad con algoritmos de caminos mínimos.

\- Representación explícita de las conexiones.

\- Facilidad para simular intervenciones.

\- Posibilidad de verificar reglas mediante pruebas automatizadas.



\## Consecuencias negativas



\- Necesidad de construir y mantener una red consistente.

\- Dependencia de la calidad de los datos geográficos.

\- Complejidad computacional creciente según el tamaño de la red.



\## Trade-offs



El MVP utilizará conexiones bidireccionales y distancias positivas.



La pendiente se representará mediante su magnitud absoluta.



Los recorridos dependientes del sentido de circulación se consideran una evolución futura.



\## Validación



Pruebas unitarias de entidades, objetos de valor e integridad de la red.



\## Referencias



\- ADR-001-clean-architecture.md

\- docs/product/business-rules.md

