import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { reviewsApi, usersApi } from '../services/api'
import { useAuth } from '../context/AuthContext'
import { Plus, X, ChevronDown, ChevronUp } from 'lucide-react'

export default function Reviews() {
  const { user } = useAuth()
  const queryClient = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [selected, setSelected] = useState(null)
  const isAdmin = user?.role === 'Admin' || user?.role === 'Principal'

  const { data: reviews = [], isLoading } = useQuery({
    queryKey: ['reviews'],
    queryFn: () => reviewsApi.getAll()
  })

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-xl font-semibold text-gray-900">Performance reviews</h1>
          <p className="text-sm text-gray-500 mt-0.5">Staff evaluation and review cycles</p>
        </div>
        {isAdmin && (
          <button
            onClick={() => setShowForm(true)}
            className="flex items-center gap-2 bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700 transition-colors"
          >
            <Plus size={16} />
            New review
          </button>
        )}
      </div>

      {isLoading ? (
        <div className="text-sm text-gray-400">Loading...</div>
      ) : reviews.length === 0 ? (
        <div className="bg-white rounded-xl border border-gray-200 px-5 py-12 text-center">
          <p className="text-gray-400 text-sm">No reviews yet</p>
        </div>
      ) : (
        <div className="space-y-3">
          {reviews.map(review => (
            <ReviewCard
              key={review.id}
              review={review}
              isAdmin={isAdmin}
              currentUser={user}
              selected={selected}
              setSelected={setSelected}
              onUpdate={() => queryClient.invalidateQueries({ queryKey: ['reviews'] })}
            />
          ))}
        </div>
      )}

      {showForm && isAdmin && (
        <ReviewForm
          onClose={() => setShowForm(false)}
          onSuccess={() => {
            setShowForm(false)
            queryClient.invalidateQueries({ queryKey: ['reviews'] })
          }}
        />
      )}
    </div>
  )
}

function ReviewCard({ review, isAdmin, currentUser, selected, setSelected, onUpdate }) {
  const isOpen = selected === review.id
  const isTeacher = currentUser?.role === 'Teacher'
  const [response, setResponse] = useState('')

  const statusMutation = useMutation({
    mutationFn: (status) => reviewsApi.updateStatus(review.id, status),
    onSuccess: onUpdate
  })

  const responseMutation = useMutation({
    mutationFn: (response) => reviewsApi.submitResponse(review.id, response),
    onSuccess: onUpdate
  })

  const ratingColor = (r) => {
    if (r >= 4) return 'text-green-600'
    if (r >= 3) return 'text-amber-500'
    return 'text-red-500'
  }

  return (
    <div className="bg-white rounded-xl border border-gray-200">
      <button
        className="w-full px-5 py-4 flex items-center justify-between text-left"
        onClick={() => setSelected(isOpen ? null : review.id)}
      >
        <div className="flex items-center gap-4">
          <div className="text-center">
            <p className={`text-lg font-semibold ${ratingColor(review.overallRating)}`}>
              {review.overallRating}
            </p>
            <p className="text-xs text-gray-400">/5</p>
          </div>
          <div>
            <p className="text-sm font-medium text-gray-900">{review.teacher?.fullName}</p>
            <p className="text-xs text-gray-400">
              {review.reviewCycle} · Reviewed by {review.reviewer?.fullName}
            </p>
          </div>
        </div>
        <div className="flex items-center gap-3">
          <StatusBadge status={review.status} />
          {isOpen
            ? <ChevronUp size={16} className="text-gray-400" />
            : <ChevronDown size={16} className="text-gray-400" />
          }
        </div>
      </button>

      {isOpen && (
        <div className="px-5 pb-5 border-t border-gray-50">
          {review.summary && (
            <div className="mt-4 p-4 bg-gray-50 rounded-lg">
              <p className="text-xs font-medium text-gray-500 mb-1">Summary</p>
              <p className="text-sm text-gray-700">{review.summary}</p>
            </div>
          )}

          {review.aiRecommendations && (
            <div className="mt-3 p-4 bg-indigo-50 rounded-lg border border-indigo-100">
              <p className="text-xs font-medium text-indigo-700 mb-1">AI recommendations</p>
              <p className="text-sm text-indigo-900">{review.aiRecommendations}</p>
            </div>
          )}

          {review.teacherResponse && (
            <div className="mt-3 p-4 bg-green-50 rounded-lg border border-green-100">
              <p className="text-xs font-medium text-green-700 mb-1">Teacher response</p>
              <p className="text-sm text-green-900">{review.teacherResponse}</p>
            </div>
          )}

          {isTeacher && review.status === 'PendingTeacher' && !review.teacherResponse && (
            <div className="mt-4">
              <p className="text-xs font-medium text-gray-700 mb-2">Your response</p>
              <textarea
                className="input h-24 resize-none mb-2"
                placeholder="Write your response to this review..."
                value={response}
                onChange={e => setResponse(e.target.value)}
              />
              <button
                onClick={() => responseMutation.mutate(response)}
                disabled={responseMutation.isPending || !response.trim()}
                className="bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700 disabled:opacity-50"
              >
                {responseMutation.isPending ? 'Submitting...' : 'Submit response'}
              </button>
            </div>
          )}

          {isAdmin && (
            <div className="mt-4 flex gap-2">
              {['Draft', 'InProgress', 'PendingTeacher', 'Completed'].map(s => (
                <button
                  key={s}
                  onClick={() => statusMutation.mutate(s)}
                  className={`px-3 py-1.5 rounded-lg text-xs font-medium border transition-colors ${
                    review.status === s
                      ? 'bg-indigo-600 text-white border-indigo-600'
                      : 'border-gray-200 text-gray-600 hover:border-indigo-300'
                  }`}
                >
                  {s}
                </button>
              ))}
            </div>
          )}

          <p className="text-xs text-gray-400 mt-4">
            Created {new Date(review.createdAt).toLocaleDateString()}
            {review.completedAt && ` · Completed ${new Date(review.completedAt).toLocaleDateString()}`}
          </p>
        </div>
      )}
    </div>
  )
}

function StatusBadge({ status }) {
  const colors = {
    Draft: 'bg-gray-100 text-gray-600',
    InProgress: 'bg-amber-50 text-amber-600',
    PendingTeacher: 'bg-blue-50 text-blue-600',
    Completed: 'bg-green-50 text-green-600',
  }
  return (
    <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${colors[status] || 'bg-gray-100 text-gray-600'}`}>
      {status}
    </span>
  )
}

function ReviewForm({ onClose, onSuccess }) {
  const [form, setForm] = useState({
    teacherId: '',
    reviewCycle: '2025-26 End of Year',
    overallRating: 3,
    summary: '',
  })

  const { data: teachers = [] } = useQuery({
    queryKey: ['teachers'],
    queryFn: () => usersApi.getTeachers()
  })

  const set = (key, val) => setForm(f => ({ ...f, [key]: val }))

  const mutation = useMutation({
    mutationFn: () => reviewsApi.create(form),
    onSuccess
  })

  return (
    <div className="fixed inset-0 bg-black/30 flex items-center justify-center z-50">
      <div className="bg-white rounded-2xl shadow-xl w-full max-w-md mx-4">
        <div className="flex items-center justify-between px-6 py-4 border-b border-gray-100">
          <h2 className="text-base font-semibold text-gray-900">New performance review</h2>
          <button onClick={onClose} className="text-gray-400 hover:text-gray-600">
            <X size={18} />
          </button>
        </div>

        <div className="px-6 py-5 space-y-4">
          <Field label="Teacher">
            <select
              className="input"
              value={form.teacherId}
              onChange={e => set('teacherId', e.target.value)}
            >
              <option value="">Select a teacher...</option>
              {teachers.map(t => (
                <option key={t.id} value={t.id}>
                  {t.fullName} — {t.department}
                </option>
              ))}
            </select>
          </Field>
          <Field label="Review cycle">
            <input className="input" value={form.reviewCycle} onChange={e => set('reviewCycle', e.target.value)} />
          </Field>
          <Field label="Overall rating (1–5)">
            <div className="flex gap-2">
              {[1, 2, 3, 4, 5].map(n => (
                <button
                  key={n}
                  onClick={() => set('overallRating', n)}
                  className={`flex-1 py-2 rounded-lg text-sm font-medium border transition-colors ${
                    form.overallRating === n
                      ? 'bg-indigo-600 text-white border-indigo-600'
                      : 'border-gray-200 text-gray-600 hover:border-indigo-300'
                  }`}
                >
                  {n}
                </button>
              ))}
            </div>
          </Field>
          <Field label="Summary">
            <textarea
              className="input h-24 resize-none"
              value={form.summary}
              onChange={e => set('summary', e.target.value)}
            />
          </Field>
        </div>

        <div className="px-6 py-4 border-t border-gray-100 flex justify-between">
          <button onClick={onClose} className="text-sm text-gray-500 hover:text-gray-700">Cancel</button>
          <button
            onClick={() => mutation.mutate()}
            disabled={mutation.isPending}
            className="bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700 disabled:opacity-50"
          >
            {mutation.isPending ? 'Saving...' : 'Create review'}
          </button>
        </div>
      </div>
    </div>
  )
}

function Field({ label, children }) {
  return (
    <div>
      <label className="block text-sm font-medium text-gray-700 mb-1">{label}</label>
      {children}
    </div>
  )
}