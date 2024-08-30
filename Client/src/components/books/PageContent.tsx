import { Star } from 'lucide-react';
import { BookPage, TitlePageContent } from '@/types/bookTypes';
import { cn } from '../../lib/utils';

interface PageContentProps {
    page: BookPage;
    className?: string;
}

export function PageContent({ page, className }: PageContentProps) {
    switch (page.type) {
        case 'title':
            // eslint-disable-next-line no-case-declarations
            const titleContent = page.content as TitlePageContent;
            return (
                <div className={cn("p-6 h-full relative", className)}>
                    <div className="text-center mb-6">
                        <h1 className="font-serif text-4xl font-bold tracking-wide text-library-text-primary dark:text-library-dark-text-primary mt-8 mb-6">
                            {titleContent.title}
                        </h1>
                        <h2 className="font-serif text-xl font-thin uppercase inline-block py-2 px-4 border-t border-b dark:text-white border-library-wood dark:border-library-dark-wood">
                            {titleContent.author}
                        </h2>
                    </div>

                    <div className="grid grid-cols-2 gap-x-8 gap-y-4 px-8 mt-8 text-library-text-secondary dark:text-library-dark-text-secondary">
                        {/* Left Column */}
                        <div className="space-y-4">
                            {titleContent.places && titleContent.places.length > 0 && (
                                <div>
                                    <h3 className="text-sm uppercase tracking-wide text-library-text-muted dark:text-library-dark-text-muted mb-1">
                                        Setting
                                    </h3>
                                    <p className="font-serif">{titleContent.places.join(', ')}</p>
                                </div>
                            )}

                            {titleContent.timePeriods && titleContent.timePeriods.length > 0 && (
                                <div>
                                    <h3 className="text-sm uppercase tracking-wide text-library-text-muted dark:text-library-dark-text-muted mb-1">
                                        Time Period
                                    </h3>
                                    <p className="font-serif">{titleContent.timePeriods.join(', ')}</p>
                                </div>
                            )}

                            {titleContent.numberOfPages && (
                                <div>
                                    <h3 className="text-sm uppercase tracking-wide text-library-text-muted dark:text-library-dark-text-muted mb-1">
                                        Length
                                    </h3>
                                    <p className="font-serif">{titleContent.numberOfPages} pages</p>
                                </div>
                            )}
                        </div>

                        {/* Right Column */}
                        <div className="space-y-4">
                            {(titleContent.ratingsAverage || titleContent.ratingsCount) && (
                                <div>
                                    <h3 className="text-sm uppercase tracking-wide text-library-text-muted dark:text-library-dark-text-muted mb-1">
                                        Rating
                                    </h3>
                                    <div className="flex items-center gap-2">
                                        <div className="flex items-center">
                                            {Array.from({ length: 5 }).map((_, index) => (
                                                <Star
                                                    key={index}
                                                    className={cn(
                                                        "w-4 h-4",
                                                        index < (titleContent.ratingsAverage || 0)
                                                            ? "fill-current text-library-gold dark:text-library-dark-gold"
                                                            : "text-library-text-muted dark:text-library-dark-text-muted"
                                                    )}
                                                />
                                            ))}
                                        </div>
                                        {titleContent.ratingsCount && (
                                            <span className="text-sm text-library-text-muted dark:text-library-dark-text-muted">
                                                ({titleContent.ratingsCount} ratings)
                                            </span>
                                        )}
                                    </div>
                                </div>
                            )}

                            {titleContent.subjects && titleContent.subjects.length > 0 && (
                                <div>
                                    <h3 className="text-sm uppercase tracking-wide text-library-text-muted dark:text-library-dark-text-muted mb-1">
                                        Genres
                                    </h3>
                                    <div className="flex flex-wrap gap-2">
                                        {titleContent.subjects.slice(0, 3).map((subject, index) => (
                                            <span
                                                key={index}
                                                className="inline-block px-2 py-1 text-sm rounded-md bg-library-primary/10 dark:bg-library-dark-primary/10 text-library-primary dark:text-library-dark-primary"
                                            >
                                                {subject}
                                            </span>
                                        ))}
                                    </div>
                                </div>
                            )}

                            {titleContent.languages && titleContent.languages.length > 0 && (
                                <div>
                                    <h3 className="text-sm uppercase tracking-wide text-library-text-muted dark:text-library-dark-text-muted mb-1">
                                        Languages
                                    </h3>
                                    <p className="font-serif capitalize">
                                        {titleContent.languages.join(', ')}
                                    </p>
                                </div>
                            )}
                        </div>
                    </div>

                    {/* Footer */}
                    <div className="absolute bottom-8 w-full px-8 flex justify-center gap-8 text-sm text-library-text-muted dark:text-library-dark-text-muted">
                        <span className="font-serif">
                            {titleContent.year && `First published ${titleContent.year}`}
                        </span>
                        -------------------------------
                        <span className="font-serif">
                            {titleContent.isEbookAvailable ? 'E-book available' : 'Print only'}
                        </span>
                    </div>
                </div>
            );

        case 'author':
            return (
                <div className={cn("p-8 h-full relative overflow-y-auto", className)}>
                    <h2 className="font-serif text-2xl font-bold text-library-text-primary dark:text-library-dark-text-primary mb-6">
                        About the Author
                    </h2>
                    <div className="flex gap-6">
                        {page.content.photoUrl && (
                            <img
                                src={page.content.photoUrl}
                                alt={page.content.name}
                                className="w-48 h-48 object-cover rounded-lg shadow-md"
                            />
                        )}
                        <div className="flex-1">
                            <h3 className="font-serif text-xl mb-2 text-library-text-primary dark:text-library-dark-text-primary">
                                {page.content.name}
                            </h3>
                            {(page.content.birthDate || page.content.deathDate) && (
                                <p className="text-sm text-library-text-secondary dark:text-library-dark-text-secondary mb-4">
                                    {page.content.birthDate && `Born: ${page.content.birthDate}`}
                                    {page.content.birthDate && page.content.deathDate && ' | '}
                                    {page.content.deathDate && `Died: ${page.content.deathDate}`}
                                </p>
                            )}
                            {page.content.bio && (
                                <div className="prose prose-sm max-w-none text-library-text-primary dark:text-library-dark-text-primary">
                                    {page?.content?.bio?.split('\n\n').map((paragraph, index) => (
                                        <p key={index} className="mb-4">{paragraph}</p>
                                    ))}
                                </div>
                            )}
                        </div>
                    </div>
                </div>
            );

        case 'contents':
            return (
                <div className={cn("p-8 h-full relative", className)}>
                    <h2 className="font-serif text-2xl uppercase tracking-wide mb-12 text-library-text-primary dark:text-library-dark-text-primary">
                        Contents
                    </h2>
                    <table className="w-full">
                        <tbody className="font-serif text-base">
                            {page.content.chapters?.map((chapter, index) => (
                                <tr key={index} className="border-b border-library-wood/20 dark:border-library-dark-wood/20">
                                    <td className="py-4 text-library-text-primary dark:text-library-dark-text-primary">
                                        {chapter.title}
                                    </td>
                                    <td className="py-4 text-right text-library-text-muted dark:text-library-dark-text-muted">
                                        {chapter.page}
                                    </td>
                                </tr>
                            ))}
                        </tbody>
                    </table>
                </div>
            );

        case 'text':
            return (
                <div className={cn("p-12 h-full relative", className)}>
                    <div className="prose prose-lg max-h-[400px] overflow-y-auto">
                        {page.content.text?.split('\n\n').map((paragraph, index) => (
                            <p key={index} className="font-serif text-base text-justify mb-6 text-library-text-primary dark:text-library-dark-text-primary">
                                {paragraph}
                            </p>
                        ))}
                    </div>
                    <div className="absolute bottom-4 w-[calc(100%-96px)] text-center font-serif text-sm text-library-text-muted dark:text-library-dark-text-muted">
                        Page {page.content.pageNumber}
                    </div>
                </div>
            );

        default:
            return null;
    }
}
