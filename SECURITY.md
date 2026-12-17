# Security

## Report a vulnerability

[Submit a private vulnerability report](https://github.com/deveel/hermodr/security/advisories/new).
Include the affected package and version, relevant framework, expected impact and
steps to reproduce with non-sensitive data. Keep details out of public issues and
pull requests until maintainers have coordinated disclosure.

## Check dependencies

Review [Dependabot alerts](https://github.com/deveel/hermodr/security/dependabot)
for known vulnerabilities on the default branch. GitHub dependency review fails
the pull request check when it detects a new high or critical vulnerability.

## Code scanning

The [CodeQL workflow](.github/workflows/codeql.yml) scans GitHub Actions, C#
and JavaScript/TypeScript on pull requests to `main`, pushes to `main` and
weekly. Keep the `pull_request` trigger so Dependabot can submit results with
its restricted token. Use advanced setup for this workflow. Enabling GitHub's
default setup blocks CodeQL uploads from repository workflows.

If CodeQL reports missing configurations, compare the three analysis jobs on
the PR with the latest scan of `main`. A neutral result does not verify that
the PR introduced no new alerts.

## Maintain dependencies

- Review weekly Dependabot updates for NuGet, npm and GitHub Actions. Keep
  major updates separate and prioritize critical and high advisories.
- Keep the SDK serviced. Use its built-in Source Link and verify repository
  and commit metadata when changing the SDK or packaging.
- Prefer upstream fixes. Remove npm overrides when the parent packages accept
  patched releases. Run `npm ci`, `npm run typecheck` and `npm run build` in
  `docs` and test the development server after changing overrides.
- If an upstream fix is unavailable, record the advisory, affected versions,
  exposure, mitigation, owner and next review date in a private report.
  Recheck the alert after the fix reaches the default branch.
