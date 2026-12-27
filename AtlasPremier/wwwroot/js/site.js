document.addEventListener("DOMContentLoaded", () => {

    // 1. REVEAL ON SCROLL LOGIC
    const reveals = document.querySelectorAll('.reveal');
    const revealOnScroll = () => {
        reveals.forEach(el => {
            const windowHeight = window.innerHeight;
            const elementTop = el.getBoundingClientRect().top;
            if (elementTop < windowHeight - 100) {
                el.classList.add('active');
            }
        });
    };
    window.addEventListener('scroll', revealOnScroll);
    revealOnScroll(); // Initial check

    // 2. ANIMATED COUNTERS
    const counters = document.querySelectorAll('[data-count]');
    const runCounters = () => {
        counters.forEach(counter => {
            const target = +counter.getAttribute('data-count');
            const speed = 200; // Lower is faster
            const updateCount = () => {
                const current = +counter.innerText;
                const increment = target / speed;
                if (current < target) {
                    counter.innerText = Math.ceil(current + increment);
                    setTimeout(updateCount, 1);
                } else {
                    counter.innerText = target;
                }
            };
            updateCount();
        });
    };

    // Trigger counters only when they enter view
    const statsSection = document.querySelector('.row.reveal');
    if (statsSection) {
        const observer = new IntersectionObserver((entries) => {
            if (entries[0].isIntersecting) {
                runCounters();
                observer.disconnect();
            }
        }, { threshold: 0.5 });
        observer.observe(statsSection);
    }
});
