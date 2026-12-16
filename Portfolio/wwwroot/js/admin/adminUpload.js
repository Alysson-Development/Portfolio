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
    if (!file) throw new Error("Selecione um arquivo primeiro.");
    const data = new FormData(); data.append("file", file);
    const response = await fetch(`/admin/assets/upload/${encodeURIComponent(kind)}`, { method: "POST", body: data });
    const payload = await response.json().catch(() => null);
    if (!response.ok) throw new Error(payload?.detail ?? "Falha ao enviar ativo.");
    return payload;
}

export async function previewFont(url, family, element) {
    if (!/^https:\/\//i.test(url ?? "") || !/^[a-zA-Z0-9 _-]{1,80}$/.test(family ?? "")) {
        throw new Error("Fonte ou família inválida.");
    }

    const font = new FontFace(family, `url(${JSON.stringify(url)})`);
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
