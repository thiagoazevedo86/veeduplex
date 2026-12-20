# Separate manual release verification from branch-only, same-VM package tests.
function Test-InstallerBranch {
    return ($env:GITHUB_EVENT_NAME -ceq 'push' -and
        $env:GITHUB_REF -ceq 'refs/heads/codex/profile-isolation-027' -and
        $env:GITHUB_WORKFLOW_REF -ceq 'thiagoazevedo86/veeduplex/.github/workflows/installer-qa.yml@refs/heads/codex/profile-isolation-027' -and
        $env:GITHUB_ACTOR -ceq 'thiagoazevedo86' -and $env:GITHUB_TRIGGERING_ACTOR -ceq 'thiagoazevedo86' -and
        $env:QA_PREVIOUS -ne 'true' -and ($env:QA_CONFIRM_FIXTURE -ne 'true' -or ($env:QA_INTERACTIVE -eq 'true' -and $env:QA_UPGRADE -eq 'true')))
}
function Assert-InstallerRunner {
    $manual=$env:GITHUB_EVENT_NAME -ceq 'workflow_dispatch' -and $env:GITHUB_REF -ceq 'refs/heads/main' -and $env:GITHUB_REF_PROTECTED -eq 'true'
    if ($env:GITHUB_ACTIONS -ne 'true' -or $env:QA_RUNNER -ne 'github-hosted' -or
        $env:GITHUB_REPOSITORY -cne 'thiagoazevedo86/veeduplex' -or !($manual -or (Test-InstallerBranch))) {
        throw 'Expected the protected main workflow or the dedicated installer QA branch on GitHub-hosted Windows'
    }
}
