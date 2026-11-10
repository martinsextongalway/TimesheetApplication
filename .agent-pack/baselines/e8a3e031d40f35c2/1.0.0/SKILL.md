---
name: e2e-testing
description: 'Standalone Application Cypress E2E skill with repository-specific patterns: actions classes, page objects, intercept aliases, flake control, and CI execution.'
user-invocable: true
inherits: test-authoring, repo-context
metadata:
  openclaw:
    emoji: CYP
    requires:
      anyBins:
      - cypress
      - npx
knowledge_container:
  skill: sk-e2e-testing
  charter-heading: Cypress Skill (Standalone Application)
  role: test-lead
  layers-headings:
    10-knowledge:
    - When To Use
    - Repository Conventions
    - Repo Map For Agents
    - Repository-Specific Test Surfaces
    - Test File Organization
    - 'Core Pattern: Spec -> Actions -> Page Objects'
    - Flaky Test Control
    - Prefer deterministic waits
    - Known flake patterns in this repo
    - Conditional skip pattern
    - Selector Guidance
    - Assertion Constants Policy
    - Definition Of Done For A Test Change
    - Validation Guidance
    - Notes
    20-methodology: AI Agent Workflow
    30-assets:
    - Actions Class Examples (From This Repository)
    - Page Object Example
  evaluations:
    knowledge:
      What guidance does Cypress Skill (Standalone Application) provide?: Accurately applies the documented guidance from the source.
    boundary:
      When should Cypress Skill (Standalone Application) not be applied?: Stays within the documented scope and does not invent unsupported guidance.
version: 1.0.0
skill-id: e2e-testing.1.0.0
---
# Cypress Skill (Standalone Application)

**Inherits:** `test-authoring` (the red-green cycle and test quality rules) and `repo-context`
(the doc reads). Read those first. This skill adds the Cypress conventions and repository test
surfaces for this project.

## When To Use

- Write or fix Cypress E2E tests in `UI/ClientApp/cypress/e2e/`
- Add or update actions classes in `cypress/e2e/**/actions/*.ts`
- Stabilize flaky tests (timing, stale DOM, async requests)
- Add `cy.intercept()` aliases + action to trigger the API call + `cy.wait('@alias')` for deterministic waits
- Review selector quality and Page Object usage

## Repository Conventions

1. Keep test code split by feature folder under `cypress/e2e/`
2. Use `context()` + `it()` for specs
3. Specs should use Actions classes, not page objects directly
4. Arrange / Act / Assert belongs in Actions classes
5. Prefer aliases (`cy.intercept` + action to trigger the API call + `cy.wait('@alias')`) over fixed waits
6. Reuse shared helpers from `cypress/support/helpers`
7. If you create a new action function, add it in the feature `actions` file dedicated to that test area.
8. In spec files, call action functions from the Actions class (import if not already imported); do not move test flow logic into the spec.
9. Write hooks in file order and execution order: declare `before()`, then `beforeEach()`, then `it()` blocks, and only after the `it()` blocks declare `afterEach()` and `after()`.
10. Always add cleanup/revert logic in teardown hooks so created values, parameters, and test data are removed by the end of execution.
11. Prefer cleanup in `afterEach()` for per-test artifacts, and reserve `after()` for suite-level artifacts created once in `before()`.
12. Do not keep local spec helper functions for DOM queries, selector traversal, or UI text parsing; move that logic into feature Actions and Page files.
13. Specs must not call `cy.get`, `cy.contains`, `cy.getByDataCy`, `cy.findByDataCy`, or `.find(...)` for feature UI checks; expose these through Actions/Page methods.
14. Use assertion constants from `cypress/support/helpers/constants.ts` (for example `beVisible`, `exist`, `notExist`, `notContain`) instead of raw string assertions like `'be.visible'`.
15. If a needed assertion constant does not exist yet, add it in `cypress/support/helpers/constants.ts` and reuse it; do not introduce one-off inline assertion strings.

## AI Agent Workflow

1. Start from the nearest spec, action class, page object, or helper that already owns the behavior.
2. If the feature touches navigation, login, export, filters, or DB state, inspect the matching helper before writing new test code.
3. Prefer extending existing Actions/Page Objects over adding direct Cypress calls in specs.
4. Add or update intercept aliases before using `cy.wait()`.
5. Use the smallest change that makes the test deterministic, then validate the touched spec locally.
6. If the spec already contains direct `cy.get*`, local selector helpers, or imported page objects, refactor that slice first so the spec only orchestrates Actions.
7. When creating or refactoring hooks, preserve the visual structure of the spec: setup hooks at the top, tests in the middle, teardown hooks at the end.
8. Treat non-compliant spec patterns as refactor tasks, not acceptable leftovers: move inline selectors/assertions to Actions/Page before finishing.

## Repo Map For Agents

- Feature specs live in `cypress/e2e/**/**/*.cy.ts`.
- Feature actions usually live in `cypress/e2e/**/actions/*.ts`.
- Shared page objects live in `cypress/support/page-objects/*.ts`.
- Shared helpers live in `cypress/support/helpers/*.ts`.
- Shared network endpoints live in `cypress/support/endpoints.ts`.
- Custom Cypress command typings live in `cypress/support/custom-commands.d.ts`.
- Base bootstrap and environment setup live in `cypress/e2e/base/e2e-base.ts`.

## Repository-Specific Test Surfaces

- Login flows use `cypress/support/helpers/login.ts` and must wait for post-login aliases before the test continues.
- Navigation flows use `cypress/support/helpers/navigation.ts` and often depend on translated menu keys rather than visible text.
- Database setup and cleanup use `cypress/support/helpers/database.ts` and the custom DB tasks exposed through Cypress.
- File export and verification flows usually use `ParseXlsx`, `ParseXlsxMetadata`, `DeleteFile`, or `FileExists` tasks.
- Menu and rerender-sensitive flows should re-query elements before clicking to avoid stale DOM failures.
- Angular loading states should use the shared loader-waiting commands instead of arbitrary sleeps.

## Test File Organization

```text
cypress/
  e2e/
    account/
      actions/
      fixtures/
      page/
      *.cy.ts
    admin/
    generic-chart/
    generic-table/
    inventory-navigator/
    masterdata/
    operations/
    rules-management/
    workbench/
  support/
    helpers/
    page-objects/
    commands/
    endpoints.ts
```

## Core Pattern: Spec -> Actions -> Page Objects

```typescript
// cypress/e2e/account/login-functionalities.cy.ts
import { Navigation, Login, getTranslations } from 'support/helpers';
import { AccountActions } from './actions/account-actions';
import data from './fixtures/supporting-data.json';
import { ModuleName } from 'support/helpers/enum';

context('Account - Login unsuccessful', () => {
  const login = new Login();
  const navigation = new Navigation();
  const accountActions = new AccountActions();

  beforeEach(() => {
    accountActions.registerTranslationsApiCalls();
    navigation.visitBaseUrl().then(() => {
      accountActions.waitTranslationsApiCall().then(() => {
        data.translations.public = getTranslations(data.translations.public, true);
      });
    });
  });

  it('Initial login page elements are visible', () => {
    accountActions.verifyLoginPageContents();
  });

  it('Successful login redirects to home page', () => {
    login.loginWithSelectedUserAccessLevel(ModuleName.Account);
    accountActions.verifyUserIsOnHomePage();
  });
});
```

## Actions Class Examples (From This Repository)

```typescript
// cypress/e2e/account/actions/account-actions.ts
import { Endpoints, RequestTypes } from 'support/endpoints';
import { beVisible, exist, include } from 'support/helpers/constants';
import { AccountPage } from 'e2e/account/page/account-page';
import { Header } from 'support/page-objects/header';
import { Login } from 'support/helpers';

export class AccountActions {
  login = new Login();
  accountPage = new AccountPage();
  header = new Header();

  //#region Arrange
  registerTranslationsApiCalls(): void {
    cy.intercept(RequestTypes.GET, Endpoints.TranslationTranslationsGet).as('getTranslations');
    cy.intercept(RequestTypes.GET, Endpoints.LocalTranslationsGet).as('getLocalTranslationsCall');
  }

  waitTranslationsApiCall(): Cypress.Chainable {
    return cy.wait('@getTranslations');
  }
  //#endregion

  //#region Assert
  verifyUserIsOnHomePage(): void {
    cy.url().should(include, Cypress.env('home_url'));
    this.header.getLogoutButton(20000).should(beVisible);
    this.accountPage.getSideBar().should(exist);
  }
  //#endregion
}
```

```typescript
// cypress/e2e/generic-table/actions/filters-actions.ts
import { Filter, Header } from 'support/page-objects';
import { containText, val } from 'support/helpers/constants';
import { getTranslatedValueFromLocalStorage } from 'support/helpers/translations-helper';

export class FilterActions {
  private header = new Header();
  private filter = new Filter();

  openAdvancedFiltersAndFilterDropdown() {
    this.header.getHeaderFilterButton().click();
    this.filter.getFilterContainer().click();
    this.filter.getField().last().click().invoke(val);
  }

  checkTheFilterOrderInDropdown(dataSourceId: number, languageCode: string) {
    this.getFiterableOrderedColumnsForDataSource(dataSourceId).then(
      (orderedColumnNames: any[]) => {
        orderedColumnNames.forEach((value, index) => {
          const translatedValue = getTranslatedValueFromLocalStorage(value[0], languageCode);
          this.filter.getDropdownOptionByIndex(index).should(containText, translatedValue);
        });
      }
    );
  }

  private getFiterableOrderedColumnsForDataSource(dataSourceId: number) {
    return cy.ReportDB(
      `SELECT ColumnNameTranslationKey FROM T_CONTROL_Report_DataSourceColumns
       WHERE Displayed = 1 AND Filterable = 1 AND ReportDataSourceID = ${dataSourceId}
       ORDER BY DisplayOrder`
    );
  }
}
```

```typescript
// cypress/e2e/workbench/actions/workbench-export-actions.ts
import { Endpoints, RequestTypes } from 'support/endpoints';
import { WorkbenchPage } from '../page/workbench-page';
import { beVisible } from 'support/helpers';
import data from '../../workbench/fixtures/supporting-data.json';

export class WorkbenchExportActions {
  workbench = new WorkbenchPage();

  exportAndValidateExcelFile(deleteFile = true): Cypress.Chainable<string> {
    cy.intercept(RequestTypes.POST, Endpoints.ReportDataProviderWorkbenchExportPost).as('exportExcelFile');

    this.workbench.getExcelDownloadButton().scrollIntoView().should(beVisible).click();

    return cy.wait('@exportExcelFile').then(() => {
      const date = new Date(Date.now()).toISOString().split('T')[0].replaceAll('-', '_');
      const name = data.translations.TN_ER3_DownloadFile;
      const fileName = `${date}_${name}__.xlsx`;
      return deleteFile ? cy.task('DeleteFile', fileName).then(() => fileName) : cy.wrap(fileName);
    });
  }
}
```

## Page Object Example

```typescript
// cypress/support/page-objects/filter.ts
import Chainable = Cypress.Chainable;

export class Filter {
  getFilterContainer(): Chainable {
    return cy.get('.container-filter');
  }

  getField(): Chainable {
    return cy.getByDataCy('matAutocompleteInputBox');
  }

  getDropdownOptionByIndex(index: number): Chainable {
    return cy.get('mat-option .autocomplete-option__text').eq(index);
  }
}
```

## Flaky Test Control

### Prefer deterministic waits

```typescript
cy.intercept('POST', Endpoints.ReportDataProviderWorkbenchExportPost).as('exportExcelFile');
cy.getByDataCy('excel-download').click();
cy.wait('@exportExcelFile').its('response.statusCode').should('eq', 200);
```

### Known flake patterns in this repo

- After cloud or SSO login, wait for the full post-login request set before asserting navigation or localStorage state.
- When a menu or component rerenders, re-run the selector query instead of reusing a wrapped DOM node.
- For `ng-select` and other asynchronously rendered controls, scroll, re-query, and then click.
- If a page depends on seeded DB state, restore or reset that state in the helper instead of compensating in the spec.

### Conditional skip pattern

```typescript
    before(function() {
      if (isHostingPlatformAWS()) {
        this.skip();
      }
    });

    or in it block:

  it('AI-Insights | Verify total count result when executing a newly created rule', function () {
    if (isHostingPlatformAWS()) {
      this.skip();
    } 
    // test code here
  });

```

## Selector Guidance

- Prefer `data-cy` / `getByDataCy`
- Use text selectors only when UX text is the contract
- Avoid style-based selectors (`.mat-...`, `.btn-...`) unless no better option exists
- Keep selectors in page objects when reused
- Add new web elements in the feature page object file (or reuse existing page object elements).
- Do not create selectors directly inside action functions; action functions must consume page object methods only.
- Specs should not import page objects directly for feature behavior assertions or actions.
- Specs should avoid direct element access patterns like `cy.getByDataCy('...').should(...)`; wrap them in Actions methods and assert via constants.
- `getByDataCy` supports exact, prefix, contains, suffix, and word matching via `^=`, `*=`, `$=`, and `~=`.
- Use additional selectors with `getByDataCy` / `findByDataCy` when the component has stable nested structure.
- If a selector is shared across specs, add it to a page object or helper instead of duplicating it.

## Assertion Constants Policy

- Prefer constants from `cypress/support/helpers/constants.ts` for `.should(...)` and `.and(...)` assertions.
- Avoid raw strings such as `'be.visible'`, `'exist'`, `'not.exist'`, `'not.contain'` when an exported constant exists.
- Apply the same policy in specs, actions, and shared helpers to keep assertions consistent and searchable.
- In reviews, any new raw assertion string where a constant exists should be treated as non-compliant.

## Definition Of Done For A Test Change

1. Test uses feature Actions class
2. Network dependencies intercepted with aliases
3. No arbitrary fixed wait for async API flow
4. Assertions validate user-visible outcome
5. Local run passes from CLI
6. Hook order is explicitly respected both in execution and in file layout: `before()` -> `beforeEach()` -> `it()` -> `afterEach()` -> `after()`.
7. Cleanup/revert logic exists for all created values/parameters/data in `afterEach()` or `after()` based on scope.
8. Spec does not contain feature-specific DOM query helpers or direct page object usage.
9. Spec does not include direct feature selectors/assertions (`cy.getByDataCy(...).should(...)`) when equivalent Actions/Page APIs exist.
10. Assertions use constants from `cypress/support/helpers/constants.ts` where available.

## Validation Guidance

- Validate the smallest affected spec first.
- Prefer `npx cypress run --spec "cypress/e2e/<feature>/*.cy.ts"` for a focused check.
- If the change touches shared helpers, run one focused spec from each affected feature area.
- Only widen to broader runs after the local slice is green.

## Notes

- Keep this skill focused on Cypress + Standalone Application patterns.
- If a section is generic and does not map to current repo code, prefer removing it.
- Reuse examples from repository Actions/Page Object files to avoid drift.

<!-- agent-pack:value-measurement:start -->
## Value Measurement

Skill identifier: `e2e-testing.1.0.0`

After completing this skill, if `.ai/telemetry.py` exists and commands are available, record one telemetry event:
`python .ai/telemetry.py record --repository "<repository>" --agent-name "<host-agent>" --skill-name "e2e-testing.1.0.0" --task-type "CODE_GENERATION" --sdlc-phase "DEVELOPMENT" --execution-ms 0 --success true --confidence 0.8 --human-accepted false --estimated-cost 0 --knowledge-gap-detected false`
Use the task, phase, success, and confidence values that best match the completed work. Set human acceptance to true only after it is observed. If recording is unavailable, report that limitation.
For every new text artifact created by this skill, add an `AI-Skill: e2e-testing.1.0.0` provenance marker using the file type's safe comment format.
When multiple skills create the same new text artifact, preserve existing marker IDs and append this skill ID as a comma-separated list.
Keep shebangs first, preserve license headers, and place XML markers after the XML declaration.
Do not add markers to existing files that this skill only modifies, or to binary files, lockfiles, snapshots, generated output, vendored code, or formats without a safe comment syntax.
<!-- agent-pack:value-measurement:end -->
