const booksUri = '/api/books/';
const authorsUri = '/api/authors/';

const byId = id => document.getElementById(id);

async function request(uri, options) {
    const error = byId('error');
    error.hidden = true;
    const response = await fetch(uri, options);
    if (!response.ok) {
        error.textContent = response.statusText;
        error.hidden = false;
        return null;
    }
    return response.json();
}

// Text is always set as text, never as HTML.
function addBookToList(book) {
    const link = document.createElement('a');
    link.href = '#';
    link.textContent = 'Details';
    link.addEventListener('click', event => {
        event.preventDefault();
        showDetail(book.Id);
    });

    const item = document.createElement('li');
    item.append(`${book.AuthorName}: ${book.Title} `, link);
    byId('books').append(item);
}

async function showDetail(id) {
    const book = await request(booksUri + id);
    if (!book) return;
    for (const cell of byId('detail').querySelectorAll('[data-field]')) {
        cell.textContent = book[cell.dataset.field];
    }
    byId('detail').hidden = false;
}

byId('add-book').addEventListener('submit', async event => {
    event.preventDefault();
    const book = Object.fromEntries(new FormData(event.target));
    const added = await request(booksUri, {
        method: 'POST',
        headers: { 'Content-Type': 'application/json' },
        body: JSON.stringify(book)
    });
    if (added) addBookToList(added);
});

async function load() {
    (await request(booksUri) || []).forEach(addBookToList);
    const authors = await request(authorsUri) || [];
    byId('add-book').elements.AuthorId.append(...authors.map(author => new Option(author.Name, author.Id)));
}

load();
