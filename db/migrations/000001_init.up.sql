create table if not exists portfolio_documents (
    key text primary key,
    content jsonb not null,
    updated_at timestamptz not null default now()
);

create table if not exists admin_users (
    id uuid primary key,
    email text not null unique,
    password_hash text not null,
    created_at timestamptz not null default now()
);

create table if not exists admin_api_keys (
    id uuid primary key,
    key_hash text not null,
    created_at timestamptz not null default now(),
    revoked_at timestamptz
);

create table if not exists admin_otps (
    id uuid primary key,
    email text not null,
    purpose text not null,
    otp_hash text not null,
    expires_at timestamptz not null,
    consumed_at timestamptz,
    created_at timestamptz not null default now()
);
