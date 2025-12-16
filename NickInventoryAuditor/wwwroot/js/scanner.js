(function () {
    document.addEventListener('DOMContentLoaded', () => {
        // Adjust selectors as needed
        const barcodeInput = document.querySelector('#barcode');
        const loadProduct = document.querySelector('#load-product');

        if (!barcodeInput) throw new Error('No #barcode-input found');

        let scanBuffer = '';
        let lastEventTime = 0;
        let commitTimer = null;

        // tuning: threshold (ms) used to detect end-of-scan when Enter is not sent.
        // Typical scanners are very fast; 40-80ms is common. Increase if you get false splits.
        const INTER_KEY_TIMEOUT = 80;

        function isTypingInAnotherField() {
            const a = document.activeElement;
            if (!a) return false;
            // if user is actively in another editable field, don't steal keystrokes
            return a !== barcodeInput && (
                a.tagName === 'INPUT' ||
                a.tagName === 'TEXTAREA' ||
                a.isContentEditable
            );
        }

        function commitScan() {
            if (!scanBuffer) return;
            // prevent opening the soft keyboard while focusing
            barcodeInput.readOnly = true;
            barcodeInput.focus(); // usually won't open keyboard when readonly
            // set the scanned value (replace existing content by default)
            barcodeInput.value = scanBuffer;
            USER_MODE = false;

            // notify any listeners
            barcodeInput.dispatchEvent(new Event('input', { bubbles: true }));
            barcodeInput.dispatchEvent(new Event('change', { bubbles: true }));

            // re-enable typing shortly after focus is applied
            //setTimeout(() => {
            //    barcodeInput.readOnly = false;
            //}, 50);

            // reset
            scanBuffer = '';
            lastEventTime = 0;
            if (commitTimer) { clearTimeout(commitTimer); commitTimer = null; }

            loadProduct.click();
        }

        // capture keydown globally
        document.addEventListener('keydown', function (e) {
            if (!USER_MODE) {
                console.log('$e - keydown event object: ', e);

                const now = Date.now();
                console.log(`$now: ${now}`);


                // if user typing elsewhere, ignore so we don't steal normal typing
                if (isTypingInAnotherField() && USER_MODE) {
                    console.log(`isTypingInAnotherField -> true`);
                    // clear any partial scan accumulation
                    scanBuffer = '';
                    lastEventTime = 0;
                    if (commitTimer) { clearTimeout(commitTimer); commitTimer = null; }
                    return;
                } console.log(`isTypingInAnotherField -> false`);

                console.log(`$e.key: ${e.key}`);
                // If it's a control key or modifier, ignore except Enter/Tab
                if (e.key === 'Enter') {
                    // commit the buffered scan if exists
                    if (scanBuffer.length > 0) {
                        e.preventDefault(); // keep focus in our input / avoid navigation
                        commitScan();
                    }
                    return;
                }

                // Only consider printable single-character keys
                if (e.key && e.key.length === 1 && !USER_MODE) {
                    // append character
                    scanBuffer += e.key;

                    // If barcodeInput is NOT the activeElement, prevent default so
                    // we don't accidentally type elsewhere (optional):
                    if (document.activeElement !== barcodeInput) {
                        e.preventDefault();
                    }

                    lastEventTime = now;

                    // restart commit timer: if no key arrives within INTER_KEY_TIMEOUT we treat it as finished
                    if (commitTimer) clearTimeout(commitTimer);
                    commitTimer = setTimeout(() => {
                        // timeout reached — treat as finished scan
                        console.log('timeout reached — treat as finished scan');
                        if (typeof USER_MODE !== "undefined") {
                            if (!USER_MODE) commitScan();
                        } else {
                            commitScan();
                        }
                    }, INTER_KEY_TIMEOUT);
                } else {
                    // non-printable key - ignore
                }
            }
        }, true);

    })
})();