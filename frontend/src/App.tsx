import PlanningAccess from './components/security/PlanningAccess'
import LoginPage from './pages/LoginPage'
import { getSession, setSession, clearSession } from './services/session'
import type { Session } from './services/session'
const CriticalSegmentsPage = lazy(() => import('./pages/CriticalSegmentsPage'))
import { useState, useEffect, lazy, Suspense } from 'react'
import {
  BrowserRouter,
  Routes,
  Route,
  useLocation
} from 'react-router-dom'

import { Construction } from 'lucide-react'

import Sidebar from './components/layout/Sidebar'
import Header from './components/layout/Header'
const DashboardPage = lazy(() => import('./pages/DashboardPage'))
const NetworkPage = lazy(() => import('./pages/NetworkPage'))
const ScenariosPage = lazy(() => import('./pages/ScenariosPage'))
const SimulationsPage = lazy(() => import('./pages/SimulationsPage'))
const OptimizationPage = lazy(() => import('./pages/OptimizationPage'))
const SettingsPage = lazy(() => import('./pages/SettingsPage'))

function PendingPage({ title }: { title: string }) {
  return (
    <div className="flex min-h-[500px] flex-col items-center justify-center rounded-xl border border-slate-800 bg-panel">
      <Construction size={48} className="mb-5 text-emerald-400" />

      <h1 className="text-2xl font-bold text-white">
        {title}
      </h1>

      <p className="mt-3 text-slate-400">
        Modulo en desarrollo
      </p>
    </div>
  )
}

const titles: Record<string, string> = {
  '/critical': 'Puntos críticos',
  '/': 'Dashboard',
  '/network': 'Red urbana',
  '/scenarios': 'Escenarios',
  '/simulations': 'Simulaciones',
  '/optimization': 'Optimizacion',
  '/settings': 'Configuracion'
}

function ApplicationLayout() {
  const [collapsed, setCollapsed] = useState(false)
  const location = useLocation()
  const [zoneRevision, setZoneRevision] = useState(0)

  useEffect(() => {
    function refreshZone() {
      setZoneRevision(previous => previous + 1)
    }

    window.addEventListener('blindspot-zone-changed', refreshZone)

    return () => {
      window.removeEventListener('blindspot-zone-changed', refreshZone)
    }
  }, [])

  return (
    <div className="flex min-h-screen">
      <Sidebar
        collapsed={collapsed}
        onToggle={() => setCollapsed(previous => !previous)}
      />

      <div className="min-w-0 flex-1">
        <Header title={titles[location.pathname] ?? 'BlindSpot'} />

        <main key={zoneRevision} className="p-6">
          <Suspense fallback={<p role="status">Cargando módulo...</p>}><Routes><Route path="/critical" element={<PlanningAccess><CriticalSegmentsPage /></PlanningAccess>} />
            <Route path="/" element={<DashboardPage />} />
            <Route path="/network" element={<NetworkPage />} />

            <Route
              path="/scenarios"
              element={<ScenariosPage />}
            />

            <Route
              path="/simulations"
              element={<PlanningAccess><SimulationsPage /></PlanningAccess>}
            />

            <Route
              path="/optimization"
              element={<PlanningAccess><OptimizationPage /></PlanningAccess>}
            />

            <Route
              path="/settings"
              element={<SettingsPage />}
            />

            <Route
              path="*"
              element={<PendingPage title="Pagina no encontrada" />}
            />
          </Routes></Suspense>
        </main>
      </div>
    </div>
  )
}

export default function App() {
  const [session, updateSession] = useState<Session | null>(
    getSession()
  )

  function login(newSession: Session) {
    setSession(newSession)
    updateSession(newSession)
  }

  function logout() {
    clearSession()
    updateSession(null)
  }

  if (!session) {
    return <LoginPage onLogin={login} />
  }

  const roleNames = {
    Administrator: 'Administrador',
    Planner: 'Planificador',
    Viewer: 'Observador'
  }

  return (
    <BrowserRouter>

      <div className="flex flex-wrap items-center justify-end gap-4 border-b border-slate-800 bg-slate-950 px-6 py-3 text-sm text-slate-300">

        <span>{session.username}</span>

        <span className="rounded-full border border-emerald-800 bg-emerald-950 px-3 py-1 text-emerald-400">
          {roleNames[session.role]}
        </span>

        <button
          onClick={logout}
          className="rounded-lg border border-slate-700 px-4 py-2 text-slate-300 hover:border-red-500 hover:text-red-400"
        >
          Cerrar sesión
        </button>

      </div>

      <ApplicationLayout />

    </BrowserRouter>
  )
}


