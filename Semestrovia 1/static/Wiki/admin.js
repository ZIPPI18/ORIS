const base = '/connection/';
const $ = s => document.querySelector(s);

let current = 'description';
let editId = null;
let items = [];

const formIds = {
    description: '#description-form',
    cards: '#card-form',
    rules: '#rule-form'
};

const labels = {
    description: 'Описание игры',
    cards: 'Карты',
    rules: 'Правила'
};

function notice(message) {
    $('#notice').textContent = message;
    $('#notice').classList.remove('hidden');
    setTimeout(() => $('#notice').classList.add('hidden'), 4500);
}

async function api(path, data) {

    const options = data
        ? {
            method: 'POST',
            headers: { 'Content-Type': 'application/x-www-form-urlencoded' },
            body: new URLSearchParams(data)
        }
        : {};

    const response = await fetch(base + path, {...options});

    let result = {};
    try {
        result = await response.json();
    } catch { }

    if (!response.ok) {
        throw new Error(result.message || 'Ошибка запроса');
    }

    return result;
}

function showWorkspace() {
    $('#login-panel').classList.add('hidden');
    $('#workspace').classList.remove('hidden');
    $('#logout').classList.remove('hidden');
    load();
}

$('#login-form').addEventListener('submit', async event => {
    event.preventDefault();
    const data = Object.fromEntries(new FormData(event.target));

    try {
        await api('auth/login', data);
        showWorkspace();
        notice('Вход выполнен.');
    } catch (error) {
        notice(error.message);
    }
});

$('#logout').addEventListener('click', async event => {
    event.preventDefault();
    try {
        await api('auth/logout', {});
    } finally {
        location.reload();
    }
});

document.querySelectorAll('[data-tab]').forEach(button => {
    button.addEventListener('click', () => selectTab(button.dataset.tab));
});

function selectTab(tab) {
    current = tab;
    editId = null;

    document.querySelectorAll('[data-tab]').forEach(button => {
        button.classList.toggle('active', button.dataset.tab === tab);
    });

    document.querySelectorAll('.edit-form').forEach(form => {
        form.classList.toggle('hidden', form.id !== formIds[tab].slice(1));
    });

    resetCurrentForm();
    load();
}

function resetCurrentForm() {
    const form = $(formIds[current]);
    form.reset();

    if (current === 'cards') {
        form.elements.value.value = '';
    }

    editId = null;

    const submit =
        form.querySelector('button[type="submit"]') ||
        form.querySelector('button:not([type])');

    if (submit) {
        submit.textContent =
            'Сохранить ' +
            (current === 'description'
                ? 'описание игры'
                : current === 'cards'
                    ? 'карту'
                    : 'правило');
    }
}

Object.entries(formIds).forEach(([type, selector]) => {
    $(selector).addEventListener('submit', event => save(event, type));
});

async function load() {
    try {
        items = await api('admin/' + current);
        renderEntries();
    } catch (error) {
        notice(error.message);
    }
}

function esc(value) {
    return String(value ?? '').replace(/[&<>"']/g, char => ({
        '&': '&amp;',
        '<': '&lt;',
        '>': '&gt;',
        '"': '&quot;',
        "'": ''
    }[char]));
}

function renderEntries() {
    $('#entries').innerHTML =
        '<h2>Существующие записи — ' +
        labels[current] +
        '</h2>' +
        (items
            .map(
                item => `
        <div class="entry">
          <span><b>${esc(item.title || item.name)}</b> <small>#${item.id}</small></span>
          <span>
            <button type="button" data-edit="${item.id}">Изменить</button>
            <button type="button" class="danger" data-delete="${item.id}">Удалить</button>
          </span>
        </div>
      `
            )
            .join('') || '<p class="muted">Записей пока нет.</p>');

    document.querySelectorAll('[data-edit]').forEach(button => {
        button.addEventListener('click', () => edit(+button.dataset.edit));
    });

    document.querySelectorAll('[data-delete]').forEach(button => {
        button.addEventListener('click', () => remove(+button.dataset.delete));
    });
}

function edit(id) {
    const item = items.find(value => value.id === id);
    if (!item) return;

    editId = id;
    const form = $(formIds[current]);

    Object.entries(item).forEach(([key, value]) => {
        if (form.elements[key]) {
            form.elements[key].value = value ?? '';
        }
    });

    if (current === 'cards' && !item.value) {
        form.elements.value.value = '';
    }

    notice('Запись загружена в форму. После сохранения изменения применятся.');
}

async function save(event, type) {
    event.preventDefault();
    const form = event.currentTarget;
    const data = Object.fromEntries(new FormData(form));

    if (type === 'cards' && !data.value) {
        data.value = '';
    }

    const suffix =
        type === 'description' ? 'Description' : type === 'cards' ? 'Card' : 'Rule';

    try {
        await api(
            'admin/' + (editId ? 'Update' : 'Add') + suffix,
            editId ? { id: editId, ...data } : data
        );
        notice('Изменения сохранены.');
        resetCurrentForm();
        await load();
    } catch (error) {
        notice(error.message);
    }
}

async function remove(id) {
    if (!confirm('Удалить запись?')) return;

    const suffix =
        current === 'description' ? 'Description' : current === 'cards' ? 'Card' : 'Rule';

    try {
        await api('admin/Delete' + suffix, { id });
        notice('Запись удалена.');
        await load();
    } catch (error) {
        notice(error.message);
    }
}

(async () => {
    try {
        await api('admin/description');
        showWorkspace();
    } catch { }
})();
