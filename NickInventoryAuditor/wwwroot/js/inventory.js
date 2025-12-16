(function () {
    document.addEventListener('DOMContentLoaded', () => {
        window.USER_MODE = false;
        const btn = document.getElementById('load-product');
        const barcode = document.getElementById('barcode');
        const showKeyboard = document.getElementById('open-keyboard');
        const quantityInput = document.getElementById('quantity');
        const countInput = document.getElementById('count');
        const textbox1 = document.getElementById('name');
        const textbox2 = document.getElementById('price');
        const textbox3 = document.getElementById('pcode');
        const mfName = document.getElementById('mf-product-name');
        const mfPrice = document.getElementById('mf-product-price');
        const mfCode = document.getElementById('mf-product-code');
        const mfQuantity = document.getElementById('mf-product-quantity');
        const mfLocation = document.getElementById('mf-product-location');
        const mfSupplier = document.getElementById('mf-product-supplier');
        const storeId = document.getElementById('store-id')?.value ?? null;
        const stageNumber = document.getElementById('stage-number')?.value ?? null;
        const addbtn = document.getElementById('add-btn');
        const removebtn = document.getElementById('rem-btn');
        const enterbtn = document.getElementById('enter-btn');
        const resultLog = document.getElementById('result-log');
        // const clickSound = document.getElementById("clickSound");
        let isReadonly = true;
        let isLoaded = false;

        if (!btn) return;

        /*** Load Product ***/
        (function () {

            function fillMoreInfoSection(content) {
                if (mfName) {
                    mfName.textContent = content.name ?? '----';
                }
                if (mfPrice) {
                    const rawPrice = content.price ?? null;
                    if (rawPrice === null || rawPrice === undefined || rawPrice === '') {
                        mfPrice.textContent = '----';
                    } else {
                        const n = Number(rawPrice);
                        mfPrice.textContent = Number.isFinite(n) ? n.toLocaleString() : String(rawPrice);
                    }
                }
                if (mfCode) {
                    const productCode = content.productCode ?? null;
                    if (productCode === null || productCode === undefined || productCode === '') {
                        mfCode.textContent = '----';
                    } else {
                        mfCode.textContent = productCode;
                    }
                }
                if (mfQuantity) {
                    const quantity = content.quantity ?? null;
                    if (quantity === null || quantity === undefined || quantity === '') {
                        mfQuantity.textContent = '----';
                    } else {
                        mfQuantity.textContent = quantity;
                    }
                }
                if (mfLocation) {
                    const location = content.location ?? null;
                    if (location === null || location === undefined || location === '') {
                        mfLocation.textContent = '----';
                    } else {
                        mfLocation.textContent = location;
                    }
                }
                if (mfSupplier) {
                    const supplier = content.supplier ?? null;
                    if (supplier === null || supplier === undefined || supplier === '') {
                        mfSupplier.textContent = '----';
                    } else {
                        mfSupplier.textContent = supplier;
                    }
                }
            }

            function fillMainSection(content) {
                const qty = content.quantity ?? '';
                if (quantityInput) quantityInput.value = (qty !== undefined && qty !== null) ? String(qty) : '';

                if (countInput) countInput.value = 0;

                // put name into textbox1
                if (textbox1) textbox1.textContent = content.name ?? '';

                // put price into textbox2 (format if numeric)
                if (textbox2) {
                    const rawPrice = content.price ?? null;
                    if (rawPrice === null || rawPrice === undefined || rawPrice === '') {
                        textbox2.textContent = '';
                    } else {
                        const n = Number(rawPrice);
                        textbox2.textContent = Number.isFinite(n) ? n.toLocaleString() : String(rawPrice);
                    }
                }

                // put product code into textbox 3
                if (textbox3) {
                    const pcode = content.productCode ?? null;
                    if (pcode === null || pcode === undefined || pcode === '') {
                        textbox3.textContent = '';
                    } else {
                        textbox3.textContent = pcode;
                    }
                }
            }

            barcode.addEventListener('click', function (e) {
                e.preventDefault();
                console.log('barcode input is clicked!');
            });

            showKeyboard.addEventListener('click', function (e) {
                // clickSound.currentTime = 0;
                // clickSound.play();
                // playClick();

                if (isReadonly) {
                    e.preventDefault();
                    USER_MODE = true;
                    console.log('show keyboard');
                    barcode.readOnly = false;
                    if (countInput) countInput.readOnly = false;
                    showKeyboard.style.background = "var(--btnKeyboard-2)";
                    showKeyboard.style.color = "var(--primary)";
                } else {
                    e.preventDefault();
                    USER_MODE = false;
                    barcode.readOnly = true;
                    if (countInput) countInput.readOnly = true;
                    showKeyboard.style.background = "var(--btnKeyboard-1)";
                    showKeyboard.style.color = "var(--bg-2)";
                }
                // navigator.keyboard.unlock(); // it also turns off scanner !!!
                isReadonly = !isReadonly;
            });

            btn.addEventListener('click', async (e) => {
                e.preventDefault();

                const code = (barcode && barcode.value) ? barcode.value.trim() : '';
                if (!code) {
                    // small UX feedback - change to whatever you prefer
                    alert('لطفا بارکد را وارد کنید'); // "please enter barcode"
                    barcode && barcode.focus();
                    return;
                }

                const url = `/Inventory/GetProduct?code=${encodeURIComponent(code)}&storeId=${encodeURIComponent(storeId)}&stageNumber=${encodeURIComponent(stageNumber)}`;
                const origText = btn.innerText;
                btn.disabled = true;
                btn.innerText = 'Loading...';

                // timeout fallback
                const controller = new AbortController();
                const timeoutMs = 4000; // 4 second
                const to = setTimeout(() => controller.abort(), timeoutMs);

                try {
                    const res = await fetch(url, {
                        method: 'GET',
                        headers: { 'Accept': 'application/json' },
                        signal: controller.signal
                    });

                    clearTimeout(to);

                    if (!res.ok) {
                        if (res.status === 404) {
                            textbox1 && (textbox1.textContent = 'محصول یافت نشد'); // "not found"
                            textbox2 && (textbox2.textContent = '');
                            if (quantityInput) quantityInput.value = '';
                            return;
                        }
                        throw new Error(`HTTP ${res.status}`);
                    }

                    const data = await res.json();
                    const content = data.content;

                    try {
                        barcode.value = "";
                        fillMainSection(content);
                        fillMoreInfoSection(content);
                    } catch { }

                    //barcode.readOnly = true;
                    isLoaded = true;

                } catch (err) {
                    clearTimeout(to);
                    if (err.name === 'AbortError') {
                        alert('تاخیر بیش از حد (timeout)'); // "Request timed out"
                        barcode.value = "";
                    } else {
                        console.error(err);
                        alert('خطا در بارگذاری محصول'); // "Failed to load product"
                        barcode.value = "";
                    }
                } finally {
                    btn.disabled = false;
                    btn.innerText = origText;
                    if (USER_MODE) barcode.readOnly = true;
                }
            });
        })();

        /*** Increase & Decrease & Enter Listeners ***/
        (function () {
            addbtn.addEventListener('click', async (e) => {
                e.preventDefault();
                countInput.value = Number(countInput.value) + 1;
            });

            removebtn.addEventListener('click', async (e) => {
                e.preventDefault();

                if (Number(countInput.value) > 0) {
                    countInput.value = Number(countInput.value) - 1;
                }
            });

            countInput.addEventListener("focus", function (e) {
                this.select();
                e.preventDefault();
            })

            enterbtn.addEventListener('click', async (e) => {
                e.preventDefault();

                // Send request to insert product into tblanbar
                if (isLoaded) SendInsertRequest();
                emptyFields();
            });

            async function SendInsertRequest() {
                const code = (barcode && barcode.value) ? barcode.value.trim() : 0;
                const count = (countInput && countInput.value) ? countInput.value.trim() : 0;
                if (!code) {
                    // small UX feedback - change to whatever you prefer
                    alert('لطفا بارکد را وارد کنید'); // "please enter barcode"
                    barcode && barcode.focus();
                    return;
                }

                const url = `/Inventory/EnterProduct?code=${encodeURIComponent(code)}&count=${encodeURIComponent(count)}&storeId=${encodeURIComponent(storeId)}&stageNum=${encodeURIComponent(stageNumber)}`;
                const origText = enterbtn.innerText;
                enterbtn.disabled = true;
                enterbtn.innerText = `Working ...`;

                // timeout fallback
                const controller = new AbortController();
                const timeoutMs = 4000; // 4 second
                const to = setTimeout(() => controller.abort(), timeoutMs);

                try {
                    const res = await fetch(url, {
                        method: 'GET',
                        headers: { 'Accept': 'application/json' },
                        signal: controller.signal
                    });

                    clearTimeout(to);
                    if (!res.ok) { throw new Error(`HTTP ${res.status}`); }

                } catch {
                    alert('خطا در انجام عملیات');
                } finally {
                    enterbtn.disabled = false;
                    enterbtn.innerText = origText;
                }
            }

            function emptyFields() {
                isLoaded = false;
                if (quantityInput) quantityInput.value = '';
                if (textbox1) textbox1.textContent = '';
                if (textbox2) textbox2.textContent = '';
                if (countInput) countInput.value = '';
            }
        })();
    });
})();