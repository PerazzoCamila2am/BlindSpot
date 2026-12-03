import { useNavigate } from 'react-router-dom'
import { useEffect, useState } from 'react'
import { blindspotApi } from '../../services/api'
import type { Zone } from '../../types/blindspot'
import { MapPin } from 'lucide-react'

export default function ZoneSelector() {
  const navigate = useNavigate()
  const [zones, setZones] = useState<Zone[]>([])
  const [error, setError] = useState(false)

  useEffect(() => {
    let active = true

    blindspotApi.getZones()
      .then(data => {
        if (active) setZones(data)
      })
      .catch(() => {
        if (active) setError(true)
      })

    return () => {
      active = false
    }
  }, [])

  const savedId = localStorage.getItem('blindspot-zone')

  const selectedId = zones.some(zone => zone.id === savedId)
    ? savedId!
    : (zones.find(zone => zone.name === 'Rosario Centro - OpenStreetMap V2') ?? zones.find(zone => zone.name.includes('OpenStreetMap')))?.id
      ?? zones[0]?.id
      ?? ''

  if (error) {
    return <span role="alert">Zonas no disponibles</span>
  }

  return (
    <label className="flex items-center gap-2">
      <MapPin size={18} className="text-emerald-400" />

      <select
        aria-label="Zona urbana"
        value={selectedId}
        onChange={event => {
          localStorage.setItem(
            'blindspot-zone',
            event.target.value
          )

          window.dispatchEvent(new Event('blindspot-zone-changed'))
          navigate('/')
        }}
        className="rounded-lg border border-slate-700 bg-slate-950 px-3 py-2 text-sm text-white"
      >
        {zones.map(zone => (
          <option key={zone.id} value={zone.id}>
            {zone.name}
          </option>
        ))}
      </select>
    </label>
  )
}


