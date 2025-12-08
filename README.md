# SoftSmart UI Test Automation – Selenium & C#

This repository contains automated UI tests for the SoftSmartAI web application, developed using  
**C#**, **.NET 8**, **Selenium WebDriver**, and **xUnit**.

The test suite currently validates:

- The login functionality  
- User interactions with Quasar-based UI components  
- Correct navigation after successful authentication  
- Overall stability of critical user flows  

This project demonstrates professional automated UI testing practices suitable for real-world quality assurance and verification engineering environments.

---

## 🔧 Technologies Used

- .NET 8
- C#
- Selenium WebDriver
- xUnit Test Framework
- Chrome & ChromeDriver
- (Optional) Page Object Model (POM) Architecture

---

## 🚀 How to Run the Tests

1. Clone the repository:

git clone https://github.com/YOUR-USERNAME/SoftSmart-UiTests.git

markdown
Copy code

2. Restore dependencies:

dotnet restore

markdown
Copy code

3. Execute tests:

dotnet test

yaml
Copy code

The tests launch a Chrome instance, interact with the login UI, and validate expected behavior.

---

## 📂 Project Structure

SoftSmart.UiTests/
├── Tests/
│ ├── LoginTests.cs
│ └── SeleniumTestBase.cs
├── Pages/ (optional for Page Object Model)
└── README.md

yaml
Copy code

- **Tests/**  
  Contains all test cases.  
- **SeleniumTestBase.cs**  
  Manages WebDriver setup and teardown.  
- **Pages/**  
  (Optional) Page Object classes for scalable test automation.

---

## 🧪 Example: Login Test Flow

The login test performs the following steps:

1. Navigates to the login page  
2. Locates and fills in username and password fields  
3. Clicks the LOGIN button  
4. Waits for navigation away from `/login`  
5. Confirms that the login succeeded

This ensures the authentication flow works as expected from an end-user perspective.

---

## 🎯 Purpose of This Project

This project was created to demonstrate:

- Practical experience with UI automation  
- Familiarity with Selenium and browser drivers  
- Ability to test modern component-based UIs (Vue/Quasar)  
- Use of .NET and C# for test automation  
- Skills relevant for Verification Engineer / Test Automation Engineer roles  

---

