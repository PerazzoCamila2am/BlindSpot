export type AnalysisMode = 'Verified' | 'Exploratory'

interface Props {
  mode: AnalysisMode
  onChange: (mode: AnalysisMode) => void
  disabled?: boolean
}

export default function AnalysisModeSelector({
  mode,
  onChange,
  disabled = false
}: Props) {
  return (
    <section className="space-y-3">
      <label className="block space-y-2">
        <span className="text-sm font-medium">
          Modalidad de análisis
        </span>

        <select
          value={mode}
          disabled={disabled}
          onChange={e => onChange(e.target.value as AnalysisMode)}
          className="w-full rounded-lg border border-slate-700 bg-slate-950 p-3"
        >
          <option value="Verified">Accesibilidad verificada</option>
          <option value="Exploratory">Planificación con valores de referencia</option>
        </select>
      </label>


    </section>
  )
}
