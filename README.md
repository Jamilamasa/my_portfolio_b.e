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
- `POST /api/admin/media` - uploads an image. Uses Cloudflare R2/S3-compatible storage when `AWS_*` variables are configured, otherwise local `wwwroot/uploads`.

## Environment

Copy `.env.example` values into your local shell, Railway variables, or deployment environment.

Required variables:

- `DATABASE_URL` - Neon Postgres connection string.
- `PORT` - HTTP port. Railway provides this automatically; local default can be `8080`.
- `JWT_SECRET` - long random secret used to sign admin tokens.
- `OWNER_EMAIL` - only this email can register and regenerate admin API keys.
- `ADMIN_BOOTSTRAP_API_KEY` - first registration key. Store it as a Railway secret.
- `ADMIN_OTP_TTL_MINUTES` - OTP lifetime. Defaults to `10`.
- `ALLOWED_ORIGINS` - comma-separated frontend origins.
- `AWS_BUCKET` - Cloudflare R2 bucket name.
- `AWS_REGION` - use `auto` for Cloudflare R2.
- `AWS_ENDPOINT` - Cloudflare R2 S3 endpoint.
- `AWS_ACCESS_KEY` - Cloudflare R2 access key.
- `AWS_SECRET_KEY` - Cloudflare R2 secret key.
- `AWS_PUBLIC_BASE_URL` - public URL for the bucket or custom media domain.
- `RESEND_API_KEY` - Resend API key for admin OTP email.
- `EMAIL_FROM` - sender address used by Resend. Use a verified Resend domain/sender.

## Deployment

This backend mirrors the deployment style used by the ChowCart backend:

- `railway.json` uses the Dockerfile builder.
- `Dockerfile` publishes the .NET API into a slim ASP.NET runtime image.
- `/v1/live` is the Railway health check.
- Neon is configured through `DATABASE_URL`.
- Cloudflare R2 is configured through the same `AWS_*` S3-compatible variables used in ChowCart.
- Resend is configured through the same `RESEND_API_KEY` and `EMAIL_FROM` variables used in ChowCart.
- Cloudflare Pages frontends must be added to `ALLOWED_ORIGINS`.

## Local Run

```bash
dotnet run
```

The API creates the `portfolio_documents` table automatically on startup.
