(() => {
  const promptPre = document.getElementById('prompt-content');
  const toggleBtn = document.getElementById('toggle-prompt-btn');

  if (promptPre) {
    fetch('./PROMPT.md')
      .then((res) => {
        if (!res.ok) throw new Error(`HTTP ${res.status}`);
        return res.text();
      })
      .then((text) => {
        promptPre.textContent = text;
      })
      .catch(() => {
        promptPre.textContent =
          'No se pudo cargar PROMPT.md de forma dinámica. Puedes abrirlo directamente en ./PROMPT.md.';
      });
  }

  if (toggleBtn && promptPre) {
    toggleBtn.addEventListener('click', () => {
      const isCollapsed = promptPre.classList.toggle('collapsed');
      toggleBtn.textContent = isCollapsed ? 'Expandir texto completo' : 'Contraer vista';
      toggleBtn.setAttribute('aria-expanded', String(!isCollapsed));
    });
  }

  const lightbox = document.getElementById('lightbox');
  const lightboxImg = document.getElementById('lightbox-img');
  const lightboxCaption = document.getElementById('lightbox-caption');
  const lightboxClose = document.getElementById('lightbox-close');

  const closeLightbox = () => {
    if (!lightbox) return;
    lightbox.hidden = true;
    if (lightboxImg) lightboxImg.src = '';
  };

  document.querySelectorAll('.shot-card').forEach((card) => {
    card.addEventListener('click', () => {
      const img = card.querySelector('img');
      if (!img || !lightbox || !lightboxImg) return;
      lightboxImg.src = img.src;
      lightboxImg.alt = img.alt;
      if (lightboxCaption) {
        lightboxCaption.textContent = card.getAttribute('data-caption') || img.alt;
      }
      lightbox.hidden = false;
    });
  });

  if (lightboxClose) lightboxClose.addEventListener('click', closeLightbox);
  if (lightbox) {
    lightbox.addEventListener('click', (e) => {
      if (e.target === lightbox) closeLightbox();
    });
  }
  document.addEventListener('keydown', (e) => {
    if (e.key === 'Escape') closeLightbox();
  });
})();
