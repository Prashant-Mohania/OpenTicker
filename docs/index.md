---
layout: home

hero:
  name: OpenTicker
  text: Background jobs for .NET
  tagline: Run one-off and cron jobs in your own app, stored in your own database. Open source under MIT or Apache-2.0.
  image:
    src: /logo.svg
    alt: OpenTicker
  actions:
    - theme: brand
      text: Get started
      link: /guide/getting-started
    - theme: alt
      text: Moving from TickerQ
      link: /guide/from-tickerq

features:
  - title: Checked when you build
    details: A source generator registers your jobs. A bad cron expression or a duplicate job name is a build error, not a surprise in production.
  - title: One-off, cron and chained jobs
    details: Run a job now, at a set time or on a schedule, and start follow-up jobs depending on how the first one ended.
  - title: Your own storage
    details: Entity Framework Core, MongoDB or Redis. With no storage set up, jobs are kept in memory.
  - title: A dashboard when you want one
    details: Add JobPilot, a separate open source project, for a dashboard and REST API with sign-in, roles and run history.
    link: https://prashant-mohania.github.io/JobPilot/
    linkText: See JobPilot
---
