let cleanup = () => {
};

export function setDocumentLanguage(languageCode) {
    if (/^[a-z]{2,3}(?:-[a-z0-9]{2,8})*$/i.test(languageCode ?? "")) {
        document.documentElement.lang = languageCode;
    }
}

export function initialize(configuredSections) {
    cleanup();

    const sections = configuredSections
        .map(({id, title}) => ({id, title, element: document.getElementById(id)}))
        .filter(section => section.element);
    if (sections.length === 0) {
        return;
    }

    const root = document.documentElement;
    const navbar = document.querySelector(".portfolio-navbar");
    const hero = document.getElementById("inicio");
    const navigation = document.querySelector(".navbar-navigation");
    const links = navigation ? Array.from(navigation.querySelectorAll("a")) : [];
    let frame = 0;
    let hasUserScrolled = window.scrollY > 0;

    root.classList.add("public-home-scroll");
    const updateNavbarOffset = () => {
        const navbarHeight = navbar?.getBoundingClientRect().height ?? 0;
        root.style.setProperty("--public-navbar-offset", `${Math.ceil(navbarHeight)}px`);
        return navbarHeight;
    };
    const initialNavbarOffset = updateNavbarOffset();
    const initialTarget = document.getElementById(window.location.hash.slice(1));
    if (initialTarget && initialTarget.getBoundingClientRect().top < initialNavbarOffset) {
        window.scrollBy(0, initialTarget.getBoundingClientRect().top - initialNavbarOffset);
    }

    const update = () => {
        frame = 0;
        const navbarOffset = navbar?.getBoundingClientRect().height ?? 0;
        const activationPoint = Math.min(
            Math.max(navbarOffset + 16, 24),
            window.innerHeight * 0.5);
        let active = sections[0];

        for (const section of sections) {
            if (section.element.getBoundingClientRect().top > activationPoint) {
                break;
            }

            active = section;
        }

        const isHeroActive = active.id === "inicio";
        if (!isHeroActive) {
            hasUserScrolled = true;
        }
        navbar?.classList.toggle("portfolio-navbar--hero", isHeroActive);
        navbar?.classList.toggle("portfolio-navbar--sections", !isHeroActive);
        hero?.classList.toggle("has-scrolled", hasUserScrolled);

        const hash = `#${active.id}`;
        if (window.location.hash !== hash) {
            window.history.replaceState(
                window.history.state,
                "",
                `${window.location.pathname}${window.location.search}${hash}`);
        }

        for (const link of links) {
            const target = new URL(link.href, window.location.href);
            if (target.pathname === window.location.pathname && target.hash === hash) {
                link.setAttribute("aria-current", "location");
            } else {
                link.removeAttribute("aria-current");
            }
        }

        const siteName = document.getElementById("inicio")?.dataset.siteName?.trim();
        const baseTitle = siteName || document.title;
        document.title = active.id === "inicio" || !active.title
            ? baseTitle
            : `${active.title} | ${baseTitle}`;
    };

    const scheduleUpdate = () => {
        if (frame === 0) {
            frame = window.requestAnimationFrame(update);
        }
    };
    const handleResize = () => {
        updateNavbarOffset();
        scheduleUpdate();
    };
    const navbarObserver = typeof ResizeObserver === "function"
        ? new ResizeObserver(() => {
            updateNavbarOffset();
            scheduleUpdate();
        })
        : null;
    if (navbar) {
        navbarObserver?.observe(navbar);
    }

    const handleScroll = () => {
        if (window.scrollY > 0) {
            hasUserScrolled = true;
        }

        scheduleUpdate();
    };

    window.addEventListener("scroll", handleScroll, {passive: true});
    window.addEventListener("resize", handleResize, {passive: true});
    window.addEventListener("hashchange", scheduleUpdate);
    window.addEventListener("popstate", scheduleUpdate);
    scheduleUpdate();

    cleanup = () => {
        window.removeEventListener("scroll", handleScroll);
        window.removeEventListener("resize", handleResize);
        window.removeEventListener("hashchange", scheduleUpdate);
        window.removeEventListener("popstate", scheduleUpdate);
        if (frame !== 0) {
            window.cancelAnimationFrame(frame);
        }
        navbarObserver?.disconnect();
        for (const link of links) {
            link.removeAttribute("aria-current");
        }
        navbar?.classList.remove("portfolio-navbar--sections");
        navbar?.classList.add("portfolio-navbar--hero");
        hero?.classList.remove("has-scrolled");
        root.classList.remove("public-home-scroll");
        root.style.removeProperty("--public-navbar-offset");
    };
}

export function dispose() {
    cleanup();
    cleanup = () => {
    };
}
