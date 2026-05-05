import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { goalsApi } from '../services/api'
import { useAuth } from '../context/AuthContext'
import { Plus, X } from 'lucide-react'

export default function Goals() {
  const { user } = useAuth()
  const queryClient = useQueryClient()
  const [showForm, setShowForm] = useState(false)

  const { data: goals = [], isLoading } = useQuery({
    queryKey: ['goals'],
    queryFn: () => goalsApi.getAll()
  })

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-xl font-semibold text-gray-900">Goals</h1>
          <p className="text-sm text-gray-500 mt-0.5">Track progress toward professional goals</p>
        </div>
        <button
          onClick={() => setShowForm(true)}
          className="flex items-center gap-2 bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700 transition-colors"
        >
          <Plus size={16} />
          New goal
        </button>
      </div>

      {isLoading ? (
        <div className="text-sm text-gray-400">Loading...</div>
      ) : goals.length === 0 ? (
        <div className="bg-white rounded-xl border border-gray-200 px-5 py-12 text-center">
          <p className="text-gray-400 text-sm">No goals yet</p>
        </div>
      ) : (
        <div className="grid grid-cols-2 gap-4">
          {goals.map(goal => (
            <GoalCard
              key={goal.id}
              goal={goal}
              onUpdate={() => queryClient.invalidateQueries({ queryKey: ['goals'] })}
            />
          ))}
        </div>
      )}

      {showForm && (
        <GoalForm
          onClose={() => setShowForm(false)}
          onSuccess={() => {
            setShowForm(false)
            queryClient.invalidateQueries({ queryKey: ['goals'] })
          }}
          currentUser={user}
        />
      )}
    </div>
  )
}

function GoalCard({ goal, onUpdate }) {
  const { user } = useAuth()
  const canEdit = user?.role !== 'Teacher' || goal.user?.id === user?.id

  const progressMutation = useMutation({
    mutationFn: (percent) => goalsApi.updateProgress(goal.id, percent),
    onSuccess: onUpdate
  })

  const categoryColors = {
    Instruction: 'bg-blue-50 text-blue-600',
    ProfessionalDevelopment: 'bg-purple-50 text-purple-600',
    StudentOutcomes: 'bg-green-50 text-green-600',
    Leadership: 'bg-amber-50 text-amber-600',
  }

  const statusColors = {
    NotStarted: 'text-gray-400',
    InProgress: 'text-amber-500',
    Completed: 'text-green-500',
    Paused: 'text-gray-400',
  }

  return (
    <div className="bg-white rounded-xl border border-gray-200 p-5">
      {/* Top row */}
      <div className="flex items-start justify-between mb-3">
        <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${categoryColors[goal.category] || 'bg-gray-100 text-gray-600'}`}>
          {goal.category}
        </span>
        <span className={`text-xs font-medium ${statusColors[goal.status]}`}>
          {goal.status}
        </span>
      </div>

      {/* Title */}
      <h3 className="text-sm font-semibold text-gray-900 mb-1">{goal.title}</h3>
      <p className="text-xs text-gray-500 mb-4 line-clamp-2">{goal.description}</p>

      {/* Progress bar */}
      <div className="mb-3">
        <div className="flex justify-between items-center mb-1.5">
          <span className="text-xs text-gray-400">Progress</span>
          <span className="text-xs font-medium text-gray-700">{goal.progressPercent}%</span>
        </div>
        <div className="h-2 bg-gray-100 rounded-full">
          <div
            className="h-2 bg-indigo-500 rounded-full transition-all"
            style={{ width: `${goal.progressPercent}%` }}
          />
        </div>
      </div>

      {/* Progress buttons */}
      {canEdit && (
        <div className="flex gap-2">
          {[0, 25, 50, 75, 100].map(p => (
            <button
              key={p}
              onClick={() => progressMutation.mutate(p)}
              className={`flex-1 py-1 rounded text-xs transition-colors ${
                goal.progressPercent === p
                  ? 'bg-indigo-600 text-white'
                  : 'bg-gray-50 text-gray-500 hover:bg-gray-100'
              }`}
            >
              {p}%
            </button>
          ))}
        </div>
      )}

      {/* Footer */}
      <div className="mt-3 pt-3 border-t border-gray-50 flex justify-between">
        <span className="text-xs text-gray-400">{goal.user?.fullName}</span>
        <span className="text-xs text-gray-400">
          Due {new Date(goal.dueDate).toLocaleDateString()}
        </span>
      </div>
    </div>
  )
}

function GoalForm({ onClose, onSuccess, currentUser }) {
  const [form, setForm] = useState({
    title: '',
    description: '',
    category: 'Instruction',
    dueDate: '',
    userId: currentUser?.id || '',
  })

  const set = (key, val) => setForm(f => ({ ...f, [key]: val }))

  const mutation = useMutation({
    mutationFn: () => goalsApi.create({
      ...form,
      dueDate: new Date(form.dueDate).toISOString(),
    }),
    onSuccess
  })

  return (
    <div className="fixed inset-0 bg-black/30 flex items-center justify-center z-50">
      <div className="bg-white rounded-2xl shadow-xl w-full max-w-md mx-4">
        <div className="flex items-center justify-between px-6 py-4 border-b border-gray-100">
          <h2 className="text-base font-semibold text-gray-900">New goal</h2>
          <button onClick={onClose} className="text-gray-400 hover:text-gray-600">
            <X size={18} />
          </button>
        </div>

        <div className="px-6 py-5 space-y-4">
          <Field label="Title">
            <input className="input" value={form.title} onChange={e => set('title', e.target.value)} />
          </Field>
          <Field label="Description">
            <textarea className="input h-20 resize-none" value={form.description} onChange={e => set('description', e.target.value)} />
          </Field>
          <Field label="Category">
            <select className="input" value={form.category} onChange={e => set('category', e.target.value)}>
              <option value="Instruction">Instruction</option>
              <option value="ProfessionalDevelopment">Professional Development</option>
              <option value="StudentOutcomes">Student Outcomes</option>
              <option value="Leadership">Leadership</option>
            </select>
          </Field>
          <Field label="Due date">
            <input type="date" className="input" value={form.dueDate} onChange={e => set('dueDate', e.target.value)} />
          </Field>
        </div>

        <div className="px-6 py-4 border-t border-gray-100 flex justify-between">
          <button onClick={onClose} className="text-sm text-gray-500 hover:text-gray-700">Cancel</button>
          <button
            onClick={() => mutation.mutate()}
            disabled={mutation.isPending}
            className="bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700 disabled:opacity-50"
          >
            {mutation.isPending ? 'Saving...' : 'Save goal'}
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