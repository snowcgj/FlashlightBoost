$ErrorActionPreference='Stop'
New-Item -ItemType Directory "$PSScriptRoot/../work/tests" -Force | Out-Null
Copy-Item "$PSScriptRoot/*.cs" "$PSScriptRoot/../work/tests"
Set-Location "$PSScriptRoot/../work/tests"
$c="$env:windir\Microsoft.NET\Framework64\v4.0.30319\csc.exe"
function Invoke-Compiler { & $c /nologo /codepage:65001 @args; if($LASTEXITCODE){throw 'compile failed'} }
Copy-Item ..\..\bin\FlashlightBoost.dll .
foreach($name in 'UnityEngine.CoreModule','Unity.InputSystem','OWML.Common'){Invoke-Compiler /target:library "$name.cs"}
Invoke-Compiler /target:library /r:OWML.Common.dll OWML.ModHelper.cs
Invoke-Compiler /target:library /r:UnityEngine.CoreModule.dll Assembly-CSharp.cs
Invoke-Compiler "/r:UnityEngine.CoreModule.dll,Assembly-CSharp.dll,OWML.ModHelper.dll,OWML.Common.dll,Unity.InputSystem.dll,FlashlightBoost.dll" Test.cs
& .\Test.exe
if($LASTEXITCODE){throw 'test failed'}
