export interface Domain {
  id: number
  name: string
}

export interface Field {
  id: number
  name: string
  type: string
  position: number
}

export interface Schema {
  domainId: number
  fields: Field[]
}

export type RatingValue = 'dislike' | 'like' | 'love'

export interface ItemRating {
  value: RatingValue
  ratedAt: string
}

export interface Item {
  id: number
  name: string
  attributes: Record<string, unknown> | null
  rating: ItemRating | null
}

export interface FieldTypeOption {
  value: string
  label: string
  hint: string
}

// Must match the server's FieldTypes allowlist (text, long_text, integer, decimal, list_text).
export const FIELD_TYPES: FieldTypeOption[] = [
  { value: 'text', label: 'Text', hint: 'Short single line' },
  { value: 'long_text', label: 'Long text', hint: 'Multi-line paragraph' },
  { value: 'integer', label: 'Whole number', hint: 'No decimals' },
  { value: 'decimal', label: 'Decimal', hint: 'Allows decimals' },
  { value: 'list_text', label: 'Tags', hint: 'List of text values' },
]

export const typeLabel = (value: string): string =>
  FIELD_TYPES.find((t) => t.value === value)?.label ?? value
