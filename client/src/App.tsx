import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { getDomains } from './api'
import { Sidebar } from './components/Sidebar'
import { SchemaEditor } from './components/SchemaEditor'
import { ItemsScreen } from './components/ItemsScreen'

export type View = 'schema' | 'items'

export default function App() {
  const { data: domains, isError, error } = useQuery({ queryKey: ['domains'], queryFn: getDomains })
  const [selectedId, setSelectedId] = useState<number | null>(null)
  const [view, setView] = useState<View>(() =>
    new URLSearchParams(window.location.search).get('view') === 'items' ? 'items' : 'schema',
  )

  const currentId = selectedId ?? domains?.[0]?.id ?? null
  const currentName = domains?.find((d) => d.id === currentId)?.name ?? ''

  const go = (v: View) => {
    setView(v)
    const p = new URLSearchParams(window.location.search)
    if (v === 'items') p.set('view', 'items')
    else p.delete('view')
    const qs = p.toString()
    window.history.replaceState(null, '', qs ? `?${qs}` : window.location.pathname)
  }

  return (
    <div className="flex h-screen bg-gray-50 text-gray-900">
      <Sidebar domains={domains ?? []} currentId={currentId} onSelect={setSelectedId} view={view} onView={go} />
      <main className="flex-1 overflow-auto">
        {isError ? (
          <div className="p-10 text-red-600">Couldn't load domains: {error?.message}</div>
        ) : currentId == null ? (
          <div className="p-10 text-gray-500">Loading…</div>
        ) : view === 'items' ? (
          <ItemsScreen key={currentId} domainId={currentId} domainName={currentName} />
        ) : (
          <SchemaEditor key={currentId} domainId={currentId} domainName={currentName} />
        )}
      </main>
    </div>
  )
}
