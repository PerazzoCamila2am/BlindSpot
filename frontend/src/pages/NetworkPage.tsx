import DataQualityPanel from '../features/network/DataQualityPanel'
import { useState } from 'react'
import NetworkMap from '../components/map/NetworkMap'
import { useUrbanData } from '../hooks/useUrbanData'

export default function NetworkPage() {
  const { network, loading, error } = useUrbanData()

  const [selected, setSelected] = useState<string[]>([])

  function toggleSegment(id: string) {
    setSelected(previous =>
      previous.includes(id)
        ? previous.filter(item => item !== id)
        : [...previous, id]
    )
  }

  if (loading) {
    return <p role="status">Cargando red urbana...</p>
  }

  if (error || !network) {
    return <p role="alert">{error ?? 'Red no disponible.'}</p>
  }

  return (
    <div className="space-y-6">

      <div>
        <h1 className="text-3xl font-bold text-white">
          Red peatonal urbana
        </h1>

        <p className="mt-2 text-slate-400">
          Inspecciona y selecciona conexiones de la infraestructura.
        </p>
      </div>

      <div className="grid gap-6 xl:grid-cols-[2fr_1fr]">
        <div className="h-[620px] overflow-hidden rounded-xl border border-slate-800">
          <NetworkMap
            network={network}
            selectedSegmentIds={selected}
            onSegmentSelect={toggleSegment}
          />
        </div>

        <section className="rounded-xl border border-slate-800 bg-panel p-5">
          <h2 className="text-lg font-semibold text-white">
            Conexiones seleccionadas
          </h2>

          <p className="my-4 text-3xl font-bold text-emerald-400">
            {selected.length}
          </p>

          <button
            onClick={() => setSelected([])}
            disabled={selected.length === 0}
            className="rounded-lg bg-slate-800 px-4 py-2 text-sm"
          >
            Limpiar seleccion
          </button>

          <div className="mt-5 space-y-3">
            {network.segments
              .filter(segment => selected.includes(segment.id))
              .map(segment => (
                <div
                  key={segment.id}
                  className="rounded-lg border border-slate-700 p-3"
                >
                  <p className="font-medium">{segment.type}</p>
                  <p className="text-sm text-slate-400">
                    {segment.distanceMeters} metros
                  </p>
                </div>
              ))}
          </div>
        </section>
      </div>

      <details className="rounded-xl border border-slate-800 bg-panel p-4">
        <summary className="cursor-pointer text-sm text-slate-400">
          Consultar calidad de datos territoriales
        </summary>
        <div className="mt-4">
          <DataQualityPanel network={network} />
        </div>
      </details>

      <section className="overflow-hidden rounded-xl border border-slate-800 bg-panel">
        <h2 className="border-b border-slate-800 p-5 font-semibold">
          Inventario de conexiones
        </h2>

        <div className="overflow-x-auto">
          <table className="w-full text-left text-sm">
            <thead className="bg-slate-950/40 text-slate-400">
              <tr>
                <th className="p-4">Seleccion</th>
                <th className="p-4">Tipo</th>
                <th className="p-4">Longitud</th>
                <th className="p-4">Ancho</th>
                <th className="p-4">Pendiente</th>
                <th className="p-4">Verificacion</th>
              </tr>
            </thead>

            <tbody>
              {network.segments.map(segment => (
                <tr
                  key={segment.id}
                  className="border-t border-slate-800"
                >
                  <td className="p-4">
                    <input
                      type="checkbox"
                      checked={selected.includes(segment.id)}
                      onChange={() => toggleSegment(segment.id)}
                      aria-label={`Seleccionar conexion ${segment.id}`}
                      className="accent-emerald-500"
                    />
                  </td>
                  <td className="p-4">{segment.type}</td>
                  <td className="p-4">{segment.distanceMeters} m</td>
                  <td className="p-4">{segment.widthMeters ?? 'Sin datos'}</td>
                  <td className="p-4">{segment.slopePercentage ?? 'Sin datos'}</td>
                  <td className="p-4">{segment.verificationStatus}</td>
                </tr>
              ))}
            </tbody>
          </table>
        </div>
      </section>
    </div>
  )
}


