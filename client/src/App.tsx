import { useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { getDomains } from './api'
import { Sidebar } from './components/Sidebar'
import { SchemaEditor } from './components/SchemaEditor'

export default function App() {
  const { data: domains, isError, error } = useQuery({ queryKey: ['domains'], queryFn: getDomains })
  const [selectedId, setSelectedId] = useState<number | null>(null)

  const currentId = selectedId ?? domains?.[0]?.id ?? null
  const currentName = domains?.find((d) => d.id === currentId)?.name ?? ''

  return (
    <div className="flex h-screen bg-gray-50 text-gray-900">
      <Sidebar domains={domains ?? []} currentId={currentId} onSelect={setSelectedId} />
      <main className="flex-1 overflow-auto">
        {isError ? (
          <div className="p-10 text-red-600">Couldn't load domains: {error?.message}</div>
        ) : currentId != null ? (
          <SchemaEditor key={currentId} domainId={currentId} domainName={currentName} />
        ) : (
          <div className="p-10 text-gray-500">Loading…</div>
        )}
      </main>
    </div>
  )
}
