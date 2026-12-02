const CriticalSegmentsPage = lazy(() => import('./pages/CriticalSegmentsPage'))
import { useState, lazy, Suspense } from 'react'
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

  return (
    <div className="flex min-h-screen">
      <Sidebar
        collapsed={collapsed}
        onToggle={() => setCollapsed(previous => !previous)}
      />

      <div className="min-w-0 flex-1">
        <Header title={titles[location.pathname] ?? 'BlindSpot'} />

        <main className="p-6">
          <Suspense fallback={<p role="status">Cargando módulo...</p>}><Routes><Route path="/critical" element={<CriticalSegmentsPage />} />
            <Route path="/" element={<DashboardPage />} />
            <Route path="/network" element={<NetworkPage />} />

            <Route
              path="/scenarios"
              element={<ScenariosPage />}
            />

            <Route
              path="/simulations"
              element={<SimulationsPage />}
            />

            <Route
              path="/optimization"
              element={<OptimizationPage />}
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
  return (
    <BrowserRouter>
      <ApplicationLayout />
    </BrowserRouter>
  )
}





