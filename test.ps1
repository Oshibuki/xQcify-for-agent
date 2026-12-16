$ErrorActionPreference = 'Stop'
Push-Location $PSScriptRoot
try {
    $fw = "$env:windir\Microsoft.NET\Framework64\v4.0.30319"
    $out = Join-Path $env:TEMP ("xqcify-tests-" + [guid]::NewGuid() + ".exe")
    & "$fw\csc.exe" /nologo /codepage:65001 /platform:x64 "/out:$out" FullRewrite.cs Scenes.cs VoiceData.cs Tests.cs
    if ($LASTEXITCODE) { throw 'Test compilation failed' }
    & $out
    if ($LASTEXITCODE) { throw 'Rewrite tests failed' }
    & "$fw\csc.exe" /nologo /codepage:65001 /platform:x64 /main:FocusTests /r:"$fw\WPF\UIAutomationClient.dll" /r:"$fw\WPF\UIAutomationTypes.dll" /r:"$fw\WPF\WindowsBase.dll" "/out:$out" App.cs FullRewrite.cs Scenes.cs VoiceData.cs FocusTests.cs
    if ($LASTEXITCODE) { throw 'Focus test compilation failed' }
    & $out
    if ($LASTEXITCODE) { throw 'Focus tests failed' }
} finally {
    if ($out -and (Test-Path -LiteralPath $out)) { Remove-Item -LiteralPath $out }
    Pop-Location
}
