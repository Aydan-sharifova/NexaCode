# AI deployment

AI is optional for core platform startup. The application uses `Ollama`/`OpenAICompatible` for every model-generated AI feature.

Local development uses `AI_PROVIDER=Ollama` with `OPENAI_COMPATIBLE_BASE_URL=http://localhost:11434/v1/`. For Ollama Cloud, use `OPENAI_COMPATIBLE_BASE_URL=https://ollama.com/v1/`, set `OPENAI_COMPATIBLE_MODEL=glm-5.3-flash`, and store the cloud secret as `OLLAMA_API_KEY`. The API maps that secret to its server-side OpenAI-compatible client. Self-hosted production Ollama must be separately hosted and reachable from the API.

Never use localhost in production or expose Ollama directly to the internet. Keep keys only in VPS/provider secrets. Configure provider timeouts at the network edge, limit output tokens and test streaming. Basic health intentionally excludes AI; AI requests should return a graceful provider error while projects, authentication and collaboration remain available. GPU/RAM requirements depend on the selected model and belong on the separate AI host.
