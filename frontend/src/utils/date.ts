export function formatBangladeshDate(value: string): string {
  return new Intl.DateTimeFormat('en-GB', {
    timeZone: 'Asia/Dhaka',
    dateStyle: 'medium',
    timeStyle: 'short',
  }).format(new Date(value))
}

export function getTodayDhakaDate(): string {
  return new Intl.DateTimeFormat('en-CA', {
    timeZone: 'Asia/Dhaka',
    year: 'numeric',
    month: '2-digit',
    day: '2-digit',
  }).format(new Date())
}

export function dhakaLocalInputToUtcIso(localValue: string): string {
  // datetime-local produces "YYYY-MM-DDTHH:mm"; interpret it explicitly as Asia/Dhaka (+06:00)
  const normalized = localValue.length === 16 ? `${localValue}:00` : localValue
  return new Date(`${normalized}+06:00`).toISOString()
}
