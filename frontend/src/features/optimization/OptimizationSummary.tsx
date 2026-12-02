import {
  TrendingDown,
  Accessibility,
  ShieldCheck,
  CalendarCheck
} from 'lucide-react'

import MetricCard from '../../components/dashboard/MetricCard'
import type { OptimizationResponse } from '../../types/blindspot'

export default function OptimizationSummary({
  result
}: {
  result: OptimizationResponse
}) {
  const before = result.originalMetrics
  const after = result.optimizedMetrics

  if (!after) return null

  const improvement =
    result.improvementPercentage === null
      ? 'N/A'
      : `${result.improvementPercentage}%`

  const rescheduled = result.interventions.filter(
    work => work.originalStartDate !== work.optimizedStartDate
  ).length

  return (
    <section className="space-y-5">
      {result.originalSimulation.analysisMode === 'Exploratory' && (
        <p role="status" className="rounded-xl border border-amber-500/30 bg-amber-500/10 p-4 text-sm text-amber-300">
          Optimización exploratoria: la propuesta requiere verificación de la infraestructura física.
        </p>
      )}
      <div className="rounded-2xl border border-emerald-500/30 bg-emerald-500/5 p-6">
        <div className="flex flex-wrap items-center justify-between gap-5">
          <div>
            <div className="flex items-center gap-2 text-emerald-400">
              <ShieldCheck size={24} />

              <span className="font-semibold">
                {result.isOptimal
                  ? 'Solución óptima encontrada'
                  : 'Solución factible encontrada'}
              </span>
            </div>

            <h2 className="mt-4 text-4xl font-bold text-white">
              {improvement}
            </h2>

            <p className="mt-2 text-slate-400">
              Reducción del costo ponderado de accesibilidad
            </p>
          </div>

          <div className="rounded-xl bg-slate-950/50 p-5">
            <p className="text-xs uppercase tracking-widest text-slate-400">
              Función objetivo
            </p>

            <div className="mt-3 flex items-center gap-4">
              <span className="text-2xl font-bold text-orange-400">
                {before.weightedCost}
              </span>

              <TrendingDown className="text-emerald-400" />

              <span className="text-2xl font-bold text-emerald-400">
                {after.weightedCost}
              </span>
            </div>
          </div>
        </div>

        {before.weightedCost === 0 && (
          <p className="mt-4 text-sm text-slate-400">
            El escenario original no presenta pérdidas de conectividad
            según la función objetivo.
          </p>
        )}
      </div>

      <div className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <MetricCard
          title="Pares-día recuperados"
          value={before.lostPairDays - after.lostPairDays}
          description="Reducción de pérdida acumulada"
          icon={<Accessibility size={20} />}
        />

        <MetricCard
          title="Pares-día esenciales"
          value={
            before.essentialLostPairDays -
            after.essentialLostPairDays
          }
          description="Pérdida esencial evitada"
          icon={<ShieldCheck size={20} />}
        />

        <MetricCard
          title="Obras reprogramadas"
          value={rescheduled}
          description="Intervenciones con nuevas fechas"
          icon={<CalendarCheck size={20} />}
        />

        <MetricCard
          title="Obras conservadas"
          value={result.interventions.length}
          description="Todas las intervenciones originales"
          icon={<CalendarCheck size={20} />}
        />
      </div>
    </section>
  )
}

