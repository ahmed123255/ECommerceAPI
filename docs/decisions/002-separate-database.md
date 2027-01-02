# 002: A separate database with one initial migration

## Problem

The only migration described an older design, in which a product belonged to one order. The C# models
had moved on, so product and order requests failed on a database built from it. A local practice
database, `ECommerceDB2`, used a third design based on customers.

## Why it happens

Models and migrations are separate files. When a model changes without a new migration, the code still
compiles, and the difference appears only when a query runs.

## Decision

- The API has its own database, `ECommerceApiDb`. `ECommerceDB2` is not used, changed or copied.
- `InitialCreate` replaces the old migration. EF Core generated it with no earlier snapshot, so it can
  only create tables. With the old snapshot it would have renamed `Products.OrderId` to `Stock`.
- `AppDbContextFactory` is gone. The EF Core tools now start from `Program.cs` and use the same
  connection string as the API, so the two cannot target different databases.
- The API does not migrate at startup. A schema change is a deliberate step, and several instances
  could otherwise attempt it together.

## Database rules

| Rule | Reason |
| --- | --- |
| Money is `decimal(18,2)` | `float` cannot store 99.99 exactly |
| `Users.Email` is unique | Two simultaneous requests can both pass a check in code |
| Checks on price, stock, quantity, total, status and role | They also cover bugs, scripts and manual edits |
| Users and products with orders cannot be deleted | Sales history must survive |
| Deleting an order deletes its items | Items mean nothing without their order |

The API validates first and returns 400 for a bad product. `Limits` holds the text lengths for both the
columns and the validation. Prices with more than two decimals are refused, because SQL Server would
round them silently. Deleting a product that appears in an order returns 409.

Whether emails ignore letter case depends on the collation of the SQL Server. The usual ones do.

## Alternatives

| Option | Why not |
| --- | --- |
| Adapt the API to `ECommerceDB2` | It has no logins and holds only practice data |
| Keep the old migration and add another | Every new database would first build the wrong tables |
| Testcontainers for the tests | It needs Docker and another package. A random database on an existing server is enough |

## Failure scenarios

- **The migration fails halfway:** each migration runs in a transaction, so its tables are not left behind.
- **The code points at a database built by the old migration:** do not do this. `InitialCreate` expects an empty database.
- **A wrong connection string:** `dotnet ef dbcontext info` shows the database name before anything changes.

## Not solved yet

Simultaneous orders can still oversell, because `Stock >= 0` does not detect two requests saving the
same number. Orders are still marked paid without a payment, and customers can still list all orders.
Each has its own later step.

## Verify

`dotnet test tests/ECommerceAPI.Tests`, with a test server as described in the README.
