---

# 🏙️ Municipal Services App

*A Gamified Issue Reporting System built with .NET 8.0 ASP.NET Core MVC*

The **Municipal Services App** enables citizens to report municipal service issues (e.g., potholes, sanitation, water outages) while keeping them engaged through **gamification features** such as points, badges, and motivational progress tracking.

---

## 🚀 Features

* 📝 **Report service issues** with location, category, description, and file attachments (images/documents).
* 🎮 **Gamification system** → earn points and unlock badges at milestones.
* 📊 **Dashboard** with progress bar, motivational messages, and quick actions.
* 📂 **Dynamic issues table** with file download support.
* 🔔 **Toast notifications** for submissions and badge achievements.
* 🚧 Placeholder pages for future features: **Events** & **Service Request Status**.

---

## 🛠️ Requirements

* [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
* Visual Studio 2022 / Visual Studio Code
* A modern web browser (Chrome, Edge, Firefox)

---

## ⚙️ Getting Started

### 1️⃣ Clone the Project

```bash
git clone https://github.com/your-repo/MunicipalServicesApp.git
cd MunicipalServicesApp
```

### 2️⃣ Restore Dependencies

```bash
dotnet restore
```

### 3️⃣ Build the Project

```bash
dotnet build
```

### 4️⃣ Run the Application

```bash
dotnet run
```

### 5️⃣ Open in Browser

* [https://localhost:5001](https://localhost:5001)
* [http://localhost:5000](http://localhost:5000)

---

## 📂 Project Structure

```
MunicipalServicesApp/
├─ Controllers/
│   ├─ HomeController.cs
│   ├─ IssuesController.cs
│   ├─ EventsController.cs       (Coming Soon)
│   └─ StatusController.cs       (Coming Soon)
│
├─ Models/
│   ├─ Issue.cs
│   ├─ User.cs
│   ├─ Badge.cs
│   ├─ LinkedList classes (Issue, Badge, BadgeKey)
│
├─ Services/
│   ├─ GamificationService.cs
│   └─ UserService.cs
│
├─ Views/
│   ├─ Home/Index.cshtml         (Dashboard)
│   ├─ Issues/Create.cshtml      (Report Issue)
│   ├─ Issues/Index.cshtml       (View Issues)
│   ├─ Events/Index.cshtml       (Coming Soon)
│   ├─ Status/Index.cshtml       (Coming Soon)
│   └─ Shared/_Layout.cshtml     (Layout + Toasts)
│
├─ wwwroot/
│   ├─ css/site.css
│   └─ uploads/                  (User uploaded files)
│
├─ Program.cs
└─ MunicipalServicesApp.csproj
```

---

## 🧑‍💻 Usage Guide

1. **Dashboard (`/`)**

   * View **points**, progress bar, and quick actions.
   * Preview upcoming features.

2. **Report a New Issue**

   * Enter location, category, and description.
   * Optionally attach an image or document.
   * Files are stored with your name included in the filename.

3. **View All Issues**

   * Browse all submitted reports.
   * Open or download attachments.

4. **Gamification Feedback**

   * Earn **5 points per issue**.
   * Unlock badges at milestones.
   * Receive toast notifications for achievements.

---

## 📌 File Upload Notes

* Files are saved in `/wwwroot/uploads`.
* Filename format:

  ```
  ReporterName_GUID_OriginalFileName
  ```
* If no reporter name →

  ```
  Anonymous_GUID_OriginalFileName
  ```

---

## 🏆 Gamification System

| Milestone       | Badge                  | Requirement               |
| --------------- | ---------------------- | ------------------------- |
| 🥇 First Report | **First Report**       | Submit 1 issue (5 points) |
| 🌟 Contributor  | **Contributor**        | Reach 10 points           |
| 🛡️ Guardian    | **Community Guardian** | Reach 25 points           |

---

## 📷 Example Toast Notifications

* ✅ *Issue submitted. You earned 5 points.*
* 🏅 *New Badge: Contributor!*

---

## 🔎 Research & Sources

For research, **Google Scholar** and **SciSpace** were used to find **peer-reviewed** and **relevant** articles on:

* Gamification in software development
* User engagement strategies in IT systems
* South African innovation in service delivery

Sources were selected for recency, relevance, and peer-review.

---

## 👨‍💻 Author

Developed as part of the **Software Development Portfolio of Evidence (PoE)** for the **PROG7312 module**.

---
