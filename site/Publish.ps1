# PowerShell 7. Use -Production only after the merged commit passes CI.
[CmdletBinding()]
param([switch]$Production,[string]$Vercel='vercel')
$ErrorActionPreference='Stop'
$previousProject=$env:VERCEL_PROJECT_ID
$previousOrg=$env:VERCEL_ORG_ID
Push-Location (Split-Path $PSScriptRoot)
try {
    $origin=git remote get-url origin
    if($origin -notmatch '^https://(thiagoazevedo86@)?github\.com/thiagoazevedo86/veeduplex(\.git)?$'){throw 'Unexpected public repository'}
    $head=git rev-parse HEAD
    if($LASTEXITCODE -or !$head){throw 'Missing commit'}
    $state=git status --porcelain --untracked-files=all -- site
    if($LASTEXITCODE -or $state){throw 'Commit website changes before deployment'}
    if($Production){
        $remote=git ls-remote origin refs/heads/main
        if($LASTEXITCODE -or ($remote -split '\s+')[0] -ne $head){throw 'Only the current public main commit can go to production'}
    }
    node site/check.mjs --downloads
    if($LASTEXITCODE){throw 'Website or download check failed'}
    $env:VERCEL_PROJECT_ID='prj_Vh64fpqUdMJpBKLf99JjGjjqp79o'
    $env:VERCEL_ORG_ID='team_UcXlbyOJdZPkR3ZBxL9kJIMK'
    Set-Location site/public
    $flags=@('deploy','--yes','--scope','thiago-azevedos-projects','--meta',"releaseCommit=$head",'--non-interactive')
    if($Production){$flags+='--prod'}
    & $Vercel @flags
    if($LASTEXITCODE){throw 'Vercel deployment failed'}
    if($Production){
        node ../check.mjs --live
        if($LASTEXITCODE){throw 'Inspect deployment and compare production files before declaring success'}
    }
} finally {
    $env:VERCEL_PROJECT_ID=$previousProject
    $env:VERCEL_ORG_ID=$previousOrg
    Pop-Location
}
