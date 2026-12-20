# Changelog

All notable changes to the Angular web app and ASP.NET Core web API project template are documented here, newest release first. Each release corresponds to an annotated Git tag of the same name.

## Release v1.0.0

*Release date to be determined.*

- Added the Copier template: the core questions with their validators, the split between the template repository and the template body in `template/`, and the template body, which renders the generated project.
- Added the tooling of the template repository itself: formatting with dprint, Markdown linting with MarkdownLint, spell checking with CSpell, secret scanning with Betterleaks, the Visual Studio Code integration, and the Claude Code hooks.
- Added the community files of the template repository, its `AGENTS.md`, its issue forms and pull request template, and its Dependabot configuration.
- Added the documentation of the template repository in `docs/`, limited to what the template has so far: the project template, with its structure, its questions, rendering and updating, the migration guide, and authoring, the development setup, the conventions, and the tooling.
- Added the `license` question, with twelve vendored license texts and the script that refreshes them. It offers the common open source licenses, including the GNU Affero General Public License, and defaults to `UNLICENSED`, a proprietary notice that reserves all rights.
- Added the documentation of the generated project in `docs/`, limited to what the project has so far: a User Manual for its users, and a Developer Manual with the first steps, the architecture, the development setup, and the conventions for Markdown, file names, commit messages, Git, GitHub, versioning, and the changelog.
- Added the community files of the generated project, its changelog, its issue forms, and its pull request template. The read me now links to the documentation, and describes the use of AI, contributing, security, and the license.
- Added formatting with dprint, Markdown linting with MarkdownLint, spell checking with CSpell, and secret scanning with Betterleaks to the generated project, with its `package.json`, its `.nvmrc`, and the `npm run format` and `npm run lint` scripts. The generated project's documentation now describes its tooling and the conventions for line length, Git blame, and dependency management, and the message after generating it now asks for `npm install` before the first commit.
- Added a placeholder logo to the generated project, a browser window with the Angular logo and C# in it, in a light and a dark variant, with its vector masters in `design/`, its copies for the title of the read me, and the logo design article that describes it and how to replace it. The Angular logo is licensed under CC BY 4.0 and attributed in the generated project. An update leaves the logo files and the article alone.
- Added the Visual Studio Code integration of the generated project, limited to what the project has so far: the recommended extensions, the shared settings, which also check the 50/72 rule of commit messages, and the tasks that run the formatter and the linters, together with the articles on setting up Visual Studio Code and on the editor integration.
- Added the Claude Code integration of the generated project, limited to what the project has so far: its `AGENTS.md`, with the rules for AI assistants and the article to read for each task, and the hooks that format and lint a file after it is edited, together with the article on the hooks and the installation of `jq` that they need.
- Added the check of the 50/72 rule of commit messages to the shared Visual Studio Code settings of the template repository, as in the generated project.
- Added the continuous integration of the template repository: the `Linters` workflow, which lints its own files and scans their history for secrets, the `Tests` workflow, which renders the template body with several answer sets that together cover every license and lints each generated project, and the `Pull Requests`, `Dependabot Security Updates`, and `Release` workflows, together with the release script and the optional branch protection that requires their checks.
