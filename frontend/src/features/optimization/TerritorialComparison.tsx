import { useState } from 'react'

import NetworkMap from '../../components/map/NetworkMap'
import OptimizationChart from './OptimizationChart'
import { formatDate } from '../../utils/dates'

import type {
  UrbanNetwork,
  OptimizationResponse
} from '../../types/blindspot'

interface Props {
  network: UrbanNetwork
  result: OptimizationResponse
}

export default function TerritorialComparison({
  network,
  result
}: Props) {
  const profiles = Array.from(
    new Map(
      result.originalSimulation.days.map(day => [
        day.profileId,
        day.profileName
      ])
    ).entries()
  )

  const [profileId, setProfileId] = useState(
    profiles[0]?.[0] ?? ''
  )

  function worstDayIndex(id: string) {
    const days = result.originalSimulation.days
      .filter(day => day.profileId === id)
      .sort((a, b) => a.date.localeCompare(b.date))

    return days.reduce((worst, day, index) =>
      day.indicator.lostPairs > (days[worst]?.indicator.lostPairs ?? 0)
        ? index : worst, 0)
  }

  const [dayIndex, setDayIndex] = useState(() => worstDayIndex(profiles[0]?.[0] ?? ''))

  const original = result.originalSimulation.days
    .filter(day => day.profileId === profileId)
    .sort((a, b) => a.date.localeCompare(b.date))

  const optimized = (result.optimizedSimulation?.days ?? [])
    .filter(day => day.profileId === profileId)
    .sort((a, b) => a.date.localeCompare(b.date))

  const before = original[dayIndex]

  const after = optimized.find(
    day => day.date === before?.date
  )

  if (!before || !after) return null

  function formatAri(value: number | null) {
    return value === null ? 'N/A' : `${value}%`
  }

  return (
    <div className="space-y-6">
      <section className="grid gap-5 rounded-xl border border-slate-800 bg-panel p-5 md:grid-cols-2">
        <label className="space-y-2">
          <span className="text-sm text-slate-400">
            Perfil de movilidad
          </span>

          <select
            value={profileId}
            onChange={e => {
              setProfileId(e.target.value)
              setDayIndex(worstDayIndex(e.target.value))
            }}
            className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3"
          >
            {profiles.map(([id, name]) => (
              <option key={id} value={id}>
                {name}
              </option>
            ))}
          </select>
        </label>

        <label className="space-y-2">
          <span className="text-sm text-slate-400">
            Fecha: {formatDate(before.date)}
          </span>

          <input
            type="range"
            min={0}
            max={original.length - 1}
            value={dayIndex}
            onChange={e => setDayIndex(Number(e.target.value))}
            className="w-full accent-emerald-500"
          />
        </label>
      </section>

      <OptimizationChart
        original={original}
        optimized={optimized}
      />

      <section className="grid gap-5 xl:grid-cols-2">
        <article className="overflow-hidden rounded-xl border border-orange-500/30 bg-panel">
          <div className="space-y-3 p-5">
            <h2 className="font-semibold text-orange-400">
              Cronograma original
            </h2>

            <div className="text-3xl font-bold">
              ARI: {formatAri(before.indicator.ari)}
            </div>

            <p className="text-sm text-slate-400">
              {before.indicator.lostPairs} pares perdidos ·
              {' '}{before.blockedSegmentIds.length} tramos cerrados
            </p>
          </div>

          <div className="h-[380px]">
            <NetworkMap
              network={network}
              blockedSegmentIds={before.blockedSegmentIds}
            />
          </div>
        </article>

        <article className="overflow-hidden rounded-xl border border-emerald-500/30 bg-panel">
          <div className="space-y-3 p-5">
            <h2 className="font-semibold text-emerald-400">
              Cronograma optimizado
            </h2>

            <div className="text-3xl font-bold">
              ARI: {formatAri(after.indicator.ari)}
            </div>

            <p className="text-sm text-slate-400">
              {after.indicator.lostPairs} pares perdidos ·
              {' '}{after.blockedSegmentIds.length} tramos cerrados
            </p>
          </div>

          <div className="h-[380px]">
            <NetworkMap
              network={network}
              blockedSegmentIds={after.blockedSegmentIds}
            />
          </div>
        </article>
      </section>

      <section className="overflow-x-auto rounded-xl border border-slate-800 bg-panel p-5">
        <h2 className="mb-4 font-semibold">
          Comparación diaria
        </h2>

        <table className="w-full text-left text-sm">
          <thead className="text-slate-400">
            <tr>
              <th className="p-3">Fecha</th>
              <th className="p-3">ARI original</th>
              <th className="p-3">ARI optimizado</th>
              <th className="p-3">Pares perdidos antes</th>
              <th className="p-3">Pares perdidos después</th>
            </tr>
          </thead>

          <tbody>
            {original.map(day => {
              const proposed = optimized.find(
                item => item.date === day.date
              )

              return (
                <tr
                  key={day.date}
                  className="border-t border-slate-800"
                >
                  <td className="p-3">{formatDate(day.date)}</td>

                  <td className="p-3">
                    {formatAri(day.indicator.ari)}
                  </td>

                  <td className="p-3">
                    {formatAri(proposed?.indicator.ari ?? null)}
                  </td>

                  <td className="p-3">
                    {day.indicator.lostPairs}
                  </td>

                  <td className="p-3">
                    {proposed?.indicator.lostPairs ?? 'N/A'}
                  </td>
                </tr>
              )
            })}
          </tbody>
        </table>
      </section>

      <p className="text-xs text-slate-400">
        La optimización reduce el impacto acumulado. Algunos días
        individuales pueden presentar mayores pérdidas que el
        cronograma original.
      </p>
    </div>
  )
}
