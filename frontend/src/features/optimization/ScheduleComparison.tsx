import type {
  Scenario,
  OptimizedIntervention
} from '../../types/blindspot'

import {
  daysBetween,
  formatDate
} from '../../utils/dates'

interface Props {
  scenario: Scenario
  interventions: OptimizedIntervention[]
}

export default function ScheduleComparison({
  scenario,
  interventions
}: Props) {
  const horizon = daysBetween(
    scenario.startDate,
    scenario.endDate
  )

  if (horizon <= 0) return null

  function bar(
    startDate: string,
    duration: number,
    optimized: boolean
  ) {
    const left =
      daysBetween(scenario.startDate, startDate) /
      horizon * 100

    const width = duration / horizon * 100

    return (
      <div className="relative h-7 overflow-hidden rounded bg-slate-950">
        <div
          className={`absolute h-full rounded ${
            optimized ? 'bg-emerald-500' : 'bg-orange-500'
          }`}
          style={{
            left: `${left}%`,
            width: `${width}%`
          }}
          title={`${formatDate(startDate)} — ${duration} días`}
        />
      </div>
    )
  }

  return (
    <section className="rounded-xl border border-slate-800 bg-panel p-5">
      <h2 className="text-lg font-semibold">
        Comparación de cronogramas
      </h2>

      <div className="mt-4 flex flex-wrap gap-5 text-sm">
        <span className="text-orange-400">■ Original</span>
        <span className="text-emerald-400">■ Optimizado</span>
      </div>

      <div className="mt-5 flex justify-between text-xs text-slate-400">
        <span>{formatDate(scenario.startDate)}</span>
        <span>{formatDate(scenario.endDate)}</span>
      </div>

      <div className="mt-6 space-y-7">
        {interventions.map(work => (
          <article
            key={work.interventionId}
            className="space-y-3 border-b border-slate-800 pb-6"
          >
            <div className="flex flex-wrap justify-between gap-2">
              <h3 className="font-medium text-white">
                {work.name}
              </h3>

              <span className="text-sm text-slate-400">
                {work.durationDays} días
              </span>
            </div>

            <div className="text-xs text-slate-400">
              Original: {formatDate(work.originalStartDate)}
            </div>

            {bar(
              work.originalStartDate,
              work.durationDays,
              false
            )}

            <div className="text-xs text-slate-400">
              Propuesta: {formatDate(work.optimizedStartDate)}
            </div>

            {bar(
              work.optimizedStartDate,
              work.durationDays,
              true
            )}
          </article>
        ))}
      </div>

      <p className="mt-4 text-xs text-slate-400">
        Las duraciones y los tramos afectados permanecen sin cambios.
      </p>
    </section>
  )
}
