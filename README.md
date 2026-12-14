# GuardedQA

A multi-tenant "ask your documents" API in .NET, built as a learning project
to practise securing AI-powered backends. Synthetic data only.

## Status
v0.0: `POST /ask` sends a question to an LLM through `IChatClient`.

## Run locally
```bash
dotnet user-secrets set "Llm:Model" "llama3.2:3b" --project src/GuardedQa.Api
dotnet run --project src/GuardedQa.Api
```

## Security notes
- Secrets are kept in `dotnet user-secrets`, never in the repo.
- Questions are limited to 2000 characters and answers to 500 tokens.
- Not yet done: authentication, tenant isolation, rate limiting.
