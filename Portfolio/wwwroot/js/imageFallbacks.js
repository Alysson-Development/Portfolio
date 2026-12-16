const fallbackImage = `data:image/svg+xml,${encodeURIComponent(
    '<svg xmlns="http://www.w3.org/2000/svg" viewBox="0 0 640 400"><rect width="640" height="400" fill="#e5e7eb"/><rect x="250" y="130" width="140" height="110" rx="8" fill="none" stroke="#9ca3af" stroke-width="12"/><circle cx="350" cy="160" r="13" fill="#9ca3af"/><path d="m260 225 42-45 30 30 22-20 28 35" fill="none" stroke="#9ca3af" stroke-linecap="round" stroke-linejoin="round" stroke-width="12"/></svg>'
)}`;

document.addEventListener("error", event => {
    const image = event.target;
    if (!(image instanceof HTMLImageElement)
        || !image.hasAttribute("data-portfolio-image")
        || image.dataset.portfolioFallback === "true") {
        return;
    }

    image.dataset.portfolioFallback = "true";
    image.classList.add("portfolio-image-load-failed");
    image.src = fallbackImage;
}, true);
