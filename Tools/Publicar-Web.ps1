param([string]$Mensagem = 'Atualiza Batalha de Angico e versão WebGL')

$ErrorActionPreference = 'Stop'
$projectRoot = (Resolve-Path (Join-Path $PSScriptRoot '..')).Path
if (-not (Test-Path -LiteralPath (Join-Path $projectRoot 'Web\index.html'))) {
    throw 'Gere primeiro o WebGL no Unity: Tools > Angico > Publicação > Gerar versão WebGL.'
}
$reportPath = Join-Path $projectRoot 'BuildReports\WebGL.txt'
if (-not (Test-Path -LiteralPath $reportPath) -or (Get-Content -LiteralPath $reportPath -TotalCount 1) -ne 'Succeeded') {
    throw 'O último build WebGL ainda não terminou com sucesso. Confira BuildReports\WebGL.txt.'
}
if (Get-ChildItem -LiteralPath (Join-Path $projectRoot 'Web') -Recurse -File | Where-Object Length -ge 100MB) {
    throw 'Há um arquivo Web maior que o limite do GitHub. Gere novamente pelo exportador Angico para dividir os dados.'
}
Push-Location -LiteralPath $projectRoot
try {
    git add .gitignore .gitattributes .vsconfig README.md Assets Packages ProjectSettings Web Tools
    if ($LASTEXITCODE -ne 0) { throw 'Não foi possível preparar os arquivos no Git.' }
    git diff --cached --quiet
    if ($LASTEXITCODE -eq 1) {
        git commit -m $Mensagem
        if ($LASTEXITCODE -ne 0) { throw 'Não foi possível criar o commit.' }
    } elseif ($LASTEXITCODE -ne 0) { throw 'Não foi possível verificar as alterações.' }
    git push -u origin main
    if ($LASTEXITCODE -ne 0) { throw 'O envio falhou. Confira sua autenticação do GitHub no terminal.' }
    Write-Host 'Enviado ao GitHub. A Vercel publicará o build da pasta Web automaticamente.'
} finally { Pop-Location }
