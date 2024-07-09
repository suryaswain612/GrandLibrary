/** @type {import('tailwindcss').Config} */
export default {
  content: ['./index.html', './src/**/*.{js,ts,jsx,tsx}'],
  darkMode: 'class',
  theme: {
    extend: {
      colors: {
        library: {
          primary: '#8B4513',
          secondary: '#D2691E',
          accent: '#CD853F',
          background: '#FFF5E6', 
          paper: '#FAF0E6', 
          wood: '#DEB887',
          gold: '#DAA520', 
          text: {
            primary: '#2C1810',
            secondary: '#5C4033', 
            muted: '#8B7355', 
          }
        },
        'library-dark': {
          primary: '#4A2511',
          secondary: '#6B3E26',
          accent: '#8B4513', 
          background: '#1A0F0F', 
          paper: '#2C1810',
          wood: '#3B2417', 
          gold: '#B8860B', 
          text: {
            primary: '#E6D5C0', 
            secondary: '#C4A484', 
            muted: '#967969', 
          }
        }
      },
      transitionProperty: {
        'transform': 'transform',
      },
      transformStyle: {
        'preserve-3d': 'preserve-3d',
      },
      perspective: {
        'none': 'none',
        '1000': '1000px',
      },
      rotate: {
        'y-10': 'rotateY(10deg)',
      },
      backgroundImage: {
        'library-texture': "url('')",
      }
    },
  },
  plugins: [],
};