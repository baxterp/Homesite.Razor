(function () {
  'use strict';

  /* ---------- Footer year ---------- */
  var yearEl = document.getElementById('footer-year');
  if (yearEl) yearEl.textContent = String(new Date().getFullYear());

  /* ---------- Hero reveal ---------- */
  setTimeout(function () {
    ['hero-name-first', 'hero-name-last', 'hero-subtitle', 'hero-socials', 'hero-contact', 'hero-cms'].forEach(function (id) {
      var el = document.getElementById(id);
      if (el) el.classList.add('revealed');
    });
  }, 300);

  /* ---------- Navbar scroll state ---------- */
  var nav = document.getElementById('navbar');
  function updateNav() {
    if (nav) nav.classList.toggle('scrolled', window.scrollY > 10);
  }
  window.addEventListener('scroll', updateNav);
  updateNav();

  /* ---------- Smooth scrolling ---------- */
  function scrollToTarget(target) {
    if (!target) {
      window.scrollTo({ top: 0, behavior: 'smooth' });
      return;
    }
    var section = document.querySelector(target);
    if (section && nav) {
      window.scrollTo({
        top: section.offsetTop - nav.offsetHeight,
        behavior: 'smooth'
      });
    }
  }

  document.querySelectorAll('a[href="#"], a[href^="#"]').forEach(function (link) {
    link.addEventListener('click', function (e) {
      e.preventDefault();
      var href = link.getAttribute('href');
      scrollToTarget(href === '#' ? null : href);
      closeMenu();
    });
  });

  /* ---------- Mobile menu ---------- */
  var menuButton = document.getElementById('menu-button');
  var mobileMenu = document.getElementById('mobile-menu');

  function closeMenu() {
    if (mobileMenu) {
      mobileMenu.hidden = true;
      if (menuButton) menuButton.setAttribute('aria-expanded', 'false');
    }
  }

  if (menuButton && mobileMenu) {
    menuButton.addEventListener('click', function () {
      var isOpen = !mobileMenu.hidden;
      mobileMenu.hidden = isOpen;
      menuButton.setAttribute('aria-expanded', String(!isOpen));
    });
  }

  /* ---------- Testimonials carousel ---------- */
  var track = document.getElementById('carousel-track');
  var dots = Array.prototype.slice.call(document.querySelectorAll('#carousel-dots .dot'));
  var slideCount = dots.length;
  var current = 0;
  var autoTimer = null;
  var resumeTimer = null;

  function goTo(index) {
    if (!track) return;
    current = (index + slideCount) % slideCount;
    track.style.transform = 'translateX(-' + current * 100 + '%)';
    dots.forEach(function (dot, i) {
      dot.classList.toggle('active', i === current);
    });
  }

  function startAuto() {
    stopAuto();
    autoTimer = setInterval(function () {
      goTo(current + 1);
    }, 4000);
  }

  function stopAuto() {
    if (autoTimer) {
      clearInterval(autoTimer);
      autoTimer = null;
    }
  }

  function manualNavigate(index) {
    goTo(index);
    stopAuto();
    if (resumeTimer) clearTimeout(resumeTimer);
    resumeTimer = setTimeout(startAuto, 5000);
  }

  var prevBtn = document.getElementById('testimonial-prev');
  var nextBtn = document.getElementById('testimonial-next');
  if (prevBtn) prevBtn.addEventListener('click', function () { manualNavigate(current - 1); });
  if (nextBtn) nextBtn.addEventListener('click', function () { manualNavigate(current + 1); });

  dots.forEach(function (dot) {
    dot.addEventListener('click', function () {
      manualNavigate(parseInt(dot.getAttribute('data-index'), 10));
    });
  });

  var carousel = document.getElementById('carousel');
  if (carousel) {
    carousel.addEventListener('mouseenter', stopAuto);
    carousel.addEventListener('mouseleave', startAuto);
  }

  if (slideCount > 0) startAuto();

  /* ---------- Virtual-me chat ---------- */
  var chatForm = document.getElementById('chat-form');
  var chatInput = document.getElementById('chat-input');
  var chatMessages = document.getElementById('chat-messages');
  var chatSend = document.getElementById('chat-send');
  var chatStatus = document.getElementById('chat-status-message');
  var chatHistory = [];

  function appendChatMessage(role, text) {
    var message = document.createElement('div');
    message.className = 'chat-message ' + role;

    var label = document.createElement('span');
    label.className = 'chat-message-label';
    label.textContent = role === 'user-message' ? 'You' : 'Virtual Baxter';

    var content = document.createElement('p');
    content.textContent = text;

    message.appendChild(label);
    message.appendChild(content);
    chatMessages.appendChild(message);
    chatMessages.scrollTop = chatMessages.scrollHeight;
    return message;
  }

  function trimChatHistory() {
    if (chatHistory.length > 12) {
      chatHistory.splice(0, chatHistory.length - 12);
    }
  }

  if (chatForm && chatInput && chatMessages && chatSend) {
    chatForm.addEventListener('submit', async function (event) {
      event.preventDefault();
      var message = chatInput.value.trim();
      if (!message) return;

      appendChatMessage('user-message', message);
      chatHistory.push({ role: 'Visitor', content: message });
      trimChatHistory();
      chatInput.value = '';
      chatInput.disabled = true;
      chatSend.disabled = true;
      if (chatStatus) chatStatus.textContent = 'Virtual Baxter is thinking...';

      var pendingMessage = appendChatMessage('assistant-message chat-pending', 'Thinking...');
      var prompt = [
        'You are Virtual Baxter, a helpful assistant representing Baxter Pearson and this professional portfolio.',
        'Answer questions about his software development experience, Microsoft technologies, services, and published work. Use only information provided in this portfolio or the conversation. If a detail is not provided, say you do not know rather than inventing it. Keep replies friendly and concise.',
        'Portfolio context: Baxter Pearson has been a commercial software developer since 2000, specializes in Microsoft software and web development, and is based in Coventry, UK. He considers projects that fit his skillset. He is very skilled at electric guitar, and is a general all round great guy',
        'Recent conversation:',
        chatHistory.map(function (entry) { return entry.role + ': ' + entry.content; }).join('\n')
      ].join('\n\n');

      try {
        var response = await fetch('api/OpenAI/GetResponse', {
          method: 'POST',
          headers: { 'Content-Type': 'application/json' },
          body: JSON.stringify({ prompt: prompt })
        });

        if (!response.ok) throw new Error('The chat service returned an error.');

        var data = await response.json();
        if (typeof data.response !== 'string' || !data.response.trim()) {
          throw new Error('The chat service returned an empty response.');
        }

        pendingMessage.remove();
        appendChatMessage('assistant-message', data.response);
        chatHistory.push({ role: 'Virtual Baxter', content: data.response });
        trimChatHistory();
        if (chatStatus) chatStatus.textContent = 'Messages are sent to AI to generate a response.';
      } catch (error) {
        pendingMessage.remove();
        appendChatMessage('assistant-message chat-error', 'Sorry, I could not get a response just now. Please try again.');
        if (chatStatus) chatStatus.textContent = 'The chat service is temporarily unavailable.';
      } finally {
        chatInput.disabled = false;
        chatSend.disabled = false;
        chatInput.focus();
      }
    });

    chatInput.addEventListener('keydown', function (event) {
      if (event.key === 'Enter' && !event.shiftKey && !event.isComposing) {
        event.preventDefault();
        chatForm.requestSubmit();
      }
    });
  }

  /* ---------- API results modal ---------- */
  var modal = document.getElementById('api-modal');
  var modalTitle = document.getElementById('api-modal-title');
  var loadingEl = document.getElementById('api-loading');
  var errorEl = document.getElementById('api-error');
  var contentEl = document.getElementById('api-content');
  var prettyEl = document.getElementById('api-pretty');
  var rawEl = document.getElementById('api-raw');
  var modeToggle = document.getElementById('api-mode-toggle');
  var prettyBtn = document.getElementById('api-mode-pretty');
  var rawBtn = document.getElementById('api-mode-raw');
  var copyBtn = document.getElementById('api-copy');
  var metaEl = document.getElementById('api-meta');
  var apiData = null;
  var apiMode = 'pretty';

  function escapeHtml(value) {
    return String(value)
      .replace(/&/g, '&amp;')
      .replace(/</g, '&lt;')
      .replace(/>/g, '&gt;')
      .replace(/"/g, '&quot;');
  }

  function linkifyHtml(value) {
    var urlPattern = /https?:\/\/(www\.)?[-a-zA-Z0-9@:%._+~#=]{1,256}\.[a-zA-Z0-9()]{1,6}\b([-a-zA-Z0-9()@:%_+.~#?&//=]*)/gi;
    var escaped = escapeHtml(value);
    if (urlPattern.test(value)) {
      var safeUrl = escapeHtml(value);
      return '<a class="json-link" href="' + safeUrl + '" target="_blank" rel="noopener noreferrer">' + safeUrl + '</a>';
    }
    return '<span class="json-string">&quot;' + escaped + '&quot;</span>';
  }

  function renderValue(value) {
    if (typeof value === 'string') return linkifyHtml(value);
    if (typeof value === 'number') return '<span class="json-number">' + value + '</span>';
    if (typeof value === 'boolean') return '<span class="json-boolean">' + value + '</span>';
    if (value === null) return '<span class="json-null">null</span>';
    return '';
  }

  function renderNode(data, key, level, isLast) {
    var indent = level * 20;
    var isObject = data !== null && typeof data === 'object';
    var isArray = Array.isArray(data);
    var html = '';

    if (!isObject) {
      html += '<div class="json-row" style="padding-left:' + indent + 'px">';
      if (key !== null) html += '<span class="json-key">&quot;' + escapeHtml(key) + '&quot;:</span>';
      html += renderValue(data) + (isLast ? '' : ',');
      html += '</div>';
      return html;
    }

    var keys = Object.keys(data);
    html += '<div class="json-row" data-collapsible style="padding-left:' + indent + 'px">';
    html += '<span class="json-bracket">' + (isArray ? '[' : '{') + '</span>';
    html += '<span class="json-count">' + keys.length + (isArray ? ' items' : ' properties') + '</span>';
    html += '</div>';

    keys.forEach(function (childKey, index) {
      html += renderNode(data[childKey], isArray ? null : childKey, level + 1, index === keys.length - 1);
    });

    html += '<div class="json-row" style="padding-left:' + indent + 'px">';
    html += '<span class="json-bracket">' + (isArray ? ']' : '}') + '</span>' + (isLast ? '' : ',');
    html += '</div>';
    return html;
  }

  function showMode() {
    if (prettyBtn && rawBtn) {
      prettyBtn.classList.toggle('active', apiMode === 'pretty');
      rawBtn.classList.toggle('active', apiMode === 'raw');
    }
    if (prettyEl) prettyEl.hidden = apiMode !== 'pretty';
    if (rawEl) rawEl.hidden = apiMode !== 'raw';
  }

  function openModal(url, title) {
    if (!modal) return;
    modal.hidden = false;
    if (modalTitle) {
      modalTitle.textContent = title;
      modalTitle.setAttribute('data-url', url);
    }
    if (loadingEl) loadingEl.hidden = false;
    if (errorEl) errorEl.hidden = true;
    if (contentEl) contentEl.hidden = true;
    if (metaEl) metaEl.textContent = '';

    fetch(url)
      .then(function (response) {
        if (!response.ok) throw new Error('HTTP error ' + response.status);
        return response.json();
      })
      .then(function (parsed) {
        apiData = parsed;
        if (loadingEl) loadingEl.hidden = true;
        if (contentEl) contentEl.hidden = false;
        if (modeToggle) modeToggle.hidden = false;
        if (copyBtn) copyBtn.hidden = false;
        apiMode = 'pretty';
        if (prettyEl) prettyEl.innerHTML = renderNode(parsed, null, 0, true);
        if (rawEl) rawEl.textContent = JSON.stringify(parsed, null, 2);
        showMode();
        if (metaEl) metaEl.textContent = Object.keys(parsed).length + ' root properties';
      })
      .catch(function () {
        if (loadingEl) loadingEl.hidden = true;
        if (errorEl) {
          errorEl.textContent = 'Failed to load API data. Please try again later.';
          errorEl.hidden = false;
        }
      });
  }

  function closeModal() {
    if (modal) modal.hidden = true;
    if (modeToggle) modeToggle.hidden = true;
    if (copyBtn) copyBtn.hidden = true;
    apiData = null;
  }

  document.querySelectorAll('[data-api-url]').forEach(function (link) {
    link.addEventListener('click', function (e) {
      e.preventDefault();
      openModal(link.getAttribute('data-api-url'), link.getAttribute('data-api-title') || 'API Results');
    });
  });

  if (prettyBtn) prettyBtn.addEventListener('click', function () { apiMode = 'pretty'; showMode(); });
  if (rawBtn) rawBtn.addEventListener('click', function () { apiMode = 'raw'; showMode(); });

  if (copyBtn) {
    copyBtn.addEventListener('click', function () {
      if (apiData && navigator.clipboard) {
        navigator.clipboard.writeText(JSON.stringify(apiData, null, 2));
      }
    });
  }

  var closeTop = document.getElementById('api-close');
  var closeBottom = document.getElementById('api-close-bottom');
  if (closeTop) closeTop.addEventListener('click', closeModal);
  if (closeBottom) closeBottom.addEventListener('click', closeModal);

  if (modal) {
    modal.addEventListener('click', function (e) {
      if (e.target === modal) closeModal();
    });
  }

  var openApiBtn = document.getElementById('api-open');
  if (openApiBtn) {
    openApiBtn.addEventListener('click', function () {
      var url = modalTitle ? modalTitle.getAttribute('data-url') : null;
      if (url) window.open(url, '_blank', 'noopener,noreferrer');
    });
  }
})();
