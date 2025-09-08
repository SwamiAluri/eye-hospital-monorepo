/**
 * Tailwind CSS configuration for Olive & Beige theme
 */
module.exports = {
  content: [
    './src/**/*.{js,jsx,ts,tsx}',
    './public/index.html',
  ],
  theme: {
    extend: {
      colors: {
        olive: {
          50: '#fafaf5',
          100: '#f5f5e6',
          200: '#e5e5c2',
          300: '#d1d1a3',
          400: '#b6b67a',
          500: '#9a9a52',
          600: '#7c7c3d',
          700: '#5e5e2d',
          800: '#3f3f1d',
          900: '#23230e',
        },
        beige: {
          50: '#fdfcf7',
          100: '#f8f5e9',
          200: '#f1e9d3',
          300: '#e6d7b7',
          400: '#d6be8e',
          500: '#c6a665',
          600: '#a98a4a',
          700: '#8a6d36',
          800: '#6b5125',
          900: '#4c3615',
        },
      },
    },
  },
  plugins: [],
};
