import { motion } from 'framer-motion';

interface Book3DProps {
    coverUrl: string | null;
    onClick: () => void;
}

export function Book3D({ coverUrl, onClick }: Book3DProps) {
    return (
        <motion.div
            className="relative w-40 h-56 cursor-pointer [transform-style:preserve-3d] group"
            whileHover={{ rotateY: -30, scale: 1.05 }}
            whileTap={{ scale: 0.95 }}
            onClick={onClick}
        >
            <motion.div
                className="absolute w-full h-full bg-cover bg-center rounded-r-md shadow-xl [transform:translateZ(20px)]"
                style={{ backgroundImage: `url(${coverUrl})` }}
            >
                <div className="absolute inset-0 bg-gradient-to-t from-black/60 via-transparent to-transparent rounded-r-md" />
            </motion.div>
            <div className="absolute w-8 h-full -left-4 bg-library-wood dark:bg-library-dark-wood [transform:rotateY(-90deg)] [transform-origin:right] rounded-l-sm">
                <div className="absolute inset-0 bg-gradient-to-r from-black/10 to-transparent" />
            </div>
            <div className="absolute w-full h-full bg-library-paper dark:bg-library-dark-paper [transform:translateZ(-1px)] rounded-r-md shadow-inner">
                <div className="absolute inset-0 bg-gradient-to-l from-black/5 to-transparent" />
            </div>
            <div className="absolute w-[98%] h-[98%] top-[1%] left-[1%] bg-white dark:bg-gray-100 [transform:translateZ(0px)] rounded-r-sm">
                <div className="absolute right-0 top-0 bottom-0 w-1 bg-gradient-to-l from-gray-200 to-transparent" />
            </div>
            <div className="absolute inset-0 bg-library-primary/0 dark:bg-library-dark-primary/0 group-hover:bg-library-primary/10 dark:group-hover:bg-library-dark-primary/10 transition-colors duration-300 rounded-r-md [transform:translateZ(21px)]" />
        </motion.div>
    );
}
