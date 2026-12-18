import OriginSelector from '../features/simulation/OriginSelector'
import AnalysisModeSelector from '../features/simulation/AnalysisModeSelector'
import type { AnalysisMode } from '../features/simulation/AnalysisModeSelector'

import { useState } from 'react'
import { isAxiosError } from 'axios'
import {
  BrainCircuit,
  LoaderCircle,
  ShieldCheck,
  AlertTriangle
} from 'lucide-react'

import { useUrbanData } from '../hooks/useUrbanData'
import { blindspotApi } from '../services/api'

import OptimizationSummary from '../features/optimization/OptimizationSummary'
import ScheduleComparison from '../features/optimization/ScheduleComparison'
import TerritorialComparison from '../features/optimization/TerritorialComparison'

import type {
  OptimizationResponse,
  Scenario
} from '../types/blindspot'

export default function OptimizationPage() {
  const {
    network,
    profiles,
    scenarios,
    loading,
    error
  } = useUrbanData()

  const [scenarioId, setScenarioId] = useState('')
  const [profileIds, setProfileIds] = useState<string[] | null>(null)
  const [timeLimit, setTimeLimit] = useState(15)

  const [originIds, setOriginIds] = useState<string[]>([])
  const [analysisMode, setAnalysisMode] = useState<AnalysisMode>('Exploratory')

  const [running, setRunning] = useState(false)
  const [message, setMessage] = useState('')

  const [result, setResult] =
    useState<OptimizationResponse | null>(null)

  const [resultScenario, setResultScenario] =
    useState<Scenario | null>(null)

  const selectedProfiles =
    profileIds ?? profiles.map(profile => profile.id)

  const availableScenarios = scenarios.filter(
    scenario => scenario.zoneId === network?.zone.id
  )

  const selectedScenario = availableScenarios.find(
    scenario => scenario.id === scenarioId
  )

  function toggleProfile(id: string) {
    setProfileIds(
      selectedProfiles.includes(id)
        ? selectedProfiles.filter(item => item !== id)
        : [...selectedProfiles, id]
    )

    setResult(null)
  }

  async function optimize() {
    if (!network || !selectedScenario) return

    setMessage('')
    setResult(null)

    if (
      selectedScenario.interventions.length < 1 ||
      selectedScenario.interventions.length > 8
    ) {
      setMessage('El optimizador admite entre 1 y 8 intervenciones.')
      return
    }

    if (originIds.length === 0 || originIds.length > 50) {
      setMessage('Seleccioná entre 1 y 50 nodos de origen.')
      return
    }

    if (selectedProfiles.length === 0) {
      setMessage('Seleccioná al menos un perfil.')
      return
    }

    setRunning(true)

    try {
      const response = await blindspotApi.optimizeScenario(
        selectedScenario.id,
        selectedProfiles,
        originIds,
        timeLimit,
        analysisMode
      )

      setResultScenario(selectedScenario)
      setResult(response)

    } catch (err) {
      if (isAxiosError(err)) {
        setMessage(
          err.response?.data?.detail ??
          err.response?.data?.title ??
          'No se pudo ejecutar la optimización.'
        )
      } else {
        setMessage('Ocurrió un error inesperado.')
      }
    } finally {
      setRunning(false)
    }
  }

  if (loading) {
    return <p role="status">Cargando optimizador...</p>
  }

  if (error || !network) {
    return <p role="alert">{error ?? 'Red no disponible.'}</p>
  }

  return (
    <div className="space-y-6">
      <header>
        <div className="flex items-center gap-2 text-emerald-400">
          <BrainCircuit size={22} />
          Optimización matemática
        </div>

        <h1 className="mt-3 text-3xl font-bold text-white">
          Planificación inteligente
        </h1>

        <p className="mt-3 text-slate-400">
          Reorganiza las fechas de las intervenciones para minimizar
          la pérdida acumulada de accesibilidad urbana.
        </p>
      </header>

      <section className="space-y-5 rounded-xl border border-slate-800 bg-panel p-6">
        <div className="rounded-lg border border-emerald-500/20 bg-emerald-500/5 p-4">
          <p className="flex items-center gap-2 font-medium text-emerald-400">
            <ShieldCheck size={20} />
            Motor de optimización CP-SAT
          </p>

          <p className="mt-2 text-sm text-slate-400">
            Conserva las obras, sus duraciones y sus tramos afectados.
            Busca minimizar las pérdidas de conectividad, priorizando
            destinos esenciales.
          </p>
        </div>

        <label className="block space-y-2">
          <span className="text-sm">Escenario urbano</span>

          <select
            value={scenarioId}
            disabled={running}
            onChange={e => {
              setScenarioId(e.target.value)
              setResult(null)
            }}
            className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3"
          >
            <option value="">Seleccionar escenario</option>

            {availableScenarios.map(scenario => (
              <option
                key={scenario.id}
                value={scenario.id}
              >
                {scenario.name}
                {' '}({scenario.interventions.length} obras)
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
            Perfiles considerados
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

        <label className="block space-y-2">
          <span className="text-sm text-slate-400">
            Límite de búsqueda CP-SAT: {timeLimit} segundos
          </span>

          <input
            type="range"
            min={5}
            max={30}
            step={5}
            value={timeLimit}
            disabled={running}
            onChange={e => setTimeLimit(Number(e.target.value))}
            className="w-full accent-emerald-500"
          />
        </label>

        <p className="text-xs text-slate-400">
          El tiempo de preparación del modelo y la verificación de
          resultados se agregan al límite de búsqueda.
        </p>

        {message && (
          <p role="alert" className="text-red-400">
            {message}
          </p>
        )}

        <button
          disabled={
            running ||
            !scenarioId ||
            selectedProfiles.length === 0
          }
          onClick={() => void optimize()}
          className="flex items-center gap-3 rounded-lg bg-emerald-500 px-6 py-3 font-semibold text-slate-950"
        >
          {running
            ? <LoaderCircle className="animate-spin" size={22} />
            : <BrainCircuit size={22} />}

          {running
            ? 'Analizando combinaciones...'
            : 'Optimizar cronograma'}
        </button>
      </section>

      {running && (
        <p
          role="status"
          className="rounded-xl border border-slate-800 bg-panel p-5 text-slate-300"
        >
          Evaluando el impacto de las combinaciones de obras,
          buscando un cronograma alternativo y verificando resultados.
        </p>
      )}

      {result && !result.isFeasible && (
        <section role="alert" className="rounded-xl border border-amber-500/30 bg-amber-500/5 p-6">
          <AlertTriangle className="mb-3 text-amber-400" />

          <h2 className="font-semibold">
            No se encontró una propuesta utilizable
          </h2>

          <p className="mt-2 text-sm text-slate-400">
            Estado del solver: {result.status}
          </p>

          <p className="mt-2 text-sm text-slate-400">
            El cronograma original permanece sin modificaciones.
          </p>
        </section>
      )}

      {result?.isFeasible && resultScenario && (
        <>
          <OptimizationSummary result={result} />

          <ScheduleComparison
            scenario={resultScenario}
            interventions={result.interventions}
          />

          <TerritorialComparison
            network={network}
            result={result}
          />

          <div className="rounded-xl border border-slate-700 p-5 text-sm text-slate-400">
            La planificación propuesta requiere evaluación municipal.
            No modifica automáticamente el escenario original.
            Los resultados dependen de la calidad de los datos.
          </div>
        </>
      )}
    </div>
  )
}
