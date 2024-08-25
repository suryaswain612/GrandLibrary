export interface Book {
    id: string;
    title: string;
    author: string;
    coverUrl: string | null;
    publishYear: string | null;
    languages: string[];
    numberOfPages: number | null;
    ratingsCount: number | null;
    ratingsAverage: number | null;
    firstSentence: string | null;
    isEbookAvailable: boolean;
    subjects: string[];
    timePeriod: string[];
    amazonIds: string[];
    userInteraction: UserBookInteraction | null;
}

export interface BookDetails {
    id: string;
    title: string;
    description: string | null;
    coverUrls: string[];
    subjects: string[];
    places: string[];
    timePeriods: string[];
    authors: AuthorInfo[];
    firstPublishDate: string | null;
    firstSentence: string | null;
    excerpts: BookExcerpt[];
    numberOfPages: number | null;
    ratingsCount: number | null;
    ratingsAverage: number | null;
    languages: string[];
    isEbookAvailable: boolean;
    userInteraction: UserBookInteraction | null;
}

export interface AuthorInfo {
    key: string;
}

export interface AuthorDetails {
    key: string;
    name: string;
    birth_date: string | null;
    death_date: string | null;
    bio: string | null;
    photos: number[];
    remote_ids: {
        wikidata: string | null;
        viaf: string | null;
        isni: string | null;
    };
    wikipedia: string | null;
}

export interface BookExcerpt {
    text: string | null;
    comment: string | null;
    authorKey: string | null;
}

export interface UserBookInteraction {
    userId: string | null;
    bookId: string | null;
    isLiked: boolean;
    isWatchlisted: boolean;
    rating: number | null;
}

export interface PaginatedResult<T> {
    data: T[];
    success: boolean;
    currentPage: number;
    totalPages: number;
    totalCount: number;
    pageSize: number;
    errors: string[];
}

export interface BooksState {
    currentBooks: PaginatedResult<Book> | null;
    selectedBook: BookDetails | null;
    selectedAuthor: AuthorDetails | null;
    watchlist: PaginatedResult<Book> | null;
    likedBooks: PaginatedResult<Book> | null;
    searchParams: {
        query: string;
        page: number;
    };
    isLoading: boolean;
    error: string | null;
}

export interface BookPage {
    type: 'title' | 'author' | 'contents' | 'text';
    content: {
        title?: string;
        author?: string;
        year?: string | null;
        chapters?: { title: string; page: number }[];
        text?: string | null;
        pageNumber?: number;

        name?: string;
        birthDate?: string | null;
        deathDate?: string | null;
        bio?: string | null;
        photoUrl?: string | null;
    };
}

export interface TitlePageContent {
    title?: string;
    author?: string;
    year?: string;
    languages?: string[];
    places?: string[];
    ratingsAverage?: number;
    ratingsCount?: number;
    numberOfPages?: number;
    subjects?: string[];
    timePeriods?: string[];
    isEbookAvailable?: boolean;
}
