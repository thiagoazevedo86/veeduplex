# Security and signing policy

VeeDuplex is experimental. Only the latest preview is maintained. The project owner and release approver is [@thiagoazevedo86](https://github.com/thiagoazevedo86).

Report security issues privately through the repository Security tab using **Report a vulnerability** when enabled. If unavailable, request a private reporting channel from the maintainer without disclosing details publicly. Never post credentials, cookies, raw logs, local profiles, personal paths, authentication links or screenshots of real accounts.

## Trust boundaries

Only the local manager is distributed. The official application must already be installed from Microsoft Store. The manager checks its version, identity and publisher. Extra profiles use separate directories with restricted permissions under the same Windows account. Other programs running as that user can still access them. File-based credential storage may conflict with workplace policies. Uninstalling preserves profiles.

The manager has no telemetry or credential upload feature. The official app has its own network and data handling behavior. Use accounts you are authorized to access and comply with service and organization policies.

## Code signing policy

Author, reviewer of external contributions and release approver: [@thiagoazevedo86](https://github.com/thiagoazevedo86). Signing requires separate manual approval for every release. See [Privacy](PRIVACY.md).

Current builds are **unsigned**. We applied to the SignPath Foundation for free code signing on December 15, 2026. The application is pending. No signing provider has approved the project. A checksum alone cannot authenticate its publisher. Never disable Windows protections or install a private root certificate to run this project.

Before signing, require multifactor authentication for maintainers, review changes to source, dependencies and build definitions, and limit signing approval to the maintainer. Only artifacts traceable to reviewed source from this repository may be submitted. Never sign the official app, arbitrary binaries or pull request artifacts. Verify the expected Authenticode identity, timestamp and final hashes after signing. Publish the provider and signer details here only after acceptance.

## Compatibility and review

See the review notes in the source repository in Portuguese. Only the original Store baseline has prior live evidence. Later versions require structural checks and consent. Users can opt into remembering consent for that Store package version and higher versions passing the checks. Reset this in About. Decline if uncertain. Verify the account before using any extra profile. Stop if histories or identities do not match. Never remove pending markers to force another launch.
