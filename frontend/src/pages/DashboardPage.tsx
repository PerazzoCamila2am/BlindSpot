import {
  Network,
  Route,
  MapPin,
  Accessibility,
  AlertTriangle,
  LoaderCircle,
  Construction
} from 'lucide-react'

import MetricCard from '../components/dashboard/MetricCard'
import NetworkMap from '../components/map/NetworkMap'
import { useUrbanData } from '../hooks/useUrbanData'

export default function DashboardPage() {
  const { network, profiles, scenarios, loading, error } = useUrbanData()

  if (loading) {
    return (
      <div role="status" className="flex min-h-96 items-center justify-center gap-3 text-slate-400">
        <LoaderCircle className="animate-spin" />
        Cargando informacion urbana...
      </div>
    )
  }

  if (error || !network) {
    return (
      <div role="alert" className="rounded-xl border border-red-500/30 bg-red-500/10 p-6 text-red-300">
        <AlertTriangle className="mb-3" />
        {error ?? 'No hay datos disponibles.'}
      </div>
    )
  }

  return (
    <div className="space-y-6">
      <section>
        <p className="text-sm font-medium text-emerald-400">
          Inteligencia territorial
        </p>

        <h1 className="mt-2 text-3xl font-bold text-white">
          Panel de control urbano
        </h1>

        <p className="mt-2 text-slate-400">
          Analiza la infraestructura peatonal y anticipa el impacto
          de las intervenciones urbanas.
        </p>
      </section>

      <div className="rounded-lg border border-amber-500/20 bg-amber-500/5 px-4 py-3 text-sm text-amber-300">
        {network.zone.name.includes('OpenStreetMap') ? 'Cartografía OpenStreetMap y datos municipales. Modelo de planificación urbana.' : 'Entorno de demostración: la red contiene datos sintéticos.'}
      </div>

      <section className="grid gap-4 sm:grid-cols-2 xl:grid-cols-4">
        <MetricCard
          title="Nodos urbanos"
          value={network.nodes.length}
          description="Puntos de conexion peatonal"
          icon={<Network size={20} />}
        />

        <MetricCard
          title="Conexiones"
          value={network.segments.length}
          description="Veredas, cruces y senderos"
          icon={<Route size={20} />}
        />

        <MetricCard
          title="Destinos"
          value={network.destinations.length}
          description="Establecimientos analizados"
          icon={<MapPin size={20} />}
        />

        <MetricCard
          title="Perfiles"
          value={profiles.length}
          description="Modelos de movilidad"
          icon={<Accessibility size={20} />}
        />
      </section>

      <section className="rounded-xl border border-slate-800 bg-panel p-5">
  <h2 className="font-semibold text-white">Cobertura de datos de accesibilidad</h2>

  <div className="mt-4 grid gap-4 sm:grid-cols-2 xl:grid-cols-3">
    {[
      { label: 'Ancho', count: network.segments.filter(s => s.widthMeters != null).length },
      { label: 'Pendiente', count: network.segments.filter(s => s.slopePercentage != null).length },
      { label: 'Escalones', count: network.segments.filter(s => s.stepCount != null).length },
      { label: 'Rampas o rebajes', count: network.segments.filter(s => s.hasCurbRamp != null).length },
      { label: 'Obstáculos', count: network.segments.filter(s => s.hasObstacle != null).length },
      { label: 'Superficie', count: network.segments.filter(s => s.isSurfaceStable != null).length }
    ].map(item => (
      <div key={item.label}>
        <div className="flex justify-between text-sm text-slate-300">
          <span>{item.label}</span>
          <span>{item.count}/{network.segments.length}</span>
        </div>
        <div className="mt-2 h-2 rounded-full bg-slate-800">
          <div
            className="h-2 rounded-full bg-emerald-500"
            style={{ width: `${network.segments.length ? item.count / network.segments.length * 100 : 0}%` }}
          />
        </div>
      </div>
    ))}
  </div>
</section>

<section className="grid gap-6 xl:grid-cols-[2fr_1fr]">
        <div className="overflow-hidden rounded-xl border border-slate-800 bg-panel">
          <div className="border-b border-slate-800 p-5">
            <h2 className="font-semibold text-white">
              Red peatonal
            </h2>

            <p className="mt-1 text-sm text-slate-400">
              {network.zone.name}
            </p>
          </div>

          <div className="h-[480px]">
            <NetworkMap network={network} />
          </div>


        </div>

        <div className="rounded-xl border border-slate-800 bg-panel p-5">
          <h2 className="flex items-center gap-2 font-semibold text-white">
            <Accessibility size={20} className="text-emerald-400" />
            Perfiles de movilidad
          </h2>

          <div className="mt-5 space-y-3">
            {profiles.map(profile => (
              <div
                key={profile.id}
                className="rounded-lg border border-slate-800 bg-slate-950/30 p-4"
              >
                <p className="font-medium text-white">
                  {profile.name}
                </p>

                <p className="mt-2 text-sm text-slate-400">
                  Ancho minimo: {profile.minimumWidthMeters ?? 'Sin restriccion'}
                </p>

                <p className="text-sm text-slate-400">
                  Pendiente maxima: {profile.maximumSlopePercentage ?? 'Sin restriccion'}
                </p>

                <p className="text-sm text-slate-400">
                  Escalones: {profile.maximumSteps ?? 'Sin restriccion'}
                </p>
              </div>
            ))}
          </div>

          <div className="mt-6 rounded-xl bg-emerald-500/5 p-4">
            <Construction className="mb-2 text-emerald-400" />

            <p className="text-2xl font-bold text-white">
              {scenarios.filter(scenario => scenario.zoneId === network.zone.id).length}
            </p>

            <p className="text-sm text-slate-400">
              Escenarios registrados
            </p>
          </div>
        </div>
      </section>
    </div>
  )
}
