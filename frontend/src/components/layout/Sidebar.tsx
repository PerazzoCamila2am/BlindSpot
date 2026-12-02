import { Radar } from 'lucide-react'
import {
  LayoutDashboard,
  Map,
  Construction,
  Activity,
  CalendarRange,
  Settings,
  Accessibility,
  ChevronLeft,
  Network
} from 'lucide-react'

import { NavLink } from 'react-router-dom'

const navigation = [
  { name: 'Puntos críticos', icon: Radar, path: '/critical' },
  { name: 'Dashboard', icon: LayoutDashboard, path: '/' },
  { name: 'Red urbana', icon: Map, path: '/network' },
  { name: 'Escenarios', icon: Construction, path: '/scenarios' },
  { name: 'Simulaciones', icon: Activity, path: '/simulations' },
  { name: 'Optimizacion', icon: CalendarRange, path: '/optimization' },
  { name: 'Configuracion', icon: Settings, path: '/settings' }
]

interface SidebarProps {
  collapsed: boolean
  onToggle: () => void
}

export default function Sidebar({
  collapsed,
  onToggle
}: SidebarProps) {
  return (
    <aside
      className={`flex min-h-screen shrink-0 flex-col border-r
      border-slate-800 bg-[#0e1726] transition-all
      ${collapsed ? 'w-20' : 'w-64'}`}
    >
      <div className="flex h-20 items-center gap-3 px-5">
        <div className="rounded-xl bg-emerald-500 p-2 text-slate-950">
          <Accessibility size={26} />
        </div>

        {!collapsed && (
          <div>
            <h1 className="text-xl font-bold tracking-tight text-white">
              BlindSpot
            </h1>
            <p className="text-[10px] uppercase tracking-widest text-emerald-400">
              Urban intelligence
            </p>
          </div>
        )}
      </div>

      <div className="mx-4 border-t border-slate-800" />

      <nav className="flex-1 space-y-2 px-3 py-6">
        {navigation.map(item => {
          const Icon = item.icon

          return (
            <NavLink
              key={item.path}
              to={item.path}
              end={item.path === '/'}
              title={item.name}
              aria-label={item.name}
              className={({ isActive }) =>
                `flex items-center gap-3 rounded-lg px-3 py-3 text-sm
                ${isActive
                  ? 'bg-emerald-500/10 text-emerald-400'
                  : 'text-slate-400 hover:bg-slate-800 hover:text-white'}`
              }
            >
              <Icon size={20} className="shrink-0" />
              {!collapsed && <span>{item.name}</span>}
            </NavLink>
          )
        })}
      </nav>

      {!collapsed && (
        <div className="mx-4 mb-4 rounded-xl border border-slate-800 bg-slate-900 p-4">
          <Network size={20} className="mb-2 text-emerald-400" />
          <p className="text-sm font-medium">BlindSpot MVP</p>
          <p className="mt-1 text-xs text-slate-500">
            Gestion de accesibilidad urbana
          </p>
        </div>
      )}

      <button
        onClick={onToggle}
        aria-label={collapsed ? 'Expandir menu' : 'Contraer menu'}
        className="flex justify-center border-t border-slate-800 p-4 text-slate-400"
      >
        <ChevronLeft className={collapsed ? 'rotate-180' : ''} />
      </button>
    </aside>
  )
}

