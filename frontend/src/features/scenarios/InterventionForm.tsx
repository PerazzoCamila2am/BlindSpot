import { useState } from 'react'
import { Plus, X } from 'lucide-react'

import NetworkMap from '../../components/map/NetworkMap'
import { interventionTypes, segmentLabel } from '../../utils/labels'
import { addDays } from '../../utils/dates'

import type {
  UrbanNetwork,
  InterventionRequest
} from '../../types/blindspot'

interface Props {
  network: UrbanNetwork
  scenarioStart: string
  scenarioEnd: string
  onAdd: (intervention: InterventionRequest) => void
  onCancel: () => void
}

const fieldClass =
  'w-full rounded-lg border border-slate-700 bg-slate-950 px-3 py-2 text-white'

export default function InterventionForm({
  network,
  scenarioStart,
  scenarioEnd,
  onAdd,
  onCancel
}: Props) {
  const [name, setName] = useState('')
  const [type, setType] = useState('SidewalkRepair')
  const [startDate, setStartDate] = useState(scenarioStart)
  const [durationDays, setDurationDays] = useState(1)
  const [selected, setSelected] = useState<string[]>([])
  const [error, setError] = useState('')

  function toggleSegment(id: string) {
    setSelected(previous =>
      previous.includes(id)
        ? previous.filter(item => item !== id)
        : [...previous, id]
    )
  }

  function submit() {
    setError('')

    if (!name.trim()) {
      setError('Ingresá un nombre para la intervención.')
      return
    }

    if (!Number.isInteger(durationDays) || durationDays < 1 || durationDays > 90) {
      setError('La duración debe ser de 1 a 90 días.')
      return
    }

    if (selected.length === 0 || selected.length > 200) {
      setError('Seleccioná entre 1 y 200 conexiones afectadas.')
      return
    }

    if (
      !startDate ||
      startDate < scenarioStart ||
      startDate >= scenarioEnd ||
      addDays(startDate, durationDays) > scenarioEnd
    ) {
      setError('La intervención debe estar dentro del período del escenario.')
      return
    }

    onAdd({
      name: name.trim(),
      type,
      startDate,
      durationDays,
      blockedSegmentIds: selected
    })
  }

  return (
    <section className="space-y-5 rounded-xl border border-emerald-500/30 bg-panel p-5">
      <div className="flex items-center justify-between">
        <h2 className="text-lg font-semibold text-white">
          Nueva intervención
        </h2>

        <button
          type="button"
          onClick={onCancel}
          aria-label="Cancelar intervención"
        >
          <X size={20} />
        </button>
      </div>

      <div className="grid gap-4 md:grid-cols-2">
        <label className="space-y-2 text-sm">
          <span>Nombre de la obra</span>
          <input
            className={fieldClass}
            value={name}
            maxLength={150}
            onChange={e => setName(e.target.value)}
            placeholder="Ej. Reparación de vereda"
          />
        </label>

        <label className="space-y-2 text-sm">
          <span>Tipo de intervención</span>
          <select
            className={fieldClass}
            value={type}
            onChange={e => setType(e.target.value)}
          >
            {interventionTypes.map(item => (
              <option key={item.value} value={item.value}>
                {item.label}
              </option>
            ))}
          </select>
        </label>

        <label className="space-y-2 text-sm">
          <span>Fecha de inicio</span>
          <input
            type="date"
            className={fieldClass}
            value={startDate}
            min={scenarioStart}
            max={scenarioEnd}
            onChange={e => setStartDate(e.target.value)}
          />
        </label>

        <label className="space-y-2 text-sm">
          <span>Duración en días</span>
          <input
            type="number"
            min={1}
            max={90}
            className={fieldClass}
            value={durationDays}
            onChange={e => setDurationDays(Number(e.target.value))}
          />
        </label>
      </div>

      <h3 className="font-medium">
        Seleccionar conexiones afectadas
      </h3>

      <p className="text-sm text-slate-400">
        Seleccioná los tramos sobre el mapa o mediante la lista.
      </p>

      <div className="h-[400px] overflow-hidden rounded-lg">
        <NetworkMap
          network={network}
          selectedSegmentIds={selected}
          onSegmentSelect={toggleSegment}
        />
      </div>

      <div className="max-h-56 space-y-2 overflow-y-auto">
        {network.segments.map((segment, index) => (
          <label
            key={segment.id}
            className="flex cursor-pointer items-center gap-3 rounded-lg border border-slate-700 p-3"
          >
            <input
              type="checkbox"
              checked={selected.includes(segment.id)}
              onChange={() => toggleSegment(segment.id)}
              className="accent-emerald-500"
            />

            <span className="text-sm">
              Tramo {index + 1} — {segmentLabel(segment.type)}
              {' '}({segment.distanceMeters} m)
            </span>
          </label>
        ))}
      </div>

      <p className="text-sm text-emerald-400">
        {selected.length} conexiones seleccionadas
      </p>

      {error && (
        <p role="alert" className="text-sm text-red-400">
          {error}
        </p>
      )}

      <button
        type="button"
        onClick={submit}
        className="flex items-center gap-2 rounded-lg bg-emerald-500 px-5 py-3 font-semibold text-slate-950"
      >
        <Plus size={18} />
        Agregar intervención
      </button>
    </section>
  )
}
