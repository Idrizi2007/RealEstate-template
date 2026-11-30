(() => {
    const form = document.querySelector('[data-filter]');
    if (!form) return;

    const prices = {
        shitje: [100000, 200000, 350000, 500000],
        qira: [300, 500, 800, 1500]
    };
    const price = form.elements.maxPrice;
    const results = document.getElementById('filterResults');
    const status = document.getElementById('filterStatus');

    function fillPrices(selected) {
        const list = [...(prices[form.elements.listing.value] ?? [])];
        const value = Number(selected);

        if (list.length && value > 0 && !list.includes(value)) {
            list.push(value);
            list.sort((a, b) => a - b);
        }

        const first = new Option(list.length ? 'Pa kufi' : 'Shitje a qira?', '');
        price.replaceChildren(first, ...list.map(n => new Option('€' + n.toLocaleString('de-DE'), n)));
        price.value = list.includes(value) ? String(value) : '';
        price.disabled = list.length === 0;
    }

    fillPrices(price.value || price.dataset.value);

    form.addEventListener('change', event => {
        if (event.target.name === 'listing') fillPrices();
        if (results) schedule();
    });

    if (!results) return;

    let timer;
    let request;
    let current = window.location.search;

    function query() {
        const params = new URLSearchParams(new FormData(form));
        for (const [key, value] of [...params]) {
            if (!value) params.delete(key);
        }
        const text = params.toString();
        return text ? '?' + text : '';
    }

    function schedule() {
        clearTimeout(timer);
        timer = setTimeout(apply, 300);
    }

    function apply() {
        clearTimeout(timer);
        const search = query();
        if (search === current) return;
        current = search;
        history.pushState(null, '', window.location.pathname + search);
        load(search);
    }

    async function load(search) {
        request?.abort();
        request = new AbortController();
        results.setAttribute('aria-busy', 'true');

        try {
            const response = await fetch(form.action + search, {
                headers: { 'X-Requested-With': 'XMLHttpRequest' },
                cache: 'no-store',
                signal: request.signal
            });
            if (!response.ok) throw new Error(response.statusText);
            results.innerHTML = await response.text();
            results.removeAttribute('aria-busy');
            status.textContent = results.querySelector('.gd-results-count')?.textContent ?? '';
        } catch (error) {
            if (error.name !== 'AbortError') window.location.reload();
        }
    }

    function restore(params) {
        const listing = params.get('listing');
        const known = listing in prices ? listing : '';
        for (const radio of form.elements.listing) {
            radio.checked = radio.value === known;
        }
        form.elements.cityId.value = params.get('cityId') ?? '';
        form.elements.typeId.value = params.get('typeId') ?? '';
        fillPrices(params.get('maxPrice'));
    }

    form.addEventListener('submit', event => {
        event.preventDefault();
        apply();
    });

    document.addEventListener('click', event => {
        const link = event.target.closest('[data-filter-clear]');
        if (!link || event.button !== 0 || event.ctrlKey || event.metaKey || event.shiftKey) return;
        event.preventDefault();
        restore(new URLSearchParams());
        apply();
    });

    window.addEventListener('popstate', () => {
        if (window.location.search === current) return;
        clearTimeout(timer);
        current = window.location.search;
        restore(new URLSearchParams(current));
        load(current);
    });
})();
