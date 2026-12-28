import { readFileSync } from 'node:fs'
import { fileURLToPath, URL } from 'node:url'
import { defineConfig, loadEnv } from 'vite'
import vue from '@vitejs/plugin-vue'
import vueDevTools from 'vite-plugin-vue-devtools'
import { dynamicBase } from 'vite-plugin-dynamic-base'
import license, { type Dependency } from 'rollup-plugin-license'

const read = (path: string) => readFileSync(new URL(path, import.meta.url), 'utf8')

function thirdPartyNotices(dependencies: Dependency[]) {
  const mitTerms = read('../../../LICENSE-MIT').split(/(?=Permission is hereby granted)/)[1]
  const licenseText = (d: Dependency) => {
    if (d.licenseText) return d.licenseText
    // Some MIT packages are published without a license file.
    if (d.license === 'MIT') return `Copyright (c) ${d.author?.name ?? `the ${d.name} authors`}\n\n${mitTerms}`
    throw new Error(`No license text found for ${d.name}`)
  }
  return [
    'The OpenTicker dashboard contains the following third-party packages.',
    ...dependencies.map((d) =>
      [`${d.name} ${d.version} (${d.license})`, licenseText(d), d.noticeText].filter(Boolean).join('\n\n'),
    ),
    // The plugin sees neither the icon font, which comes in through CSS, nor code copied into a package.
    `@mdi/font (Apache-2.0 and MIT)\n\n${read('./node_modules/@mdi/font/LICENSE')}\n\n${read('../../../LICENSE-APACHE')}`,
    `d3, parts included in echarts (BSD-3-Clause)\n\n${read('./node_modules/echarts/licenses/LICENSE-d3')}`,
  ].join(`\n\n${'-'.repeat(80)}\n\n`)
}

export default defineConfig(({ mode }) => {
  return {
    plugins: [
      vue(),
      vueDevTools({ launchEditor: undefined }),
      dynamicBase({
        // keep a single runtime variable; we'll set it in index.html
        publicPath: 'window.__dynamic_base__',
        transformIndexHtml: true,
      }),
      // The bundle contains these packages, so their licenses have to ship with it.
      license({
        thirdParty: {
          output: {
            file: fileURLToPath(new URL('./dist/THIRD-PARTY-NOTICES.txt', import.meta.url)),
            template: thirdPartyNotices,
          },
        },
      }),
    ],

    // Use dynamic base only in production, normal base in development
    base: mode === 'production' ? '/__dynamic_base__/' : '/',

    build: {
      outDir: 'dist',
      assetsDir: 'assets',
    },

    resolve: {
      alias: { '@': fileURLToPath(new URL('./src', import.meta.url)) },
    }
  }
})