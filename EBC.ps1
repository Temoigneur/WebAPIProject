$projectPath = "E:\WebAPIProject\WebAPIProject\" # Replace with your project path
$outputFile = "E:\WebAPIProject\WebAPIProject\complete_code.txt" # Replace with desired output file path

function Export-NamespaceFolder($path, $currentNamespace) {
    Get-ChildItem -Path $path -Recurse | Where-Object { $_.PSIsContainer } | ForEach-Object {
        $folderName = $_.Name
        $newNamespace = "$currentNamespace.$folderName"
        
        Write-Output "`n$($newNamespace)" | Out-File -Append $outputFile
        
        $files = Get-ChildItem $_.FullName -Filter "*.cs"
        if ($files.Count -gt 0) {
            Write-Output "`n`n" | Out-File -Append $outputFile
            
            foreach ($file in $files) {
                $fileName = $file.Name
                $content = Get-Content $file.FullName
                
                $className = $null
                $interfaceName = $null
                foreach ($line in $content) {
                    if ($line -match '\bpublic class\b') {
                        $className = $line.Trim().Split()[1].Trim('()')
                    }
                    elseif ($line -match '\bpublic interface\b') {
                        $interfaceName = $line.Trim().Split()[1].Trim('()')
                    }
                }

                if ($className) {
                    Write-Output "`nFile: $($fileName)" | Out-File -Append $outputFile
                    Write-Output "`n$($newNamespace).$className" | Out-File -Append $outputFile
                    
                    $content | ForEach-Object {
                        if ($_ -notmatch '\busing\b' -and $_ -notmatch '\bpublic class\b' -and $_ -notmatch '\bpublic interface\b') {
                            Write-Output $_ | Out-File -Append $outputFile
                        }
                    }
                    
                    Write-Output "`n" | Out-File -Append $outputFile
                } elseif ($interfaceName) {
                    Write-Output "`nFile: $($fileName)" | Out-File -Append $outputFile
                    Write-Output "`n$($newNamespace).$interfaceName" | Out-File -Append $outputFile
                    
                    $content | ForEach-Object {
                        if ($_ -notmatch '\busing\b' -and $_ -notmatch '\bpublic class\b' -and $_ -notmatch '\bpublic interface\b') {
                            Write-Output $_ | Out-File -Append $outputFile
                        }
                    }
                    
                    Write-Output "`n" | Out-File -Append $outputFile
                }
            }
        } else {
            Write-Output "`n`n" | Out-File -Append $outputFile
        }
    }
}

Export-NamespaceFolder $projectPath