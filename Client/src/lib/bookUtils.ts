import { BookDetails, AuthorDetails, BookPage, TitlePageContent } from '../types/bookTypes';

export function getAuthorPhotoUrl(photoId: number, size: 'S' | 'M' | 'L' = 'L') {
    return `https://covers.openlibrary.org/b/id/${photoId}-${size}.jpg`;
}

function getAuthorBio(bio: string | { type: string; value: string } | null): string | null {
    if (!bio) return null;
    if (typeof bio === 'string') return bio;
    if (typeof bio === 'object' && 'value' in bio) return bio.value;
    return null;
}

export function createBookPages(book: BookDetails, authorDetails: AuthorDetails | undefined): BookPage[] {
    const pages: BookPage[] = [
        {
            type: 'title',
            content: {
                title: book.title,
                author: authorDetails?.name || "Unknown Author",
                year: book.firstPublishDate,
                languages: book.languages,
                places: book.places,
                ratingsAverage: book.ratingsAverage,
                ratingsCount: book.ratingsCount,
                numberOfPages: book.numberOfPages,
                subjects: book.subjects,
                timePeriods: book.timePeriods,
                isEbookAvailable: book.isEbookAvailable
            } as TitlePageContent
        }
    ];

    if (authorDetails) {
        pages.push({
            type: 'author',
            content: {
                name: authorDetails.name,
                birthDate: authorDetails.birth_date,
                deathDate: authorDetails.death_date,
                bio: getAuthorBio(authorDetails.bio),
                photoUrl: authorDetails.photos?.[0]
                    ? getAuthorPhotoUrl(authorDetails.photos[0])
                    : null
            }
        });
    }

    if (book.description) {
        pages.push({
            type: 'text',
            content: {
                text: book.description,
                pageNumber: pages.length + 1
            }
        });
    }

    if (book.excerpts && book.excerpts.length > 0) {
        pages.push({
            type: 'contents',
            content: {
                chapters: book.excerpts.map((excerpt, index) => ({
                    title: excerpt.comment || `Chapter ${index + 1}`,
                    page: pages.length + index + 1
                }))
            }
        });

        book.excerpts.forEach((excerpt) => {
            pages.push({
                type: 'text',
                content: {
                    text: excerpt.text,
                    pageNumber: pages.length + 1
                }
            });
        });
    }

    return pages;
}
