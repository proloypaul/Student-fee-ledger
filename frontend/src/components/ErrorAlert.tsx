import { AlertCircle } from 'lucide-react'

export function ErrorAlert({ title = 'Error', message }: { title?: string; message: string }) {
  return (
    <div className="flex items-start gap-3 rounded-lg border border-red-200 bg-red-50 p-4 text-red-800">
      <AlertCircle className="mt-0.5 h-5 w-5 shrink-0 text-red-600" />
      <div>
        <h3 className="text-sm font-semibold">{title}</h3>
        <p className="mt-1 text-sm text-red-700">{message}</p>
      </div>
    </div>
  )
}
