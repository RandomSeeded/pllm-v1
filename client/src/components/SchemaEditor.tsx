import { useState } from 'react'
import { useMutation, useQuery, useQueryClient } from '@tanstack/react-query'
import { addField, deleteField, getSchema } from '../api'
import { FIELD_TYPES, typeLabel } from '../types'

interface Props {
  domainId: number
  domainName: string
}

export function SchemaEditor({ domainId, domainName }: Props) {
  const qc = useQueryClient()
  const { data: schema, isLoading, isError, error: schemaError } = useQuery({
    queryKey: ['schema', domainId],
    queryFn: () => getSchema(domainId),
  })

  const [name, setName] = useState('')
  const [type, setType] = useState(FIELD_TYPES[0].value)
  const [error, setError] = useState<string | null>(null)
  const [pendingDelete, setPendingDelete] = useState<number | null>(null)

  const add = useMutation({
    mutationFn: () => addField(domainId, { name: name.trim(), type }),
    onSuccess: () => {
      setName('')
      setType(FIELD_TYPES[0].value)
      setError(null)
      qc.invalidateQueries({ queryKey: ['schema', domainId] })
    },
    onError: (e: Error) => setError(e.message),
  })

  const remove = useMutation({
    mutationFn: (fieldId: number) => deleteField(domainId, fieldId),
    onSuccess: () => {
      setPendingDelete(null)
      qc.invalidateQueries({ queryKey: ['schema', domainId] })
    },
    onError: (e: Error) => {
      setError(e.message)
      setPendingDelete(null)
    },
  })

  const fields = schema?.fields ?? []
  const singular = domainName.toLowerCase().replace(/s$/, '')

  return (
    <div className="mx-auto max-w-4xl p-8">
      <header className="mb-6">
        <h1 className="text-2xl font-semibold tracking-tight">{domainName} schema</h1>
        <p className="text-gray-500">Add and remove the fields that describe a {singular}.</p>
      </header>

      <div className="overflow-hidden rounded-lg border border-gray-200 bg-white">
        <table className="w-full text-sm">
          <thead>
            <tr className="border-b border-gray-200 bg-gray-50 text-left text-[11px] uppercase tracking-wide text-gray-500">
              <th className="w-12 px-4 py-3">#</th>
              <th className="px-4 py-3">Field name</th>
              <th className="px-4 py-3">Type</th>
              <th className="px-4 py-3"></th>
            </tr>
          </thead>
          <tbody>
            {isLoading && (
              <tr>
                <td colSpan={4} className="px-4 py-6 text-center text-gray-400">
                  Loading…
                </td>
              </tr>
            )}

            {isError && (
              <tr>
                <td colSpan={4} className="px-4 py-6 text-center text-red-600">
                  Couldn't load the schema: {schemaError?.message}
                </td>
              </tr>
            )}

            {!isLoading && !isError && fields.length === 0 && (
              <tr>
                <td colSpan={4} className="px-4 py-6 text-center text-gray-400">
                  No fields yet — add your first one below.
                </td>
              </tr>
            )}

            {fields.map((f, i) => (
              <tr key={f.id} className="border-b border-gray-100 last:border-0">
                <td className="px-4 py-3 text-gray-400">{i + 1}</td>
                <td className="px-4 py-3 font-medium">{f.name}</td>
                <td className="px-4 py-3">
                  <span className="rounded-full bg-gray-100 px-2 py-0.5 text-xs font-semibold text-gray-600">
                    {typeLabel(f.type)}
                  </span>
                </td>
                <td className="px-4 py-3 text-right">
                  {pendingDelete === f.id ? (
                    <span className="inline-flex items-center gap-2">
                      <span className="text-xs text-gray-500">Delete?</span>
                      <button
                        onClick={() => remove.mutate(f.id)}
                        className="rounded-md bg-red-50 px-2 py-1 text-xs font-semibold text-red-600 hover:bg-red-100"
                      >
                        Yes
                      </button>
                      <button
                        onClick={() => setPendingDelete(null)}
                        className="rounded-md px-2 py-1 text-xs text-gray-500 hover:bg-gray-100"
                      >
                        No
                      </button>
                    </span>
                  ) : (
                    <button
                      onClick={() => setPendingDelete(f.id)}
                      className="rounded p-1 text-gray-400 hover:bg-red-50 hover:text-red-600"
                      title="Delete field"
                    >
                      🗑
                    </button>
                  )}
                </td>
              </tr>
            ))}

            <tr className="bg-gray-50">
              <td></td>
              <td colSpan={3} className="px-4 py-3">
                <form
                  onSubmit={(e) => {
                    e.preventDefault()
                    if (!add.isPending) add.mutate()
                  }}
                  className="flex items-center gap-2"
                >
                  <input
                    value={name}
                    onChange={(e) => {
                      setName(e.target.value)
                      if (error) setError(null)
                    }}
                    placeholder="e.g. director"
                    className="flex-1 rounded-md border border-gray-200 px-3 py-2 focus:border-indigo-500 focus:outline-none focus:ring-2 focus:ring-indigo-100"
                  />
                  <select
                    value={type}
                    onChange={(e) => setType(e.target.value)}
                    className="rounded-md border border-gray-200 px-3 py-2 focus:border-indigo-500 focus:outline-none"
                  >
                    {FIELD_TYPES.map((t) => (
                      <option key={t.value} value={t.value}>
                        {t.label} — {t.hint}
                      </option>
                    ))}
                  </select>
                  <button
                    type="submit"
                    disabled={add.isPending}
                    className="rounded-md bg-indigo-600 px-4 py-2 font-semibold text-white hover:bg-indigo-700 disabled:opacity-50"
                  >
                    Add field
                  </button>
                </form>
                {error && <div className="mt-2 text-xs text-red-600">{error}</div>}
              </td>
            </tr>
          </tbody>
        </table>
      </div>
    </div>
  )
}
