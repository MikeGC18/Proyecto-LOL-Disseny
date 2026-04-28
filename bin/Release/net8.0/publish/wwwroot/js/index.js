document.addEventListener('DOMContentLoaded', () => {
    gsap.registerPlugin(ScrollTrigger);
    gsap.to(".lol-title-3d", {
        scrollTrigger: {
            trigger: ".hero-section",
            start: "top top", end: "bottom top",
            scrub: true, pin: true
        },
        scale: 0.3, opacity: 0, z: -1500, rotationX: 70, filter: "blur(20px)"
    });

    // 2. CONFIGURACIÓN CARRUSEL 3D
    const items = document.querySelectorAll('.carousel-item-3d');
    const numItems = items.length;
    const angle = 360 / numItems;
    const radius = 650; 

    items.forEach((item, i) => {
        gsap.set(item, {
            rotationY: i * angle,
            z: radius,
            transformOrigin: `50% 50% ${-radius}px`
        });
    });

    const carouselRotation = gsap.to(".carousel-3d", {
        rotationY: -360, duration: 40, 
        repeat: -1, ease: "none"
    });


    const container = document.querySelector('.carousel-container');
    const dynamicBg = document.querySelector('.dynamic-background');

    items.forEach(item => {
        item.addEventListener('mouseenter', (e) => {
            carouselRotation.pause();
            const splash = item.getAttribute('data-splash');
            dynamicBg.style.backgroundImage = `url(${splash})`;
        });

        item.addEventListener('mouseleave', () => {
            carouselRotation.play();
            dynamicBg.style.backgroundImage = "url('https://images.contentstack.io/v3/assets/...sumonnersrift.jpg')";
        });
    });

    const searchBar = document.getElementById('searchBar');
    searchBar.addEventListener('keyup', (e) => {
        const term = e.target.value.toLowerCase();
        document.querySelectorAll('.champion-card-wrapper').forEach(card => {
            const name = card.querySelector('.lol-gold-text').innerText.toLowerCase();
            card.style.display = name.includes(term) ? "block" : "none";
        });
    });
});
