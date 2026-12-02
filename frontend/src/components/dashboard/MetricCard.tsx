import type { ReactNode } from 'react'

interface MetricCardProps {
  title: string
  value: string | number
  description: string
  icon: ReactNode
}

export default function MetricCard({
  title,
  value,
  description,
  icon
}: MetricCardProps) {
  return (
    <article className="rounded-xl border border-slate-800 bg-[#111c2e] p-5">
      <div className="flex items-center justify-between">
        <p className="text-sm font-medium text-slate-400">
          {title}
        </p>

        <div className="rounded-lg bg-emerald-500/10 p-2 text-emerald-400">
          {icon}
        </div>
      </div>

      <p className="mt-4 text-3xl font-bold text-white">
        {value}
      </p>

      <p className="mt-2 text-xs text-slate-500">
        {description}
      </p>
    </article>
  )
}
