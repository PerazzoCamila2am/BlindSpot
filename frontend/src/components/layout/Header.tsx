import { Building2 } from 'lucide-react'
import ZoneSelector from './ZoneSelector'

interface HeaderProps {
  title: string
}

export default function Header({ title }: HeaderProps) {
  return (
    <header className="flex min-h-20 items-center justify-between border-b border-slate-800 bg-[#0e1726] px-6">
      <div>
        <p className="text-xs uppercase tracking-widest text-slate-500">
          Centro de gestion urbana
        </p>
        <h2 className="mt-1 text-xl font-semibold text-white">
          {title}
        </h2>
      </div>

      <div className="flex items-center gap-6">
        <ZoneSelector />

        <div className="flex items-center gap-3 border-l border-slate-800 pl-6">
          <div className="rounded-lg bg-slate-800 p-2">
            <Building2 size={20} className="text-emerald-400" />
          </div>

          <div className="hidden md:block">
            <p className="text-sm font-medium text-white">
              Administracion
            </p>
            <p className="text-xs text-slate-500">
              Entorno de demostracion
            </p>
          </div>
        </div>
      </div>
    </header>
  )
}

