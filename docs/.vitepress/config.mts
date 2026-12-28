import { defineConfig } from 'vitepress'

// GitHub Pages serves the site under the repository's name.
const base = '/OpenTicker/'

export default defineConfig({
  base,
  title: 'OpenTicker',
  description: 'An open source background job scheduler for .NET, with compile-time job registration, one-off and cron jobs, and your own database.',
  lastUpdated: true,
  sitemap: { hostname: `https://prashant-mohania.github.io${base}` },
  head: [['link', { rel: 'icon', type: 'image/svg+xml', href: `${base}logo.svg` }]],
  themeConfig: {
    logo: '/logo.svg',
    nav: [
      { text: 'Guide', link: '/guide/introduction' },
      { text: 'Configuration', link: '/guide/configuration' },
      { text: 'JobPilot dashboard', link: 'https://prashant-mohania.github.io/JobPilot/' }
    ],
    sidebar: [
      {
        text: 'Introduction',
        items: [
          { text: 'What is OpenTicker?', link: '/guide/introduction' },
          { text: 'Getting started', link: '/guide/getting-started' },
          { text: 'Moving from TickerQ', link: '/guide/from-tickerq' }
        ]
      },
      {
        text: 'Jobs',
        items: [
          { text: 'Writing jobs', link: '/guide/jobs' },
          { text: 'Scheduling', link: '/guide/scheduling' },
          { text: 'Retries, errors and stopping', link: '/guide/errors' },
          { text: 'Chains', link: '/guide/chains' }
        ]
      },
      {
        text: 'Running it',
        items: [
          { text: 'Storage', link: '/guide/storage' },
          { text: 'Configuration', link: '/guide/configuration' },
          { text: 'Several servers', link: '/guide/several-servers' },
          { text: 'Dashboard and tracing', link: '/guide/monitoring' }
        ]
      }
    ],
    socialLinks: [{ icon: 'github', link: 'https://github.com/Prashant-Mohania/OpenTicker' }],
    editLink: {
      pattern: 'https://github.com/Prashant-Mohania/OpenTicker/edit/main/docs/:path',
      text: 'Edit this page on GitHub'
    },
    footer: {
      message: 'Released under the MIT or Apache-2.0 license, at your choice. A fork of TickerQ, not affiliated with Arcenox LLC.',
      copyright: 'Copyright © 2025-present Arcenox LLC; 2026-present Prashant Mohania'
    },
    search: { provider: 'local' }
  }
})
