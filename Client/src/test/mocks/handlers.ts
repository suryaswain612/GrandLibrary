import { http, HttpResponse } from 'msw';
import { Book, PaginatedResult } from '@/types/bookTypes';

const mockBooks: Book[] = [
  {
    id: '1',
    title: 'Test Book 1',
    author: 'Test Author 1',
    coverUrl: 'test1.jpg',
    publishYear: '2024',
    languages: ['English'],
    numberOfPages: 200,
    ratingsCount: 100,
    ratingsAverage: 4.5,
    subjects: ['Fiction'],
    isEbookAvailable: true,
    userInteraction: null,
    firstSentence: null,
    timePeriod: [],
    amazonIds: []
  },
  // Add more mock books as needed
];

export const handlers = [
  http.get('*/api/books/search', ({ request }) => {
    const url = new URL(request.url);
    const page = Number(url.searchParams.get('page')) || 1;
    const query = url.searchParams.get('query') || '';

    const filteredBooks = query
      ? mockBooks.filter(book => 
          book.title.toLowerCase().includes(query.toLowerCase()) ||
          book.author.toLowerCase().includes(query.toLowerCase())
        )
      : mockBooks;

    const pageSize = 20;
    const start = (page - 1) * pageSize;
    const end = start + pageSize;
    const paginatedBooks = filteredBooks.slice(start, end);

    const response: PaginatedResult<Book> = {
      data: paginatedBooks,
      success: true,
      currentPage: page,
      totalPages: Math.ceil(filteredBooks.length / pageSize),
      totalCount: filteredBooks.length,
      pageSize,
      errors: []
    };

    return HttpResponse.json(response);
  }),

  http.get('*/api/books/:id', ({ params }) => {
    const { id } = params;
    const book = mockBooks.find(b => b.id === id);

    if (!book) {
      return new HttpResponse(null, { status: 404 });
    }

    return HttpResponse.json(book);
  }),

  // Add more handlers as needed
];
