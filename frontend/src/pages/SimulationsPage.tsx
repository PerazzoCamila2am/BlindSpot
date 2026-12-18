import OriginSelector from '../features/simulation/OriginSelector'
import AnalysisModeSelector from '../features/simulation/AnalysisModeSelector'
import type { AnalysisMode } from '../features/simulation/AnalysisModeSelector'

import { useState } from 'react'
import { useSearchParams } from 'react-router-dom'
import { Play, LoaderCircle } from 'lucide-react'

import { useUrbanData } from '../hooks/useUrbanData'
import { blindspotApi } from '../services/api'
import SimulationResults from '../features/simulation/SimulationResults'

import type {
  Scenario,
  SimulationResult
} from '../types/blindspot'

export default function SimulationsPage() {
  const { network, profiles, scenarios, loading, error } = useUrbanData()

  const [searchParams] = useSearchParams()

  const [scenarioId, setScenarioId] = useState(
    searchParams.get('scenario') ?? ''
  )

  const [profileIds, setProfileIds] = useState<string[] | null>(null)

  const [originIds, setOriginIds] = useState<string[]>([])
  const [analysisMode, setAnalysisMode] = useState<AnalysisMode>('Exploratory')

  const [running, setRunning] = useState(false)
  const [message, setMessage] = useState('')

  const [result, setResult] = useState<SimulationResult | null>(null)
  const [resultScenario, setResultScenario] = useState<Scenario | null>(null)

  const availableScenarios = scenarios.filter(
    scenario => scenario.zoneId === network?.zone.id
  )

  const selectedProfiles = profileIds ?? profiles.map(profile => profile.id)

  function toggleProfile(id: string) {
    setProfileIds(
      selectedProfiles.includes(id)
        ? selectedProfiles.filter(item => item !== id)
        : [...selectedProfiles, id]
    )
  }

  async function simulate() {
    if (!network) return

    const scenario = availableScenarios.find(item => item.id === scenarioId)

    if (!scenario || selectedProfiles.length === 0) {
      setMessage('Seleccioná un escenario y al menos un perfil.')
      return
    }

    if (originIds.length === 0 || originIds.length > 50) {
      setMessage('Seleccioná entre 1 y 50 nodos de origen.')
      return
    }

    setMessage('')
    setRunning(true)
    setResult(null)

    try {
      const data = await blindspotApi.simulateScenario(
        scenarioId,
        selectedProfiles,
        originIds,
        analysisMode
      )

      setResult(data)
      setResultScenario(scenario)

    } catch {
      setMessage('No se pudo ejecutar la simulación.')
    } finally {
      setRunning(false)
    }
  }

  if (loading) {
    return <p role="status">Cargando simulaciones...</p>
  }

  if (error || !network) {
    return <p role="alert">{error ?? 'Red no disponible.'}</p>
  }

  return (
    <div className="space-y-6">
      <header>
        <h1 className="text-3xl font-bold text-white">
          Simulación de accesibilidad
        </h1>

        <p className="mt-2 text-slate-400">
          Anticipá las consecuencias de las obras antes de ejecutarlas.
        </p>
      </header>

      <section className="space-y-5 rounded-xl border border-slate-800 bg-panel p-6">
        <label className="block space-y-2">
          <span className="text-sm">Escenario urbano</span>

          <select
            value={scenarioId}
            disabled={running}
            onChange={e => setScenarioId(e.target.value)}
            className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3"
          >
            <option value="">Seleccionar escenario</option>

            {availableScenarios.map(scenario => (
              <option key={scenario.id} value={scenario.id}>
                {scenario.name}
              </option>
            ))}
          </select>
        </label>

        <OriginSelector
          network={network}
          selected={originIds}
          onChange={setOriginIds}
          disabled={running}
        />

        <AnalysisModeSelector
          mode={analysisMode}
          onChange={setAnalysisMode}
          disabled={running}
        />

        <fieldset>
          <legend className="mb-3 text-sm">
            Perfiles de movilidad
          </legend>

          <div className="grid gap-3 md:grid-cols-3">
            {profiles.map(profile => (
              <label
                key={profile.id}
                className="flex items-center gap-3 rounded-lg border border-slate-700 p-4"
              >
                <input
                  type="checkbox"
                  disabled={running}
                  checked={selectedProfiles.includes(profile.id)}
                  onChange={() => toggleProfile(profile.id)}
                  className="accent-emerald-500"
                />

                {profile.name}
              </label>
            ))}
          </div>
        </fieldset>

        <p className="text-sm text-slate-400">
          Se analizarán {originIds.length} nodos de origen
          y {network.destinations.length} destinos.
        </p>

        {message && (
          <p role="alert" className="text-red-400">{message}</p>
        )}

        <button
          disabled={running || !scenarioId || selectedProfiles.length === 0}
          onClick={() => void simulate()}
          className="flex items-center gap-2 rounded-lg bg-emerald-500 px-6 py-3 font-semibold text-slate-950"
        >
          {running
            ? <LoaderCircle className="animate-spin" size={20} />
            : <Play size={20} />}

          {running ? 'Simulando...' : 'Ejecutar simulación'}
        </button>
      </section>

      {result && resultScenario && (
        <SimulationResults
          result={result}
          scenario={resultScenario}
          network={network}
        />
      )}
    </div>
  )
}
