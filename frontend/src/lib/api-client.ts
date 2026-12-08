import axios from 'axios'
import type { ApiResponse } from '../types/api'

const baseURL = import.meta.env.VITE_API_BASE_URL || 'http://localhost:8080/api'

export const apiClient = axios.create({
  baseURL,
  headers: {
    'Content-Type': 'application/json',
  },
  timeout: 15000,
})

function mapHttpError(status: number, serverMessage?: string): string {
  switch (status) {
    case 400:
      return serverMessage || 'Please check the information you entered.'
    case 404:
      return serverMessage || 'The requested student or payment was not found.'
    case 409:
      return serverMessage || 'This payment has already been reversed or conflicts with an existing transaction.'
    case 422:
      return serverMessage || "Payment exceeds the student's remaining due."
    case 500:
      return 'Something went wrong. Please try again.'
    default:
      return serverMessage || 'An unexpected error occurred.'
  }
}

apiClient.interceptors.response.use(
  (response) => response,
  (error) => {
    if (axios.isAxiosError(error)) {
      if (!error.response) {
        return Promise.reject(new Error('Unable to connect to the server. Please check your connection.'))
      }
      const apiError = error.response.data as ApiResponse<unknown> | undefined
      const message = mapHttpError(error.response.status, apiError?.error?.message)
      return Promise.reject(new Error(message))
    }
    return Promise.reject(error instanceof Error ? error : new Error('Network error'))
  },
)
