export interface ApiError {
  code: string
  message: string
  details?: Record<string, string[]>
}

export interface ApiResponse<T> {
  success: boolean
  data: T | null
  error: ApiError | null
  traceId?: string
  timestamp: string
}

export interface HealthCheckEntry {
  status: string
  durationMs: number
  description?: string
}

export interface HealthStatusData {
  status: string
  environment: string
  totalDurationMs: number
  checks: Record<string, HealthCheckEntry>
}
