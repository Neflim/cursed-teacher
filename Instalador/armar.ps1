# Arma el instalador con el juego ya compilado.
# Uso:  powershell -ExecutionPolicy Bypass -File armar.ps1 -Juego "carpeta del juego compilado" -Salida "Instalar Cursed Teacher.exe"
param([Parameter(Mandatory)][string]$Juego, [string]$Salida = "Instalar Cursed Teacher.exe")
$ErrorActionPreference = 'Stop'
$aca = $PSScriptRoot
$Juego = (Resolve-Path $Juego).Path.TrimEnd('\')
$Salida = $ExecutionContext.SessionState.Path.GetUnresolvedProviderPathFromPSPath($Salida)
if (-not (Test-Path "$Juego\Cursed Teacher.exe")) { throw "En esa carpeta no esta el juego compilado: $Juego" }
Add-Type -AssemblyName System.IO.Compression, System.IO.Compression.FileSystem
$tmp = Join-Path $env:TEMP ("ct-" + [guid]::NewGuid().ToString('N'))
New-Item -ItemType Directory $tmp | Out-Null
try {
    # 1. el programa, con el compilador que trae Windows
    & "$env:WINDIR\Microsoft.NET\Framework64\v4.0.30319\csc.exe" /nologo /codepage:65001 /optimize+ /target:winexe "/out:$tmp\programa.exe" "/win32icon:$aca\Cursed Teacher.ico" "/win32manifest:$aca\app.manifest" "/resource:$aca\portada.png,portada.png" /r:System.IO.Compression.dll /r:Microsoft.CSharp.dll /r:System.Core.dll "$aca\Instalador.cs"
    if ($LASTEXITCODE -ne 0) { throw "No compilo el instalador" }
    # 2. el juego comprimido
    $z = [IO.Compression.ZipFile]::Open("$tmp\juego.zip", 'Create')
    foreach ($f in Get-ChildItem $Juego -Recurse -File) {
        [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($z, $f.FullName, $f.FullName.Substring($Juego.Length + 1).Replace('\', '/'), 'Optimal')
    }
    [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($z, "$aca\Cursed Teacher.ico", 'Cursed Teacher.ico')
    [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($z, "$aca\LEEME-juego.txt", 'LEEME.txt')
    $z.Dispose()
    # 3. todo junto: programa + juego + largo + marca
    $o = [IO.File]::Create($Salida)
    foreach ($p in 'programa.exe', 'juego.zip') { $i = [IO.File]::OpenRead("$tmp\$p"); $i.CopyTo($o); $i.Dispose() }
    $fin = [BitConverter]::GetBytes([long](Get-Item "$tmp\juego.zip").Length) + [Text.Encoding]::ASCII.GetBytes('CTJUEGO1')
    $o.Write($fin, 0, 16); $o.Dispose()
    "Listo: $Salida ($([int]((Get-Item $Salida).Length / 1MB)) MB)"
}
finally { Remove-Item $tmp -Recurse -Force }
