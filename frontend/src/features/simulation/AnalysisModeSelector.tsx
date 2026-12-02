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
          <option value="Exploratory">Conectividad exploratoria</option>
        </select>
      </label>

      {mode === 'Exploratory' && (
        <div className="rounded-lg border border-amber-500/30 bg-amber-500/10 p-4 text-sm text-amber-300">
          Este análisis admite conexiones con información incompleta.
          Sus resultados son hipótesis de planificación y no garantizan
          recorridos físicamente accesibles.
        </div>
      )}
    </section>
  )
}
