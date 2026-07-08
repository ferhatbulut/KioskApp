# Contributing to KioskApp

Thanks for your interest in contributing! This file provides a lightweight workflow and expectations for contributions to the KioskApp repository.

Scope
- Bug fixes, documentation, small features, and security hardening are welcome.
- For larger changes (architecture, major feature additions), open an issue first to discuss design and compatibility.

Branching and commits
1. Fork the repo and clone your fork.
2. Create a branch for your work: `git checkout -b feature/your-feature` or `git checkout -b fix/bug-description`.
3. Keep changes focused and create small commits with descriptive messages.

Coding guidelines
- Follow idiomatic C# and .NET best practices.
- Keep UI changes accessible (keyboard navigation, high-contrast where applicable).
- Avoid committing secrets (passwords, API keys, certificates). If needed, use a secure provisioning process.

Testing
- Run the app locally and exercise the kiosk flows (start, rotate sites, open password overlay, exit).
- If adding logic that can be unit tested, include tests in the test project (if present) and run them locally.

Pull requests
1. Push your branch to your fork and open a pull request against the main repository.
2. In the PR description, explain the change, any migration steps, and testing performed.
3. Link the PR to a previously opened issue if applicable.

Security-sensitive changes
- Changes that affect authentication, password handling, or kiosk lockdown must be reviewed carefully. Add a note in the PR description explaining how secrets are stored and how devices should be provisioned for production.

License
By contributing, you agree that your contributions will be licensed under the project's license (see LICENSE).

Thank you for helping improve KioskApp!