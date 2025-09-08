/** @type {import('tailwindcss').Config} */
module.exports = {
  content: [
    "./src/**/*.{js,jsx,ts,tsx}",
    "./App.{js,jsx,ts,tsx}"
  ],
  theme: {
    extend: {
      colors: {
        olive: {
          DEFAULT: '#6B7755', // Olive
        },
        beige: {
          DEFAULT: '#E8E2D0', // Beige
        },
      },
    },
  },
  plugins: [],
};
