export async function copyText(text) {
    if (typeof navigator.clipboard?.writeText !== "function") {
        throw new Error("Clipboard access is unavailable in this browser context.");
    }

    await navigator.clipboard.writeText(text);
}
