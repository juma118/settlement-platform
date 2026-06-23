/** @type {import('tailwindcss').Config} */
module.exports = {
  content: ['./src/**/*.{html,ts}'],
  theme: {
    extend: {
      colors: {
        // Mirror the design tokens defined in styles.css so Tailwind utilities
        // (e.g. text-surface, bg-primary) stay consistent with Material/theme.
        bg: '#0f172a',
        surface: '#1e293b',
        'surface-2': '#273449',
        border: '#334155',
        muted: '#94a3b8',
        primary: '#6366f1'
      }
    }
  },
  // Preflight is disabled so Tailwind's CSS reset does not fight Angular
  // Material's component styles or our existing global stylesheet.
  corePlugins: {
    preflight: false
  },
  plugins: []
};
