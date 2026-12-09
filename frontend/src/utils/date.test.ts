import { describe, expect, it } from 'vitest'
import { dhakaLocalInputToUtcIso, formatBangladeshDate } from './date'

describe('formatBangladeshDate', () => {
  it('formats UTC ISO timestamp in Asia/Dhaka (+06:00)', () => {
    // 2026-12-06T18:30:00Z == 2026-12-07 00:30 in Asia/Dhaka
    const formatted = formatBangladeshDate('2026-12-06T18:30:00Z')
    expect(formatted).toContain('7 Dec 2026')
    expect(formatted).toContain('00:30')
  })
})

describe('dhakaLocalInputToUtcIso', () => {
  it('treats datetime-local input as Asia/Dhaka (+06:00) before converting to UTC', () => {
    expect(dhakaLocalInputToUtcIso('2026-12-07T00:30')).toBe('2026-12-06T18:30:00.000Z')
  })
})
