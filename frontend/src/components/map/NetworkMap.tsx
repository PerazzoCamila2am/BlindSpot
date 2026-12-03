import { useEffect } from 'react'
import {
  MapContainer,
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
              dashArray: segment.isEstimatedGeometry && !blocked ? '3 7' : blocked
                ? '5 5'
                : unknown
                  ? '10 8'
                  : undefined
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
            <Popup>
              <div className="space-y-1">
                <strong>{segment.streetName ?? segment.type}</strong>
                <p>{segment.type}</p>
                {segment.isEstimatedGeometry && (
                  <p>Geometría peatonal aproximada sobre eje vial</p>
                )}
                <p>Longitud: {segment.distanceMeters} m</p>
                <p>Ancho: {segment.widthMeters ?? 'Sin datos'}</p>
                <p>Pendiente: {segment.slopePercentage ?? 'Sin datos'}</p>
                <p>Verificacion: {segment.verificationStatus}</p>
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
            <Popup>
              <strong>{destination.name}</strong>
              <p>Categoría: {destination.type}</p>

              {destination.osmNodeId != null && (
                <div className="mt-2 space-y-1">
                  <p>Fuente: OpenStreetMap</p>
                  <p>Acceso asociado de manera aproximada.</p>
                  <p>Entrada accesible pendiente de verificación.</p>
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
    </MapContainer>
  )
}






