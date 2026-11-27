//   in "wwwroot/js/media.js"
// "<script src="/js/media.js"></script>"
window.mediaPlayback = {
    play: async function (element) {
        if (!element) {
            return;
        }

        try {
            await element.play();
        } catch {
            // Autoplay kan door de browser worden geblokkeerd.
        }
    },

    pause: function (element) {
        if (!element) {
            return;
        }

        element.pause();
    },

    reset: function (element) {
        if (!element) {
            return;
        }

        element.pause();
        element.currentTime = 0;
    }
};
export { mediaPlayback };