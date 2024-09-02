import { motion } from 'framer-motion';
import { Hero } from '../components/home/Hero';
import { BookSection } from '../components/books/BookSection';

function SectionDivider() {
  return (
    <div className="w-full max-w-7xl mx-auto px-6">
      <div className="border-t border-library-wood/10 dark:border-library-dark-wood/10" />
    </div>
  );
}

export default function Home() {
  return (
    <motion.div
      initial={{ opacity: 0 }}
      animate={{ opacity: 1 }}
      transition={{ duration: 0.3 }}
    >
      <Hero />
      <BookSection title="Featured Books" query="featured" />
      <SectionDivider />
      <BookSection title="Recommended Books" query="recommended" />
    </motion.div>
  );
}

