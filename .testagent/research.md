# Test Generation Research

## Project Overview
- **Path**: `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend`
- **Language**: C#
- **Production projects (.NET)**: `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend\Backend Classes\Backend Classes.csproj` — C#, `.csproj`, source `.cs`, target `net10.0`.
- **Test language and extensions (.NET)**: C#, test project `.csproj`, test source `.cs`; use existing `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend\MsTests\MsTests.csproj`.
- **Template language argument (.NET)**: `--language "C#"` (explicit user request; consistent with production language).
- **Framework**: .NET 10 target; SDK-style projects. Locally available SDK is 11.0.100.
- **Test Framework**: MSTest 4.0.2 (`MSTest.TestFramework` and `MSTest.TestAdapter` 4.0.2).
- **Project system**: SDK-style production and test projects.
- **Dependency format and versions**: `PackageReference`. MSTest meta-package 4.0.2 resolves `Microsoft.NET.Test.Sdk` 18.0.1 and MSTest framework/adapter 4.0.2. EF Core SQL Server is 10.0.15. No mocking or EF in-memory provider package is declared in the canonical test project.
- **Runner contract**: VSTest is the current default (`EnableMSTestRunner` defaults to `false` in the imported MSTest adapter targets); the MTP packages are transitively available but MTP is not opted in. Use `dotnet test`/`--list-tests` with the solution. `.slnx` entry point: `VægtTracker - Backend.slnx`.
- **New-file registration**: SDK default compile globs include new `.cs` test files; no explicit `<Compile Include>` is needed. The existing solution already includes `MsTests/MsTests.csproj`.

## Dependency Graph
- **Leaf types** (no in-scope dependencies): `Backend_Classes.Models.Meal` (depends on out-of-scope `MealItems` and `User` model types/framework types).
- **Mid-layer types** (depend on leaves): `Backend_Classes.Repositories.MealRepository` depends on `Meal`, `RepositoryBase<Meal>`, `IMealRepository`, and EF Core. `RepositoryBase`, `IMealRepository`, and the database context are outside this requested source boundary.
- **Top-layer types**: none.

## Build & Test Commands
- **Build**: `dotnet build "VægtTracker - Backend.slnx" --no-restore` (solution-level CI-equivalent; CI currently runs `dotnet build --no-restore`).
- **Test (scoped — fix cycles)**: `dotnet test "MsTests/MsTests.csproj"`
- **Test (harness-equivalent — discovery check)**: `dotnet test "VægtTracker - Backend.slnx" --list-tests` (from repository root, against the checked-in solution; CI's execution command is `dotnet test --no-build --verbosity normal`).
- **Lint**: none configured/discovered; optional .NET formatter is not a repository command.

## Scope
- **Boundary**: exactly the two requested concrete types/source files; no neighboring production types are added to the inventory.
- **Targets**: `Backend Classes/Models/Meal.cs`; `Backend Classes/Repositories/MealRepository.cs`.
- **Scope ledger**: `.testagent/scope-ledger.md`
- **Canonical .NET test project and entry point**: `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend\MsTests\MsTests.csproj`; solution `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend\VægtTracker - Backend.slnx`.
- **Representative existing tests**: `MsTests/Userstory24/SimpleIngredientRepositoryTests.cs`; `MsTests/Userstory22/UserRepositoryTests.cs`.

## Files to Test

### High Priority
| File | Classes/Functions | Testability | Estimated Coverage | Notes |
|------|-------------------|-------------|-------------------|-------|
| `Backend Classes/Repositories/MealRepository.cs` | `MealRepository.GetByUser`, `Create`, `Update`, `Delete(int,int)` | Medium | Untested | Core repository behavior; concrete EF context/database dependency. `RepositoryBase` eagerly initializes its cache; its protected virtual context factory is a possible seam. `Create` also reads `DateTime.Now`. |

### Medium Priority
| File | Classes/Functions | Testability | Estimated Coverage | Notes |
|------|-------------------|-------------|-------------------|-------|
| `Backend Classes/Models/Meal.cs` | `Meal` properties and initialized `MealItems` collection | High | Untested | EF-generated partial POCO, no custom behavior in this file. The partial constructor in `Models/Extension.cs` is outside the requested inventory. |

### Low Priority / Skip
| File | Reason |
|------|--------|
| None | Both requested source files remain in scope. |

## Existing Tests & Coverage Classification
- `Backend Classes/Models/Meal.cs` — no paired test file; **untested** by the namespace-aware static pairing heuristic.
- `Backend Classes/Repositories/MealRepository.cs` — no paired test file; **untested** by the namespace-aware static pairing heuristic.
- The Roslyn pairing run scanned the repository and reports both targets unpaired. Its raw suggested paths were `Backend Test/Models/MealTests.cs` and `Backend Test/Repositories/MealRepositoryTests.cs`; that separate xUnit project is not an entry in the checked-in `.slnx`. Given the explicit MSTest requirement, the canonical destination is the existing `MsTests` project. This is static source-to-test pairing only, not line/branch coverage evidence.

## Existing Test Projects

- **Project file**: `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend\MsTests\MsTests.csproj`
  - **Test language and extensions**: C#, `.csproj`, `.cs`.
  - **Target source project**: `Backend Classes/Backend Classes.csproj` (also references the API project).
  - **Framework/runner**: MSTest 4.0.2; VSTest default.
  - **Test files**: `MsTests/ControllerTest/IngrediensControllerTests.cs`; `MsTests/Userstory22/UserRepositoryTests.cs`; `MsTests/Userstory24/SimpleIngredientDbTests.cs`; `MsTests/Userstory24/SimpleIngredientRepositoryTests.cs`; `MsTests/WeightApiTests/NutritionCalculatorTests.cs`; `MsTests/WeightApiTests/WeightControllerTests.cs`; `MsTests/WeightApiTests/WeightRepositoryTests.cs`.
- **Project file**: `Backend Test/Backend Test.csproj` (not included in the checked-in solution; not canonical for this MSTest request).
  - **Test language and extensions**: C#, `.csproj`, `.cs`.
  - **Target source project**: `Backend Classes/Backend Classes.csproj` (also references the API project).
  - **Framework**: xUnit 2.9.3 with `Microsoft.NET.Test.Sdk` 17.14.1; not selected because the user explicitly requests MSTest.
  - **Test files**: `Backend Test/UnitTest1.cs`; `Backend Test/Userstory9/SimpleIngredient_Tests.cs`; `Backend Test/Userstory9/UnitTest1.cs`.

## Testing Patterns
- MSTest tests use `[TestClass]`, `[TestMethod]`, and sometimes `[DataRow]`, with direct `Assert` calls; `MSTestSettings.cs` applies method-level parallelization.
- `SimpleIngredientRepositoryTests` uses deterministic in-process objects and multiple state/result assertions. Some existing repository tests use real persistence; no mocking framework is referenced in `MsTests.csproj`.
- Keep new tests in MSTest 4.0.2 and the canonical `MsTests` project; do not select the analyzer's non-solution xUnit suggestion.

## Recommendations
- Cover the `Meal` leaf first, then `MealRepository` behavior that depends on it. Prioritize repository query/order, create defaults/ID handling, update item-copy semantics, and user-scoped deletion behavior.
- Repository tests should isolate EF behavior where practical. The repository base eagerly loads database state and the default context configures SQL Server, so avoid accidental dependency on an external database; consider the existing overridable context factory or a local test provider if test implementation is requested. `DateTime.Now` is not injectable.
- The working tree already contains modifications to production files in and around this scope. Research reflects the current on-disk state; no production files, test sources, or project wiring were changed for this research.

## MSTest Framework Guidance (4.0.2)
- MSTest 4.0.2 supports `Assert.ThrowsExactly` and unified collection assertions (`Assert.Contains`, `Assert.DoesNotContain`, `Assert.HasCount`, `Assert.IsEmpty`, `Assert.IsNotEmpty`). Use these where relevant; no compatibility fallback or dependency upgrade is needed.
- Use `[TestClass]` + `[TestMethod]`, sealed test classes, Arrange-Act-Assert (AAA), and the repository's existing direct-assertion and naming conventions.
- Use expected-first `Assert.AreEqual(expected, actual)` to preserve clear Expected/Actual diagnostics.
- Keep all added tests in the canonical MSTest project. Do not upgrade MSTest, EF Core, or other dependencies. Repository tests must use an isolated in-process context/data setup and must not access a real database or network.
