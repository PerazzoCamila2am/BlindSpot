import type { ReactNode } from 'react'
import { ShieldAlert } from 'lucide-react'
import { canPlan } from '../../services/session'

export default function PlanningAccess({
  children
}: {
  children: ReactNode
}) {
  if (canPlan()) {
    return <>{children}</>
  }

  return (
    <section className="flex min-h-[500px] flex-col items-center justify-center rounded-xl border border-slate-800 bg-slate-900 p-8 text-center">

      <ShieldAlert size={52} className="mb-5 text-amber-400" />

      <h1 className="text-2xl font-bold text-white">
        Acceso restringido
      </h1>

      <p className="mt-3 max-w-md text-slate-400">
        Esta funcionalidad requiere permisos de planificación.
        Contacta con el administrador de tu organización.
      </p>

    </section>
  )
}
