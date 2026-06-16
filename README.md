# MyPortfolio.Backend

.NET API for managing portfolio content.

## Endpoints

- `GET /health` - service health check.
- `GET /v1/live` - Railway health check.
- `GET /api/portfolio` - public portfolio content document.
- `POST /api/auth/register` - creates the owner admin account. Requires `X-Admin-API-Key`.
- `POST /api/auth/login` - returns an admin JWT.
- `POST /api/auth/api-key/otp` - sends an OTP to the configured owner email.
- `POST /api/auth/api-key/regenerate` - validates OTP, revokes active admin API keys, and returns a new one.
- `PUT /api/admin/portfolio` - updates the portfolio content document. Requires `Bearer` token.
- `PUT /api/admin/portfolio/{section}` - updates one content section. Supported sections: `nav`, `hero`, `about`, `projects`, `testimonials`, `experience`, `social`.
- `POST /api/admin/media` - uploads an image. Uses Cloudflare R2 when `R2_*` variables are configured, otherwise local `wwwroot/uploads`.

## Environment

Copy `.env.example` values into your local shell, Railway variables, or deployment environment.

Required variables:

- `DATABASE_URL` - Neon Postgres connection string.
- `JWT_SECRET` - long random secret used to sign admin tokens.
- `OWNER_EMAIL` - only this email can register and regenerate admin API keys.
- `ADMIN_BOOTSTRAP_API_KEY` - first registration key. Store it as a Railway secret.
- `ADMIN_OTP_TTL_MINUTES` - OTP lifetime. Defaults to `10`.
- `ALLOWED_ORIGINS` - comma-separated frontend origins.
- `R2_ACCOUNT_ID` - Cloudflare account ID.
- `R2_ACCESS_KEY_ID` - Cloudflare R2 access key.
- `R2_SECRET_ACCESS_KEY` - Cloudflare R2 secret key.
- `R2_BUCKET` - Cloudflare R2 bucket name.
- `R2_PUBLIC_BASE_URL` - public URL for the bucket or custom media domain.
- `SMTP_HOST` - SMTP host for admin OTP email. If omitted in development, OTPs are logged.
- `SMTP_PORT` - SMTP port. Defaults to `587`.
- `SMTP_USER` - SMTP username.
- `SMTP_PASS` - SMTP password.
- `SMTP_FROM` - email sender address.

## Deployment

This backend mirrors the deployment style used by the ChowCart backend:

- `railway.json` uses the Dockerfile builder.
- `Dockerfile` publishes the .NET API into a slim ASP.NET runtime image.
- `/v1/live` is the Railway health check.
- Neon is configured through `DATABASE_URL`.
- Cloudflare R2 is configured through the `R2_*` variables.
- Cloudflare Pages frontends must be added to `ALLOWED_ORIGINS`.

## Local Run

```bash
dotnet run
```

The API creates the `portfolio_documents` table automatically on startup.
