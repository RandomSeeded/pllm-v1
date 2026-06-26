import type { Domain, Field, Item, Schema } from './types'

/** Turns a non-2xx response into an Error, preferring the ProblemDetails `detail`/`title`. */
async function fail(res: Response): Promise<never> {
  let message = `Request failed (${res.status})`
  try {
    const pd = await res.json()
    message = pd.detail ?? pd.title ?? message
  } catch {
    /* body wasn't JSON */
  }
  throw new Error(message)
}

export async function getDomains(): Promise<Domain[]> {
  const res = await fetch('/api/domains')
  if (!res.ok) return fail(res)
  return res.json()
}

export async function getSchema(domainId: number): Promise<Schema> {
  const res = await fetch(`/api/domains/${domainId}/schema`)
  if (!res.ok) return fail(res)
  return res.json()
}

export async function getItems(domainId: number): Promise<Item[]> {
  const res = await fetch(`/api/domains/${domainId}/items`)
  if (!res.ok) return fail(res)
  return res.json()
}

export async function addField(
  domainId: number,
  body: { name: string; type: string },
): Promise<Field> {
  const res = await fetch(`/api/domains/${domainId}/schema/fields`, {
    method: 'POST',
    headers: { 'Content-Type': 'application/json' },
    body: JSON.stringify(body),
  })
  if (!res.ok) return fail(res)
  return res.json()
}

export async function deleteField(domainId: number, fieldId: number): Promise<void> {
  const res = await fetch(`/api/domains/${domainId}/schema/fields/${fieldId}`, {
    method: 'DELETE',
  })
  if (!res.ok) await fail(res)
}
