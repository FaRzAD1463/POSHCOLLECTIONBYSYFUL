/* ============================================================
   POSH COLLECTION BY SYFUL — site.js
   ============================================================ */

// ── PAGE LOADER ──
(function () {
    var loader = document.getElementById('page-loader');
    if (!loader) return;

    function hideLoader() {
        setTimeout(function () {
            loader.classList.add('hidden');
        }, 1200);
    }

    if (document.readyState === 'complete') {
        hideLoader();
    } else {
        window.addEventListener('load', hideLoader);
    }

    // Hide on back/forward navigation
    window.addEventListener('pageshow', function (e) {
        if (e.persisted) {
            loader.classList.add('hidden');
        }
    });
})();

const navbar = document.querySelector('.navbar');

document.addEventListener('DOMContentLoaded', function () {

    /* ── 1. NAVBAR SCROLL SHRINK ── */
    window.addEventListener('scroll', function () {
        if (window.scrollY > 60) {
            navbar?.classList.add('scrolled');
        } else {
            navbar?.classList.remove('scrolled');
        }
    });

    /* ── 2. HERO SLIDER ── */
    const sliderTrack = document.getElementById('sliderTrack');
    const sliderDots = document.getElementById('sliderDots');
    const slideLabels = document.querySelectorAll('.slide-label');

    if (sliderTrack) {
        const slides = sliderTrack.querySelectorAll('.slide');
        let current = 0;
        let autoTimer;

        // Build dots
        slides.forEach((_, i) => {
            const dot = document.createElement('button');
            dot.className = 'dot' + (i === 0 ? ' active' : '');
            dot.addEventListener('click', () => { goTo(i); resetTimer(); });
            sliderDots?.appendChild(dot);
        });

        function goTo(index) {
            current = (index + slides.length) % slides.length;
            sliderTrack.style.transform = `translateX(-${current * 100}%)`;

            document.querySelectorAll('.dot').forEach((d, i) =>
                d.classList.toggle('active', i === current));

            slideLabels.forEach((l, i) =>
                l.classList.toggle('active', i === current));
        }

        window.slideMove = function (dir) {
            goTo(current + dir);
            resetTimer();
        };

        function resetTimer() {
            clearInterval(autoTimer);
            autoTimer = setInterval(() => goTo(current + 1), 5000);
        }

        resetTimer();
    }

    /* ── 3. TOUCHPAD SWIPE NAVIGATION ── */
    let touchStartX = 0;
    let touchStartY = 0;

    document.addEventListener('touchstart', function (e) {
        touchStartX = e.touches[0].clientX;
        touchStartY = e.touches[0].clientY;
    }, { passive: true });

    document.addEventListener('touchend', function (e) {
        const dx = e.changedTouches[0].clientX - touchStartX;
        const dy = e.changedTouches[0].clientY - touchStartY;

        if (Math.abs(dx) > Math.abs(dy) && Math.abs(dx) > 80) {
            if (dx > 0) {
                window.history.back();
            }
        }
    }, { passive: true });

    let wheelTimer;
    document.addEventListener('wheel', function (e) {
        if (Math.abs(e.deltaX) > Math.abs(e.deltaY) && Math.abs(e.deltaX) > 60) {
            clearTimeout(wheelTimer);
            wheelTimer = setTimeout(() => {
                if (e.deltaX < -60) {
                    window.history.back();
                }
            }, 50);
        }
    }, { passive: true });

    /* ── 4. MOBILE MENU ── */
    const hamburger = document.querySelector('.hamburger');
    const mobileMenu = document.querySelector('.mobile-menu');
    const overlayBg = document.querySelector('.overlay-bg');
    const closeBtn = document.querySelector('.close-btn');

    function openMenu() {
        mobileMenu?.classList.add('open');
        overlayBg?.classList.add('show');
        hamburger?.classList.add('open');
        document.body.style.overflow = 'hidden';
    }

    function closeMenu() {
        mobileMenu?.classList.remove('open');
        overlayBg?.classList.remove('show');
        hamburger?.classList.remove('open');
        document.body.style.overflow = '';
    }

    hamburger?.addEventListener('click', openMenu);
    closeBtn?.addEventListener('click', closeMenu);
    overlayBg?.addEventListener('click', closeMenu);

    /* ── 5. WISHLIST TOGGLE ── */
    document.querySelectorAll('.wishlist-toggle').forEach(btn => {
        btn.addEventListener('click', function () {
            const productId = this.dataset.productId;
            const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';

            const formData = new FormData();
            formData.append('productId', productId);
            formData.append('__RequestVerificationToken', token);

            fetch('/Wishlist/Toggle', {
                method: 'POST',
                body: formData
            })
                .then(res => res.json())
                .then(data => {
                    if (data.requiresLogin) {
                        showToast('Sign in to save to wishlist.', 'warn');
                        return;
                    }
                    const icon = this.querySelector('i');
                    if (data.added) {
                        icon?.classList.replace('fa-regular', 'fa-solid');
                        this.style.color = '#c0392b';
                        showToast('Added to wishlist!');
                    } else {
                        icon?.classList.replace('fa-solid', 'fa-regular');
                        this.style.color = '';
                        showToast('Removed from wishlist.');
                    }
                })
                .catch(() => showToast('Something went wrong.', 'error'));
        });
    });

    /* ── 6. PRODUCT CARD SCROLL REVEAL ── */
    if ('IntersectionObserver' in window) {
        const cards = document.querySelectorAll('.product-card');
        const observer = new IntersectionObserver((entries) => {
            entries.forEach((entry, i) => {
                if (entry.isIntersecting) {
                    setTimeout(() => {
                        entry.target.style.opacity = '1';
                        entry.target.style.transform = 'translateY(0)';
                    }, i * 60);
                    observer.unobserve(entry.target);
                }
            });
        }, { threshold: 0.1 });

        cards.forEach(card => {
            card.style.opacity = '0';
            card.style.transform = 'translateY(12px)';
            card.style.transition = 'opacity 0.3s ease, transform 0.3s ease';
            observer.observe(card);
        });
    }

    /* ── 7. AUTO CLOSE ADMIN ALERTS ── */
    document.querySelectorAll('.admin-alert').forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s ease';
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 500);
        }, 4000);
    });

});

/* ── IMAGE PROTECTION ── */
document.addEventListener('contextmenu', function (e) {
    if (e.target.tagName === 'IMG') {
        e.preventDefault();
        return false;
    }
});

document.addEventListener('dragstart', function (e) {
    if (e.target.tagName === 'IMG') {
        e.preventDefault();
        return false;
    }
});

document.addEventListener('keydown', function (e) {
    if (e.ctrlKey && e.key === 's') {
        e.preventDefault();
        return false;
    }
    if (e.ctrlKey && e.key === 'u') {
        e.preventDefault();
        return false;
    }
});

/* ── TOAST HELPER ── */
function showToast(message, type = 'success') {
    const existing = document.querySelector('.toast');
    if (existing) existing.remove();

    const toast = document.createElement('div');
    toast.className = 'toast';
    toast.textContent = message;

    if (type === 'warn' || type === 'error') {
        toast.style.borderLeftColor = '#c0392b';
        toast.style.background = '#2a1a1a';
    }

    document.body.appendChild(toast);
    setTimeout(() => toast?.remove(), 3000);
}

/* ── CART ICON PULSE ── */
function pulseCartIcon() {
    const cartIcon = document.querySelector('.nav-icons a[href*="Cart"]');
    if (!cartIcon) return;
    cartIcon.style.transition = 'all 0.3s ease';
    cartIcon.style.transform = 'scale(1.4)';
    cartIcon.style.color = 'var(--gold)';
    setTimeout(() => {
        cartIcon.style.transform = 'scale(1)';
        cartIcon.style.color = '';
    }, 300);
}

/* ── ANTI FORGERY TOKEN ── */
function getAntiForgeryToken() {
    return document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';
}

// ── BOUTIQUE VIDEO SLIDER ──
(function () {
    var track = document.getElementById('bvTrack');
    if (!track) return;

    var dotsWrap = document.getElementById('bvDots');
    var slides = track.querySelectorAll('.bv-slide');
    var total = slides.length;
    var current = 0;

    if (total === 0) return;

    // Build dots
    slides.forEach(function (_, i) {
        if (!dotsWrap) return;
        var d = document.createElement('button');
        d.className = 'bv-dot' + (i === 0 ? ' active' : '');
        d.addEventListener('click', function () { goTo(i); });
        dotsWrap.appendChild(d);
    });

    function goTo(n) {
        // Pause current video
        var currentVideo = slides[current].querySelector('video');
        if (currentVideo) {
            currentVideo.pause();
            currentVideo.removeEventListener('ended', onVideoEnded);
        }

        current = (n + total) % total;
        track.style.transform = 'translateX(-' + (current * 100) + '%)';

        // Update dots
        if (dotsWrap) {
            dotsWrap.querySelectorAll('.bv-dot').forEach(function (d, i) {
                d.classList.toggle('active', i === current);
            });
        }

        // Play new video and listen for end
        var nextVideo = slides[current].querySelector('video');
        if (nextVideo) {
            nextVideo.currentTime = 0;
            nextVideo.play().catch(function () { });
            nextVideo.addEventListener('ended', onVideoEnded);
        } else {
            setTimeout(function () { goTo(current + 1); }, 5000);
        }
    }

    function onVideoEnded() {
        goTo(current + 1);
    }

    // Hide placeholder if first video loads
    var firstVideo = slides[0] ? slides[0].querySelector('video') : null;
    if (firstVideo) {
        firstVideo.addEventListener('canplay', function () {
            var ph = document.getElementById('bvPlaceholder');
            if (ph) ph.style.display = 'none';
        }, { once: true });
    }

    window.bvMove = function (dir) { goTo(current + dir); };

    goTo(0);
})();