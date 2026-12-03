import type { UrbanNetwork } from '../../types/blindspot'
import { Database, ShieldCheck } from 'lucide-react'

interface Props {
  network: UrbanNetwork
}

export default function DataQualityPanel({ network }: Props) {
  const segments = network.segments
  const total = segments.length

  const indicators = [
    {
      label: 'Ancho disponible',
      count: segments.filter(s => s.widthMeters != null).length
    },
    {
      label: 'Pendiente disponible',
      count: segments.filter(s => s.slopePercentage != null).length
    },
    {
      label: 'Escalones registrados',
      count: segments.filter(s => s.stepCount != null).length
    },
    {
      label: 'Estabilidad de superficie',
      count: segments.filter(s => s.isSurfaceStable != null).length
    },
    {
      label: 'Información de rampas',
      count: segments.filter(s => s.hasCurbRamp != null).length
    },
    {
      label: 'Información de obstáculos',
      count: segments.filter(s => s.hasObstacle != null).length
    },
    {
      label: 'Verificación registrada',
      count: segments.filter(
        s => s.verificationStatus === 'Verified'
      ).length
    }
  ]

  const estimated = segments.filter(
    s => s.isEstimatedGeometry
  ).length

  return (
    <section className="space-y-5 rounded-xl border border-slate-800 bg-panel p-6">
      <div className="flex items-center gap-3">
        <Database size={22} className="text-emerald-400" />

        <h2 className="text-lg font-semibold">
          Calidad de información territorial
        </h2>
      </div>

      <p className="text-sm text-slate-400">
        Cobertura de atributos disponibles sobre {total} conexiones.
        Estos indicadores no representan porcentajes de accesibilidad.
      </p>

      <div className="grid gap-5 md:grid-cols-2">
        {indicators.map(item => {
          const percentage = total === 0
            ? 0
            : Math.round(item.count / total * 100)

          return (
            <div key={item.label} className="space-y-2">
              <div className="flex justify-between gap-3 text-sm">
                <span>{item.label}</span>

                <span className="text-slate-400">
                  {item.count}/{total} ({percentage}%)
                </span>
              </div>

              <progress
                aria-label={item.label}
                value={item.count}
                max={Math.max(total, 1)}
                className="h-2 w-full accent-emerald-500"
              />
            </div>
          )
        })}
      </div>

      <div className="flex gap-3 rounded-lg border border-amber-500/20 bg-amber-500/5 p-4 text-sm text-amber-300">
        <ShieldCheck size={22} className="shrink-0" />

        <p>
          {estimated} conexiones utilizan geometría aproximada.
          Los datos desconocidos requieren relevamiento antes de
          garantizar la accesibilidad física.
        </p>
      </div>
    </section>
  )
}
