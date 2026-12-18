export function selectedFileName(input) {
    return input.files?.[0]?.name ?? "";
}

export function preview(input) {
    const file = input.files?.[0];

    return file
        ? URL.createObjectURL(file)
        : "";
}

export async function uploadAssetInput(input, kind) {
    const file = input.files?.[0];
    if (!file) throw new Error("Select a file first.");
    const isFont = kind.toLowerCase() === "font";
    if (isFont) {
        if (!/\.ttf$/i.test(file.name)) {
            throw new Error("Only TTF font files are allowed.");
        }
        if (file.size > 5 * 1024 * 1024) {
            throw new Error("TTF font files must not exceed 5 MB.");
        }
    }
    const data = new FormData(); data.append("file", file);
    const response = await fetch(`/admin/assets/upload/${encodeURIComponent(kind)}`, { method: "POST", body: data });
    const payload = await response.json().catch(() => null);
    if (!response.ok) {
        const detail = typeof payload?.detail === "string" && payload.detail.trim()
            ? payload.detail
            : `Upload failed (HTTP ${response.status}).`;
        throw new Error(detail);
    }
    if (!payload || !Number.isInteger(payload.id) || typeof payload.url !== "string" || !payload.url) {
        throw new Error("The server returned an invalid upload response.");
    }
    return payload;
}

export async function previewFont(url, family, element) {
    let fontUrl;
    try {
        fontUrl = new URL(url, window.location.href);
    } catch {
        throw new Error("Invalid font URL.");
    }

    if (!["http:", "https:"].includes(fontUrl.protocol)
        || fontUrl.origin !== window.location.origin
        || !/^[a-zA-Z0-9 _-]{1,80}$/.test(family ?? "")) {
        throw new Error("Invalid font or font family.");
    }

    const font = new FontFace(family, `url(${JSON.stringify(fontUrl.href)}) format("truetype")`);
    await font.load();
    document.fonts.add(font);
    element.style.fontFamily = `"${family}"`;
}

export function refreshThemeStylesheet() {
    const link = [...document.querySelectorAll('link[rel="stylesheet"]')]
        .find(item => new URL(item.href).pathname === "/theme.css");
    if (link) {
        const url = new URL(link.href);
        url.searchParams.set("v", Date.now().toString());
        link.href = url.toString();
    }
}
