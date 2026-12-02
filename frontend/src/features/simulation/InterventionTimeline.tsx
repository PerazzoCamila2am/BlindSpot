import type { Scenario } from '../../types/blindspot'
import { daysBetween, formatDate } from '../../utils/dates'

export default function InterventionTimeline({
  scenario
}: {
  scenario: Scenario
}) {
  const horizon = daysBetween(
    scenario.startDate,
    scenario.endDate
  )

  if (horizon <= 0) return null

  return (
    <section className="rounded-xl border border-slate-800 bg-panel p-5">
      <h2 className="font-semibold text-white">
        Cronograma de intervenciones
      </h2>

      <div className="mt-5 flex justify-between text-xs text-slate-400">
        <span>{formatDate(scenario.startDate)}</span>
        <span>{formatDate(scenario.endDate)}</span>
      </div>

      <div className="mt-4 space-y-5">
        {scenario.interventions.map(work => {
          const offset = daysBetween(
            scenario.startDate,
            work.startDate
          )

          const left = offset / horizon * 100
          const width = work.durationDays / horizon * 100

          return (
            <div key={work.id}>
              <div className="mb-2 flex flex-wrap justify-between gap-2 text-sm">
                <span>{work.name}</span>

                <span className="text-slate-400">
                  {formatDate(work.startDate)} · {work.durationDays} días
                </span>
              </div>

              <div className="relative h-7 overflow-hidden rounded-md bg-slate-900">
                <div
                  className="absolute h-full rounded-md bg-orange-500/80"
                  style={{
                    left: `${left}%`,
                    width: `${width}%`
                  }}
                  title={`${work.name}: ${work.durationDays} días`}
                />
              </div>
            </div>
          )
        })}
      </div>
    </section>
  )
}
