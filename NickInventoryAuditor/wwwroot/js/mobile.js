// Mobile-only "slide to more-info" behavior. Desktop keeps normal scrolling.
(function () {
    const MOBILE_Q = '(max-width:420px)';
    let isMobile = window.matchMedia(MOBILE_Q).matches;
    const mq = window.matchMedia(MOBILE_Q);
    const wrapper = document.querySelector('.sliding-wrapper');
    const moreInfo = document.querySelector('.more-info');
    const threshold = 80; // px needed to trigger a slide
    let startY = 0, deltaY = 0, touching = false, isSlid = false;

    function setTranslate(y) {
        if (!wrapper) return;
        wrapper.style.transform = `translateY(${y}px)`;
    }

    // function setTranslate(y) {
    //     if (!wrapper) return;
    //     wrapper.style.transform = `translate3d(0, ${y}px, 0)`;
    // }

    function onTouchStart(e) {
        if (e.touches.length !== 1) return;
        startY = e.touches[0].clientY;
        deltaY = 0;
        touching = true;
    }

    function onTouchMove(e) {
        if (!touching) return;
        const currentY = e.touches[0].clientY;
        deltaY = startY - currentY; // positive = upward swipe

        // If currently not slid and user swiping up, or currently slid and swiping down
        if ((!isSlid && deltaY > 0) || (isSlid && deltaY < 0)) {
            // prevent the browser's native scroll
            e.preventDefault();
            // calculate interim translate
            const viewportH = window.innerHeight;
            let translate = isSlid ? -viewportH - deltaY : -Math.min(viewportH, deltaY);
            // clamp
            if (translate > 0) translate = 0;
            if (translate < -viewportH) translate = -viewportH;
            setTranslate(translate);
        }
    }

    function onTouchEnd(e) {
        if (!touching) return;
        touching = false;
        const viewportH = window.innerHeight;

        if (!isSlid && deltaY > threshold) {
            // commit slide up
            setTranslate(-viewportH);
            isSlid = true;
        } else if (isSlid && deltaY < -threshold) {
            // commit slide down
            setTranslate(0);
            isSlid = false;
        } else {
            // revert to current state
            setTranslate(isSlid ? -viewportH : 0);
        }

        deltaY = 0;
    }

    function enableTouch() {
        if (!wrapper) return;
        document.documentElement.style.height = '100%';
        document.body.style.height = '100%';
        document.body.style.overflow = 'hidden'; // lock body
        if (moreInfo) {
            moreInfo.style.overflow = 'auto'; // allow panel scroll
            moreInfo.style.webkitOverflowScrolling = 'touch';
        }
        wrapper.addEventListener('touchstart', onTouchStart, { passive: true });
        wrapper.addEventListener('touchmove', onTouchMove, { passive: false });
        wrapper.addEventListener('touchend', onTouchEnd, { passive: true });
    }

    function disableTouch() {
        if (!wrapper) return;
        document.body.style.overflow = '';
        if (moreInfo) {
            moreInfo.style.overflow = '';
        }
        wrapper.removeEventListener('touchstart', onTouchStart);
        wrapper.removeEventListener('touchmove', onTouchMove);
        wrapper.removeEventListener('touchend', onTouchEnd);
        setTranslate(0);
        isSlid = false;
    }

    function handleChange(event) {
        isMobile = event.matches;
        if (isMobile) enableTouch(); else disableTouch();
    }

    // Initialize based on current viewport
    if (isMobile) { enableTouch(); }
    // watch for viewport changes
    mq.addEventListener('change', handleChange);

    // Clean-up on page unload
    window.addEventListener('unload', function () {
        mq.removeEventListener('change', handleChange);
        disableTouch();
    });
})();