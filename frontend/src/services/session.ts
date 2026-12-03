export interface Session {
  accessToken: string
  username: string
  role: 'Administrator' | 'Planner' | 'Viewer'
}

let currentSession: Session | null = null

export function setSession(session: Session | null) {
  currentSession = session
}

export function getSession() {
  return currentSession
}

export function clearSession() {
  currentSession = null
}

export function canPlan() {
  return currentSession?.role === 'Administrator'
    || currentSession?.role === 'Planner'
}
