$version = Get-Content ".\VERSION.txt" -Raw | ForEach-Object { $_.Trim() }

echo "Version: $version"
echo "Copying..."

Remove-Item -Path ".\tmp" -Recurse -Force

Copy-Item -Path ".\bin\Debug\net10.0" -Destination ".\tmp\console" -Recurse
Copy-Item -Path ".\shim\dist" -Destination ".\tmp\driver" -Recurse

echo "Compressing..."

New-Item -ItemType Directory -Force -Path ".\dist"

Compress-Archive -Path ".\tmp\*"  -DestinationPath ".\dist\openvr-fake-headset_$version.zip"

Remove-Item -Path ".\tmp" -Recurse -Force

echo "Done"