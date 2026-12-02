param([string]$Version='1.0.37', [string]$NativeExePath='', [string]$ReduxHelperPath='', [string]$OriginalHelperPath='', [string]$ShaderRuntimePath='', [string]$WorkspaceRoot=$PSScriptRoot, [string]$PythonExe='')
$ErrorActionPreference='Stop'
$isOfficial=$Version -match '^\d+\.\d+\.\d+$'
$projectRoot=[IO.Path]::GetFullPath($WorkspaceRoot)
if(!$PythonExe){$PythonExe=Join-Path $projectRoot 'native-source\.venv\Scripts\python.exe';if(!(Test-Path -LiteralPath $PythonExe)){$PythonExe=(Get-Command python.exe -ErrorAction Stop).Source}}
$releaseRoot=Join-Path $projectRoot 'release'
$stamp=(Get-Date -Format 'yyyyMMdd-HHmmss')+'-'+[guid]::NewGuid().ToString('N').Substring(0,8)
$staging=Join-Path $releaseRoot ('.redux-staging-'+$stamp)
$app=Join-Path $staging 'EarthBound Companion'
$docs=$PSScriptRoot
if(!(Test-Path -LiteralPath (Join-Path $docs 'Companion'))){$docs=Join-Path $projectRoot 'github-repo'}
if(!$NativeExePath){throw 'Pass -NativeExePath for the explicitly tested native candidate. Packaging an unspecified older build is not allowed.'}
if(!$ReduxHelperPath -or !$OriginalHelperPath){throw 'Pass -ReduxHelperPath and -OriginalHelperPath for the tested setup helpers. Packaging unspecified older helpers is not allowed.'}
if(!$ShaderRuntimePath){throw 'Pass -ShaderRuntimePath for the explicitly tested D3D11 shader runtime.'}
$native=[IO.Path]::GetFullPath($NativeExePath)
$helper=[IO.Path]::GetFullPath($ReduxHelperPath)
$originalHelper=[IO.Path]::GetFullPath($OriginalHelperPath)
$shaderRuntime=[IO.Path]::GetFullPath($ShaderRuntimePath)
foreach($input in @($native,$helper,$originalHelper,$shaderRuntime)){if(!(Test-Path -LiteralPath $input -PathType Leaf)){throw "Missing build input: $input"}}
# Check the actual launcher/native contract before publishing or copying any candidate.
& $PythonExe (Join-Path $docs 'scripts\check_launcher_contract.py') --native $native
if($LASTEXITCODE -ne 0){throw 'Native EXE is incompatible with the Companion launcher. Do not package an older source build.'}
New-Item -ItemType Directory -Path $app -Force | Out-Null
foreach($folder in @('Game','msu','UserData','Profiles','Mods','Licenses')){New-Item -ItemType Directory -Path (Join-Path $app $folder) -Force | Out-Null}
& dotnet publish (Join-Path $docs 'Companion\Companion.csproj') -c Release -o (Join-Path $staging 'publish') *> (Join-Path $staging 'publish.log')
if($LASTEXITCODE -ne 0){throw 'Companion publish failed. See the staging publish.log.'}
Copy-Item -LiteralPath (Join-Path $staging 'publish\EarthBound Companion.exe') -Destination $app
Copy-Item -LiteralPath (Join-Path $docs 'Companion\Assets\earthbound-companion.ico') -Destination (Join-Path $app 'EarthBound Companion.ico')
Copy-Item -LiteralPath $native -Destination (Join-Path $app 'Game\earthbound.exe')
Copy-Item -LiteralPath $helper -Destination (Join-Path $app 'Game\redux-setup.exe')
Copy-Item -LiteralPath $originalHelper -Destination (Join-Path $app 'Game\ebtools-setup.exe')
Copy-Item -LiteralPath $shaderRuntime -Destination (Join-Path $app 'Game\librashader.dll')
Copy-Item -LiteralPath (Join-Path $docs 'Shaders') -Destination $app -Recurse
Copy-Item -LiteralPath (Join-Path $projectRoot 'tools\SDL2-2.32.10\x86_64-w64-mingw32\bin\SDL2.dll') -Destination (Join-Path $app 'Game\SDL2.dll')
$docHelper=Join-Path $docs 'scripts\prepare_package_docs.py'
& $PythonExe $docHelper --source $docs --destination $app
if($LASTEXITCODE -ne 0){throw 'Package documentation links could not be prepared.'}
foreach($file in Get-ChildItem -LiteralPath (Join-Path $docs 'Mods') -File){Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $app 'Mods')}
foreach($file in Get-ChildItem -LiteralPath (Join-Path $projectRoot 'EarthBound Companion\Licenses') -File){Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $app 'Licenses')}
foreach($file in Get-ChildItem -LiteralPath (Join-Path $docs 'Licenses') -Filter 'librashader*' -File){Copy-Item -LiteralPath $file.FullName -Destination (Join-Path $app 'Licenses') -Force}
Copy-Item -LiteralPath (Join-Path $docs 'docs\RETROACHIEVEMENTS.md') -Destination (Join-Path $app 'RETROACHIEVEMENTS.md')
# RecompLauncher reads this beside the launcher exe (top of the ZIP's folder).
Copy-Item -LiteralPath (Join-Path $docs 'recomplauncher.json') -Destination (Join-Path $app 'recomplauncher.json')
Copy-Item -LiteralPath (Join-Path $docs 'Licenses\rcheevos-LICENSE') -Destination (Join-Path $app 'Licenses')
Copy-Item -LiteralPath (Join-Path $projectRoot '_BuildScratch\CoilSnake\LICENSE') -Destination (Join-Path $app 'Licenses\CoilSnake-LICENSE')
Copy-Item -LiteralPath (Join-Path $projectRoot '_BuildScratch\CoilSnake\coilsnake\util\eb\exhal\COPYING.txt') -Destination (Join-Path $app 'Licenses\Exhal-COPYING.txt')
@'
EarthBound Companion — Redux development edition

1. Extract this entire folder and run EarthBound Companion.exe.
2. Choose your clean EarthBound (USA) .sfc or .smc ROM.
3. The MSU soundtrack is optional. Leave it selected for enhanced music, or
   uncheck it to use original music. A music download outage does not block setup.
4. Setup downloads the pinned Redux source and soundtrack, checks them,
   and builds the native game data locally. No Python installation is needed.
5. Play from Play, or generate a Story Shuffle adventure.

This is an experimental native conversion. One user-reported Redux campaign
reached the credits, with testing boosts near the end. Exhaustive compatibility
and randomized campaigns remain unverified. Read MATERNALBOUND-NATIVE.md.
Game Mode lets you return to original EarthBound. Each edition and seed
keeps separate saves. Back up phone saves before moving between builds.

This ZIP contains no ROM, playable game asset pack, soundtrack or saves.
No game files are uploaded. MSU files download during setup; missing tracks
fall back to the converted SPC soundtrack.

F1 settings | F6 save | F7 load | F9 pause | F11 fullscreen
F12 screenshot | Tab fast-forward | M soundtrack

Credits, source and development updates:
https://github.com/rages4calm/earthbound-companion
'@ | Set-Content -LiteralPath (Join-Path $app 'START HERE.txt') -Encoding utf8
if($isOfficial){
@'
EarthBound Companion — official Windows release

1. Extract this entire folder and run EarthBound Companion.exe.
2. Choose your clean EarthBound (USA) .sfc or .smc ROM.
3. The MSU soundtrack is optional. Leave it selected for enhanced music, or
   uncheck it to use original music. A music download outage does not block setup.
4. Setup downloads the pinned Redux source and soundtrack, checks them,
   and builds the native game data locally. No Python installation is needed.
5. Play either edition, or generate a Story Shuffle adventure.

The supported feature set is complete. Future updates focus on reported bugs.
The owner and community completed campaigns; exhaustive compatibility and
full randomized progression remain unverified. Read MATERNALBOUND-NATIVE.md.
Game Mode selects Original or MaternalBound Redux. Each edition and seed keeps
separate saves. Existing saves and seeds remain compatible. RetroAchievements: sign in
   under Achievements in the launcher (Original EarthBound only).

This ZIP contains no ROM, playable game asset pack, soundtrack or saves.
No game files are uploaded. MSU files download during setup; missing tracks
fall back to the converted SPC soundtrack.

F1 settings | F6 save | F7 load | F9 pause | F11 fullscreen
F12 screenshot | Tab fast-forward | M soundtrack | Hold the bound controller button to fast-forward

Credits, source and bug reports:
https://github.com/rages4calm/earthbound-companion
'@ | Set-Content -LiteralPath (Join-Path $app 'START HERE.txt') -Encoding utf8
}
foreach($edition in @('Original','Redux')){
 $switch=if($edition -eq 'Original'){'--play-original'}else{'--play-redux'}
 '@echo off'+"`r`n"+'start "" /wait "%~dp0EarthBound Companion.exe" '+$switch+"`r`n" | Set-Content -LiteralPath (Join-Path $app ("Play "+$edition+".cmd")) -Encoding ascii
}
$forbidden=@('.sfc','.smc','.fig','.swc','.rom','.pak','.pcm','.srm','.sav','.state','.bmp','.png','.replay')
$bad=Get-ChildItem -LiteralPath $app -File -Recurse | Where-Object {$_.Extension -in $forbidden -or $_.Name -match '^quicksave_'}
if($bad){throw 'Game-derived content entered the package staging folder.'}
$manifest=Get-ChildItem -LiteralPath $app -File -Recurse | Sort-Object FullName | ForEach-Object {
 [pscustomobject]@{Path=$_.FullName.Substring($app.Length+1).Replace('\','/');Bytes=$_.Length;SHA256=(Get-FileHash -LiteralPath $_.FullName -Algorithm SHA256).Hash}
}
$packageStatus=if($isOfficial){'official-feature-complete'}else{'development-only'}
@{Version=$Version;Status=$packageStatus;FullPlaythroughVerified=$false;Files=$manifest} | ConvertTo-Json -Depth 6 | Set-Content -LiteralPath (Join-Path $app 'PACKAGE-MANIFEST.json') -Encoding utf8
$packageName=if($isOfficial){'EarthBound-Companion-Windows'}else{'EarthBound-Companion-Redux-Tester'}
$zip=Join-Path $releaseRoot ("$packageName-v$Version.zip")
if(Test-Path -LiteralPath $zip){$zip=Join-Path $releaseRoot ("$packageName-v$Version-$stamp.zip")}
Compress-Archive -LiteralPath $app -DestinationPath $zip -CompressionLevel Optimal
$archive=[IO.Compression.ZipFile]::OpenRead($zip)
try{
 foreach($entry in $archive.Entries){if([IO.Path]::GetExtension($entry.Name) -in $forbidden -or $entry.Name -match '^quicksave_'){throw 'Forbidden game data entered the ZIP.'}}
}finally{$archive.Dispose()}
$result=[pscustomobject]@{Zip=$zip;Bytes=(Get-Item -LiteralPath $zip).Length;SHA256=(Get-FileHash -LiteralPath $zip -Algorithm SHA256).Hash;Staging=$app;FullPlaythroughVerified=$false}
$receiptName=if($isOfficial){'official-package.json'}else{'redux-development-package.json'}
$result | ConvertTo-Json | Set-Content -LiteralPath (Join-Path $releaseRoot $receiptName) -Encoding utf8
$result
