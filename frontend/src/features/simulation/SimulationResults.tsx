import { useState } from 'react'
import {
  Accessibility,
  Route,
  AlertTriangle,
  Construction
} from 'lucide-react'

import type {
  Scenario,
  SimulationResult,
  UrbanNetwork
} from '../../types/blindspot'

import MetricCard from '../../components/dashboard/MetricCard'
import NetworkMap from '../../components/map/NetworkMap'
import AriChart from './AriChart'
import InterventionTimeline from './InterventionTimeline'
import { formatDate } from '../../utils/dates'

interface Props {
  result: SimulationResult
  scenario: Scenario
  network: UrbanNetwork
}

function percentage(value: number | null) {
  return value === null ? 'N/A' : `${value}%`
}

export default function SimulationResults({
  result,
  scenario,
  network
}: Props) {
  const profiles = Array.from(
    new Map(result.days.map(day => [
      day.profileId,
      day.profileName
    ])).entries()
  )

  const [profileId, setProfileId] = useState(profiles[0]?.[0] ?? '')
  const [dayIndex, setDayIndex] = useState(() =>
    Math.max(0, result.days
      .filter(day => day.profileId === profiles[0]?.[0])
      .sort((a, b) => a.date.localeCompare(b.date))
      .findIndex(day => day.blockedSegmentIds.length > 0))
  )
  const [routeIndex, setRouteIndex] = useState<number | null>(null)

  const days = result.days
    .filter(day => day.profileId === profileId)
    .sort((a, b) => a.date.localeCompare(b.date))

  const day = days[Math.min(dayIndex, days.length - 1)]

  if (!day) {
    return <p>No hay resultados disponibles.</p>
  }

  const route = routeIndex === null
    ? undefined
    : day.routes[routeIndex]

  const affectedDestinations = network.destinations.flatMap(destination => {
    const affected = day.routes
      .map((item, index) => ({ item, index }))
      .filter(({ item }) => item.destinationId === destination.id &&
        (item.isLost || (item.additionalDistanceMeters ?? 0) > 0))
    if (!affected.length) return []
    const lost = affected.filter(({ item }) => item.isLost)
    return [{ destination, affected, lost, representative: lost[0] ?? affected[0] }]
  })

  return (
    <div className="space-y-6">


      <section className="rounded-xl border border-slate-800 bg-panel p-5">
        <div className="grid gap-5 md:grid-cols-2">
          <label className="space-y-2">
            <span className="text-sm text-slate-400">
              Perfil de movilidad
            </span>

            <select
              value={profileId}
              onChange={e => {
                setProfileId(e.target.value)
                setRouteIndex(null)
              }}
              className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3"
            >
              {profiles.map(([id, name]) => (
                <option key={id} value={id}>{name}</option>
              ))}
            </select>
          </label>

          <label className="space-y-2">
            <span className="text-sm text-slate-400">
              Fecha analizada: {formatDate(day.date)}
            </span>

            <input
              aria-label="Fecha de simulación"
              type="range"
              min={0}
              max={days.length - 1}
              value={dayIndex}
              onChange={e => {
                setDayIndex(Number(e.target.value))
                setRouteIndex(null)
              }}
              className="w-full accent-emerald-500"
            />
          </label>
        </div>
      </section>

      <section className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <MetricCard
          title="ARI general"
          value={percentage(day.indicator.ari)}
          description="Conectividad conservada"
          icon={<Accessibility size={20} />}
        />

        <MetricCard
          title="ARI esencial"
          value={percentage(day.essentialDestinationIndicator.ari)}
          description="Acceso a destinos esenciales"
          icon={<Route size={20} />}
        />

        <MetricCard
          title="Pares perdidos"
          value={day.indicator.lostPairs}
          description="Conexiones origen-destino perdidas"
          icon={<AlertTriangle size={20} />}
        />

        <MetricCard
          title="Tramos cerrados"
          value={day.blockedSegmentIds.length}
          description="Conexiones bloqueadas ese día"
          icon={<Construction size={20} />}
        />
      </section>

            <section className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <MetricCard
          title="Pares alcanzables inicialmente"
          value={day.indicator.baselineReachablePairs}
          description="Conectividad antes de las obras"
          icon={<Route size={20} />}
        />

        <MetricCard
          title="Pares conservados"
          value={day.indicator.retainedReachablePairs}
          description="Conectividad durante las obras"
          icon={<Accessibility size={20} />}
        />

        <MetricCard
          title="Recorridos con desvíos"
          value={day.routes.filter(r => (r.additionalDistanceMeters ?? 0) > 0).length}
          description="Rutas que requieren caminar más"
          icon={<AlertTriangle size={20} />}
        />

        <MetricCard
          title="Distancia adicional acumulada"
          value={`${Math.round(day.routes.reduce((total, r) => total + (r.additionalDistanceMeters ?? 0), 0))} m`}
          description="Suma de los desvíos analizados"
          icon={<Route size={20} />}
        />
      </section>

      <AriChart days={days} />

      <InterventionTimeline scenario={scenario} />

      <section className="grid gap-6 xl:grid-cols-[2fr_1fr]">
        <div id="simulation-territory" className="scroll-mt-4 overflow-hidden rounded-xl border border-slate-800 bg-panel">
          <h2 className="p-5 font-semibold">
            Impacto territorial
          </h2>
          {route && (
            <p className="px-5 pb-4 text-sm text-slate-300">
              Nodo {network.nodes.findIndex(node => node.id === route.originNodeId) + 1}
              {' → '}{route.destinationName} · {route.isLost ? 'Sin ruta durante las obras' : 'Recorrido seleccionado'}
            </p>
          )}

          <div className="h-[500px]">
            <NetworkMap
              network={network}
              blockedSegmentIds={day.blockedSegmentIds}
              routeOriginNodeId={route?.originNodeId}
              routeDestinationNodeId={route?.destinationNodeId}
              baselineSegmentIds={route?.baselineRoute.segmentIds ?? []}
              impactedSegmentIds={route?.impactedRoute.segmentIds ?? []}
            />
          </div>

          <div className="flex flex-wrap gap-4 p-4 text-xs">
            <span className="text-orange-400">■ Tramo cerrado</span>
            <span className="text-violet-400">● Ruta original</span>
            <span className="text-emerald-400">◆ Ruta disponible</span>
          </div>
        </div>

        <section className="rounded-xl border border-slate-800 bg-panel p-5">
          <h2 className="font-semibold">
            Destinos afectados ({affectedDestinations.length})
          </h2>

          <div className="mt-4 max-h-[450px] space-y-3 overflow-y-auto">
            {affectedDestinations.map(({ destination, affected, lost, representative }) => (
              <button
                key={destination.id}
                onClick={() => setRouteIndex(representative.index)}
                aria-pressed={route?.destinationId === destination.id}
                className={`w-full rounded-lg border p-4 text-left ${
                  route?.destinationId === destination.id
                    ? 'border-sky-400 bg-sky-500/10'
                    : 'border-slate-700'
                }`}
              >
                <p className="font-medium">{destination.name}</p>
                {destination.isEssential && (
                  <p className="text-xs text-violet-400">Destino esencial</p>
                )}
                {lost.length > 0 && (
                  <p className="mt-2 text-sm text-red-400">
                    {lost.length} orígenes sin acceso
                  </p>
                )}
                {affected.length > lost.length && (
                  <p className="mt-2 text-sm text-orange-400">
                    {affected.length - lost.length} orígenes con desvíos
                  </p>
                )}
                <p className="mt-2 text-xs text-slate-400">Ver un recorrido afectado</p>
              </button>
            ))}
          </div>

          {affectedDestinations.length === 0 && (
            <p className="mt-4 text-sm text-slate-400">
              No se detectaron pérdidas ni desvíos respecto de la red original.
            </p>
          )}
        </section>
      </section>

      <section className="overflow-hidden rounded-xl border border-slate-800 bg-panel">
        <h2 className="p-5 font-semibold">
          Comparación de recorridos
        </h2>

        <div className="overflow-x-auto">
          <table className="w-full text-left text-sm">
            <thead className="bg-slate-950/40 text-slate-400">
              <tr>
                <th className="p-3">Origen</th>
                <th className="p-3">Destino</th>
                <th className="p-3">Antes</th>
                <th className="p-3">Durante</th>
                <th className="p-3">Impacto</th>
                <th className="p-3">Mapa</th>
              </tr>
            </thead>

            <tbody>
              {day.routes.map((item, index) => (
                <tr
                  key={`${item.originNodeId}-${item.destinationId}`}
                  className="border-t border-slate-800"
                >
                  <td className="p-3">
                    Nodo {network.nodes.findIndex(
                      node => node.id === item.originNodeId
                    ) + 1}
                  </td>

                  <td className="p-3">{item.destinationName}</td>

                  <td className="p-3">
                    {item.baselineRoute.distanceMeters === null
                      ? 'Sin ruta'
                      : `${Math.round(item.baselineRoute.distanceMeters)} m`}
                  </td>

                  <td className="p-3">
                    {item.impactedRoute.distanceMeters === null
                      ? 'Sin ruta'
                      : `${Math.round(item.impactedRoute.distanceMeters)} m`}
                  </td>

                  <td className="p-3">
                    {item.isLost
                      ? 'Perdido'
                      : !item.baselineRoute.isReachable
                        ? 'Sin acceso original'
                        : `+${Math.round(item.additionalDistanceMeters ?? 0)} m`}
                  </td>

                  <td className="p-3">
                    <button
                      aria-pressed={routeIndex === index}
                      onClick={() => {
                        setRouteIndex(index)
                        document.getElementById('simulation-territory')?.scrollIntoView({ block: 'start' })
                      }}
                      className="text-emerald-400 underline"
                    >
                      Ver ruta
                    </button>
                  </td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>

      <p className="text-xs text-slate-400">
        ARI mide conectividad conservada, no certificación normativa
        ni porcentaje de población accesible.
      </p>
    </div>
  )
}

