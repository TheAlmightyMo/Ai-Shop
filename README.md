# Ai-Shop — AI-powered e-commerce platform
Ai-Shop is a print-on-demand store: a customer picks a blank t-shirt or hoodie, uploads their own design or adds text, pays through Stripe, and gets similar-product suggestions generated from the image they uploaded.
Graduation project: an e-commerce backend with an AI product-recommendation engine,
an admin dashboard, and a documented REST API.

> **Team project.** This was built by a team as our graduation project. The repository
> is published here as part of my portfolio.
>
> **My contribution — the entire backend.** The ASP.NET Core Web API, the EF Core data
> layer and repository pattern, the service layer, JWT authentication and identity, and
> the Stripe payment integration. The six Postman collections in `postman/` document the
> API surface I built.

## Stack

- **ASP.NET Core 6 Web API** — layered architecture
- **Entity Framework Core** with SQL Server
- **ASP.NET Core MVC** admin dashboard
- **Python** recommendation engine (image-similarity based)
- **Stripe** for payments
- **JWT** authentication

## Layout

| Folder | What it is |
|---|---|
| `src/Ai-Shop.APIs` | the Web API — controllers, DTOs, middleware |
| `src/AiShop.Core` | entities, interfaces, specifications |
| `src/Ai-Shop.Repository` | EF Core data access, configurations, migrations |
| `src/Ai-Shop.Service` | business logic |
| `src/Dashboard` | MVC admin dashboard |
| `recommendation/` | Python recommendation service (`API.py`, `app.py`, `main.py`) |
| `postman/` | 6 Postman collections: Product, Basket, Wishlist, Order, Payment, Security |

## Running it

```bash
cd src
dotnet restore
dotnet run --project Ai-Shop.APIs
```

The recommendation service runs separately:

```bash
cd recommendation
pip install -r requirements.txt   # if present
python API.py
```

## Notes on this repository

- **All credentials have been replaced with placeholders.** `appsettings.json` ships
  with a local connection string and `REPLACE_ME` keys — set your own before running.
  Nothing here is a working secret.
- **The product-image dataset is not included.** The original project used several
  thousand product images; a handful of samples are kept so the structure is clear.
- Build output (`bin`, `obj`, `.vs`) and archives are excluded.
