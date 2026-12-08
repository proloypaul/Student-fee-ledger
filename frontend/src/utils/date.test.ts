import { describe, expect, it } from 'vitest'
import { formatBangladeshDate } from './date'

describe('formatBangladeshDate', () => {
  it('formats UTC ISO timestamp in Asia/Dhaka (+06:00)', () => {
    // 2026-12-06T18:30:00Z == 2026-12-07 00:30 in Asia/Dhaka
    const formatted = formatBangladeshDate('2026-12-06T18:30:00Z')
    expect(formatted).toContain('7 Dec 2026')
    expect(formatted).toContain('00:30')
  })
})
