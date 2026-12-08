(() => {
    const number = document.getElementById('Number');
    const lookup = document.getElementById('lookup-form');
    const registration = document.getElementById('registration-form');
    if (!number || !lookup || !registration) return;
    const el = id => document.getElementById(id);
    const card = el('employee-card'), button = el('register-button'), message = el('registration-message');
    let busy = false, enterHeld = false;
    let ready = !card.hidden && !button.disabled;
    let loadedNumber = card.dataset.number || '';
    let photoVersion = 0;
    const notify = text => { message.textContent = text; message.hidden = false; };
    const focus = () => number.focus({ preventScroll: true });
    const valid = () => /^[0-9]{1,5}$/.test(number.value);
    const setBusy = value => {
        busy = value;
        number.readOnly = value;
        for(const id of ['CoordinatorRoomId','SelectedServiceType','ServiceDate'])if(el(id))el(id).disabled=value;
        el('lookup-button').disabled = value;
        button.disabled = value || !ready;
        registration.setAttribute('aria-busy', String(value));
    };
    function showPhoto(url, name) {
        const version = ++photoVersion;
        const photo = el('employee-photo'), placeholder = el('photo-placeholder');
        photo.hidden = true; placeholder.hidden = false;
        el('photo-label').textContent = 'Cargando fotografía…';
        photo.onload = () => { if (version !== photoVersion) return; photo.hidden = false; placeholder.hidden = true; };
        photo.onerror = () => { if (version !== photoVersion) return; photo.hidden = true; placeholder.hidden = false; el('photo-label').textContent = 'Sin fotografía disponible'; };
        photo.alt = `Fotografía de ${name || 'empleado'}`;
        photo.src = url;
    }
    const explain = error => error.name === 'TimeoutError' ? 'Se agotó el tiempo de espera.' : error.name === 'TypeError' ? 'No se pudo contactar al servidor.' : error.message;
    async function json(response) {
        if (response.redirected || !response.headers.get('content-type')?.includes('application/json')) {
            throw new Error('La sesión pudo terminar. Actualiza la página e inicia sesión antes de continuar.');
        }
        if (!response.ok) throw new Error('No se pudo completar la solicitud. Revisa la conexión y vuelve a intentar.');
        return response.json();
    }
    function warnLimit(text) {
        const dialog=el('limit-dialog');
        el('limit-message').textContent=text;message.hidden=true;
        ready=false;button.disabled=true;
        return new Promise(resolve=>{
            dialog.addEventListener('close',()=>{number.select();resolve();},{once:true});
            dialog.showModal();el('limit-accept').focus();
        });
    }
    function warnOutsideHours(text) {
        const dialog = el('hours-dialog');
        el('hours-message').textContent = text;
        message.hidden = true;
        ready = false; button.disabled = true;
        return new Promise(resolve => {
            dialog.addEventListener('close', () => { resolve(); }, { once: true });
            dialog.showModal();
            el('hours-accept').focus();
        });
    }
    function warnNotFound() {
        const dialog = el('not-found-dialog');
        message.textContent = ''; message.hidden = true;
        ready = false; loadedNumber = ''; card.hidden = true; card.dataset.number = '';
        button.disabled = true; el('registration-number').value = ''; el('RequestId').value = '';
        return new Promise(resolve => {
            dialog.addEventListener('close', resolve, { once: true });
            dialog.showModal(); el('not-found-accept').focus();
        });
    }
    function warnInactive() {
        const dialog = el('inactive-dialog');
        ready = false; button.disabled = true;
        card.classList.add('employee-is-inactive');
        el('employee-stage').textContent = 'EMPLEADO DADO DE BAJA';
        notify('Empleado dado de baja. No se permite registrar servicios. Consulta a Recursos Humanos.');
        return new Promise(resolve => {
            dialog.addEventListener('close', resolve, { once: true });
            dialog.showModal(); el('inactive-accept').focus();
        });
    }
    lookup.addEventListener('submit', async event => {
        event.preventDefault();
        if (busy) return;
        ready = false; button.disabled = true;
        if (!valid()) { notify('Escribe de 1 a 5 dígitos.'); focus(); return; }
        setBusy(true); card.hidden = true; notify('Consultando empleado…');
        try {
            const url = new URL(lookup.dataset.lookupUrl, window.location.origin);
            url.searchParams.set('number', number.value);if(el('ServiceDate')?.value)url.searchParams.set('serviceDate',el('ServiceDate').value);
            const data = await json(await fetch(url, { cache: 'no-store', credentials: 'same-origin', signal: AbortSignal.timeout(15000) }));
            if (!data.ok) { if (data.notFound) { await warnNotFound(); number.select(); } else notify(data.message); return; }
            loadedNumber = data.number;
            if (el('server-banner').dataset.manual !== 'true') el('current-service').textContent = data.currentService;
            el('registration-number').value = data.number;
            el('RequestId').value = data.requestId;
            for (const [id, text] of Object.entries({
                'employee-name': data.name || 'Nombre no disponible en el catálogo',
                'employee-number': data.number, 'employee-area': data.area,
                'employee-position': data.position, 'employee-schedule': data.workSchedule,
                'employee-special': data.specialShift ? 'Sí' : 'No', 'employee-count': data.todayCount
            })) el(id).textContent = text;
            el('employee-stage').textContent = 'COMENSAL CONSULTADO';
            card.classList.toggle('employee-is-inactive', data.active !== true);
            card.hidden = false; ready = data.active === true && data.canRegister;
            showPhoto(data.photoUrl, data.name);
            if (data.active !== true) { await warnInactive(); number.select(); }
            else if (data.outsideHours) { await warnOutsideHours(data.message); number.select(); }
            else notify(data.message);
        } catch (error) { notify(explain(error)); }
        finally { setBusy(false); focus(); }
    });
    function confirmRepeat(data) {
        const dialog = el('repeat-dialog');
        el('repeat-message').textContent = data.message;
        dialog.returnValue = 'cancel';
        return new Promise(resolve => {
            dialog.addEventListener('close', () => resolve(dialog.returnValue === 'continue'), { once: true });
            dialog.showModal();
            el('cancel-repeat').focus();
        });
    }
    registration.addEventListener('submit', async event => {
        event.preventDefault();
        if (busy || !ready || number.value !== loadedNumber) return;
        if (!registration.reportValidity()) return;
        const payload = new FormData(registration); // Mismo RequestId al reintentar tras error de red.
        setBusy(true); notify('Registrando servicio…');
        try {
            const send = () => fetch(registration.dataset.quickUrl, {
                method: 'POST', body: payload, credentials: 'same-origin', signal: AbortSignal.timeout(15000), headers: { Accept: 'application/json' }
            }).then(json);
            let data = await send();
            while (data.needsConfirmation) {
                if (!await confirmRepeat(data)) { notify('Registro cancelado. No se guardó otro servicio.'); return; }
                payload.set('ConfirmedSegmentCount', String(data.segmentCount));
                payload.set('ConfirmedServiceType', data.serviceType);
                notify('Registrando servicio confirmado…');
                data = await send();
            }
            if (data.limitReached) { await warnLimit(data.message); }
            else if (data.outsideHours) { await warnOutsideHours(data.message); number.select(); }
            else notify(data.message);
            if (data.ok) {
                document.dispatchEvent(new Event("sicom:service-saved"));
                ready = false; loadedNumber = ''; number.value = '';
                el('registration-number').value = ''; el('RequestId').value = '';
                // Conserva comedor y tipo para atender grupos sin repetir la selección.
                card.hidden = true; card.dataset.number = '';
                const cleanUrl = new URL(window.location.href);
                for (const key of [...cleanUrl.searchParams.keys()]) if (key.toLowerCase() === 'number') cleanUrl.searchParams.delete(key);
                history.replaceState(history.state, '', cleanUrl);
                ++photoVersion; // Invalida cualquier carga de fotografía que siga pendiente.
                const photo = el('employee-photo');
                photo.onload = null; photo.onerror = null; photo.removeAttribute('src'); photo.hidden = true;
                photo.alt = 'Fotografía del empleado';
                el('photo-placeholder').hidden = false; el('photo-label').textContent = 'Sin fotografía';
                for (const id of ['employee-name','employee-number','employee-area','employee-position','employee-schedule','employee-special','employee-count']) el(id).textContent = '';
                el('employee-stage').textContent = 'COMENSAL CONSULTADO';
                button.disabled = true;
                message.textContent = ''; message.hidden = true;
                const dialog = el('success-dialog');
                el('success-message').textContent = data.message;
                await new Promise(resolve => {
                    dialog.addEventListener('close', resolve, { once: true });
                    dialog.showModal(); el('success-accept').focus();
                });
            }
        } catch (error) { notify(explain(error) + ' Puedes reintentar esta misma solicitud sin duplicarla.'); }
        finally { setBusy(false); focus(); }
    });
    function dateLabel(){const date=el('ServiceDate')?.value;if(el('selected-date-label'))el('selected-date-label').textContent='Fecha del servicio: '+(date?date.split('-').reverse().join('/'):'Selecciona fecha');}
    el('ServiceDate')?.addEventListener('change',dateLabel);dateLabel();
    for(const id of ['CoordinatorRoomId','SelectedServiceType','ServiceDate'])el(id)?.addEventListener('change',()=>{ready=false;button.disabled=true;card.hidden=true;notify('Contexto actualizado. Consulta nuevamente al empleado para esta fecha y servicio.');});
    number.addEventListener('input', () => {
        ready = false; button.disabled = true;
        if (!busy) card.hidden = true;
    });
    document.addEventListener('keydown', event => {
        if (event.key === 'Escape' && !busy && document.activeElement === number) {
            event.preventDefault(); ready = false; loadedNumber = ''; number.value = ''; card.hidden = true; button.disabled = true; focus();
        }
        if (event.key !== 'Enter') return;
        const target = event.target;
        if (target !== number && target !== button && target !== el('lookup-button')) return;
        event.preventDefault();
        if (event.repeat || enterHeld || busy || event.isComposing) return;
        enterHeld = true;
        if (target === el('lookup-button')) lookup.requestSubmit();
        else if (ready && number.value === loadedNumber) registration.requestSubmit();
        else if (target === number) lookup.requestSubmit();
    });
    document.addEventListener('keyup', event => { if (event.key === 'Enter') enterHeld = false; });
    window.addEventListener('blur', () => { enterHeld = false; });
    focus();
    if (el('limit-dialog').dataset.show === 'true') {
        setBusy(true);warnLimit(el('limit-message').textContent).then(()=>{setBusy(false);focus();});
    } else if (el('not-found-dialog').dataset.show === 'true') {
        setBusy(true);
        warnNotFound().then(() => { setBusy(false); focus(); number.select(); });
    } else if (el('inactive-dialog').dataset.show === 'true') {
        setBusy(true);
        warnInactive().then(() => { setBusy(false); focus(); number.select(); });
    } else if (el('hours-dialog').dataset.show === 'true') {
        warnOutsideHours(el('hours-message').textContent).then(() => { focus(); number.select(); });
    }
})();
