# AI Provider Integration

## Supported providers

- `Gemini` (default)
- `OpenAI`

## Behavior

- Provider is selected by `agent.Provider`.
- If `agent.Provider` is empty, API uses `AiProviders:DefaultProvider`.
- Agent policy fields are injected in the prompt/system message:
  - allowed actions template
  - forbidden actions template
  - knowledge base summary

## Endpoints used

- Gemini: `POST /v1beta/models/{model}:generateContent`
- OpenAI: `POST /v1/chat/completions`

## Fallback mode

- `AiProviders:EnableFallbackResponses = true`: API returns fallback text when provider key/response fails.
- `AiProviders:EnableFallbackResponses = false`: API returns `503` for provider/configuration failures.
