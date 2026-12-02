import { Settings, Database, ShieldCheck } from 'lucide-react'
import { useUrbanData } from '../hooks/useUrbanData'

export default function SettingsPage() {
  const { profiles, loading, error } = useUrbanData()

  if (loading) return <p role="status">Cargando configuración...</p>
  if (error) return <p role="alert">{error}</p>

  return (
    <div className="space-y-6">
      <header>
        <h1 className="text-3xl font-bold text-white">
          Configuración del sistema
        </h1>

        <p className="mt-2 text-slate-400">
          Parámetros operativos de BlindSpot.
        </p>
      </header>

      <section className="rounded-xl border border-slate-800 bg-panel p-6">
        <Settings className="mb-4 text-emerald-400" />

        <h2 className="font-semibold">
          Límites operativos
        </h2>

        <dl className="mt-5 grid gap-4 md:grid-cols-2">
          <div className="rounded-lg bg-slate-950/40 p-4">
            <dt className="text-sm text-slate-400">
              Horizonte de simulación
            </dt>
            <dd className="mt-2 text-xl font-bold">90 días</dd>
          </div>

          <div className="rounded-lg bg-slate-950/40 p-4">
            <dt className="text-sm text-slate-400">
              Intervenciones por optimización
            </dt>
            <dd className="mt-2 text-xl font-bold">8</dd>
          </div>

          <div className="rounded-lg bg-slate-950/40 p-4">
            <dt className="text-sm text-slate-400">
              Nodos de origen
            </dt>
            <dd className="mt-2 text-xl font-bold">50</dd>
          </div>

          <div className="rounded-lg bg-slate-950/40 p-4">
            <dt className="text-sm text-slate-400">
              Ponderación de destinos esenciales
            </dt>
            <dd className="mt-2 text-xl font-bold">3x</dd>
          </div>
        </dl>
      </section>

      <section className="rounded-xl border border-slate-800 bg-panel p-6">
        <ShieldCheck className="mb-4 text-emerald-400" />

        <h2 className="font-semibold">
          Perfiles de movilidad
        </h2>

        <div className="mt-4 grid gap-4 lg:grid-cols-3">
          {profiles.map(profile => (
            <article
              key={profile.id}
              className="space-y-3 rounded-lg border border-slate-700 p-5"
            >
              <h3 className="font-semibold">{profile.name}</h3>

              <p className="text-sm text-slate-400">
                Ancho mínimo: {
                  profile.minimumWidthMeters === null
                    ? 'Sin límite'
                    : `${profile.minimumWidthMeters} m`
                }
              </p>

              <p className="text-sm text-slate-400">
                Pendiente máxima: {
                  profile.maximumSlopePercentage === null
                    ? 'Sin límite'
                    : `${profile.maximumSlopePercentage}%`
                }
              </p>

              <p className="text-sm text-slate-400">
                Escalones: {profile.maximumSteps ?? 'Sin límite'}
              </p>

              <p className="text-sm text-slate-400">
                Rampa en cruces:
                {' '}{profile.requiresCurbRamp ? 'Requerida' : 'No requerida'}
              </p>
            </article>
          ))}
        </div>
      </section>

      <section className="rounded-xl border border-slate-800 bg-panel p-6">
        <Database className="mb-4 text-emerald-400" />

        <h2 className="font-semibold">
          Información técnica
        </h2>

        <p className="mt-3 text-sm text-slate-400">
          ASP.NET Core · .NET 10 · PostgreSQL · React · CP-SAT
        </p>

        <p className="mt-3 text-sm text-slate-400">
          Entorno MVP. Los parámetros de movilidad son experimentales
          y no constituyen una certificación normativa.
        </p>

        <p className="mt-3 text-xs text-slate-500">
          Esta sección es informativa. Los parámetros operativos
          no pueden modificarse desde la interfaz actual.
        </p>
      </section>
    </div>
  )
}
