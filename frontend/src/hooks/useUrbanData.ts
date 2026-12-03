import { useEffect, useState } from 'react'
import { blindspotApi } from '../services/api'

import type {
  UrbanNetwork,
  MobilityProfile,
  Scenario
} from '../types/blindspot'

export function useUrbanData() {
  const [network, setNetwork] = useState<UrbanNetwork | null>(null)
  const [profiles, setProfiles] = useState<MobilityProfile[]>([])
  const [scenarios, setScenarios] = useState<Scenario[]>([])
  const [loading, setLoading] = useState(true)
  const [error, setError] = useState<string | null>(null)

  useEffect(() => {
    let active = true

    async function load() {
      try {
        const [zones, profileData, scenarioData] = await Promise.all([
          blindspotApi.getZones(),
          blindspotApi.getProfiles(),
          blindspotApi.getScenarios()
        ])

        if (zones.length === 0) {
          throw new Error('No hay zonas urbanas disponibles.')
        }

        const savedId = localStorage.getItem('blindspot-zone')

        const selectedZone =
          zones.find(zone => zone.id === savedId) ??
          (zones.find(zone => zone.name === 'Rosario Centro - OpenStreetMap V2') ?? zones.find(zone => zone.name.includes('OpenStreetMap'))) ??
          zones[0]

        const networkData =
          await blindspotApi.getNetwork(selectedZone.id)

        if (!active) return

        setNetwork(networkData)
        setProfiles(profileData)
        setScenarios(scenarioData.filter(item => item.zoneId === selectedZone.id))
      } catch (err) {
        if (!active) return

        setError(
          err instanceof Error
            ? err.message
            : 'No se pudo conectar con BlindSpot.'
        )
      } finally {
        if (active) setLoading(false)
      }
    }

    void load()

    return () => {
      active = false
    }
  }, [])

  return { network, profiles, scenarios, loading, error }
}



