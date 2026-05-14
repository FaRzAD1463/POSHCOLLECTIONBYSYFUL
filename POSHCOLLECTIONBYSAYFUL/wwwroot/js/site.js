/* ============================================================
   POSH COLLECTION BY SYFUL — site.js
   ============================================================ */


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

    /* ── HERO SLIDER ── */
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

            // Update dots
            document.querySelectorAll('.dot').forEach((d, i) =>
                d.classList.toggle('active', i === current));

            // Update labels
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

    /* ── TOUCHPAD SWIPE NAVIGATION ── */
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

    // Mouse wheel horizontal scroll (trackpad two-finger swipe)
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

    /* ── 2. MOBILE MENU ── */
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

    /* ── 3. SIZE SELECTOR ── */
    const sizeBtns = document.querySelectorAll('.size-btn');
    let selectedSize = null;

    sizeBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            sizeBtns.forEach(b => b.classList.remove('selected'));
            this.classList.add('selected');
            selectedSize = this.dataset.size;
        });
    });

    /* ── 4. ADD TO CART ── */
    const addToCartBtn = document.getElementById('addToCartBtn');

    addToCartBtn?.addEventListener('click', function () {
        if (!selectedSize) {
            showToast('Please select a size first.', 'warn');
            return;
        }

        const productId = this.dataset.productId;
        const token = document.querySelector('input[name="__RequestVerificationToken"]')?.value || '';

        const formData = new FormData();
        formData.append('productId', productId);
        formData.append('size', selectedSize);
        formData.append('quantity', '1');
        formData.append('__RequestVerificationToken', token);

        fetch('/Cart/AddToCart', {
            method: 'POST',
            body: formData
        })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    showToast('Added to your bag!');
                    pulseCartIcon();
                }
            })
            .catch(() => showToast('Something went wrong.', 'error'));
    });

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

    /* ── 6. PAGE FADE IN ── */
    document.body.style.opacity = '0';
    document.body.style.transition = 'opacity 0.4s ease';
    requestAnimationFrame(() => {
        document.body.style.opacity = '1';
    });

    /* ── 7. PRODUCT CARD SCROLL REVEAL ── */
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

    /* ── 8. AUTO CLOSE ADMIN ALERTS — closes ALL alerts not just first ── */
    document.querySelectorAll('.admin-alert').forEach(alert => {
        setTimeout(() => {
            alert.style.transition = 'opacity 0.5s ease';
            alert.style.opacity = '0';
            setTimeout(() => alert.remove(), 500);
        }, 4000);
    });

});

/* ── IMAGE PROTECTION ── */

// Block right-click context menu on images
document.addEventListener('contextmenu', function (e) {
    if (e.target.tagName === 'IMG') {
        e.preventDefault();
        return false;
    }
});

// Block drag and drop saving of images
document.addEventListener('dragstart', function (e) {
    if (e.target.tagName === 'IMG') {
        e.preventDefault();
        return false;
    }
});

// Block keyboard shortcuts
document.addEventListener('keydown', function (e) {
    // Disable Ctrl+S (Save page)
    if (e.ctrlKey && e.key === 's') {
        e.preventDefault();
        return false;
    }
    // Disable Ctrl+U (View source)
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