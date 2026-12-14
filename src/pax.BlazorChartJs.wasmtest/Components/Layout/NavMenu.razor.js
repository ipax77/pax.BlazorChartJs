let listeners;

export function initialize(header, component) {
    listeners = new AbortController();
    const options = { signal: listeners.signal };
    const dialog = header.querySelector('dialog');
    const menus = header.querySelector('.menus');
    const toggle = header.querySelector('.toggle');
    const opener = () => header.querySelector('.toggle[aria-expanded=true], .trigger[aria-expanded=true]');
    const dismissOutside = event => {
        if (opener() && !menus.contains(event.target) && !toggle.contains(event.target)) {
            component.invokeMethodAsync('CloseMenus');
        }
    };
    document.addEventListener('pointerdown', dismissOutside, options);
    document.addEventListener('focusin', dismissOutside, options);
    window.addEventListener('resize', () => reveal(header), options);
    document.addEventListener('keydown', event => {
        if ((event.ctrlKey || event.metaKey) && event.key.toLowerCase() === 'k') {
            event.preventDefault();
            if (!dialog.open) header.querySelector('.search').click();
        } else if (dialog.open) {
            const results = [...dialog.querySelectorAll('.results a')];
            if (event.key === 'Escape') {
                event.preventDefault();
                dialog.close();
            } else if (event.key === 'Enter' && event.target.matches('input')) {
                results[0]?.click();
            } else if (event.key === 'ArrowDown' || event.key === 'ArrowUp') {
                event.preventDefault();
                const index = results.indexOf(event.target) + (event.key === 'ArrowDown' ? 1 : -1);
                (results[index] ?? dialog.querySelector('input')).focus();
            }
        } else if (event.key === 'Escape' && opener()) {
            (toggle.offsetWidth ? toggle : opener()).focus();
            component.invokeMethodAsync('CloseMenus');
        }
    }, options);
    dialog.addEventListener('click', event => {
        if (event.target === dialog) dialog.close();
    }, options);
}

export function show(dialog) {
    dialog.showModal();
}

export function close(dialog) {
    dialog.close();
}

export function reveal(header) {
    const active = header.nextElementSibling?.querySelector('[aria-current=page]');
    if (active) {
        const row = active.parentElement;
        row.scrollLeft = active.offsetLeft - (row.clientWidth - active.offsetWidth) / 2;
    }
}

export function dispose() {
    listeners.abort();
}
