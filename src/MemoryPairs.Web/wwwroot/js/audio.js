/* The gesture handlers run in the WebView's activation event, before the asynchronous Blazor tap. */
(() => {
    "use strict";
    let context, master, melody, note = 0, muted = true, effects = 0, music = 0;
    const scale = [261.63, 293.66, 329.63, 392, 440, 523.25];
    const voice = window.speechSynthesis;
    function tone(hz, start, length, volume, wave = "sine") {
        if (!context || context.state !== "running" || muted || document.hidden || volume <= 0) return;
        const oscillator = context.createOscillator(), envelope = context.createGain();
        const t = context.currentTime + start;
        oscillator.type = wave;
        oscillator.frequency.value = hz;
        envelope.gain.setValueAtTime(0.0001, t);
        envelope.gain.exponentialRampToValueAtTime(Math.max(0.0002, volume), t + 0.025);
        envelope.gain.exponentialRampToValueAtTime(0.0001, t + length);
        oscillator.connect(envelope).connect(master);
        oscillator.onended = () => { oscillator.disconnect(); envelope.disconnect(); };
        oscillator.start(t); oscillator.stop(t + length + 0.02);
    }
    function stopMusic() { clearInterval(melody); melody = undefined; }
    function startMusic() {
        if (melody || !context || muted || !music || document.hidden) return;
        melody = setInterval(() => {
            note = (note + 1 + Math.floor(Math.random() * 2)) % scale.length;
            tone(scale[note] / 2, 0, 0.9, music * 0.16);
        }, 1550);
    }
    function gesture() {
        if (muted || document.hidden) return;
        const Constructor = window.AudioContext || window.webkitAudioContext;
        if (!Constructor) return;
        if (!context) {
            try { context = new Constructor(); } catch { return; }
            master = context.createGain();
            // A fixed bus ceiling and compressor also bound overlapping rapid taps.
            master.gain.value = 0.12;
            const limiter = context.createDynamicsCompressor();
            limiter.threshold.value = -24;
            limiter.ratio.value = 16;
            master.connect(limiter).connect(context.destination);
        }
        context.resume().then(startMusic).catch(() => {});
    }
    function sound(cue, combo = 1) {
        const level = effects * 0.42;
        const lift = Math.min(4, Math.max(1, combo));
        const notes = {
            tap: [430], flip: [345, 460], miss: [295, 246],
            match: [392 + lift * 24, 494 + lift * 30, 588 + lift * 34],
            complete: [392, 494, 587, 784], sparkle: [740, 880]
        }[cue] || [];
        notes.forEach((hz, i) => tone(hz, i * 0.105, cue === "tap" ? 0.09 : 0.28, level));
        if (cue === "complete") [0.55, 0.70, 0.85].slice(0, lift).forEach(t => tone(880, t, 0.18, level/2));
    }
    function silence() { stopMusic(); voice?.cancel(); if (context) context.suspend().catch(() => {}); }
    window.addEventListener("pointerdown",gesture,{passive:true});
    window.addEventListener("keydown",gesture);
    document.addEventListener("click",e => {
        if (e.target.closest("a,button") && !e.target.closest(".card")) sound("tap");
    });
    document.addEventListener("visibilitychange",()=>{if(document.hidden) silence();});
    window.addEventListener("blur",silence);
    window.addEventListener("pagehide",silence);
    window.meadow = {
        sound, silence,
        apply(theme, reduce, symbols, size, lang, accent, mute, fx, bg) {
            const root = document.documentElement;
            root.dataset.theme = theme; root.dataset.motion = reduce ? "reduce" : "system";
            root.dataset.symbols = String(symbols); root.dataset.accent = accent;
            root.lang = lang; root.dir = /^(ar|fa|he|ur)(-|$)/.test(lang) ? "rtl" : "ltr";
            root.style.fontSize = size + "%";
            muted = mute; effects = fx / 100; music = bg / 100;
            if (muted) silence(); else if (!music) stopMusic(); else startMusic();
        },
        openDialog(element) {
            if (element.open) return;
            element.addEventListener("cancel", event => event.preventDefault());
            if (typeof element.showModal === "function") element.showModal();
            else {
                element.setAttribute("open", "");
                element.setAttribute("role", "dialog");
                element.querySelector("button")?.focus();
            }
        },
        stopVoice() { voice?.cancel(); },
        narrate(text, lang) {
            // Only installed local voices qualify. Never fall back to a network speech provider.
            const local = voice?.getVoices().find(v => v.localService && v.lang.split("-")[0] === lang);
            if (!local || muted) return false;
            voice.cancel();
            const utterance = new SpeechSynthesisUtterance(text);
            utterance.voice = local; utterance.lang = lang; utterance.rate = 0.86;
            utterance.volume = effects * 0.35; voice.speak(utterance); return true;
        }
    };
})();
