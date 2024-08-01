import { motion } from 'framer-motion';
import { Book, Feather, BookOpen } from 'lucide-react';
import { Link } from 'react-router-dom';
import heroImage from '../../assets/hero.png';

export function Hero() {
    return (
        <div className="relative bg-library-paper dark:bg-library-dark-paper overflow-hidden">
            <div className="absolute inset-0 victorian-border opacity-10 dark:opacity-5" />

            <div className="max-w-7xl mx-auto">
                <div className="relative z-10 pb-8 sm:pb-16 md:pb-20 lg:max-w-2xl lg:w-full lg:pb-28 xl:pb-32">
                    <main className="mt-10 mx-auto max-w-7xl px-4 sm:mt-12 sm:px-6 md:mt-16 lg:mt-20 lg:px-8 xl:mt-28">
                        <motion.div
                            initial={{ opacity: 0, y: 20 }}
                            animate={{ opacity: 1, y: 0 }}
                            transition={{ duration: 0.5 }}
                            className="sm:text-center lg:text-left"
                        >
                            <motion.div
                                initial={{ scale: 0 }}
                                animate={{ scale: 1 }}
                                transition={{ delay: 0.2, type: "spring", stiffness: 100 }}
                                className="hidden lg:block absolute -top-4 -left-4 w-16 h-16 bg-library-gold/10 dark:bg-library-dark-gold/10 rounded-full"
                            >
                                <Book className="w-8 h-8 absolute top-1/2 left-1/2 transform -translate-x-1/2 -translate-y-1/2 text-library-gold dark:text-library-dark-gold" />
                            </motion.div>

                            <h1 className="text-4xl tracking-tight font-serif font-bold text-library-text-primary dark:text-library-dark-text-primary sm:text-5xl md:text-6xl">
                                <span className="block">Welcome to the</span>
                                <span className="block text-library-primary dark:text-library-dark-primary">
                                    Grand Library
                                </span>
                            </h1>

                            <div className="my-6 flex justify-center lg:justify-start items-center">
                                <div className="h-px w-16 bg-library-wood dark:bg-library-dark-wood" />
                                <Feather className="mx-4 w-5 h-5 text-library-gold dark:text-library-dark-gold" />
                                <div className="h-px w-16 bg-library-wood dark:bg-library-dark-wood" />
                            </div>

                            <p className="mt-3 text-base text-library-text-secondary dark:text-library-dark-text-secondary sm:mt-5 sm:text-lg sm:max-w-xl sm:mx-auto md:mt-5 md:text-xl lg:mx-0">
                                Step into a world of endless stories. Discover tales that will transport you through time,
                                across worlds, and into the depths of imagination.
                            </p>

                            <div className="mt-8 sm:mt-10 flex flex-col sm:flex-row sm:justify-center lg:justify-start gap-4">
                                <Link
                                    to="/browse"
                                    className="group relative flex items-center justify-center px-8 py-3 border border-transparent text-base font-medium rounded-lg text-white bg-library-primary dark:bg-library-dark-primary hover:bg-library-secondary dark:hover:bg-library-dark-secondary transition-colors duration-300"
                                >
                                    <BookOpen className="w-5 h-5 mr-2" />
                                    Begin Your Journey
                                </Link>
                                <Link
                                    to="/about"
                                    className="group relative flex items-center justify-center px-8 py-3 border-2 border-library-wood dark:border-library-dark-wood text-base font-medium rounded-lg text-library-text-primary dark:text-library-dark-text-primary hover:bg-library-wood/10 dark:hover:bg-library-dark-wood/10 transition-colors duration-300"
                                >
                                    Learn More
                                </Link>
                            </div>
                        </motion.div>
                    </main>
                </div>
            </div>

            <div className="lg:absolute lg:inset-y-0 lg:right-0 lg:w-1/2">
                <div className="h-56 w-full object-cover sm:h-72 md:h-96 lg:w-full lg:h-full relative">
                    <div className="absolute inset-0 bg-library-paper dark:bg-library-dark-paper opacity-20" />
                    <img
                        className="h-full w-full object-cover"
                        src={heroImage}
                        // src="https://images.unsplash.com/photo-1507842217343-583bb7270b66?auto=format&fit=crop&q=80"
                        alt="Victorian library interior"
                    />
                    <div className="absolute inset-0 bg-gradient-to-r from-library-paper dark:from-library-dark-paper via-transparent to-transparent lg:from-transparent" />
                </div>
            </div>
        </div>
    );
}
