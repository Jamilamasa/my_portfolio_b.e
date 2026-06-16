using Npgsql;

namespace MyPortfolio.Backend.Auth;

public sealed class AdminAuthRepository(NpgsqlDataSource dataSource)
{
    public async Task InitializeAsync()
    {
        await using var command = dataSource.CreateCommand("""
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
            """);

        await command.ExecuteNonQueryAsync();
    }

    public async Task SeedBootstrapApiKeyAsync(string bootstrapApiKey, PasswordHasher hasher)
    {
        await using var existsCommand = dataSource.CreateCommand("""
            select exists (
                select 1 from admin_api_keys where revoked_at is null
            );
            """);

        if (await existsCommand.ExecuteScalarAsync() is true)
        {
            return;
        }

        await StoreApiKeyAsync(bootstrapApiKey, hasher);
    }

    public async Task<AdminUser?> FindUserByEmailAsync(string email)
    {
        await using var command = dataSource.CreateCommand("""
            select id, email, password_hash
            from admin_users
            where lower(email) = lower(@email);
            """);

        command.Parameters.AddWithValue("email", email);

        await using var reader = await command.ExecuteReaderAsync();
        if (!await reader.ReadAsync())
        {
            return null;
        }

        return new AdminUser(reader.GetGuid(0), reader.GetString(1), reader.GetString(2));
    }

    public async Task<bool> AdminExistsAsync()
    {
        await using var command = dataSource.CreateCommand("select exists (select 1 from admin_users);");
        return await command.ExecuteScalarAsync() is true;
    }

    public async Task CreateAdminAsync(string email, string passwordHash)
    {
        await using var command = dataSource.CreateCommand("""
            insert into admin_users (id, email, password_hash)
            values (@id, lower(@email), @passwordHash);
            """);

        command.Parameters.AddWithValue("id", Guid.NewGuid());
        command.Parameters.AddWithValue("email", email);
        command.Parameters.AddWithValue("passwordHash", passwordHash);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<bool> ValidateApiKeyAsync(string apiKey, PasswordHasher hasher)
    {
        await using var command = dataSource.CreateCommand("""
            select key_hash
            from admin_api_keys
            where revoked_at is null
            order by created_at desc;
            """);

        await using var reader = await command.ExecuteReaderAsync();
        while (await reader.ReadAsync())
        {
            if (hasher.Verify(apiKey, reader.GetString(0)))
            {
                return true;
            }
        }

        return false;
    }

    public async Task RevokeActiveApiKeysAsync()
    {
        await using var command = dataSource.CreateCommand("""
            update admin_api_keys
            set revoked_at = now()
            where revoked_at is null;
            """);

        await command.ExecuteNonQueryAsync();
    }

    public async Task StoreApiKeyAsync(string apiKey, PasswordHasher hasher)
    {
        await using var command = dataSource.CreateCommand("""
            insert into admin_api_keys (id, key_hash)
            values (@id, @keyHash);
            """);

        command.Parameters.AddWithValue("id", Guid.NewGuid());
        command.Parameters.AddWithValue("keyHash", hasher.Hash(apiKey));

        await command.ExecuteNonQueryAsync();
    }

    public async Task StoreOtpAsync(string email, string purpose, string otpHash, DateTimeOffset expiresAt)
    {
        await using var command = dataSource.CreateCommand("""
            insert into admin_otps (id, email, purpose, otp_hash, expires_at)
            values (@id, lower(@email), @purpose, @otpHash, @expiresAt);
            """);

        command.Parameters.AddWithValue("id", Guid.NewGuid());
        command.Parameters.AddWithValue("email", email);
        command.Parameters.AddWithValue("purpose", purpose);
        command.Parameters.AddWithValue("otpHash", otpHash);
        command.Parameters.AddWithValue("expiresAt", expiresAt);

        await command.ExecuteNonQueryAsync();
    }

    public async Task<string?> GetLatestOtpHashAsync(string email, string purpose)
    {
        await using var command = dataSource.CreateCommand("""
            select otp_hash
            from admin_otps
            where lower(email) = lower(@email)
                and purpose = @purpose
                and consumed_at is null
                and expires_at > now()
            order by created_at desc
            limit 1;
            """);

        command.Parameters.AddWithValue("email", email);
        command.Parameters.AddWithValue("purpose", purpose);

        return await command.ExecuteScalarAsync() as string;
    }

    public async Task ConsumeLatestOtpAsync(string email, string purpose)
    {
        await using var command = dataSource.CreateCommand("""
            update admin_otps
            set consumed_at = now()
            where id = (
                select id
                from admin_otps
                where lower(email) = lower(@email)
                    and purpose = @purpose
                    and consumed_at is null
                    and expires_at > now()
                order by created_at desc
                limit 1
            );
            """);

        command.Parameters.AddWithValue("email", email);
        command.Parameters.AddWithValue("purpose", purpose);

        await command.ExecuteNonQueryAsync();
    }
}
