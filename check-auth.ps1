param(
    [Parameter(Mandatory = $true)]
    [string]$AppId,

    [Parameter(Mandatory = $true)]
    [string]$AppPassword
)

$body = @{
    grant_type    = "client_credentials"
    client_id     = "$AppId"
    client_secret = "$AppPassword"
    scope         = "https://api.botframework.com/.default"
}

$response = Invoke-RestMethod `
    -Uri "https://login.microsoftonline.com/botframework.com/oauth2/v2.0/token" `
    -Method Post `
    -Body $body `
    -ContentType "application/x-www-form-urlencoded"

$response