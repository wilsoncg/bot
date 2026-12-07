param(
    [switch]$Run
)

$env:DOTNET_ROLL_FORWARD = "Major"

$project = ".\Rachael.AzureFunction\Rachael.AzureFunction.csproj"

if ($Run) {
    dotnet run --project $project
}
else {
    dotnet build $project
}

exit $LASTEXITCODE
