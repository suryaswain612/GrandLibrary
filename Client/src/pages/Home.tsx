import { motion } from 'framer-motion';
import { Hero } from '../components/home/Hero';
import { FeaturedBooks } from '@/components/books/FeaturedBooks';

export default function Home() {
  return (
    <motion.div
      initial={{ opacity: 0 }}
      animate={{ opacity: 1 }}
      transition={{ duration: 0.3 }}
    >
      <Hero />
      <div className="max-w-7xl mx-auto px-4 sm:px-6 lg:px-8">
        <FeaturedBooks />
      </div>
    </motion.div>
  );
}
