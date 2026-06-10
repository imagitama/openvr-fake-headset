Remove-Item -Path ".\dist" -Recurse -Force

$env:OPENVR_SDK = ".\vendor\openvr"

$msbuild = "C:\Program Files\Microsoft Visual Studio\2022\Community\MSBuild\Current\Bin\MSBuild.exe"

& $msbuild driver_shim.vcxproj /p:Configuration=Release /p:Platform=x64

Copy-Item -Path ".\bin" -Destination ".\dist\bin" -Recurse
Copy-Item -Path "driver.vrdrivermanifest" -Destination ".\dist"