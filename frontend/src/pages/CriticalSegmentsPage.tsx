import OriginSelector from '../features/simulation/OriginSelector'
import AnalysisModeSelector from '../features/simulation/AnalysisModeSelector'
import type { AnalysisMode } from '../features/simulation/AnalysisModeSelector'

import { useState } from 'react'
import { AlertTriangle, Radar, LoaderCircle } from 'lucide-react'
import { useUrbanData } from '../hooks/useUrbanData'
import { blindspotApi } from '../services/api'
import NetworkMap from '../components/map/NetworkMap'
import { segmentLabel } from '../utils/labels'

import type { CriticalSegment } from '../types/blindspot'

export default function CriticalSegmentsPage() {
  const { network, profiles, loading, error } = useUrbanData()

  const [profileId, setProfileId] = useState('')
  const [results, setResults] = useState<CriticalSegment[]>([])
  const [originIds, setOriginIds] = useState<string[]>([])
  const [analysisMode, setAnalysisMode] = useState<AnalysisMode>('Exploratory')

  const [running, setRunning] = useState(false)
  const [completed, setCompleted] = useState(false)
  const [message, setMessage] = useState('')
  const [selected, setSelected] = useState<string[]>([])

  const activeProfile = profileId || profiles[0]?.id || ''

  async function analyze() {
    if (!network || !activeProfile) return

    if (originIds.length === 0 || originIds.length > 50) {
      setMessage('Seleccioná entre 1 y 50 orígenes.')
      return
    }

    setRunning(true)
    setMessage('')
    setCompleted(false)
    setSelected([])

    try {
      const response = await blindspotApi.getCriticalSegments(
        network.zone.id,
        [activeProfile],
        originIds,
        analysisMode
      )

      setResults(response)
      setCompleted(true)

    } catch {
      setMessage('No se pudo completar el análisis territorial.')
    } finally {
      setRunning(false)
    }
  }

  if (loading) {
    return <p role="status">Cargando inteligencia territorial...</p>
  }

  if (error || !network) {
    return <p role="alert">{error ?? 'Red no disponible.'}</p>
  }

  const critical = results.filter(item => item.lostPairs > 0)

  return (
    <div className="space-y-6">
      <header>
        <div className="flex items-center gap-2 text-emerald-400">
          <Radar size={24} />
          Inteligencia territorial
        </div>

        <h1 className="mt-3 text-3xl font-bold text-white">
          Detector de puntos críticos
        </h1>

        <p className="mt-3 text-slate-400">
          Identificá las conexiones cuya interrupción puede provocar
          pérdidas de acceso a destinos urbanos.
        </p>
      </header>

      <section className="space-y-4 rounded-xl border border-slate-800 bg-panel p-6">
        <label className="block space-y-2">
          <span className="text-sm">Perfil de movilidad</span>

          <select
            value={activeProfile}
            disabled={running}
            onChange={e => {
              setProfileId(e.target.value)
              setResults([])
              setCompleted(false)
              setSelected([])
            }}
            className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3"
          >
            {profiles.map(profile => (
              <option key={profile.id} value={profile.id}>
                {profile.name}
              </option>
            ))}
          </select>
        </label>

                <OriginSelector
          network={network}
          selected={originIds}
          onChange={ids => {
            setOriginIds(ids)
            setResults([])
            setCompleted(false)
            setSelected([])
          }}
          disabled={running}
        />

        <AnalysisModeSelector
          mode={analysisMode}
          onChange={mode => {
            setAnalysisMode(mode)
            setResults([])
            setCompleted(false)
            setSelected([])
          }}
          disabled={running}
        />
<button disabled={running || !activeProfile || originIds.length === 0}
          onClick={() => void analyze()}
          className="flex items-center gap-3 rounded-lg bg-emerald-500 px-5 py-3 font-semibold text-slate-950"
        >
          {running
            ? <LoaderCircle className="animate-spin" size={20} />
            : <Radar size={20} />}

          {running ? 'Analizando...' : 'Analizar red urbana'}
        </button>

        {message && <p role="alert" className="text-red-400">{message}</p>}
      </section>

      {completed && (
        <div className="grid gap-4 md:grid-cols-3">
          <article className="rounded-xl border border-slate-800 bg-panel p-5">
            <p className="text-sm text-slate-400">Conexiones analizadas</p>
            <p className="mt-3 text-3xl font-bold">{results.length}</p>
          </article>

          <article className="rounded-xl border border-red-500/30 bg-panel p-5">
            <p className="flex items-center gap-2 text-sm text-red-400">
              <AlertTriangle size={16} />
              Conexiones críticas
            </p>

            <p className="mt-3 text-3xl font-bold">{critical.length}</p>
          </article>

          <article className="rounded-xl border border-slate-800 bg-panel p-5">
            <p className="text-sm text-slate-400">
              Conexiones con desvíos adicionales
            </p>

            <p className="mt-3 text-3xl font-bold">
              {results.filter(
                item => item.additionalDistanceMeters > 0
              ).length}
            </p>
          </article>
        </div>
      )}

      <div className="overflow-hidden rounded-xl border border-slate-800 bg-panel">
        <h2 className="p-5 font-semibold">
          Mapa de infraestructura crítica
        </h2>

        <div className="h-[500px]">
          <NetworkMap
            network={network}
            criticalSegmentIds={critical.map(item => item.segmentId)}
            selectedSegmentIds={selected}
          />
        </div>

        <p className="p-4 text-sm text-red-400">
          Rojo: conexión cuyo cierre provoca pérdida de conectividad.
        </p>
      </div>

      {completed && (
        <section className="overflow-hidden rounded-xl border border-slate-800 bg-panel">
          <h2 className="p-5 font-semibold">
            Ranking de impacto
          </h2>

          <div className="overflow-x-auto">
            <table className="w-full text-left text-sm">
              <thead className="bg-slate-950/40 text-slate-400">
                <tr>
                  <th className="p-3">Tramo</th>
                  <th className="p-3">Tipo</th>
                  <th className="p-3">Pares perdidos</th>
                  <th className="p-3">Pares esenciales perdidos</th>
                  <th className="p-3">ARI</th>
                  <th className="p-3">Costo</th>
                  <th className="p-3">Desvío acumulado</th>
                  <th className="p-3">Estado</th>
                </tr>
              </thead>

              <tbody>
                {results.map(item => (
                  <tr
                    key={item.segmentId}
                    className="border-t border-slate-800"
                  >
                    <td className="p-3">
                      <button
                        onClick={() => setSelected([item.segmentId])}
                        aria-pressed={selected.includes(item.segmentId)}
                        className="text-sky-400 underline"
                      >
                        Tramo {network.segments.findIndex(
                          segment => segment.id === item.segmentId
                        ) + 1}
                      </button>
                    </td>

                    <td className="p-3">
                      {segmentLabel(item.segmentType)}
                    </td>

                    <td className="p-3">{item.lostPairs}</td>

                    <td className="p-3">{item.essentialLostPairs}</td>

                    <td className="p-3">
                      {item.ari === null ? 'N/A' : `${item.ari}%`}
                    </td>

                    <td className="p-3">{item.weightedCost}</td>

                    <td className="p-3">
                      {Math.round(item.additionalDistanceMeters)} m
                    </td>

                    <td className="p-3">
                      {item.baselineReachablePairs === 0
                        ? <span className="text-slate-400">Sin línea base</span>
                        : item.lostPairs > 0
                          ? <span className="text-red-400">Crítico</span>
                          : <span className="text-emerald-400">Sin pérdida</span>}
                    </td>
                  </tr>
                ))}
              </tbody>
            </table>
          </div>

          {results.length === 0 && (
            <p className="p-5 text-slate-400">
              No se encontraron conexiones evaluables para este perfil.
            </p>
          )}
        </section>
      )}

      <p className="text-xs text-slate-400">
        El análisis considera cierres individuales y conectividad
        de la red modelada. No certifica la seguridad de los recorridos.
      </p>
    </div>
  )
}
