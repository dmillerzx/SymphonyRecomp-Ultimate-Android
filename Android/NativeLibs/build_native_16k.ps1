<#
.SYNOPSIS
    Builds 16 KB ELF page-aligned libmain.so and libSDL2.so for Android
    (arm64-v8a and x86_64) using Android NDK + CMake/Ninja, replacing the
    4 KB-aligned NDK r21e binaries bundled inside Silk.NET.Windowing.Sdl.aar.
#>
[CmdletBinding()]
param(
    [string]$SdlSourceDir = "",
    # Must match Silk.NET.Windowing.Sdl 2.23.0's Java SDLActivity version check (2.30.8).
    [string]$SdlVersion = "2.30.8",
    [string]$AndroidNdk = "",
    [int]$Jobs = 4
)

$ErrorActionPreference = "Stop"
$nativeDir = $PSScriptRoot

# 1. Locate Android NDK
if (-not $AndroidNdk) {
    $AndroidNdk = $env:ANDROID_NDK_HOME
}
if (-not $AndroidNdk) {
    $sdk = @($env:ANDROID_HOME, $env:ANDROID_SDK_ROOT, "C:\Android\Sdk") |
        Where-Object { $_ -and (Test-Path (Join-Path $_ "ndk")) } |
        Select-Object -First 1
    if ($sdk) {
        $AndroidNdk = (Get-ChildItem (Join-Path $sdk "ndk") -Directory | Sort-Object Name -Descending | Select-Object -First 1).FullName
    }
}
if (-not $AndroidNdk -or -not (Test-Path (Join-Path $AndroidNdk "build\cmake\android.toolchain.cmake"))) {
    throw "Android NDK not found. Pass -AndroidNdk or set ANDROID_NDK_HOME."
}
Write-Host "Using Android NDK: $AndroidNdk" -ForegroundColor Cyan

$toolchainBin = Join-Path $AndroidNdk "toolchains\llvm\prebuilt\windows-x86_64\bin"
$toolchainCmake = (Join-Path $AndroidNdk "build\cmake\android.toolchain.cmake") -replace "\\", "/"
$llvmStrip = Join-Path $toolchainBin "llvm-strip.exe"
$llvmReadelf = Join-Path $toolchainBin "llvm-readelf.exe"
$mainShimC = Join-Path $nativeDir "main_shim.c"

# 2. Locate or download SDL2 source
$tempRoot = Join-Path ([IO.Path]::GetTempPath()) "sotn_sdl2_16k_build"
if (Test-Path $tempRoot) { Remove-Item $tempRoot -Recurse -Force }
New-Item -ItemType Directory -Path $tempRoot | Out-Null

try {
    if (-not $SdlSourceDir) {
        $tarball = Join-Path $tempRoot "SDL2-$SdlVersion.tar.gz"
        $url = "https://github.com/libsdl-org/SDL/releases/download/release-$SdlVersion/SDL2-$SdlVersion.tar.gz"
        Write-Host "Downloading $url ..." -ForegroundColor Cyan
        Invoke-WebRequest -Uri $url -OutFile $tarball -UseBasicParsing
        & tar -xzf $tarball -C $tempRoot
        if ($LASTEXITCODE -ne 0) { throw "Failed to extract $tarball" }
        $SdlSourceDir = Join-Path $tempRoot "SDL2-$SdlVersion"
    }
    if (-not (Test-Path (Join-Path $SdlSourceDir "CMakeLists.txt"))) {
        throw "SDL2 CMakeLists.txt not found at $SdlSourceDir"
    }
    $verHeader = Get-Content (Join-Path $SdlSourceDir "include\SDL_version.h") -Raw
    if ($verHeader -match "SDL_MAJOR_VERSION\s+(\d+)" ) { $maj = $Matches[1] }
    if ($verHeader -match "SDL_MINOR_VERSION\s+(\d+)" ) { $min = $Matches[1] }
    if ($verHeader -match "SDL_PATCHLEVEL\s+(\d+)" )    { $pat = $Matches[1] }
    $detectedVer = "$maj.$min.$pat"
    if ($detectedVer -ne $SdlVersion) {
        throw "SDL2 source version mismatch: expected $SdlVersion (required by Silk.NET SDLActivity), found $detectedVer"
    }
    Write-Host "Verified SDL2 source version: $detectedVer" -ForegroundColor Green

    $abis = @(
        @{ Abi = "arm64-v8a"; Triple = "aarch64-linux-android21" },
        @{ Abi = "x86_64";    Triple = "x86_64-linux-android21" }
    )

    foreach ($entry in $abis) {
        $abi = $entry.Abi
        $clang = Join-Path $toolchainBin "$($entry.Triple)-clang.cmd"
        $outAbiDir = Join-Path $nativeDir $abi
        New-Item -ItemType Directory -Force -Path $outAbiDir | Out-Null

        # Build libSDL2.so (shared, 16 KB aligned)
        $sdlBuildDir = Join-Path $tempRoot "build-$abi"
        Write-Host "`n=== Building libSDL2.so ($abi, 16 KB aligned) ===" -ForegroundColor Cyan
        & cmake -S $SdlSourceDir -B $sdlBuildDir -G Ninja `
            "-DCMAKE_TOOLCHAIN_FILE=$toolchainCmake" `
            "-DANDROID_ABI=$abi" `
            "-DANDROID_PLATFORM=android-21" `
            "-DCMAKE_BUILD_TYPE=Release" `
            "-DSDL_SHARED=ON" `
            "-DSDL_STATIC=OFF" `
            "-DSDL_TEST=OFF" `
            "-DSDL_TESTS=OFF" `
            "-DCMAKE_SHARED_LINKER_FLAGS=-Wl,-z,max-page-size=16384"
        if ($LASTEXITCODE -ne 0) { throw "CMake configure failed for SDL2 ($abi)" }

        & cmake --build $sdlBuildDir --target SDL2 --parallel $Jobs
        if ($LASTEXITCODE -ne 0) { throw "CMake build failed for SDL2 ($abi)" }

        $builtSdl = Join-Path $sdlBuildDir "libSDL2.so"
        $outSdl = Join-Path $outAbiDir "libSDL2.so"
        & $llvmStrip --strip-unneeded -o $outSdl $builtSdl
        if ($LASTEXITCODE -ne 0) { throw "llvm-strip failed for $outSdl" }

        # Build libmain.so (Silk.NET sdSetMain/SDL_main shim, 16 KB aligned)
        Write-Host "=== Building libmain.so ($abi, 16 KB aligned) ===" -ForegroundColor Cyan
        $outMain = Join-Path $outAbiDir "libmain.so"
        & $clang -shared -fPIC -O2 `
            "-Wl,-soname,libmain.so" `
            "-Wl,-z,max-page-size=16384" `
            -o $outMain $mainShimC `
            "-L$outAbiDir" -lSDL2 -llog -ldl -lm
        if ($LASTEXITCODE -ne 0) { throw "clang build failed for libmain.so ($abi)" }
        & $llvmStrip --strip-unneeded $outMain
        if ($LASTEXITCODE -ne 0) { throw "llvm-strip failed for $outMain" }

        # Verify 16 KB PT_LOAD alignment on both
        foreach ($so in @($outSdl, $outMain)) {
            $loads = & $llvmReadelf -l $so | Select-String "^\s*LOAD\s"
            if (-not $loads) { throw "No PT_LOAD segments in $so" }
            foreach ($line in $loads) {
                $alignHex = ($line.Line.Trim() -split "\s+")[-1]
                $alignVal = [Convert]::ToInt64($alignHex, 16)
                if ($alignVal -lt 16384 -or ($alignVal % 16384) -ne 0) {
                    throw "FAILED 16 KB alignment on ${so}: $alignHex"
                }
            }
            $uniq = ($loads | ForEach-Object { ($_.Line.Trim() -split "\s+")[-1] } | Select-Object -Unique) -join ","
            Write-Host "  [OK] $([IO.Path]::GetFileName($so)) ($abi): PT_LOAD Align=$uniq" -ForegroundColor Green
        }
    }
} finally {
    if (Test-Path $tempRoot) { Remove-Item $tempRoot -Recurse -Force }
}
