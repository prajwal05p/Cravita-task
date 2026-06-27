const API_BASE = 'https://localhost:13393/api';

function getToken() { return localStorage.getItem('token'); }
function getUser() { return JSON.parse(localStorage.getItem('user') || 'null'); }
function setAuth(token, user) {
  localStorage.setItem('token', token);
  localStorage.setItem('user', JSON.stringify(user));
}
function clearAuth() {
  localStorage.removeItem('token');
  localStorage.removeItem('user');
}
function isAdmin() { return getUser()?.role === 'Admin'; }

async function request(path, options = {}) {
  const token = getToken();
  const res = await fetch(`${API_BASE}${path}`, {
    ...options,
    headers: {
      'Content-Type': 'application/json',
      ...(token ? { 'Authorization': `Bearer ${token}` } : {}),
      ...options.headers
    }
  });
  if (res.status === 401) { clearAuth(); window.location.href = 'index.html'; return; }
  const data = res.status !== 204 ? await res.json() : null;
  if (!res.ok) throw new Error(data?.message || `Error ${res.status}`);
  return data;
}

const API = {
  login: (body) => request('/Auth/login', { method: 'POST', body: JSON.stringify(body) }),
  register: (body) => request('/Auth/register', { method: 'POST', body: JSON.stringify(body) }),
  dashboard: () => request('/Tasks/dashboard'),
  employees: (page=1, pageSize=10, search='') => request(`/Employees?page=${page}&pageSize=${pageSize}&search=${encodeURIComponent(search)}`),
  getEmployee: (id) => request(`/Employees/${id}`),
  updateEmployee: (id, body) => request(`/Employees/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
  deleteEmployee: (id) => request(`/Employees/${id}`, { method: 'DELETE' }),
  tasks: (params={}) => {
    const q = new URLSearchParams(Object.fromEntries(Object.entries(params).filter(([,v])=>v!==''&&v!=null)));
    return request(`/Tasks?${q}`);
  },
  myTasks: (params={}) => {
    const q = new URLSearchParams(Object.fromEntries(Object.entries(params).filter(([,v])=>v!==''&&v!=null)));
    return request(`/Tasks/my?${q}`);
  },
  createTask: (body) => request('/Tasks', { method: 'POST', body: JSON.stringify(body) }),
  updateTask: (id, body) => request(`/Tasks/${id}`, { method: 'PUT', body: JSON.stringify(body) }),
  updateTaskStatus: (id, status) => request(`/Tasks/${id}/status`, { method: 'PATCH', body: JSON.stringify({ status }) }),
  deleteTask: (id) => request(`/Tasks/${id}`, { method: 'DELETE' }),
};
