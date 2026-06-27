function renderLayout(activePage, pageTitle, pageSub) {
  const user = getUser();
  if (!user) { window.location.href = 'index.html'; return; }

  const adminLinks = `
    <a href="dashboard.html" class="nav-item ${activePage==='dashboard'?'active':''}">
      <span class="nav-icon">📊</span> Dashboard
    </a>
    <a href="employees.html" class="nav-item ${activePage==='employees'?'active':''}">
      <span class="nav-icon">👥</span> Employees
    </a>
    <a href="tasks.html" class="nav-item ${activePage==='tasks'?'active':''}">
      <span class="nav-icon">✅</span> All Tasks
    </a>`;

  const employeeLinks = `
    <a href="my-tasks.html" class="nav-item ${activePage==='my-tasks'?'active':''}">
      <span class="nav-icon">✅</span> My Tasks
    </a>`;

  document.body.innerHTML = `
    <div class="app-layout">
      <aside class="sidebar">
        <div class="sidebar-logo">
          <div class="logo-icon">⚡</div>
          <span class="logo-text">TaskManager</span>
        </div>
        <div class="sidebar-user">
          <div class="user-name">${user.name}</div>
          <span class="user-role">${user.role}</span>
        </div>
        <nav class="sidebar-nav">
          ${user.role === 'Admin' ? adminLinks : employeeLinks}
        </nav>
        <div class="sidebar-footer">
          <button class="nav-item" onclick="logout()" style="color:var(--danger)">
            <span class="nav-icon">🚪</span> Sign Out
          </button>
        </div>
      </aside>
      <div class="main-content">
        <header class="topbar">
          <div>
            <div class="page-title">${pageTitle}</div>
            ${pageSub ? `<div class="page-sub">${pageSub}</div>` : ''}
          </div>
        </header>
        <main class="content-area" id="page-content"></main>
      </div>
    </div>
    <div id="toast-container"></div>
    <div id="modal-root"></div>
  `;
}

function logout() {
  clearAuth();
  window.location.href = 'index.html';
}

function toast(msg, type = 'info') {
  const container = document.getElementById('toast-container');
  const el = document.createElement('div');
  el.className = `toast toast-${type}`;
  const icons = { success: '✓', error: '✕', info: 'ℹ' };
  el.innerHTML = `<span>${icons[type]||'ℹ'}</span><span>${msg}</span>`;
  container.appendChild(el);
  setTimeout(() => el.remove(), 3500);
}

function showModal(html) {
  const root = document.getElementById('modal-root');
  root.innerHTML = `<div class="modal-overlay" onclick="closeModalOnOverlay(event)">${html}</div>`;
}

function closeModal() {
  document.getElementById('modal-root').innerHTML = '';
}

function closeModalOnOverlay(e) {
  if (e.target === e.currentTarget) closeModal();
}

function formatDate(d) {
  if (!d) return '—';
  return new Date(d).toLocaleDateString('en-IN', { day: '2-digit', month: 'short', year: 'numeric' });
}

function isOverdue(task) {
  return new Date(task.dueDate) < new Date() && task.status !== 'Completed';
}

function priorityBadge(p) {
  return `<span class="badge badge-${p.toLowerCase()}">${p}</span>`;
}

function statusBadge(s) {
  const key = s.toLowerCase().replace(' ','');
  return `<span class="badge badge-${key}">${s}</span>`;
}
