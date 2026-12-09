import { useEffect, useState } from 'react'
import { useForm } from 'react-hook-form'
import { zodResolver } from '@hookform/resolvers/zod'
import { z } from 'zod'
import { CheckCircle2 } from 'lucide-react'
import { useBranchContext } from '../../../app/BranchContext'
import { useCreatePayment } from '../hooks/usePayments'
import { ErrorAlert } from '../../../components/ErrorAlert'
import { dhakaLocalInputToUtcIso } from '../../../utils/date'

const paymentSchema = z.object({
  branchId: z.string().min(1, 'Branch is required'),
  amount: z.number().int().min(1, 'Amount must be greater than 0'),
  receivedAt: z.string().optional(),
  paymentMethod: z.string().min(1),
  notes: z.string().optional(),
})

type PaymentFormValues = z.infer<typeof paymentSchema>

export function TakePaymentForm({
  studentId,
  currentDue,
}: {
  studentId: string
  currentDue: number
}) {
  const [idempotencyKey, setIdempotencyKey] = useState(() => crypto.randomUUID())
  // const { branches, selectedBranchId } = useBranchContext()
  const { branches, selectedBranchId, setSelectedBranchId } = useBranchContext()
  const paymentMutation = useCreatePayment(studentId)

  const form = useForm<PaymentFormValues>({
    resolver: zodResolver(paymentSchema),
    defaultValues: {
      branchId: selectedBranchId,
      amount: currentDue > 0 ? currentDue : 0,
      receivedAt: '',
      paymentMethod: 'Cash',
      notes: '',
    },
  })

  useEffect(() => {
    if (selectedBranchId) {
      form.setValue('branchId', selectedBranchId)
    }
  }, [selectedBranchId, form])

  const amount = form.watch('amount') || 0
  const remainingAfter = currentDue - amount

  const onSubmit = (data: PaymentFormValues) => {
    paymentMutation.mutate(
      {
        branchId: data.branchId,
        amount: data.amount,
        receivedAt: data.receivedAt ? dhakaLocalInputToUtcIso(data.receivedAt) : undefined,
        idempotencyKey,
        paymentMethod: data.paymentMethod,
        notes: data.notes || undefined,
      },
      {
        onSuccess: () => {
          setIdempotencyKey(crypto.randomUUID())
          form.reset({
            branchId: data.branchId,
            amount: 0,
            receivedAt: '',
            paymentMethod: 'Cash',
            notes: '',
          })
        },
      },
    )
  }

  return (
    <form onSubmit={form.handleSubmit(onSubmit)} className="space-y-4">
      {paymentMutation.isError && <ErrorAlert message={paymentMutation.error.message} />}

      {paymentMutation.data && (
        <div className="rounded-lg border border-emerald-200 bg-emerald-50 p-3 text-sm text-emerald-900">
          <div className="flex items-center gap-2 font-semibold">
            <CheckCircle2 className="h-4 w-4 text-emerald-600" />
            <span>Payment Recorded</span>
          </div>
          <p className="mt-1 font-mono text-xs">
            Receipt: {paymentMutation.data.receiptNumber} · Paid: ৳
            {paymentMutation.data.amount.toLocaleString()}
          </p>
        </div>
      )}

      <div>
        <label className="block text-sm font-medium text-slate-700">Selected Branch</label>
        <select
          {...form.register('branchId', {
            onChange: (e) => setSelectedBranchId(e.target.value),
          })}
          className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
        >
          <option value="">Select branch</option>
          {branches.map((b) => (
            <option key={b.branchId} value={b.branchId}>
              {b.name} ({b.code})
            </option>
          ))}
        </select>
        {form.formState.errors.branchId && (
          <p className="mt-1 text-xs text-red-600">{form.formState.errors.branchId.message}</p>
        )}
      </div>

      <div className="grid gap-3 sm:grid-cols-2">
        <div>
          <label className="block text-sm font-medium text-slate-700">Payment Amount (৳)</label>
          <input
            type="number"
            {...form.register('amount', { valueAsNumber: true })}
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          />
          {form.formState.errors.amount && (
            <p className="mt-1 text-xs text-red-600">{form.formState.errors.amount.message}</p>
          )}
        </div>

        <div>
          <label className="block text-sm font-medium text-slate-700">Method</label>
          <select
            {...form.register('paymentMethod')}
            className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
          >
            <option value="Cash">Cash</option>
            <option value="BankTransfer">Bank Transfer</option>
            <option value="MobileBanking">Mobile Banking</option>
            <option value="Card">Card</option>
          </select>
        </div>
      </div>

      <div>
        <label className="block text-sm font-medium text-slate-700">Received At (Optional)</label>
        <input
          type="datetime-local"
          {...form.register('receivedAt')}
          className="mt-1 w-full rounded-lg border border-slate-300 px-3 py-2 text-sm"
        />
      </div>

      <div className="rounded-lg bg-slate-50 p-3 text-sm space-y-1">
        <div className="flex justify-between">
          <span className="text-slate-600">Current due</span>
          <span className="font-mono font-semibold">৳{currentDue.toLocaleString()}</span>
        </div>
        <div className="flex justify-between">
          <span className="text-slate-600">Remaining after payment</span>
          <span
            className={`font-mono font-semibold ${remainingAfter < 0 ? 'text-red-600' : 'text-emerald-700'
              }`}
          >
            ৳{remainingAfter.toLocaleString()}
          </span>
        </div>
      </div>

      <button
        type="submit"
        disabled={paymentMutation.isPending || currentDue <= 0}
        className="w-full rounded-lg bg-slate-900 px-4 py-2 text-sm font-medium text-white hover:bg-slate-800 disabled:opacity-50"
      >
        {paymentMutation.isPending ? 'Processing...' : 'Submit Payment'}
      </button>
    </form>
  )
}
