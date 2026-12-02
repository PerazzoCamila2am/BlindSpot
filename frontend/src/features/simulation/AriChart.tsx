import {
  ResponsiveContainer,
  LineChart,
  Line,
  XAxis,
  YAxis,
  Tooltip,
  CartesianGrid
} from 'recharts'

import type { DailySimulationResult } from '../../types/blindspot'
import { formatDate } from '../../utils/dates'

interface Props {
  days: DailySimulationResult[]
}

export default function AriChart({ days }: Props) {
  const data = days.map(day => ({
    date: formatDate(day.date),
    ari: day.indicator.ari,
    essential: day.essentialDestinationIndicator.ari
  }))

  return (
    <section className="rounded-xl border border-slate-800 bg-panel p-5">
      <h2 className="font-semibold text-white">
        Evolución de la accesibilidad
      </h2>

      <p className="mt-1 text-sm text-slate-400">
        Porcentaje de conectividad original conservada.
      </p>

      <div className="mt-5 h-[320px]">
        <ResponsiveContainer width="100%" height="100%">
          <LineChart data={data}>
            <CartesianGrid stroke="#263449" strokeDasharray="4 4" />

            <XAxis dataKey="date" stroke="#94a3b8" fontSize={11} />

            <YAxis domain={[0, 100]} stroke="#94a3b8" unit="%" />

            <Tooltip
              contentStyle={{
                backgroundColor: '#111c2e',
                borderColor: '#334155',
                borderRadius: 8,
                color: '#ffffff'
              }}
            />

            <Line
              type="linear"
              dataKey="ari"
              name="ARI general"
              stroke="#34d399"
              strokeWidth={3}
              connectNulls={false}
              dot={{ r: 4 }}
            />

            <Line
              type="linear"
              dataKey="essential"
              name="ARI destinos esenciales"
              stroke="#a78bfa"
              strokeWidth={2}
              strokeDasharray="6 4"
              connectNulls={false}
              dot={{ r: 3 }}
            />
          </LineChart>
        </ResponsiveContainer>
      </div>

      <div className="flex flex-wrap gap-5 text-sm">
        <span className="text-emerald-400">● ARI general</span>
        <span className="text-violet-400">◆ Destinos esenciales</span>
      </div>
    </section>
  )
}
