import type { Domain } from '../types'

interface Props {
  domains: Domain[]
  currentId: number | null
  onSelect: (id: number) => void
}

export function Sidebar({ domains, currentId, onSelect }: Props) {
  return (
    <aside className="w-56 shrink-0 border-r border-gray-200 bg-white p-4">
      <div className="px-2 pb-4">
        <div className="text-sm font-bold">Personalization</div>
        <div className="text-[11px] uppercase tracking-wide text-gray-400">Engine</div>
      </div>

      <div className="px-2 pb-2 text-[11px] uppercase tracking-wide text-gray-400">Domain</div>
      <nav className="space-y-1">
        {domains.map((d) => (
          <button
            key={d.id}
            onClick={() => onSelect(d.id)}
            className={`flex w-full items-center gap-2 rounded-md px-3 py-2 text-left text-sm ${
              d.id === currentId
                ? 'bg-indigo-50 font-semibold text-indigo-600'
                : 'text-gray-700 hover:bg-gray-50'
            }`}
          >
            <span className="grid h-5 w-5 place-items-center rounded bg-indigo-100 text-xs">🎬</span>
            {d.name}
          </button>
        ))}
        <div className="flex items-center justify-center gap-2 rounded-md border border-dashed border-gray-200 px-3 py-2 text-sm text-gray-300">
          + New domain
        </div>
      </nav>
    </aside>
  )
}
