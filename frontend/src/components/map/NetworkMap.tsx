import { useEffect } from 'react'
import { osmEvidence } from '../../data/osmEvidence'
import {
  MapContainer,
  LayersControl,
  LayerGroup,
  Pane,
  TileLayer,
  Polyline,
  CircleMarker,
  Popup,
  Tooltip,
  useMap
} from 'react-leaflet'

import type { LatLngTuple } from 'leaflet'
import type { UrbanNetwork } from '../../types/blindspot'

interface NetworkMapProps {
  network: UrbanNetwork
  selectedSegmentIds?: string[]
  blockedSegmentIds?: string[]
  criticalSegmentIds?: string[]
  baselineSegmentIds?: string[]
  impactedSegmentIds?: string[]
  routeOriginNodeId?: string
  routeDestinationNodeId?: string
  onSegmentSelect?: (segmentId: string) => void
}

function FitNetwork({ network }: { network: UrbanNetwork }) {
  const map = useMap()

  useEffect(() => {
    if (network.nodes.length === 0) return

    const points: LatLngTuple[] = network.nodes.map(node => [
      node.latitude,
      node.longitude
    ])

    map.fitBounds(points, {
      padding: [25, 25],
      maxZoom: 18
    })
  }, [network, map])

  return null
}

export default function NetworkMap({
  network,
  selectedSegmentIds = [],
  blockedSegmentIds = [],
  criticalSegmentIds = [],
  baselineSegmentIds = [],
  impactedSegmentIds = [],
  routeOriginNodeId,
  routeDestinationNodeId,
  onSegmentSelect
}: NetworkMapProps) {
  const nodes = new Map(
    network.nodes.map(node => [node.id, node])
  )

  return (
    <MapContainer
      center={[-32.9468, -60.6393]}
      zoom={16}
      scrollWheelZoom
    >
      <TileLayer
        attribution='&copy; <a href="https://www.openstreetmap.org/copyright">OpenStreetMap</a> contributors'
        url="https://tile.openstreetmap.org/{z}/{x}/{y}.png"
      />

      <FitNetwork network={network} />

      {network.segments.map(segment => {
        const from = nodes.get(segment.fromNodeId)
        const to = nodes.get(segment.toNodeId)

        if (!from || !to) return null

        const useReference = segment.osmWayId != null &&
          segment.verificationStatus !== 'Verified'

        const displayValue = (
          actual: number | boolean | null,
          reference: number | boolean | null
        ) => {
          const value = actual ?? (useReference ? reference : null)

          if (value == null) return 'Sin datos'

          const label = typeof value === 'boolean'
            ? value ? 'Sí' : 'No'
            : String(value)

          return label + (actual == null ? '*' : '')
        }

        const selected = selectedSegmentIds.includes(segment.id)
        const blocked = blockedSegmentIds.includes(segment.id)

        const unknown =
          segment.verificationStatus !== 'Verified' ||
          segment.widthMeters === null ||
          segment.hasObstacle === null

        const baseline = baselineSegmentIds.includes(segment.id)
        const impacted = impactedSegmentIds.includes(segment.id)

        const critical = criticalSegmentIds.includes(segment.id)

        const color = critical && !blocked
          ? '#ef4444'
          : blocked
          ? '#f97316'
          : impacted
            ? '#10b981'
            : baseline
              ? '#a78bfa'
              : selected
            ? '#38bdf8'
            : unknown
              ? '#eab308'
              : '#64748b'

        return (
          <Polyline
            key={segment.id}
            positions={[
              [from.latitude, from.longitude],
              [to.latitude, to.longitude]
            ]}
            pathOptions={{
              color,
              weight: critical || selected || blocked || baseline || impacted ? 7 : 4,
              opacity: 0.95,
              dashArray: blocked ? '5 5'
                : baseline || impacted || selected || critical ? undefined
                : segment.isEstimatedGeometry ? '3 7'
                : unknown ? '10 8' : undefined
            }}
            eventHandlers={{
              click: () => onSegmentSelect?.(segment.id)
            }}
          >
            <Tooltip sticky>
              <strong>
                {segment.streetName ?? segment.type}
              </strong>
              <br />
              {Math.round(segment.distanceMeters)} m
              {segment.isEstimatedGeometry && (
                <>
                  <br />
                  Geometría aproximada
                </>
              )}
            </Tooltip>
            <Popup pane="popupPane">
              <div className="space-y-1">
                <strong>{segment.streetName ?? segment.type}</strong>
                <p>{segment.type}</p>
                {segment.isEstimatedGeometry && (
                  <p>Geometría peatonal aproximada sobre eje vial</p>
                )}
                <p>Longitud: {segment.distanceMeters} m</p>
                <p>Ancho: {displayValue(segment.widthMeters, segment.type === 'PedestrianPath' ? 2 : 1.5)}</p>
                <p>Pendiente: {displayValue(segment.slopePercentage, 2)} %</p>
                <p>Escalones: {displayValue(segment.stepCount, segment.type === 'Stairs' ? null : 0)}</p>
<p>Rampas o rebajes: {segment.type !== 'PedestrianCrossing' && segment.hasCurbRamp == null ? 'No aplica' : displayValue(segment.hasCurbRamp, true)}</p>
<p>Obstáculos: {displayValue(segment.hasObstacle, false)}</p>
<p>Superficie estable: {displayValue(segment.isSurfaceStable, true)}</p>
<p>Verificación: {segment.verificationStatus}</p>
{useReference && (
  <p className="text-xs">* Valor de referencia para simulación.</p>
)}
                {blocked && <strong>Tramo cerrado</strong>}
                {critical && <p><strong>Conexion critica</strong></p>}
              </div>
            </Popup>
          </Polyline>
        )
      })}

      {network.nodes.map(node => (
        <CircleMarker
          key={node.id}
          center={[node.latitude, node.longitude]}
          radius={2}
          pathOptions={{
            color: '#0f172a',
            fillColor: '#ffffff',
            fillOpacity: 1
          }}
        />
      ))}

      {network.zone.name.includes('OpenStreetMap') && (
        <LayersControl position="topright">
          <LayersControl.Overlay checked name="Evidencia de accesibilidad">
            <LayerGroup>
              <Pane name="osm-evidence" style={{ zIndex: 450 }}>
              {osmEvidence.map(point => (
                <CircleMarker
                  key={point.id}
                  interactive={true}
                  bubblingMouseEvents={false}
                  center={[point.latitude, point.longitude]}
                  radius={5}
                  pathOptions={{
                    color: '#ffffff',
                    weight: 1,
                    fillColor: point.tactilePaving === 'no'
                      ? '#f43f5e'
                      : '#06b6d4',
                    fillOpacity: 0.95
                  }}
                >
                  <Popup pane="popupPane">
                    <strong>Evidencia de infraestructura</strong>
                    <p>Cordón: {point.kerb === 'flush' ? 'A nivel' : point.kerb === 'lowered' ? 'Rebajado' : 'Sin datos'}</p>
                    <p>Cruce: {point.crossing === 'traffic_signals' ? 'Semaforizado' : point.crossing === 'uncontrolled' ? 'No semaforizado' : 'Sin datos'}</p>
                    <p>Pavimento táctil: {point.tactilePaving === 'yes' ? 'Sí' : point.tactilePaving === 'no' ? 'No' : 'Sin datos'}</p>
                    <p>Fuente: OpenStreetMap</p>
                    <p>Dato puntual, no certifica la accesibilidad del tramo.</p>
                  </Popup>
                </CircleMarker>
              ))}
              </Pane>
            </LayerGroup>
          </LayersControl.Overlay>
        </LayersControl>
      )}

      {network.destinations.map(destination => {
        const node = nodes.get(destination.nodeId)

        if (!node) return null

        return (
          <CircleMarker
            key={destination.id}
            center={[destination.sourceLatitude ?? node.latitude, destination.sourceLongitude ?? node.longitude]}
            radius={7}
            pathOptions={{
              color: '#ffffff',
              weight: 3,
              fillColor: destination.isEssential
                ? '#8b5cf6'
                : '#3b82f6',
              fillOpacity: 1
            }}
          >
            <Popup pane="popupPane">
              <strong>{destination.name}</strong>
              <p>Categoría: {destination.type}</p>

              {destination.sourceLatitude != null && destination.sourceLongitude != null && (
                <div className="mt-2 space-y-1">
                  <p>Fuente: {destination.osmNodeId != null ? "OpenStreetMap" : "Municipalidad de Rosario"}</p>
                  <p>Destino conectado a la red peatonal.</p>
                  <p>El análisis evalúa el recorrido hasta el nodo asociado, no el acceso al interior.</p>
                </div>
              )}
              <p>
                {destination.isEssential
                  ? 'Destino esencial'
                  : 'Destino general'}
              </p>
            </Popup>
          </CircleMarker>
        )
      })}
      <Pane name="route-endpoints" style={{ zIndex: 475 }}>
        {network.nodes
          .filter(node =>
            node.id === routeOriginNodeId ||
            node.id === routeDestinationNodeId
          )
          .map(node => (
            <CircleMarker
              key={node.id}
              center={[node.latitude, node.longitude]}
              radius={9}
              pathOptions={{
                color: '#ffffff',
                weight: 3,
                fillColor: node.id === routeOriginNodeId
                  ? '#0284c7'
                  : '#9333ea',
                fillOpacity: 1
              }}
            >
              <Tooltip permanent direction="top" offset={[0, -10]}>
                <strong>
                  {node.id === routeOriginNodeId &&
                   node.id === routeDestinationNodeId
                    ? 'Origen y destino'
                    : node.id === routeOriginNodeId
                      ? 'Origen'
                      : 'Destino'}
                </strong>
              </Tooltip>
            </CircleMarker>
          ))}
      </Pane>
    </MapContainer>
  )
}

