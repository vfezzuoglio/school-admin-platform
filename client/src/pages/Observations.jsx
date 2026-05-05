import { useState } from 'react'
import { useQuery, useMutation, useQueryClient } from '@tanstack/react-query'
import { observationsApi, usersApi } from '../services/api'
import { useAuth } from '../context/AuthContext'
import { Plus, X, ChevronDown, ChevronUp } from 'lucide-react'

export default function Observations() {
  const { user } = useAuth()
  const queryClient = useQueryClient()
  const [showForm, setShowForm] = useState(false)
  const [selected, setSelected] = useState(null)
  const isAdmin = user?.role === 'Admin' || user?.role === 'Principal'

  const { data: observations = [], isLoading } = useQuery({
    queryKey: ['observations'],
    queryFn: () => observationsApi.getAll()
  })

  return (
    <div className="p-6">
      <div className="flex items-center justify-between mb-6">
        <div>
          <h1 className="text-xl font-semibold text-gray-900">Observations</h1>
          <p className="text-sm text-gray-500 mt-0.5">Classroom observation records</p>
        </div>
        {isAdmin && (
          <button
            onClick={() => setShowForm(true)}
            className="flex items-center gap-2 bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700 transition-colors"
          >
            <Plus size={16} />
            New observation
          </button>
        )}
      </div>

      {isLoading ? (
        <div className="text-sm text-gray-400">Loading...</div>
      ) : observations.length === 0 ? (
        <div className="bg-white rounded-xl border border-gray-200 px-5 py-12 text-center">
          <p className="text-gray-400 text-sm">No observations yet</p>
        </div>
      ) : (
        <div className="space-y-3">
          {observations.map(obs => (
            <ObservationCard
              key={obs.id}
              obs={obs}
              isAdmin={isAdmin}
              selected={selected}
              setSelected={setSelected}
            />
          ))}
        </div>
      )}

      {showForm && isAdmin && (
        <ObservationForm
          onClose={() => setShowForm(false)}
          onSuccess={() => {
            setShowForm(false)
            queryClient.invalidateQueries({ queryKey: ['observations'] })
          }}
        />
      )}
    </div>
  )
}

function ObservationCard({ obs, isAdmin, selected, setSelected }) {
  const isOpen = selected === obs.id
  const avgScore = ((obs.instructionRating + obs.engagementRating +
    obs.classroomManagementRating + obs.professionalPracticeRating) / 4).toFixed(1)

  return (
    <div className="bg-white rounded-xl border border-gray-200">
      <button
        className="w-full px-5 py-4 flex items-center justify-between text-left"
        onClick={() => setSelected(isOpen ? null : obs.id)}
      >
        <div className="flex items-center gap-4">
          <div className="text-center">
            <p className="text-lg font-semibold text-gray-900">{avgScore}</p>
            <p className="text-xs text-gray-400">/4</p>
          </div>
          <div>
            <p className="text-sm font-medium text-gray-900">{obs.teacher?.fullName}</p>
            <p className="text-xs text-gray-400">
              {obs.subject} · {obs.gradeLevel} · {new Date(obs.observationDate).toLocaleDateString()}
            </p>
          </div>
        </div>
        <div className="flex items-center gap-3">
          <StatusBadge status={obs.status} />
          {isOpen
            ? <ChevronUp size={16} className="text-gray-400" />
            : <ChevronDown size={16} className="text-gray-400" />}
        </div>
      </button>

      {isOpen && (
        <div className="px-5 pb-5 border-t border-gray-50">
          <div className="grid grid-cols-4 gap-3 mt-4 mb-5">
            {[
              { label: 'Instruction', value: obs.instructionRating },
              { label: 'Engagement', value: obs.engagementRating },
              { label: 'Classroom mgmt', value: obs.classroomManagementRating },
              { label: 'Professional', value: obs.professionalPracticeRating },
            ].map(({ label, value }) => (
              <div key={label} className="bg-gray-50 rounded-lg p-3 text-center">
                <p className="text-xl font-semibold text-gray-900">{value}</p>
                <p className="text-xs text-gray-400 mt-0.5">{label}</p>
              </div>
            ))}
          </div>

          <div className="space-y-3">
            <NoteRow label="Strengths" value={obs.strengths} color="green" />
            <NoteRow label="Areas for growth" value={obs.areasForGrowth} color="amber" />
            <NoteRow label="Next steps" value={obs.nextSteps} color="blue" />
          </div>

          <AiSummaryPanel obsId={obs.id} existingSummary={obs.aiSummary} isAdmin={isAdmin} />

          <p className="text-xs text-gray-400 mt-4">
            Observed by {obs.observer?.fullName} · {obs.studentCount} students
          </p>
        </div>
      )}
    </div>
  )
}

function NoteRow({ label, value, color }) {
  const colors = {
    green: 'border-green-200 bg-green-50',
    amber: 'border-amber-200 bg-amber-50',
    blue: 'border-blue-200 bg-blue-50',
  }
  return (
    <div className={`border rounded-lg p-3 ${colors[color]}`}>
      <p className="text-xs font-medium text-gray-500 mb-1">{label}</p>
      <p className="text-sm text-gray-700">{value}</p>
    </div>
  )
}

function StatusBadge({ status }) {
  const colors = {
    Draft: 'bg-gray-100 text-gray-600',
    Submitted: 'bg-blue-50 text-blue-600',
    Acknowledged: 'bg-green-50 text-green-600',
    Closed: 'bg-gray-50 text-gray-400',
  }
  return (
    <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${colors[status] || 'bg-gray-100 text-gray-600'}`}>
      {status}
    </span>
  )
}

function AiSummaryPanel({ obsId, existingSummary, isAdmin }) {
  const queryClient = useQueryClient()
  const [summary, setSummary] = useState(existingSummary)
  const [loading, setLoading] = useState(false)
  const [error, setError] = useState('')

  const handleGenerate = async () => {
    setLoading(true)
    setError('')
    try {
      const data = await observationsApi.generateSummary(obsId)
      setSummary(data.summary)
      queryClient.invalidateQueries({ queryKey: ['observations'] })
    } catch {
      setError('Failed to generate summary. Check your API key.')
    } finally {
      setLoading(false)
    }
  }

  if (!isAdmin && !summary) return null

  return (
    <div className="mt-4 p-4 bg-indigo-50 rounded-lg border border-indigo-100">
      <div className="flex items-center justify-between mb-2">
        <p className="text-xs font-medium text-indigo-700">AI summary</p>
        {isAdmin && (
          <button
            onClick={handleGenerate}
            disabled={loading}
            className="text-xs text-indigo-600 hover:text-indigo-800 font-medium disabled:opacity-50"
          >
            {loading ? 'Generating...' : summary ? 'Regenerate' : 'Generate with AI'}
          </button>
        )}
      </div>
      {error && <p className="text-xs text-red-500 mb-2">{error}</p>}
      {loading && (
        <div className="flex items-center gap-2">
          <div className="w-1.5 h-1.5 bg-indigo-400 rounded-full animate-bounce" />
          <div className="w-1.5 h-1.5 bg-indigo-400 rounded-full animate-bounce delay-100" />
          <div className="w-1.5 h-1.5 bg-indigo-400 rounded-full animate-bounce delay-200" />
          <span className="text-xs text-indigo-500 ml-1">Claude is analyzing the observation...</span>
        </div>
      )}
      {summary && !loading && (
        <p className="text-sm text-indigo-900 leading-relaxed">{summary}</p>
      )}
      {!summary && !loading && isAdmin && (
        <p className="text-xs text-indigo-400">
          Click "Generate with AI" to create a professional summary from the observation data.
        </p>
      )}
    </div>
  )
}

function ObservationForm({ onClose, onSuccess }) {
  const [step, setStep] = useState(1)
  const [form, setForm] = useState({
    teacherId: '',
    observationDate: new Date().toISOString().split('T')[0],
    subject: '',
    gradeLevel: '',
    studentCount: '',
    instructionRating: 0,
    engagementRating: 0,
    classroomManagementRating: 0,
    professionalPracticeRating: 0,
    strengths: '',
    areasForGrowth: '',
    nextSteps: '',
  })

  const { data: teachers = [] } = useQuery({
    queryKey: ['teachers'],
    queryFn: () => usersApi.getTeachers()
  })

  const set = (key, val) => setForm(f => ({ ...f, [key]: val }))

  const mutation = useMutation({
    mutationFn: () => observationsApi.create({
      ...form,
      studentCount: parseInt(form.studentCount),
      observationDate: new Date(form.observationDate).toISOString(),
    }),
    onSuccess
  })

  return (
    <div className="fixed inset-0 bg-black/30 flex items-center justify-center z-50">
      <div className="bg-white rounded-2xl shadow-xl w-full max-w-lg mx-4">
        <div className="flex items-center justify-between px-6 py-4 border-b border-gray-100">
          <div>
            <h2 className="text-base font-semibold text-gray-900">New observation</h2>
            <p className="text-xs text-gray-400">Step {step} of 3</p>
          </div>
          <button onClick={onClose} className="text-gray-400 hover:text-gray-600">
            <X size={18} />
          </button>
        </div>

        <div className="px-6 py-5">
          {step === 1 && (
            <div className="space-y-4">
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
              <div className="grid grid-cols-2 gap-3">
                <Field label="Subject">
                  <input className="input" value={form.subject} onChange={e => set('subject', e.target.value)} />
                </Field>
                <Field label="Grade level">
                  <input className="input" value={form.gradeLevel} onChange={e => set('gradeLevel', e.target.value)} />
                </Field>
              </div>
              <div className="grid grid-cols-2 gap-3">
                <Field label="Date">
                  <input type="date" className="input" value={form.observationDate} onChange={e => set('observationDate', e.target.value)} />
                </Field>
                <Field label="Student count">
                  <input type="number" className="input" value={form.studentCount} onChange={e => set('studentCount', e.target.value)} />
                </Field>
              </div>
            </div>
          )}

          {step === 2 && (
            <div className="space-y-4">
              {[
                { key: 'instructionRating', label: 'Instruction quality' },
                { key: 'engagementRating', label: 'Student engagement' },
                { key: 'classroomManagementRating', label: 'Classroom management' },
                { key: 'professionalPracticeRating', label: 'Professional practice' },
              ].map(({ key, label }) => (
                <div key={key}>
                  <p className="text-sm font-medium text-gray-700 mb-2">{label}</p>
                  <div className="flex gap-2">
                    {[1, 2, 3, 4].map(n => (
                      <button
                        key={n}
                        onClick={() => set(key, n)}
                        className={`flex-1 py-2 rounded-lg text-sm font-medium border transition-colors ${
                          form[key] === n
                            ? 'bg-indigo-600 text-white border-indigo-600'
                            : 'border-gray-200 text-gray-600 hover:border-indigo-300'
                        }`}
                      >
                        {n}
                      </button>
                    ))}
                  </div>
                </div>
              ))}
            </div>
          )}

          {step === 3 && (
            <div className="space-y-4">
              <Field label="Strengths">
                <textarea className="input h-20 resize-none" value={form.strengths} onChange={e => set('strengths', e.target.value)} />
              </Field>
              <Field label="Areas for growth">
                <textarea className="input h-20 resize-none" value={form.areasForGrowth} onChange={e => set('areasForGrowth', e.target.value)} />
              </Field>
              <Field label="Next steps">
                <textarea className="input h-20 resize-none" value={form.nextSteps} onChange={e => set('nextSteps', e.target.value)} />
              </Field>
            </div>
          )}
        </div>

        <div className="px-6 py-4 border-t border-gray-100 flex justify-between">
          <button
            onClick={() => step > 1 ? setStep(s => s - 1) : onClose()}
            className="text-sm text-gray-500 hover:text-gray-700"
          >
            {step === 1 ? 'Cancel' : 'Back'}
          </button>
          {step < 3 ? (
            <button
              onClick={() => setStep(s => s + 1)}
              className="bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700"
            >
              Next
            </button>
          ) : (
            <button
              onClick={() => mutation.mutate()}
              disabled={mutation.isPending}
              className="bg-indigo-600 text-white px-4 py-2 rounded-lg text-sm font-medium hover:bg-indigo-700 disabled:opacity-50"
            >
              {mutation.isPending ? 'Saving...' : 'Save observation'}
            </button>
          )}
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