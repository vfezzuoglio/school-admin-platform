import { useQuery } from '@tanstack/react-query'
import { observationsApi, goalsApi, reviewsApi } from '../services/api'
import { useAuth } from '../context/AuthContext'
import { Eye, Target, ClipboardList, TrendingUp } from 'lucide-react'
import { LineChart, Line, XAxis, YAxis, Tooltip, ResponsiveContainer, BarChart, Bar } from 'recharts'
export default function Dashboard() {
  const { user } = useAuth()

  const { data: observations = [] } = useQuery({
    queryKey: ['observations'],
    queryFn: () => observationsApi.getAll()
  })

  const { data: goals = [] } = useQuery({
    queryKey: ['goals'],
    queryFn: () => goalsApi.getAll()
  })

  const { data: reviews = [] } = useQuery({
    queryKey: ['reviews'],
    queryFn: () => reviewsApi.getAll()
  })

  const stats = [
    {
      label: 'Total observations',
      value: observations.length,
      icon: Eye,
      color: 'bg-blue-50 text-blue-600'
    },
    {
      label: 'Active goals',
      value: goals.filter(g => g.status === 'InProgress').length,
      icon: Target,
      color: 'bg-green-50 text-green-600'
    },
    {
      label: 'Pending reviews',
      value: reviews.filter(r => r.status !== 'Completed').length,
      icon: ClipboardList,
      color: 'bg-amber-50 text-amber-600'
    },
    {
      label: 'Avg observation score',
      value: observations.length
        ? (observations.reduce((sum, o) =>
            sum + (o.instructionRating + o.engagementRating +
                   o.classroomManagementRating + o.professionalPracticeRating) / 4, 0
          ) / observations.length).toFixed(1)
        : '—',
      icon: TrendingUp,
      color: 'bg-indigo-50 text-indigo-600'
    },
  ]

  return (
    <div className="p-6">
      {/* Header */}
      <div className="mb-6">
        <h1 className="text-xl font-semibold text-gray-900">
          Welcome back, {user?.fullName?.split(' ')[0]}
        </h1>
        <p className="text-gray-500 text-sm mt-0.5">
          Here's what's happening at your school today
        </p>
      </div>

      {/* Stat cards */}
      <div className="grid grid-cols-4 gap-4 mb-8">
        {stats.map(({ label, value, icon: Icon, color }) => (
          <div key={label} className="bg-white rounded-xl border border-gray-200 p-4">
            <div className={`w-9 h-9 rounded-lg ${color} flex items-center justify-center mb-3`}>
              <Icon size={18} />
            </div>
            <p className="text-2xl font-semibold text-gray-900">{value}</p>
            <p className="text-xs text-gray-500 mt-0.5">{label}</p>
          </div>
        ))}
      </div>
      {/* Charts row */}
<div className="grid grid-cols-2 gap-4 mb-6">
  {/* Observation scores over time */}
  <div className="bg-white rounded-xl border border-gray-200 p-5">
    <h2 className="text-sm font-medium text-gray-900 mb-4">Observation scores</h2>
    <ResponsiveContainer width="100%" height={180}>
      <LineChart data={observations.map(o => ({
        name: o.teacher?.fullName?.split(' ')[1],
        score: ((o.instructionRating + o.engagementRating +
          o.classroomManagementRating + o.professionalPracticeRating) / 4).toFixed(1)
      }))}>
        <XAxis dataKey="name" tick={{ fontSize: 11 }} />
        <YAxis domain={[1, 4]} tick={{ fontSize: 11 }} />
        <Tooltip />
        <Line
          type="monotone"
          dataKey="score"
          stroke="#6366f1"
          strokeWidth={2}
          dot={{ fill: '#6366f1', r: 4 }}
        />
      </LineChart>
    </ResponsiveContainer>
  </div>

  {/* Goals by category */}
  <div className="bg-white rounded-xl border border-gray-200 p-5">
    <h2 className="text-sm font-medium text-gray-900 mb-4">Goals by status</h2>
    <ResponsiveContainer width="100%" height={180}>
      <BarChart data={[
        { name: 'Not started', count: goals.filter(g => g.status === 'NotStarted').length },
        { name: 'In progress', count: goals.filter(g => g.status === 'InProgress').length },
        { name: 'Completed', count: goals.filter(g => g.status === 'Completed').length },
        { name: 'Paused', count: goals.filter(g => g.status === 'Paused').length },
      ]}>
        <XAxis dataKey="name" tick={{ fontSize: 11 }} />
        <YAxis allowDecimals={false} tick={{ fontSize: 11 }} />
        <Tooltip />
        <Bar dataKey="count" fill="#6366f1" radius={[4, 4, 0, 0]} />
      </BarChart>
    </ResponsiveContainer>
  </div>
</div>

      {/* Recent observations */}
      <div className="bg-white rounded-xl border border-gray-200">
        <div className="px-5 py-4 border-b border-gray-100">
          <h2 className="text-sm font-medium text-gray-900">Recent observations</h2>
        </div>
        {observations.length === 0 ? (
          <div className="px-5 py-8 text-center text-sm text-gray-400">
            No observations yet
          </div>
        ) : (
          <div className="divide-y divide-gray-50">
            {observations.slice(0, 5).map(obs => (
              <div key={obs.id} className="px-5 py-3 flex items-center justify-between">
                <div>
                  <p className="text-sm font-medium text-gray-900">
                    {obs.teacher?.fullName}
                  </p>
                  <p className="text-xs text-gray-400">
                    {obs.subject} · {obs.gradeLevel} · {new Date(obs.observationDate).toLocaleDateString()}
                  </p>
                </div>
                <div className="flex items-center gap-3">
                  <span className="text-sm font-medium text-gray-700">
                    {((obs.instructionRating + obs.engagementRating +
                       obs.classroomManagementRating + obs.professionalPracticeRating) / 4).toFixed(1)}
                    <span className="text-gray-400 font-normal">/4</span>
                  </span>
                  <StatusBadge status={obs.status} />
                </div>
              </div>
            ))}
          </div>
        )}
      </div>
    </div>
  )
}

function StatusBadge({ status }) {
  const colors = {
    Draft: 'bg-gray-100 text-gray-600',
    Submitted: 'bg-blue-50 text-blue-600',
    Acknowledged: 'bg-green-50 text-green-600',
    Closed: 'bg-gray-50 text-gray-400',
    InProgress: 'bg-amber-50 text-amber-600',
    Completed: 'bg-green-50 text-green-600',
    NotStarted: 'bg-gray-100 text-gray-500',
  }
  return (
    <span className={`text-xs px-2 py-0.5 rounded-full font-medium ${colors[status] || 'bg-gray-100 text-gray-600'}`}>
      {status}
    </span>
  )
}