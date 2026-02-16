# Docker Compose Run

Before starting, make sure MongoDB is running on your machine (`mongodb://localhost:27017`).
The API container reaches it through `host.docker.internal:27017`.

## Start

```powershell
docker compose up -d --build
```

## Endpoints

- Site (public portal): `http://localhost:5200`
- Web (logged area): `http://localhost:5300`
- API: `http://localhost:5100`

## Optional provider keys

Use environment variables before running compose:

```powershell
$env:GEMINI_API_KEY = "your-gemini-key"
$env:OPENAI_API_KEY = "your-openai-key"
docker compose up -d --build
```

If keys are not provided, chat uses fallback response mode in Development.

## Stop

```powershell
docker compose down
```
