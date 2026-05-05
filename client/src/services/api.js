import axios from 'axios'

const api = axios.create({ baseURL: '/api' })

api.interceptors.request.use(config => {
  const token = localStorage.getItem('token')
  if (token) config.headers.Authorization = `Bearer ${token}`
  return config
})

api.interceptors.response.use(
  res => res,
  err => {
    if (err.response?.status === 401) {
      localStorage.removeItem('token')
      localStorage.removeItem('user')
      window.location.href = '/login'
    }
    return Promise.reject(err)
  }
)

export const authApi = {
  login: (data) => api.post('/auth/login', data).then(r => r.data),
  register: (data) => api.post('/auth/register', data).then(r => r.data),
}

export const observationsApi = {
  getAll: (teacherId) => api.get('/observations', { params: { teacherId } }).then(r => r.data),
  getById: (id) => api.get(`/observations/${id}`).then(r => r.data),
  create: (data) => api.post('/observations', data).then(r => r.data),
  update: (id, data) => api.put(`/observations/${id}`, data).then(r => r.data),
  updateStatus: (id, status) => api.patch(`/observations/${id}/status`, { status }).then(r => r.data),
  generateSummary: (id) => api.post(`/observations/${id}/ai-summary`).then(r => r.data),
}

export const goalsApi = {
  getAll: (userId) => api.get('/goals', { params: { userId } }).then(r => r.data),
  getById: (id) => api.get(`/goals/${id}`).then(r => r.data),
  create: (data) => api.post('/goals', data).then(r => r.data),
  update: (id, data) => api.put(`/goals/${id}`, data).then(r => r.data),
  updateProgress: (id, percent) => api.patch(`/goals/${id}/progress`, { percent }).then(r => r.data),
  delete: (id) => api.delete(`/goals/${id}`).then(r => r.data),
}

export const notesApi = {
  getAll: (params) => api.get('/notes', { params }).then(r => r.data),
  create: (data) => api.post('/notes', data).then(r => r.data),
  delete: (id) => api.delete(`/notes/${id}`).then(r => r.data),
}

export const reviewsApi = {
  getAll: (teacherId) => api.get('/reviews', { params: { teacherId } }).then(r => r.data),
  getById: (id) => api.get(`/reviews/${id}`).then(r => r.data),
  create: (data) => api.post('/reviews', data).then(r => r.data),
  updateStatus: (id, status) => api.patch(`/reviews/${id}/status`, { status }).then(r => r.data),
  submitResponse: (id, response) => api.patch(`/reviews/${id}/response`, { response }).then(r => r.data),
}

export const usersApi = {
  getTeachers: () => api.get('/users/teachers').then(r => r.data),
  getAll: () => api.get('/users').then(r => r.data),
}

export default api