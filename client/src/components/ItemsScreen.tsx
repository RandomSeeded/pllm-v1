import { useMemo, useState } from 'react'
import { useQuery } from '@tanstack/react-query'
import { getItems } from '../api'
import type { Item, RatingValue } from '../types'

interface Props {
  domainId: number
  domainName: string
}

type Sort = 'date' | 'name' | 'rating'

function SortHeader({ column, label, current, onSort, className = '' }: {
  column: Sort
  label: string
  current: Sort
  onSort: (s: Sort) => void
  className?: string
}) {
  return (
    <th className={`px-4 py-3 ${className}`}>
      <button
        onClick={() => onSort(column)}
        className={`uppercase tracking-wide ${current === column ? 'text-indigo-600' : 'hover:text-gray-700'}`}
      >
        {label} {current === column ? '↓' : ''}
      </button>
    </th>
  )
}

// Faithful to the source thumbs: down / up / double-up = dislike / like / love.
const RATING: Record<RatingValue, { label: string; icon: string; chip: string; order: number }> = {
  dislike: { label: 'Disliked', icon: '👎', chip: 'bg-rose-50 text-rose-700 ring-1 ring-rose-200', order: 0 },
  like: { label: 'Liked', icon: '👍', chip: 'bg-sky-50 text-sky-700 ring-1 ring-sky-200', order: 1 },
  love: { label: 'Loved', icon: '👍👍', chip: 'bg-emerald-50 text-emerald-700 ring-1 ring-emerald-200', order: 2 },
}

const MONTHS = ['Jan', 'Feb', 'Mar', 'Apr', 'May', 'Jun', 'Jul', 'Aug', 'Sep', 'Oct', 'Nov', 'Dec']
// Parse the date parts straight from the ISO prefix to avoid any local-timezone day-shift.
function formatRatedAt(iso: string): string {
  const [y, m, d] = iso.slice(0, 10).split('-').map(Number)
  return `${MONTHS[m - 1]} ${d}, ${y}`
}

function RatingChip({ value }: { value: RatingValue }) {
  const r = RATING[value]
  return (
    <span className={`inline-flex items-center gap-1.5 rounded-full px-2.5 py-0.5 text-xs font-semibold ${r.chip}`}>
      <span>{r.icon}</span>
      {r.label}
    </span>
  )
}

export function ItemsScreen({ domainId, domainName }: Props) {
  const { data: items, isLoading, isError, error } = useQuery({
    queryKey: ['items', domainId],
    queryFn: () => getItems(domainId),
  })
  const [query, setQuery] = useState('')
  const [sort, setSort] = useState<Sort>('date')

  const rows = useMemo(() => {
    const all = items ?? []
    const needle = query.trim().toLowerCase()
    const filtered = needle ? all.filter((i) => i.name.toLowerCase().includes(needle)) : all
    const compare: Record<Sort, (a: Item, b: Item) => number> = {
      name: (a, b) => a.name.localeCompare(b.name),
      rating: (a, b) =>
        RATING[b.rating?.value ?? 'dislike'].order - RATING[a.rating?.value ?? 'dislike'].order ||
        a.name.localeCompare(b.name),
      date: (a, b) => (b.rating?.ratedAt ?? '').localeCompare(a.rating?.ratedAt ?? ''),
    }
    return [...filtered].sort(compare[sort])
  }, [items, query, sort])

  return (
    <div className="mx-auto max-w-4xl p-8">
      <header className="mb-6 flex items-end justify-between gap-4">
        <div>
          <h1 className="text-2xl font-semibold tracking-tight">{domainName} — items &amp; ratings</h1>
          <p className="text-gray-500">{items ? `${rows.length} of ${items.length} items` : 'Loading…'}</p>
        </div>
        <input
          value={query}
          onChange={(e) => setQuery(e.target.value)}
          placeholder="Search titles…"
          className="w-64 rounded-md border border-gray-200 px-3 py-2 text-sm focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
        />
      </header>

      <div className="overflow-hidden rounded-lg border border-gray-200 bg-white">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-gray-200 bg-gray-50 text-left text-[11px] text-gray-500">
              <th className="w-12 px-4 py-3 text-[11px] uppercase tracking-wide">#</th>
              <SortHeader column="name" label="Title" current={sort} onSort={setSort} />
              <SortHeader column="rating" label="Reaction" current={sort} onSort={setSort} />
              <SortHeader column="date" label="Rated" current={sort} onSort={setSort} className="text-right" />
            </tr>
          </thead>
          <tbody>
            {isLoading && (
              <tr><td colSpan={4} className="px-4 py-6 text-center text-gray-400">Loading items…</td></tr>
            )}
            {isError && (
              <tr><td colSpan={4} className="px-4 py-6 text-center text-red-600">Couldn't load items: {(error as Error)?.message}</td></tr>
            )}
            {!isLoading && !isError && rows.length === 0 && (
              <tr><td colSpan={4} className="px-4 py-6 text-center text-gray-400">
                {items && items.length > 0 ? 'No titles match your search.' : 'No items yet.'}
              </td></tr>
            )}
            {rows.map((item, i) => (
              <tr key={item.id} className="border-b border-gray-100 last:border-0 hover:bg-gray-50">
                <td className="px-4 py-2.5 text-gray-400">{i + 1}</td>
                <td className="px-4 py-2.5 font-medium">{item.name}</td>
                <td className="px-4 py-2.5">
                  {item.rating ? <RatingChip value={item.rating.value} /> : <span className="text-gray-300">—</span>}
                </td>
                <td className="px-4 py-2.5 text-right text-gray-500">
                  {item.rating ? formatRatedAt(item.rating.ratedAt) : '—'}
                </td>
              </tr>
            ))}
          </tbody>
        </table>
      </div>
    </div>
  )
}
