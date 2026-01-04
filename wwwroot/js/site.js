(function () {
  // Auto-hide toast after a few seconds (if present)
  const toastEl = document.querySelector('.toast');
  if (toastEl && window.bootstrap) {
    const t = new bootstrap.Toast(toastEl, { delay: 3500 });
    t.show();
  }

  // Confirm delete buttons (forms)
  document.addEventListener('submit', function (e) {
    const form = e.target;
    if (form.matches('[data-confirm="delete"]')) {
      const title = form.getAttribute('data-title') || 'this expense';
      const ok = confirm(`Delete ${title}? This cannot be undone.`);
      if (!ok) e.preventDefault();
    }
  });
})();
