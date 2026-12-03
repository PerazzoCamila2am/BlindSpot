import { useState } from 'react'
import type { FormEvent } from 'react'
import axios from 'axios'
import {
  MapPinned,
  ShieldCheck,
  LockKeyhole,
  ArrowRight,
  Eye,
  EyeOff
} from 'lucide-react'
import type { Session } from '../services/session'

interface LoginPageProps {
  onLogin: (session: Session) => void
}

export default function LoginPage({ onLogin }: LoginPageProps) {
  const [username, setUsername] = useState('')
  const [password, setPassword] = useState('')
  const [visible, setVisible] = useState(false)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  async function handleSubmit(event: FormEvent<HTMLFormElement>) {
    event.preventDefault()

    setError('')
    setLoading(true)

    try {
      const response = await axios.post<Session>(
        '/api/auth/login',
        { username, password },
        { timeout: 15000 }
      )

      onLogin(response.data)
    } catch (error) {
      if (axios.isAxiosError(error)) {
        const status = error.response?.status

        setError(
          status === 429
            ? 'Demasiados intentos. Intenta nuevamente en un minuto.'
            : status === 401
              ? 'Usuario o contraseña incorrectos.'
              : 'No se pudo conectar con el servidor.'
        )
      } else {
        setError('No se pudo iniciar sesión.')
      }
    } finally {
      setLoading(false)
      setPassword('')
    }
  }

  return (
    <main className="grid min-h-screen bg-slate-950 text-white lg:grid-cols-2">

      <section className="hidden flex-col justify-between border-r border-slate-800 bg-gradient-to-br from-slate-900 via-slate-950 to-emerald-950 p-16 lg:flex">

        <div className="flex items-center gap-3">
          <MapPinned size={36} className="text-emerald-400" />
          <span className="text-2xl font-bold">BlindSpot</span>
        </div>

        <div>
          <span className="rounded-full border border-emerald-700 px-4 py-2 text-sm text-emerald-400">
            Inteligencia territorial
          </span>

          <h1 className="mt-8 text-5xl font-bold leading-tight">
            Una ciudad accesible empieza antes de construirla.
          </h1>

          <p className="mt-6 max-w-lg text-lg leading-relaxed text-slate-400">
            Anticipa el impacto de las obras públicas, protege la
            conectividad peatonal y optimiza las intervenciones urbanas.
          </p>

          <div className="mt-10 grid grid-cols-3 gap-4">
            {[
              ['Analizar', 'Red territorial'],
              ['Simular', 'Impacto urbano'],
              ['Optimizar', 'Planificación']
            ].map(([title, description]) => (
              <div
                key={title}
                className="rounded-xl border border-slate-700 bg-slate-900/70 p-4"
              >
                <p className="font-semibold text-emerald-400">
                  {title}
                </p>
                <p className="mt-1 text-sm text-slate-400">
                  {description}
                </p>
              </div>
            ))}
          </div>
        </div>

        <p className="text-sm text-slate-500">
          BlindSpot | Urban Impact & Accessibility Management
        </p>
      </section>

      <section className="flex items-center justify-center p-8">
        <div className="w-full max-w-md">

          <div className="mb-8 flex items-center gap-3">
            <div className="rounded-xl bg-emerald-950 p-4 text-emerald-400">
              <LockKeyhole size={28} />
            </div>

            <div>
              <p className="text-sm text-emerald-400">
                Acceso institucional
              </p>
              <h2 className="text-2xl font-bold">Iniciar sesión</h2>
            </div>
          </div>

          <p className="mb-8 text-slate-400">
            Ingresa tus credenciales para acceder a la plataforma.
          </p>

          <form onSubmit={handleSubmit} className="space-y-6">

            <div>
              <label htmlFor="username" className="mb-2 block text-sm">
                Usuario
              </label>

              <input
                id="username"
                autoComplete="username"
                value={username}
                onChange={event => setUsername(event.target.value)}
                required
                className="w-full rounded-lg border border-slate-700 bg-slate-900 p-3 focus:outline-emerald-400"
              />
            </div>

            <div>
              <label htmlFor="password" className="mb-2 block text-sm">
                Contraseña
              </label>

              <div className="relative">
                <input
                  id="password"
                  type={visible ? 'text' : 'password'}
                  autoComplete="current-password"
                  value={password}
                  onChange={event => setPassword(event.target.value)}
                  required
                  className="w-full rounded-lg border border-slate-700 bg-slate-900 min-h-14 p-3 pr-16 focus:outline-emerald-400"
                />

                <button
                  type="button"
                  aria-label={visible ? 'Ocultar contraseña' : 'Mostrar contraseña'}
                  aria-pressed={visible}
                  onClick={() => setVisible(!visible)}
                  className="absolute right-1 top-1/2 -translate-y-1/2 flex h-12 w-12 items-center justify-center rounded-lg text-slate-400 hover:text-white focus-visible:outline-2 focus-visible:outline-emerald-400"
                >
                  {visible ? <EyeOff size={20} /> : <Eye size={20} />}
                </button>
              </div>
            </div>

            {error && (
              <p role="alert" className="rounded-lg border border-red-900 bg-red-950 p-3 text-sm text-red-300">
                {error}
              </p>
            )}

            <button
              type="submit"
              disabled={loading}
              className="flex w-full items-center justify-center gap-3 rounded-lg bg-emerald-500 p-3 font-bold text-slate-950 hover:bg-emerald-400 disabled:opacity-50 focus-visible:outline-2 focus-visible:outline-offset-4 focus-visible:outline-emerald-400"
            >
              {loading ? 'Verificando...' : 'Acceder a BlindSpot'}
              <ArrowRight size={18} />
            </button>

          </form>

          <div className="mt-8 flex items-center gap-2 text-xs text-slate-400">
            <ShieldCheck size={18} className="text-emerald-400" />
            Autenticación y control de acceso por roles
          </div>

        </div>
      </section>

    </main>
  )
}


