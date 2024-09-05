import { useRef, useCallback } from 'react';
import { useVirtualizer } from '@tanstack/react-virtual';
import { Book } from '@/types/bookTypes';
import { BookCard } from './BookCard';

interface VirtualizedBookListProps {
  books: Book[];
  onLoadMore: () => void;
  hasNextPage: boolean;
  isLoading: boolean;
}

export function VirtualizedBookList({
  books,
  onLoadMore,
  hasNextPage,
  isLoading
}: VirtualizedBookListProps) {
  const parentRef = useRef<HTMLDivElement>(null);

  const rowVirtualizer = useVirtualizer({
    count: hasNextPage ? books.length + 1 : books.length,
    getScrollElement: () => parentRef.current,
    estimateSize: () => 300,
    overscan: 5
  });

  const lastItemRef = useCallback((node: HTMLElement | null) => {
    if (node && hasNextPage && !isLoading) {
      const observer = new IntersectionObserver(
        (entries) => {
          if (entries[0].isIntersecting) {
            onLoadMore();
          }
        },
        { threshold: 0.5 }
      );

      observer.observe(node);
      return () => observer.disconnect();
    }
  }, [hasNextPage, isLoading, onLoadMore]);

  return (
    <div
      ref={parentRef}
      className="h-[calc(100vh-5rem)] overflow-auto"
      style={{
        contain: 'strict',
      }}
    >
      <div
        style={{
          height: `${rowVirtualizer.getTotalSize()}px`,
          width: '100%',
          position: 'relative',
        }}
      >
        {rowVirtualizer.getVirtualItems().map((virtualRow) => {
          const book = books[virtualRow.index];
          const isLoaderRow = virtualRow.index === books.length;

          return (
            <div
              key={virtualRow.index}
              ref={isLoaderRow ? lastItemRef : undefined}
              className="absolute top-0 left-0 w-full"
              style={{
                height: `${virtualRow.size}px`,
                transform: `translateY(${virtualRow.start}px)`,
              }}
            >
              {isLoaderRow ? (
                hasNextPage && (
                  <div className="flex justify-center items-center h-full">
                    <div className="animate-spin rounded-full h-8 w-8 border-b-2 border-library-primary" />
                  </div>
                )
              ) : (
                <BookCard book={book} index={virtualRow.index} />
              )}
            </div>
          );
        })}
      </div>
    </div>
  );
}
