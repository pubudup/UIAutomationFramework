# UI Automation Framework

This project contains a UI automation framework for https://automationintesting.online/ site. Implemented using **Playwright (.NET)**, follows the **Page Object Model (POM)** design pattern, and implements **BDD with Reqnroll**. Test cases include Smoke Tests, UI validation, Room Reservation and negative scenarios. Test cases are grouped by following tags @smoke, @happy_path, @negative, @ui. This project can be integrated with CI/CD pipelines. Generates HTML test reports under `TestResults/`



---

## **Test Coverage**

The following features are automated:

| Feature           | Description                                                                                               |
|-------------------|-----------------------------------------------------------------------------------------------------------|
| **Reservation**   | Verifies user can successfully reserve a room                                                             |
| **Contact**       | Validates user can successfully submit contact form <br/> Validates relevant error messages are displayed |
| **Navigation**    | Verifies user can successfully navigate the site using header links                                       |
| **UI Validation** | Verifies key elements are present in the UI                                                               |
| **Admin**         | Verifies admin page displays login elements                                                               |

---

## **Test Tags**

You can selectively execute tests using these tags:

| Tag            | Scope                       |
|----------------|-----------------------------|
| `@happy_path`  | Verifies booking happy path |
| `@smoke`       | Tests key user flows        |
| `@negative`    | Verifies negative scenarios |
| `@ui`          | General UI behavior         |

---

## **Build Instructions**

To build the project:

```bash
dotnet build
```

To run tests, execute the following command by replacing provided variables (CI/CD friendly). Test report will be created at TestResults directory:
```bash
dotnet test \
  --filter "TestCategory=[TAG]" \
  --logger "html;LogFileName=PlaywrightReport.html" \
  -- \
  Playwright.BrowserName=[BROWSER] \
  Playwright.LaunchOptions.Headless=true \
  Playwright.LaunchOptions.Channel=[CHANNEL]
open TestResults/PlaywrightReport.html 
```
| **[BROWSER]** | **[CHANNEL]** |
|---------------|---------------|
| `chromium`    | `chrome`      |
| `chromium`    | *(default)*   |
| `firefox`     | `firefox`     |
| `webkit`      | `webkit`      |


[TAG]: happy_path, smoke, negative, ui
