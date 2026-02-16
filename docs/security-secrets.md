# Secrets and Production Config

## Required keys

- `Jwt:SigningKey`
- `Mongo:ConnectionString`
- `AiProviders:Gemini:ApiKey` (if Gemini is used)
- `AiProviders:OpenAi:ApiKey` (if OpenAI is used)

## Local development (user-secrets)

```powershell
dotnet user-secrets set "Jwt:SigningKey" "<long-random-key>" --project src/Triad.Io.Api
dotnet user-secrets set "Mongo:ConnectionString" "mongodb://localhost:27017" --project src/Triad.Io.Api
dotnet user-secrets set "AiProviders:Gemini:ApiKey" "<gemini-key>" --project src/Triad.Io.Api
dotnet user-secrets set "AiProviders:OpenAi:ApiKey" "<openai-key>" --project src/Triad.Io.Api
```

## Production

Use environment variables (or managed vault):

- `Jwt__SigningKey`
- `Mongo__ConnectionString`
- `AiProviders__Gemini__ApiKey`
- `AiProviders__OpenAi__ApiKey`

`appsettings.Production.json` is committed with placeholders only.

## Runtime validation

API startup fails fast if `Jwt:SigningKey` or `Mongo:ConnectionString` is still placeholder/missing.

