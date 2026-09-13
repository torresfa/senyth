// @ts-check

/** @typedef {'inicio' | 'clientes' | 'servicos' | 'ordens' | 'usuarios'} PageId */
/** @typedef {{ page: PageId, scrollY: number }} PageHistoryState */
/** @typedef {{ replace?: boolean, immediate?: boolean, focus?: boolean, trigger?: Element | null }} NavigateOptions */

const motionPreference = window.matchMedia('(prefers-reduced-motion: reduce)');
const pageIds = /** @type {PageId[]} */ (['inicio', 'clientes', 'servicos', 'ordens', 'usuarios']);

/**
 * Keeps the topbar mounted while only the active page changes.
 * @param {{ canAccess: (page: PageId) => boolean }} options
 */
export function createPageNavigator({ canAccess }) {
  const pages = /** @type {HTMLElement[]} */ ([...document.querySelectorAll('.page')]);
  const links = /** @type {HTMLAnchorElement[]} */ ([...document.querySelectorAll('.nav-link')]);
  let currentPage = /** @type {PageId} */ (pages.find(page => page.classList.contains('active'))?.id || 'inicio');
  let requestedPage = currentPage;
  let sequence = 0;
  /** @type {ViewTransition | null} */
  let transition = null;
  /** @type {Animation | null} */
  let fallbackAnimation = null;
  /** @type {HTMLElement | null} */
  let sharedSource = null;
  /** @type {HTMLElement | null} */
  let sharedTarget = null;

  /** @param {string} requested */
  function resolve(requested) {
    const page = pageIds.includes(/** @type {PageId} */ (requested)) ? /** @type {PageId} */ (requested) : 'inicio';
    return canAccess(page) ? page : 'inicio';
  }

  /** @param {PageId} page */
  function show(page) {
    pages.forEach(section => section.classList.toggle('active', section.id === page));
    links.forEach(link => {
      const active = link.dataset.page === page;
      link.classList.toggle('active', active);
      if (active) link.setAttribute('aria-current', 'page');
      else link.removeAttribute('aria-current');
    });
    currentPage = page;
  }

  /** @param {PageId} page @param {number} scrollY @param {boolean} focus */
  function settle(page, scrollY, focus) {
    window.scrollTo({ top: scrollY, behavior: 'instant' });
    if (!focus) return;
    const heading = pages.find(section => section.id === page)?.querySelector('h1');
    if (heading instanceof HTMLElement) {
      heading.tabIndex = -1;
      heading.focus({ preventScroll: true });
    }
  }

  /** @param {PageId} page @param {number} scrollY @param {boolean} focus @param {Element | null} trigger */
  async function change(page, scrollY, focus, trigger) {
    const ticket = ++sequence;
    requestedPage = page;
    transition?.skipTransition();
    fallbackAnimation?.cancel();
    if (sharedSource) sharedSource.style.viewTransitionName = '';
    if (sharedTarget) sharedTarget.style.viewTransitionName = '';
    sharedSource = null;
    sharedTarget = null;
    const source = trigger?.closest('.category-card, .record');
    const target = pages.find(section => section.id === page)?.querySelector(
      source?.classList.contains('record') ? '.form-panel h2' : '.heading h1'
    );
    const shared = source instanceof HTMLElement && target instanceof HTMLElement && !motionPreference.matches;

    const update = () => {
      if (ticket !== sequence) return;
      show(page);
      // The new snapshot is captured at its destination, so long pages never flash at the old scroll offset.
      window.scrollTo({ top: scrollY, behavior: 'instant' });
      if (shared) {
        target.style.viewTransitionName = 'route-shared';
        sharedTarget = target;
      }
    };

    if (document.startViewTransition) {
      if (shared) {
        source.style.viewTransitionName = 'route-shared';
        sharedSource = source;
      }
      transition = document.startViewTransition(update);
      try { await transition.finished; } catch { /* A newer navigation replaced this one. */ }
      if (ticket === sequence) {
        if (sharedSource) sharedSource.style.viewTransitionName = '';
        if (sharedTarget) sharedTarget.style.viewTransitionName = '';
        sharedSource = null;
        sharedTarget = null;
        transition = null;
        settle(page, scrollY, focus);
      }
      return;
    }

    const previous = pages.find(section => section.id === currentPage);
    if (previous && !motionPreference.matches) {
      fallbackAnimation = previous.animate(
        [{ opacity: 1, transform: 'scale(1)' }, { opacity: 0, transform: 'scale(.992)' }],
        { duration: 110, easing: 'cubic-bezier(.4, 0, 1, 1)' }
      );
      try { await fallbackAnimation.finished; } catch { return; }
      if (ticket !== sequence) return;
    }
    update();
    const next = pages.find(section => section.id === page);
    if (next) {
      fallbackAnimation = next.animate(
        motionPreference.matches
          ? [{ opacity: .94 }, { opacity: 1 }]
          : [{ opacity: 0, transform: 'translateY(12px)' }, { opacity: 1, transform: 'translateY(0)' }],
        { duration: motionPreference.matches ? 80 : 260, easing: 'cubic-bezier(.16, 1, .3, 1)' }
      );
      try { await fallbackAnimation.finished; } catch { return; }
    }
    if (ticket === sequence) {
      fallbackAnimation = null;
      settle(page, scrollY, focus);
    }
  }

  /** @param {string} requested @param {NavigateOptions} [options] */
  function goTo(requested, options = {}) {
    const page = resolve(requested);
    const scrollY = 0;
    if (page === requestedPage && !options.immediate) {
      window.scrollTo({ top: 0, behavior: motionPreference.matches ? 'instant' : 'smooth' });
      return Promise.resolve();
    }
    if (options.replace || options.immediate) {
      history.replaceState(/** @type {PageHistoryState} */ ({ page, scrollY }), '', `#${page}`);
    } else {
      history.replaceState(/** @type {PageHistoryState} */ ({ page: currentPage, scrollY: window.scrollY }), '', location.href);
      history.pushState(/** @type {PageHistoryState} */ ({ page, scrollY: 0 }), '', `#${page}`);
    }
    if (options.immediate) {
      ++sequence;
      requestedPage = page;
      transition?.skipTransition();
      fallbackAnimation?.cancel();
      if (sharedSource) sharedSource.style.viewTransitionName = '';
      if (sharedTarget) sharedTarget.style.viewTransitionName = '';
      sharedSource = null;
      sharedTarget = null;
      show(page);
      window.scrollTo({ top: scrollY, behavior: 'instant' });
      return Promise.resolve();
    }
    return change(page, scrollY, options.focus !== false, options.trigger || null);
  }

  history.scrollRestoration = 'manual';
  window.addEventListener('popstate', event => {
    const page = resolve(location.hash.slice(1));
    const saved = /** @type {PageHistoryState | null} */ (event.state);
    void change(page, saved?.page === page ? saved.scrollY : 0, true, null);
  });
  window.addEventListener('hashchange', () => {
    const page = resolve(location.hash.slice(1));
    if (page !== requestedPage) void change(page, 0, true, null);
  });

  return { goTo };
}
