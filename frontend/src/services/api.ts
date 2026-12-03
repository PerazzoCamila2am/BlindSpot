import { getSession, clearSession } from './session'
import type { CriticalSegment } from '../types/blindspot'
import axios from 'axios'
import type {
  Zone,
  UrbanNetwork,
  MobilityProfile,
  Scenario,
  CreateScenarioRequest,
  SimulationResult,
  OptimizationResponse
} from '../types/blindspot'

const api = axios.create({
  baseURL: '/api',
  timeout: 30000,
  headers: {
    'Content-Type': 'application/json'
  }
})

api.interceptors.request.use(config => {
  const session = getSession()

  if (session) {
    config.headers.Authorization = `Bearer ${session.accessToken}`
  }

  return config
})

api.interceptors.response.use(
  response => response,
  error => {
    if (error.response?.status === 401 && getSession()) {
      clearSession()
      window.location.reload()
    }

    return Promise.reject(error)
  }
)

export const blindspotApi = {
  async getCriticalSegments(
    zoneId: string,
    profileIds: string[],
    originNodeIds: string[],
    analysisMode = 'Verified'
  ): Promise<CriticalSegment[]> {
    const response = await api.post<CriticalSegment[]>(
      `/zones/${zoneId}/critical-segments`,
      { profileIds, originNodeIds, analysisMode },
      { timeout: 120000 }
    )

    return response.data
  },

  async optimizeScenario(
    scenarioId: string,
    profileIds: string[],
    originNodeIds: string[],
    timeLimitSeconds = 15,
    analysisMode = 'Verified'
  ): Promise<OptimizationResponse> {
    const response = await api.post<OptimizationResponse>(
      `/scenarios/${scenarioId}/optimize`,
      {
        profileIds,
        originNodeIds,
        timeLimitSeconds,
        analysisMode
      },
      { timeout: 120000 }
    )

    return response.data
  },

  async getZones(): Promise<Zone[]> {
    const response = await api.get<Zone[]>('/zones')
    return response.data
  },

  async getNetwork(zoneId: string): Promise<UrbanNetwork> {
    const response = await api.get<UrbanNetwork>(
      `/zones/${zoneId}/network`
    )
    return response.data
  },

  async getProfiles(): Promise<MobilityProfile[]> {
    const response = await api.get<MobilityProfile[]>('/profiles')
    return response.data
  },

  async getScenarios(): Promise<Scenario[]> {
    const response = await api.get<Scenario[]>('/scenarios')
    return response.data
  },

  async createScenario(data: CreateScenarioRequest): Promise<Scenario> {
    const response = await api.post<Scenario>('/scenarios', data)
    return response.data
  },

  async simulateScenario(
    scenarioId: string,
    profileIds: string[],
    originNodeIds: string[],
    analysisMode = 'Verified'
  ): Promise<SimulationResult> {
    const response = await api.post<SimulationResult>(
      `/scenarios/${scenarioId}/simulate`,
      { profileIds, originNodeIds, analysisMode }
    )
    return response.data
  }
}






