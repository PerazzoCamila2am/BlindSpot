import {
  ResponsiveContainer,
  LineChart,
  Line,
  XAxis,
  YAxis,
  CartesianGrid,
  Tooltip,
  Legend
} from 'recharts'

import type {
  DailySimulationResult
} from '../../types/blindspot'

import { formatDate } from '../../utils/dates'

interface Props {
  original: DailySimulationResult[]
  optimized: DailySimulationResult[]
}

export default function OptimizationChart({
  original,
  optimized
}: Props) {
  const optimizedByDate = new Map(
    optimized.map(day => [day.date, day])
  )

  const data = [...original]
    .sort((a, b) => a.date.localeCompare(b.date))
    .map(day => ({
      date: formatDate(day.date),
      original: day.indicator.ari,
      optimized: optimizedByDate.get(day.date)?.indicator.ari ?? null
    }))

  return (
    <section className="rounded-xl border border-slate-800 bg-panel p-5">
      <h2 className="text-lg font-semibold text-white">
        Comparación de accesibilidad
      </h2>

      <p className="mt-2 text-sm text-slate-400">
        Evolución del ARI antes y después de optimizar el cronograma.
      </p>

      <div className="mt-5 h-[350px]">
        <ResponsiveContainer width="100%" height="100%">
          <LineChart data={data}>
            <CartesianGrid
              stroke="#263449"
              strokeDasharray="4 4"
            />

            <XAxis
              dataKey="date"
              stroke="#94a3b8"
              fontSize={11}
            />

            <YAxis
              domain={[0, 100]}
              stroke="#94a3b8"
              unit="%"
            />

            <Tooltip
              contentStyle={{
                backgroundColor: '#111c2e',
                borderColor: '#334155',
                borderRadius: 8
              }}
            />

            <Legend />

            <Line
              type="linear"
              dataKey="original"
              name="Cronograma original"
              stroke="#fb923c"
              strokeWidth={3}
              strokeDasharray="6 4"
              connectNulls={false}
            />

            <Line
              type="linear"
              dataKey="optimized"
              name="Cronograma optimizado"
              stroke="#34d399"
              strokeWidth={3}
              connectNulls={false}
            />
          </LineChart>
        </ResponsiveContainer>
      </div>
    </section>
  )
}
