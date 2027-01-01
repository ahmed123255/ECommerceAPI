# 001: JWT key and secrets

## Problem

The JWT signing key was committed to a public repository. Anyone who read it could sign a token
with the Admin role, and the API would accept it.

## Why it happens

`appsettings.json` is the easiest place for configuration, and it is committed by default. Git keeps
every version, so deleting the key from the current file does not remove it. The key must be treated
as known to everyone, permanently.

## Concept

HS256 uses one secret both to sign and to verify tokens, so whoever holds the key can create valid
tokens. The fix is rotation: once the API uses another key, every token signed with the old one
fails verification. Configuration that differs by environment or is secret stays outside the code.

## Decision

- Each environment has its own random key. User Secrets holds it in development, and an environment
  variable or secret provider holds it elsewhere. ASP.NET Core reads all of them without extra packages.
- `JwtOptions` is validated at startup. The old key is refused through its SHA-256 hash, in case
  someone copies it back from Git.
- `AuthService` and the JWT middleware read the same validated options, and only HS256 is accepted.
- Tokens last 1 hour instead of 24. They cannot be revoked, so this limits how long a stolen or outdated
  token works. Users log in again after an hour until refresh tokens exist.
- The development connection string moved to `appsettings.Development.json`, so another environment
  cannot silently fall back to a local database.

## Alternatives

| Option | Why not now |
| --- | --- |
| Only remove the key from Git history | Copies may exist, so it does not make the key secret again. It was done as well, but the new key is the protection |
| RS256 with a private and public key | Useful when other services verify tokens. Here one API does both |
| Azure Key Vault or similar | Adds a cloud dependency before there is a deployment. It can be added later as a configuration provider without changing this code |
| Accept old and new keys during rotation | Avoids logging users out, but the old key is public, so its tokens must stop working at once |

## Git history

On 2027-01-01 the key was replaced with `***REMOVED***` in every commit, and the clean history was
published in a new repository with the same name. All commit IDs changed. The original repository is
kept private as a backup. Do not push from a clone made before that date, because it would publish
the old key again.

## Flow

1. Configuration is read from the JSON files, then User Secrets (Development only), then environment variables.
2. `JwtOptionsValidator` runs before the server accepts requests.
3. Login signs with the key, and the middleware verifies with the same key.

## Failure scenarios

- **Key or connection string missing:** the app exits at startup and names the setting, never its value.
- **Key changed:** existing tokens get 401 and users log in again.
- **Several API instances:** all of them need the same key, or a token from one fails on another.
- **User Secrets:** they are not encrypted. They keep secrets out of Git and are for development only.

## Verify

`dotnet test tests/ECommerceAPI.Tests` covers missing and weak keys, a missing issuer, audience and
connection string, and tokens signed with the wrong key or algorithm.

The published key must not appear in the tests. They prove that a key whose hash is listed is
rejected, using a random key, and that the listed hash has not changed. To check the real key, someone
who has the private backup can start the app with it and see it refused.
