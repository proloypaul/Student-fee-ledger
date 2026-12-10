import { render, screen } from '@testing-library/react'
import { describe, expect, it } from 'vitest'
import { ErrorAlert } from './ErrorAlert'

describe('ErrorAlert', () => {
  it('renders error title and message', () => {
    render(<ErrorAlert title="Payment Error" message="Payment exceeds remaining due." />)
    expect(screen.getByText('Payment Error')).toBeTruthy()
    expect(screen.getByText('Payment exceeds remaining due.')).toBeTruthy()
  })
})
