/* Browser storage and file dialogs for the web build. */
(() => {
    "use strict";
    const KEY = "memory-pairs.v1";
    const meadow = window.meadow = window.meadow || {};
    const store = window.meadowStore = window.meadowStore || {};

    store.load = () => localStorage.getItem(KEY);
    store.save = (json) => localStorage.setItem(KEY, json);
    store.clear = () => localStorage.removeItem(KEY);

    // Grown-up backup: download the encrypted JSON the same way the phone saves a file.
    meadow.saveFile = (base64, name) => {
        const bytes = Uint8Array.from(atob(base64), c => c.charCodeAt(0));
        const url = URL.createObjectURL(new Blob([bytes], { type: "application/json" }));
        const link = document.createElement("a");
        link.href = url;
        link.download = name || "memory-pairs-backup.json";
        document.body.appendChild(link);
        link.click();
        link.remove();
        setTimeout(() => URL.revokeObjectURL(url), 1000);
    };

    // ...and read one back. Resolves with base64, or "" when the picker is dismissed.
    meadow.pickFile = () => new Promise(resolve => {
        const input = document.createElement("input");
        input.type = "file";
        input.accept = "application/json,.json";
        input.style.display = "none";
        input.addEventListener("change", () => {
            const file = input.files && input.files[0];
            if (!file) { input.remove(); resolve(""); return; }
            const reader = new FileReader();
            reader.onload = () => {
                const bytes = new Uint8Array(reader.result);
                let binary = "";
                for (let i = 0; i < bytes.length; i += 0x8000) {
                    binary += String.fromCharCode.apply(null, bytes.subarray(i, i + 0x8000));
                }
                input.remove();
                resolve(btoa(binary));
            };
            reader.onerror = () => { input.remove(); resolve(""); };
            reader.readAsArrayBuffer(file);
        });
        document.body.appendChild(input);
        input.click();
    });
})();
