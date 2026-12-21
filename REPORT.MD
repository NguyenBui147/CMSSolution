# CMSSolution – Project Analysis

_Date: 2026-12-21 · Branch: `add-idenity`_

## Summary

You've built the data model for a blog CMS, but nothing works end to end yet. The solution doesn't build, and no feature (APIs, login, admin screens, public pages) exists. The next steps are to fix the build and some data-layer bugs, create the database, then build the features in layers.

## What has been done

**Git history:** 3 commits (initial project, "Add entity", and a merge). Everything on the `add-idenity` branch is uncommitted.

### `NobuBlog.Core` (domain model)

- **Content:** `Post` has a status workflow (Draft, WaitingForApproval, Rejected, Published). There are also `PostCategory` (supports parent/child), `Tag`, the `PostTag` link table, `Series`, `PostInSeries`, and `PostActivityLog`, which records each status change.
- **Identity:** `AppUser` and `AppRole`, built on ASP.NET Identity with `Guid` keys.
- **Royalty:** `Transaction`, plus `IsPaid`, `RoyaltyAmount` and `PaidDate` on `Post`, so authors can be paid per post.
- Category and author names are copied onto `Post` (`CategoryName`, `AuthorName`, and so on) so reading a post doesn't need joins. That's a reasonable choice for a blog.

### `NobuBlog.Data`

`NobuBlogContext` extends `IdentityDbContext<AppUser, AppRole, Guid>`. It renames the Identity tables to `App*`, sets composite keys on the link tables, and fills in `DateCreated` automatically when saving.

### `NobuBlog.Api`

Registers SQL Server (LocalDB database `NobuBlog`), Identity, and Swagger. The only controller is still the template's `WeatherForecastController`.

### `NobuBlog.WebApp`

Still the empty MVC template, with no database connection.

## Problems to fix first

1. **The build fails.** You deleted `WeatherForecast.cs`, but `WeatherForecastController.cs` still uses it (error CS0246). Delete the controller too.
2. **`OnModelCreating` never calls `base.OnModelCreating(builder)`.** Identity's own setup (indexes, relationships, column lengths) is then skipped. Add the call as the first line.
3. **Two Identity table keys are too narrow.** `AppUserLogins` and `AppUserTokens` use only `UserId` as the key, so each user can have only one external login and one token. Use `(LoginProvider, ProviderKey)` for logins and `(UserId, LoginProvider, Name)` for tokens.
4. **The framework is out of support.** `net5.0` has been out of support since 2022, and .NET 8 support ended in November 2026. The .NET 10 SDK is installed and is the current long-term-support release. Upgrade before writing much more code.
5. **Smaller model issues:**
   - `Transaction.Amount` is `double`. Money should be `decimal`, like `Post.RoyaltyAmount`.
   - `AppUser` has `Source`, `Tags`, `SeoDescription` and `ViewCount`, which look copied from `Post`.
   - `AppUser` is missing fields you'll need: `IsActive`, `RefreshToken`, `RefreshTokenExpiryTime`, `LastLoginDate`, `Balance`, and royalty-per-post.
   - `Tag.Slug` has no unique index.
   - `SaveChangesAsync` uses `DateTime.Now` instead of `DateTime.UtcNow`, and never sets `DateModified`.
   - `NobuBlog.Core` references the SQL Server, Design and Tools packages. It only needs EF Core and Identity.
   - File names don't match class names: `NobuBlogDBContext.cs` holds `NobuBlogContext`, and `PostSeries.cs` holds `PostInSeries`.

## Roadmap

1. **Database.** Fix the items above, then run `Add-Migration Initial` and `Update-Database` with `NobuBlog.Api` as the startup project. Seed an admin role and an admin user.
2. **Data layer.** Add a generic repository and unit of work in `NobuBlog.Data`, plus specific repositories (for example, posts by category or tag, and paging). Use DTOs and AutoMapper (or Mapster) so entities never go straight out of the API.
3. **Authentication.** Add a login endpoint that returns a JWT access token and a refresh token. Base permissions on role claims (for example `Permissions.Posts.Create`) using a custom authorization policy.
4. **Admin APIs.** Build create/read/update/delete endpoints for categories, tags, series, users and roles. Then build the post workflow: submit for approval, approve, reject, and publish, with each step writing a `PostActivityLog`. Add image upload for thumbnails.
5. **Royalty.** Pay authors for published posts by marking `IsPaid`, creating a `Transaction`, and updating the user's balance.
6. **Admin UI.** Build an admin single-page app that calls the API, for example Angular with the CoreUI template or React. Generate the API client from Swagger.
7. **Public site.** In `NobuBlog.WebApp`, add pages for the home page, category, tag, series, post detail by slug and author. Add SEO meta tags, a sitemap and view counting. Add caching for the public pages.
8. **Hardening.** Add logging with Serilog, input validation, global error handling, tests, and Docker or deployment setup.
