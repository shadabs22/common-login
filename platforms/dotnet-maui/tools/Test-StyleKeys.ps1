<#
  Fails (exit 1) when StyleOne/StyleTwo/StyleThree do not define the same x:Key names.
  Usage:  pwsh tools/Test-StyleKeys.ps1
#>
$stylesDir = Join-Path $PSScriptRoot '..\src\AuthWireframeKit.Maui\Styles'
$files = 'StyleOne.xaml', 'StyleTwo.xaml', 'StyleThree.xaml'
$keys = @{}
foreach ($f in $files) {
    $content = Get-Content (Join-Path $stylesDir $f) -Raw
    $keys[$f] = [regex]::Matches($content, 'x:Key="([^"]+)"') | ForEach-Object { $_.Groups[1].Value } | Sort-Object -Unique
}
$reference = $keys['StyleOne.xaml']
$failed = $false
foreach ($f in $files[1..2]) {
    $diff = Compare-Object $reference $keys[$f]
    if ($diff) {
        $failed = $true
        Write-Host "$f differs from StyleOne.xaml:" -ForegroundColor Red
        $diff | ForEach-Object { Write-Host ("  {0} {1}" -f $(if ($_.SideIndicator -eq '<=') { 'missing' } else { 'extra  ' }), $_.InputObject) }
    }
}
if ($failed) { exit 1 }
Write-Host ("OK: all three styles define the same {0} keys." -f $reference.Count) -ForegroundColor Green
