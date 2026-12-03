import { canPlan } from '../services/session'
import { useState } from 'react'
import { useNavigate } from 'react-router-dom'
import {
  Plus,
  Construction,
  Trash2,
  CalendarDays,
  Play,
  LoaderCircle
} from 'lucide-react'

import { useUrbanData } from '../hooks/useUrbanData'
import { blindspotApi } from '../services/api'
import InterventionForm from '../features/scenarios/InterventionForm'
import { today, addDays, daysBetween, formatDate } from '../utils/dates'
import { interventionLabel } from '../utils/labels'

import type {
  Scenario,
  InterventionRequest
} from '../types/blindspot'

const fieldClass =
  'w-full rounded-lg border border-slate-700 bg-slate-950 px-3 py-2 text-white'

export default function ScenariosPage() {
  const { network, scenarios, loading, error } = useUrbanData()

  const navigate = useNavigate()
  const planningAllowed = canPlan()

  const [created, setCreated] = useState<Scenario[]>([])
  const [name, setName] = useState('')
  const [startDate, setStartDate] = useState(today)
  const [endDate, setEndDate] = useState(() => addDays(today(), 7))
  const [interventions, setInterventions] = useState<InterventionRequest[]>([])
  const [showForm, setShowForm] = useState(false)
  const [addingWork, setAddingWork] = useState(false)
  const [saving, setSaving] = useState(false)
  const [message, setMessage] = useState('')

  function validDates() {
    const days = daysBetween(startDate, endDate)
    return Number.isFinite(days) && days >= 1 && days <= 90
  }

  async function saveScenario() {
    setMessage('')

    if (!network || !planningAllowed) return

    if (!name.trim() || !validDates()) {
      setMessage('Ingresá un nombre y un período válido de hasta 90 días.')
      return
    }

    if (interventions.length === 0) {
      setMessage('Agregá al menos una intervención.')
      return
    }

    if (interventions.some(work =>
      work.startDate < startDate ||
      addDays(work.startDate, work.durationDays) > endDate
    )) {
      setMessage('Hay intervenciones fuera del período seleccionado.')
      return
    }

    setSaving(true)

    try {
      const result = await blindspotApi.createScenario({
        zoneId: network.zone.id,
        name: name.trim(),
        startDate,
        endDate,
        interventions
      })

      setCreated(previous => [result, ...previous])
      setShowForm(false)
      setAddingWork(false)
      setName('')
      setInterventions([])

    } catch {
      setMessage('No se pudo guardar el escenario. Verificá los datos.')
    } finally {
      setSaving(false)
    }
  }

  if (loading) return <p role="status">Cargando escenarios...</p>

  if (error || !network) {
    return <p role="alert">{error ?? 'Red no disponible.'}</p>
  }

  const allScenarios = [...created, ...scenarios]
    .filter(item => item.zoneId === network.zone.id)

  return (
    <div className="space-y-6">
      <header className="flex flex-wrap items-center justify-between gap-4">
        <div>
          <h1 className="text-3xl font-bold text-white">
            Escenarios urbanos
          </h1>

          <p className="mt-2 text-slate-400">
            Planificá intervenciones y analizá sus consecuencias.
          </p>
        </div>

        {planningAllowed && (<button
          onClick={() => setShowForm(previous => !previous)}
          className="flex items-center gap-2 rounded-lg bg-emerald-500 px-5 py-3 font-semibold text-slate-950"
        >
          <Plus size={20} />
          {showForm ? 'Cerrar formulario' : 'Nuevo escenario'}
        </button>)}
      </header>

      {planningAllowed && showForm && (
        <section className="space-y-5 rounded-xl border border-slate-800 bg-panel p-6">
          <h2 className="text-xl font-semibold">
            Crear escenario
          </h2>

          <div className="grid gap-4 md:grid-cols-3">
            <label className="space-y-2 text-sm">
              <span>Nombre</span>

              <input
                className={fieldClass}
                value={name}
                maxLength={150}
                onChange={e => setName(e.target.value)}
                placeholder="Plan de obras urbanas"
              />
            </label>

            <label className="space-y-2 text-sm">
              <span>Inicio</span>

              <input
                type="date"
                className={fieldClass}
                value={startDate}
                disabled={addingWork}
                onChange={e => setStartDate(e.target.value)}
              />
            </label>

            <label className="space-y-2 text-sm">
              <span>Fin del período (exclusivo)</span>

              <input
                type="date"
                className={fieldClass}
                value={endDate}
                disabled={addingWork}
                onChange={e => setEndDate(e.target.value)}
              />
            </label>
          </div>

          <div className="flex items-center justify-between">
            <h3 className="font-semibold">
              Intervenciones ({interventions.length})
            </h3>

            <button
              disabled={addingWork || !validDates() || interventions.length >= 20}
              onClick={() => setAddingWork(true)}
              className="flex items-center gap-2 rounded-lg border border-emerald-500/40 px-4 py-2 text-sm text-emerald-400"
            >
              <Plus size={16} />
              Agregar obra
            </button>
          </div>

          {interventions.map((work, index) => (
            <div
              key={index}
              className="flex items-center justify-between rounded-lg border border-slate-700 p-4"
            >
              <div>
                <p className="font-medium">{work.name}</p>

                <p className="text-sm text-slate-400">
                  {interventionLabel(work.type)} · {work.durationDays} días
                </p>

                <p className="text-sm text-slate-400">
                  Inicio: {formatDate(work.startDate)} ·
                  {' '}{work.blockedSegmentIds.length} tramos
                </p>
              </div>

              <button
                aria-label={`Eliminar ${work.name}`}
                onClick={() => setInterventions(previous =>
                  previous.filter((_, position) => position !== index)
                )}
                className="text-red-400"
              >
                <Trash2 size={18} />
              </button>
            </div>
          ))}

          {addingWork && (
            <InterventionForm
              network={network}
              scenarioStart={startDate}
              scenarioEnd={endDate}
              onCancel={() => setAddingWork(false)}
              onAdd={work => {
                setInterventions(previous => [...previous, work])
                setAddingWork(false)
              }}
            />
          )}

          {message && (
            <p role="alert" className="text-red-400">
              {message}
            </p>
          )}

          <button
            disabled={saving || addingWork}
            onClick={() => void saveScenario()}
            className="flex items-center gap-2 rounded-lg bg-emerald-500 px-5 py-3 font-semibold text-slate-950"
          >
            {saving && <LoaderCircle className="animate-spin" size={18} />}
            Guardar escenario
          </button>
        </section>
      )}

      <section className="grid gap-4 lg:grid-cols-2 xl:grid-cols-3">
        {allScenarios.map(scenario => (
          <article
            key={scenario.id}
            className="space-y-4 rounded-xl border border-slate-800 bg-panel p-5"
          >
            <Construction className="text-emerald-400" />

            <h2 className="text-lg font-semibold text-white">
              {scenario.name}
            </h2>

            <div className="flex items-center gap-2 text-sm text-slate-400">
              <CalendarDays size={16} />
              {formatDate(scenario.startDate)} — {formatDate(scenario.endDate)}
            </div>

            <p className="text-sm text-slate-400">
              {scenario.interventions.length} intervenciones
            </p>

            {planningAllowed && (<button
              onClick={() => navigate(`/simulations?scenario=${scenario.id}`)}
              className="flex w-full items-center justify-center gap-2 rounded-lg bg-emerald-500/10 py-3 text-sm font-medium text-emerald-400"
            >
              <Play size={16} />
              Simular escenario
            </button>)}
          </article>
        ))}
      </section>

      {allScenarios.length === 0 && (
        <p className="rounded-xl border border-slate-800 p-8 text-center text-slate-400">
          Todavía no hay escenarios registrados.
        </p>
      )}
    </div>
  )
}

