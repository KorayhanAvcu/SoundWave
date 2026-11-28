// Çalma sayfasındaki özel oynatıcı: çal/duraklat, dalga formu üzerinde ilerleme ve atlama.
(() => {
    const root = document.querySelector("[data-player]");
    if (!root) return;

    const audio = root.querySelector("[data-audio]");
    const toggle = root.querySelector("[data-toggle]");
    const wave = root.querySelector("[data-wave]");
    const bars = Array.from(wave.children);
    const current = root.querySelector("[data-current]");
    const duration = root.querySelector("[data-duration]");

    const format = (seconds) => {
        if (!Number.isFinite(seconds)) return "0:00";
        const m = Math.floor(seconds / 60);
        const s = Math.floor(seconds % 60).toString().padStart(2, "0");
        return `${m}:${s}`;
    };

    const progress = () => (audio.duration ? audio.currentTime / audio.duration : 0);

    const render = () => {
        const played = Math.round(progress() * bars.length);
        bars.forEach((bar, i) => bar.classList.toggle("is-played", i < played));
        current.textContent = format(audio.currentTime);
        wave.setAttribute("aria-valuenow", Math.round(progress() * 100));
    };

    const setPlaying = (isPlaying) => {
        root.classList.toggle("is-playing", isPlaying);
        toggle.setAttribute("aria-label", isPlaying ? "Duraklat" : "Çal");
    };

    const seek = (ratio) => {
        if (!audio.duration) return;
        audio.currentTime = Math.min(Math.max(ratio, 0), 1) * audio.duration;
        render();
    };

    // Dinlenme sayısı: şarkı ilk kez çalmaya başlayınca Fetch API ile bir kere bildirilir.
    // Antiforgery token, sayfadaki gizli input'tan okunup header'a eklenir.
    let playReported = false;
    const reportPlay = async () => {
        if (playReported) return;
        playReported = true;

        const token = root.querySelector("input[name='__RequestVerificationToken']")?.value;
        try {
            const response = await fetch(root.dataset.playedUrl, {
                method: "POST",
                headers: { "RequestVerificationToken": token }
            });
            if (!response.ok) playReported = false; // başarısızsa bir sonraki çalışta tekrar dene
        } catch {
            playReported = false;
        }
    };

    toggle.addEventListener("click", () => (audio.paused ? audio.play() : audio.pause()));

    audio.addEventListener("play", () => {
        setPlaying(true);
        reportPlay();
    });
    audio.addEventListener("pause", () => setPlaying(false));
    audio.addEventListener("ended", () => setPlaying(false));
    audio.addEventListener("timeupdate", render);
    audio.addEventListener("loadedmetadata", () => {
        duration.textContent = format(audio.duration);
        render();
    });

    wave.addEventListener("click", (event) => {
        const box = wave.getBoundingClientRect();
        seek((event.clientX - box.left) / box.width);
    });

    // Klavye: sağ/sol ok ile 5 saniye ileri/geri
    wave.addEventListener("keydown", (event) => {
        if (!audio.duration) return;
        const step = 5 / audio.duration;
        if (event.key === "ArrowRight") { seek(progress() + step); event.preventDefault(); }
        if (event.key === "ArrowLeft") { seek(progress() - step); event.preventDefault(); }
    });

    // Tarayıcı izin verirse otomatik başlat
    audio.play().catch(() => setPlaying(false));
})();
