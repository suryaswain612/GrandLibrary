import { BookOpen } from 'lucide-react';

export function Footer() {
  return (
    <footer className="w-full py-6 border-library-border dark:border-library-dark-border bg-library-paper dark:bg-library-dark-paper">
      <div className="container mx-auto px-4">
        <div className="flex flex-col sm:flex-row items-center justify-center gap-4">
          <div className="text-sm text-library-text-muted dark:text-library-dark-text-muted">
            <span className="flex items-center gap-2">
              {new Date().getFullYear()} GrandLibrary{' '}
              <BookOpen className="w-4 h-4" /> by{' '}
              <a
                href=""
                target="_blank"
                rel="noreferrer"
                className="hover:text-library-text-primary dark:hover:text-library-dark-text-primary transition-colors"
              >
                @suryaswain
              </a>
            </span>
          </div>
        </div>
      </div>
    </footer>
  );
}
