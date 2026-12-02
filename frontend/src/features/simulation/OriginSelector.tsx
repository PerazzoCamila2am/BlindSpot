import type { UrbanNetwork } from '../../types/blindspot'

interface Props {
  network: UrbanNetwork
  selected: string[]
  onChange: (ids: string[]) => void
  disabled?: boolean
}

export default function OriginSelector({
  network,
  selected,
  onChange,
  disabled = false
}: Props) {

  function toggle(id: string) {
    if (selected.includes(id)) {
      onChange(selected.filter(item => item !== id))
    } else if (selected.length < 50) {
      onChange([...selected, id])
    }
  }

  return (
    <section className="space-y-4">
      <h3 className="font-semibold">Orígenes de análisis</h3>

      <p className="text-sm text-slate-400">
        Seleccioná hasta 50 puntos de partida de la red urbana.
      </p>

      <div className="flex flex-wrap gap-3">
        <button
          disabled={disabled}
          type="button"
          onClick={() => {
            const count = Math.min(10, network.nodes.length)

            const sample = Array.from(
              { length: count },
              (_, index) => network.nodes[
                Math.floor(index * network.nodes.length / count)
              ].id
            )

            onChange(sample)
          }}
          className="rounded-lg bg-slate-800 px-4 py-2 text-sm"
        >
          Seleccionar muestra de 10 nodos
        </button>

        <button
          disabled={disabled}
          type="button"
          onClick={() => onChange([])}
          className="rounded-lg bg-slate-800 px-4 py-2 text-sm"
        >
          Limpiar selección
        </button>
      </div>

      <p className="text-sm text-emerald-400">
        {selected.length} / 50 seleccionados
      </p>

      <div className="grid max-h-48 gap-2 overflow-y-auto sm:grid-cols-2 xl:grid-cols-4">
        {network.nodes.map((node, index) => (
          <label
            key={node.id}
            className="flex items-center gap-2 rounded-lg border border-slate-700 p-3 text-sm"
          >
            <input
              type="checkbox"
              checked={selected.includes(node.id)}
              disabled={disabled ||
                (!selected.includes(node.id) && selected.length >= 50)}
              onChange={() => toggle(node.id)}
              className="accent-emerald-500"
            />

            Nodo {index + 1}
          </label>
        ))}
      </div>
    </section>
  )
}
