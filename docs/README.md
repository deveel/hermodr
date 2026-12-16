# Hermodr documentation

[Docusaurus](https://docusaurus.io/) builds [hermodr.deveel.org](https://hermodr.deveel.org/)
from this directory. Edit [the current documentation](content/README.md) in
`content/` and update `sidebars.ts` when adding a page. The development version
appears at `/docs/next/`. The latest published version appears at `/docs/`.

## Local development

Use Node.js 24. From the repository root, run

```sh
cd docs
npm ci
npm start
```

To check the site before submitting changes, run these commands from `docs/`.

```sh
npm run typecheck
npm run build
npm run serve
```

## Cloudflare Pages

Use the [Pages build settings](https://developers.cloudflare.com/pages/configuration/build-configuration/)
below for production and previews.

| Setting | Value |
| --- | --- |
| Root directory | `docs` |
| Framework preset | Docusaurus |
| Build command | `npm run build` |
| Build output directory | `build` |

The output directory is relative to the project root. Keep automatic dependency
installation enabled. The lockfile and `.node-version` are in this directory.
If build watch paths are restricted, include `docs/*` from the repository root.

The repository's `website` symlink points to `docs` for Pages deployments
that still use the old root. Make changes in `docs/`. Remove the symlink
only after both production and preview builds use `docs` directly.

## Versioned documentation

Run `npm run docusaurus docs:version vX.Y.Z` from this directory for a new
release, replacing `vX.Y.Z` with the release tag. Review the generated snapshot
in `versioned_docs/`, its sidebar in `versioned_sidebars/` and `versions.json`.
Update `lastVersion` and the version labels in `docusaurus.config.ts`, then
build and preview the site.
