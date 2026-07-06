# Migration & Postgres fix TODO

- [x] Inspect existing EF Core/PostgreSQL configuration and current migrations.
- [x] Attempt to apply EF Core migrations to PostgreSQL.
- [x] Diagnose PostgreSQL connection failure (role `postgres` missing).
- [ ] Update backend connection string(s) to use the existing PostgreSQL user.
- [ ] Create/migrate the DB (`StudyCompanionDb`) using `dotnet ef database update`.
- [ ] Run `dotnet test` and `dotnet build` to ensure backend compiles and tests pass.

