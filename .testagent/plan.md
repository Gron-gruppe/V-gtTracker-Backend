# Test Implementation Plan

## Overview
Implement tests for both pending ledger rows: the `Meal` leaf model, followed by `MealRepository` and its behavior that depends on `Meal`. Use the existing MSTest 4.0.2 project and place both files in the explicitly requested `MsTests/MealTests` folder. Repository behavior will be exercised with isolated, in-process test data/context only - never a real database or network. No production scope, project wiring, or dependency upgrades are included.

### User requirement checklist
- [x] `Test, med mstest, Meal og MealRepository, og læg testene ind i folderen MealTests.`
- [x] Cover both pending source rows from `.testagent/scope-ledger.md`.
- [x] Preserve canonical `MsTests` project and solution identity; do not edit test source or create scaffolding during planning.

## .NET Project Identity
- **Production projects**: `Backend Classes/Backend Classes.csproj` - C#, `.csproj`, production source `.cs`, target `net10.0`.
- **Canonical test project and entry point**: `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend\MsTests\MsTests.csproj`; solution `C:\Users\jonas\Documents\Zealand\Semester3\Systemudvikling\Eksamen\Weight-Backend\VægtTracker - Backend.slnx`.
- **Test language and extensions**: C#, test project `.csproj`, test source `.cs`.
- **Template language argument**: `--language "C#"`.
- **Test framework**: MSTest 4.0.2 (existing dependencies; no upgrades).
- **Test folder**: `MsTests/MealTests`.
- **Conventions/API guidance**: `[TestClass]` + `[TestMethod]`; sealed test classes; AAA; follow existing repository naming/assertion conventions. Use expected-first `Assert.AreEqual(expected, actual)`. MSTest 4.0.2 supports `Assert.ThrowsExactly` and unified collection assertions (`Contains`, `DoesNotContain`, `HasCount`, `IsEmpty`, `IsNotEmpty`). Do not upgrade dependencies.

## Commands
- **Build**: `dotnet build "VægtTracker - Backend.slnx" --no-restore`
- **Test**: `dotnet test "MsTests/MsTests.csproj"`
- **Discovery check**: `dotnet test "VægtTracker - Backend.slnx" --list-tests`
- **Lint**: None configured/discovered.

## Phase Summary
| Phase | Focus | Files | Est. Tests |
|-------|-------|-------|------------|
| 1 | Meal model defaults and property behavior (leaf) | 1 | 3-5 |
| 2 | MealRepository query and CRUD behavior (mid-layer) | 1 | 8-12 |

---

## Phase 1: Meal Model Defaults and Properties

### Overview
Test the leaf model first, without database or network dependencies. Verify initialized collection defaults and that each public model property accepts and retains assigned values; include the declared scalar CLR defaults without assuming custom defaults absent from the model definition.

### Files to Test

#### 1. `Meal.cs`
- **Source**: `Backend Classes/Models/Meal.cs`
- **Test File**: `MsTests/MealTests/MealTests.cs`
- **Test Class**: `MealTests` (sealed, `[TestClass]`)

**Methods/behavior to test**:
1. `Meal` construction - property and collection defaults
   - Happy path: a new `Meal` has a non-null, empty `MealItems` collection and scalar properties begin at their declared CLR defaults.
   - Edge case: create two meals and verify each starts with an independent collection, so adding an item to one does not affect the other.
2. Public `Meal` properties - assignment/round-trip
   - Happy path: assign representative valid values to every public persisted/scalar property and verify each value is retained with expected-first equality assertions.
   - Collection case: assign/populate `MealItems` and verify the collection contains the expected item(s), without relying on database behavior.

### Success Criteria
- [ ] `MealTests.cs` is added under the existing `MsTests` project and requested folder.
- [ ] Model default, independent collection, and public property behavior is asserted.
- [ ] Tests compile and pass using the existing project dependencies.

---

## Phase 2: MealRepository Query and CRUD Semantics

### Overview
Exercise the mid-layer after the model. Use isolated in-process repository data/context through the existing context-factory seam or an equivalent test-local in-memory substitute. Do not connect to SQL Server or any other real database, perform network I/O, or add/upgrade dependencies. Seed multiple users, meals, dates, and item collections so filtering, ordering, replacement, authorization, return values, and cache state are observable.

### Files to Test

#### 1. `MealRepository.cs`
- **Source**: `Backend Classes/Repositories/MealRepository.cs`
- **Test File**: `MsTests/MealTests/MealRepositoryTests.cs`
- **Test Class**: `MealRepositoryTests` (sealed, `[TestClass]`)

**Methods to Test**:
1. `GetByUser` - user filtering and date ordering
   - Happy path: with meals belonging to multiple users and on multiple dates, return only meals for the requested user.
   - Ordering: results for that user are in descending date order; include equal-date records without asserting an unsupported tie-break order.
   - Edge cases: user with no meals returns an empty collection; another user's meals never appear.
2. `Create` - generated ID, default date, persistence, return, and cache
   - Happy path: create a meal with no supplied ID; verify a valid generated ID is assigned and the created entity is persisted in the isolated context and represented in the repository cache.
   - Default date: when the method supplies its default date, verify it is populated within a bounded interval around the operation (do not compare exactly to a moving clock value); preserve any explicitly supplied date if that is the method's behavior.
   - Return behavior: verify the returned result represents the created meal, including assigned ID and values; assert reference identity only if the existing method contract returns the same instance.
   - Edge case: verify creating a second meal does not overwrite the first and both persisted/cache results remain distinguishable.
3. `Update` - meal and item replacement semantics
   - Happy path: update an existing meal's scalar values and verify the persisted/returned result reflects the replacement values without creating a duplicate meal.
   - Item replacement: provide a changed `MealItems` collection; verify old items are replaced (not appended or merged), new item values are present, and removed items no longer remain in persisted/cache state.
   - Edge cases: update a meal with an empty replacement collection and verify the resulting collection is empty; exercise the implementation's defined missing-ID outcome without changing unrelated meals.
4. `Delete(int, int)` - authorization and removal outcomes
   - Authorized case: the owning user can delete the target meal; verify the method's success/result contract and that the meal is removed from persisted and cache state.
   - Unauthorized case: a different user cannot remove the target; verify the defined denial/no-op result and that the meal remains present and unchanged.
   - Edge cases: deleting a nonexistent ID has the defined not-found/no-op outcome and does not remove other meals; deleting one meal leaves unrelated meals intact.

### Success Criteria
- [ ] `MealRepositoryTests.cs` is placed in `MsTests/MealTests` and runs in the canonical MSTest project.
- [ ] Query filtering/order, create ID/default-date/persistence/return/cache, update replacement, and delete authorization/removal behaviors are covered.
- [ ] All repository tests are isolated and in-process with no real database or network access and no dependency upgrades.
- [ ] `dotnet test "MsTests/MsTests.csproj"` builds, discovers the new tests, and passes.
