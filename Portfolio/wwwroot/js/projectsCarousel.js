const carouselHandlers = new WeakMap();

export function initialize(track, dotNetReference, itemSelector = ".project-card") {
    if (!track || !dotNetReference) {
        return;
    }

    dispose(track);

    let disposed = false;
    const updateState = () => {
        if (disposed || !track.isConnected) {
            return;
        }

        const items = Array.from(track.querySelectorAll(itemSelector));
        if (items.length > 0) {
            const trackCenter = track.getBoundingClientRect().left + track.clientWidth / 2;
            let centeredItem = items[0];
            let nearestDistance = Number.POSITIVE_INFINITY;
            for (const item of items) {
                const bounds = item.getBoundingClientRect();
                const distance = Math.abs(bounds.left + bounds.width / 2 - trackCenter);
                if (distance < nearestDistance) {
                    nearestDistance = distance;
                    centeredItem = item;
                }
            }

            for (const item of items) {
                item.classList.toggle("is-centered", item === centeredItem);
            }
        }

        const scrollWidth = track.scrollWidth;
        const clientWidth = track.clientWidth;
        const scrollLeft = track.scrollLeft;
        const maxScroll = Math.max(0, scrollWidth - clientWidth);
        const width = scrollWidth <= 0 ? 100 : (clientWidth / scrollWidth) * 100;
        const maxPosition = Math.max(0, 100 - width);
        const position = maxScroll <= 0 ? 0 : (scrollLeft / maxScroll) * maxPosition;

        dotNetReference.invokeMethodAsync(
            "UpdateProgress",
            position,
            width,
            scrollLeft > 2,
            scrollLeft < maxScroll - 2
        ).catch(error => {
            if (!disposed) {
                console.error("Could not update project carousel state.", error);
            }
        });
    };

    const handleKeyDown = event => {
        if (event.target !== track) {
            return;
        }

        if (event.key === "ArrowRight" || event.key === "ArrowLeft") {
            event.preventDefault();
            track.scrollBy({
                left: event.key === "ArrowRight"
                    ? getScrollAmount(track, itemSelector)
                    : -getScrollAmount(track, itemSelector),
                behavior: getScrollBehavior()
            });
        }
    };

    const resizeObserver = typeof ResizeObserver === "function"
        ? new ResizeObserver(updateState)
        : null;
    resizeObserver?.observe(track);
    track.addEventListener("scroll", updateState, { passive: true });
    track.addEventListener("keydown", handleKeyDown);
    window.addEventListener("resize", updateState, { passive: true });

    const items = track.querySelectorAll(itemSelector);
    const initialItem = items[items.length > 2 ? 1 : 0];
    if (initialItem) {
        centerItem(track, initialItem, "auto");
    }

    carouselHandlers.set(track, {
        dispose: () => {
            disposed = true;
            resizeObserver?.disconnect();
            track.removeEventListener("scroll", updateState);
            track.removeEventListener("keydown", handleKeyDown);
            window.removeEventListener("resize", updateState);
        },
        updateState
    });

    updateState();
}

export function refresh(track) {
    carouselHandlers.get(track)?.updateState();
}

export function dispose(track) {
    const handlers = carouselHandlers.get(track);
    if (!handlers) {
        return;
    }

    handlers.dispose();
    carouselHandlers.delete(track);
}

export function scrollToStart(track, itemSelector = ".project-card") {
    if (!track) {
        return;
    }

    const items = track.querySelectorAll(itemSelector);
    const item = items[items.length > 2 ? 1 : 0];
    if (item) {
        centerItem(track, item, getScrollBehavior());
    } else {
        track.scrollTo({ left: 0, behavior: getScrollBehavior() });
    }
}

export function scrollNext(track, itemSelector = ".project-card") {
    if (track) {
        track.scrollBy({ left: getScrollAmount(track, itemSelector), behavior: getScrollBehavior() });
    }
}

export function scrollPrevious(track, itemSelector = ".project-card") {
    if (track) {
        track.scrollBy({ left: -getScrollAmount(track, itemSelector), behavior: getScrollBehavior() });
    }
}

function getScrollAmount(track, itemSelector) {
    const card = track.querySelector(itemSelector);
    if (!card) {
        return 0;
    }

    const gap = parseFloat(getComputedStyle(track).gap) || 0;
    return card.offsetWidth + gap;
}

function centerItem(track, item, behavior) {
    const trackBounds = track.getBoundingClientRect();
    const itemBounds = item.getBoundingClientRect();
    const offset = itemBounds.left + itemBounds.width / 2
        - (trackBounds.left + track.clientWidth / 2);
    track.scrollTo({ left: track.scrollLeft + offset, behavior });
}

function getScrollBehavior() {
    return window.matchMedia?.("(prefers-reduced-motion: reduce)").matches
        ? "auto"
        : "smooth";
}
