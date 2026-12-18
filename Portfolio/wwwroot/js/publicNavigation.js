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
        .map(({id, title, route}) => ({
            id,
            title,
            route: normalizePath(new URL(route ?? "/", window.location.origin).pathname),
            element: document.getElementById(id)
        }))
        .filter(section => section.element);
    if (sections.length === 0) {
        return;
    }

    const root = document.documentElement;
    const navbar = document.querySelector(".portfolio-navbar");
    const hero = document.getElementById("inicio");
    const navigation = document.querySelector(".navbar-navigation");
    const links = navigation ? Array.from(navigation.querySelectorAll("a")) : [];
    const siteName = hero?.dataset.siteName?.trim();
    const baseTitle = siteName || document.title;
    let frame = 0;
    let pendingNavigationId = null;
    let hasUserScrolled = window.scrollY > 0;

    root.classList.add("public-home-scroll");
    const updateNavbarOffset = () => {
        const navbarHeight = navbar?.getBoundingClientRect().height ?? 0;
        root.style.setProperty("--public-navbar-offset", `${Math.ceil(navbarHeight)}px`);
        return navbarHeight;
    };
    const sectionForPath = path => sections.find(section => section.route === normalizePath(path));
    const sectionForHash = hash => sections.find(section => `#${section.id}` === hash);
    const scrollToSection = (section, behavior = getScrollBehavior()) => {
        updateNavbarOffset();
        const top = section.element.getBoundingClientRect().top + window.scrollY
            - (navbar?.getBoundingClientRect().height ?? 0);
        window.scrollTo({top: Math.max(0, top), behavior});
    };
    updateNavbarOffset();

    const initialSection = sectionForHash(window.location.hash)
        || sectionForPath(window.location.pathname)
        || sections[0];
    if (initialSection.id !== "inicio" || window.location.hash) {
        scrollToSection(initialSection, "auto");
    }
    if (window.location.hash) {
        window.history.replaceState(
            window.history.state,
            "",
            `${initialSection.route}${window.location.search}`);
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
        document.querySelector(".projects-progress")
            ?.classList.toggle("is-hidden", active.id !== "projetos");

        const activeUrl = `${active.route}${window.location.search}`;
        if (active.id === pendingNavigationId) {
            pendingNavigationId = null;
        }
        if (!pendingNavigationId
            && (window.location.pathname !== active.route || window.location.hash)) {
            window.history.replaceState(
                window.history.state,
                "",
                activeUrl);
        }

        for (const link of links) {
            const target = new URL(link.href, window.location.href);
            if (sectionForPath(target.pathname)?.id === active.id) {
                link.setAttribute("aria-current", "location");
            } else {
                link.removeAttribute("aria-current");
            }
        }

        document.title = isHeroActive || !active.title
            ? baseTitle
            : `${baseTitle} | ${active.title}`;
    };

    const scheduleUpdate = () => {
        if (frame === 0) {
            frame = window.requestAnimationFrame(update);
        }
    };
    const handleNavigationClick = event => {
        if (event.defaultPrevented
            || event.button !== 0
            || event.metaKey
            || event.ctrlKey
            || event.shiftKey
            || event.altKey)
            return;

        const anchor = event.target instanceof Element
            ? event.target.closest("a[href]")
            : null;
        if (!anchor || anchor.target || anchor.hasAttribute("download"))
            return;

        const target = new URL(anchor.href, window.location.href);
        if (target.origin !== window.location.origin)
            return;

        const targetSection = sectionForPath(target.pathname) || sectionForHash(target.hash);
        if (!targetSection)
            return;

        event.preventDefault();
        event.stopPropagation();
        pendingNavigationId = targetSection.id;
        const nextUrl = `${targetSection.route}${target.search}`;
        if (`${window.location.pathname}${window.location.search}` !== nextUrl) {
            window.history.pushState({portfolioSection: targetSection.id}, "", nextUrl);
        }
        hasUserScrolled = targetSection.id !== "inicio";
        scrollToSection(targetSection);
        scheduleUpdate();
    };
    const handlePopState = () => {
        pendingNavigationId = null;
        const targetSection = sectionForPath(window.location.pathname)
            || sectionForHash(window.location.hash);
        if (targetSection)
            scrollToSection(targetSection, "auto");
        scheduleUpdate();
    };
    const handleHashChange = () => {
        const targetSection = sectionForHash(window.location.hash);
        if (targetSection) {
            window.history.replaceState(
                window.history.state,
                "",
                `${targetSection.route}${window.location.search}`);
            scrollToSection(targetSection);
        }
        scheduleUpdate();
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
    document.addEventListener("click", handleNavigationClick, true);
    window.addEventListener("hashchange", handleHashChange);
    window.addEventListener("popstate", handlePopState);
    scheduleUpdate();

    cleanup = () => {
        window.removeEventListener("scroll", handleScroll);
        window.removeEventListener("resize", handleResize);
        document.removeEventListener("click", handleNavigationClick, true);
        window.removeEventListener("hashchange", handleHashChange);
        window.removeEventListener("popstate", handlePopState);
        if (frame !== 0) {
            window.cancelAnimationFrame(frame);
        }
        navbarObserver?.disconnect();
        for (const link of links) {
            link.removeAttribute("aria-current");
        }
        navbar?.classList.remove("portfolio-navbar--sections");
        navbar?.classList.add("portfolio-navbar--hero");
        document.querySelector(".projects-progress")?.classList.remove("is-hidden");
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

function normalizePath(path) {
    const normalized = path.replace(/\/+$/, "");
    return normalized || "/";
}

function getScrollBehavior() {
    return window.matchMedia?.("(prefers-reduced-motion: reduce)").matches
        ? "auto"
        : "smooth";
}
