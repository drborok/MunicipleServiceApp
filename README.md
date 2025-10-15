# 🏙️ Municipal Services App

*A Gamified Issue Reporting System built with .NET 8.0 ASP.NET Core MVC*

The **Municipal Services App** empowers citizens to report municipal issues such as potholes, sanitation concerns, and power or water outages.
It integrates **gamification**, **community updates**, and **recommendations** to encourage consistent participation and civic engagement.

---

## 🚀 Features

* 📝 **Report service issues** with category, description, and optional image/document uploads.
* 🎮 **Gamification system** — earn points and unlock badges at milestones.
* 📊 **Dashboard** with progress tracking, motivational messages, and quick actions.
* 🔔 **Toast notifications** for successful submissions and badge achievements.
* 📅 **Local Events & Announcements** — view, filter, and sort upcoming municipal activities.
* 💡 **Recommendation system** suggesting relevant community events.
* 🚧 Placeholder for **Service Request Status** and **Community Leaderboard** (coming soon).

---

## 🛠️ Requirements

* [.NET 8.0 SDK](https://dotnet.microsoft.com/download)
* Visual Studio 2022 or VS Code
* A modern browser (Chrome, Edge, Firefox)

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
│   ├─ EventsController.cs       → Local events listing, filtering & recommendations
│   └─ StatusController.cs       → Placeholder (Coming Soon)
│
├─ Models/
│   ├─ Issue.cs
│   ├─ User.cs
│   ├─ Badge.cs
│   ├─ Event.cs
│   └─ LinkedList classes (IssueNode, BadgeNode, BadgeKey)
│
├─ Services/
│   ├─ GamificationService.cs    → Handles points, badges, and progress
│   └─ UserService.cs            → Mock user data and tracking
│
├─ Views/
│   ├─ Home/Index.cshtml         → Dashboard & progress view
│   ├─ Issues/Create.cshtml      → Report new issue
│   ├─ Issues/Index.cshtml       → View all reported issues
│   ├─ Events/Index.cshtml       → Local events & announcements
│   ├─ Status/Index.cshtml       → Coming soon
│   └─ Shared/_Layout.cshtml     → Navbar, footer, global styling
│
├─ wwwroot/
│   ├─ css/site.css              → Global visual theme
│   ├─ images/                   → Branding & illustration assets
│   └─ uploads/                  → User-uploaded files
│
├─ Program.cs
└─ MunicipalServicesApp.csproj
```

---

## 🧭 Usage Guide

### 🏠 Home Dashboard

* View points, badges, and progress toward your next milestone.
* Access **quick actions** to report or view issues.
* Stay informed with community events and “Coming Soon” features.

### 🧾 Report a New Issue

* Fill in location, category, and description.
* Optionally attach an image or document (.png, .jpg, .pdf etc.).
* Toast notification confirms success and adds 5 points.

### 🗂️ View All Issues

* Browse submitted issues with attachments and descriptions.
* Downloads available directly from the table.

### 🏅 Gamification System

| Milestone       | Badge                  | Requirement               |
| --------------- | ---------------------- | ------------------------- |
| 🥇 First Report | **First Report**       | Submit 1 issue (5 points) |
| 🌟 Contributor  | **Contributor**        | Reach 10 points           |
| 🛡️ Guardian    | **Community Guardian** | Reach 25 points           |

Toast notifications appear when badges are unlocked.

### 📅 Local Events & Announcements

* Filter events by category and date.
* Sort by name or date.
* View helpful recommendations based on community activity.
* Designed to keep citizens informed and engaged in local initiatives.

---

## 📦 File Upload Notes

All uploaded files are stored under `/wwwroot/uploads`
**Filename pattern:**

```
ReporterName_GUID_OriginalFileName
```

If no reporter name is provided:

```
Anonymous_GUID_OriginalFileName
```

---

## 📷 Example Toast Notifications

| Type      | Message                                               |
| --------- | ----------------------------------------------------- |
| ✅ Success | *Your issue has been submitted. You earned 5 points!* |
| 🏅 Badge  | *New Badge Unlocked: Contributor!*                    |
| 🔔 Events | *New local event added in your community.*            |

---

## 🔎 Research & Sources

Research was conducted using **Google Scholar** and **SciSpace** to find peer-reviewed articles on:

* Gamification in software design
* Community participation and user engagement
* Digital innovation in South African municipal services

These sources were chosen for their academic reliability, recency, and direct relevance to user motivation and digital governance.

---

## 👨‍💻 Author

Developed as part of the **Software Development Portfolio of Evidence (PoE)**
for the **PROG7312 module**, focusing on data structures, UI enhancement, and citizen engagement through gamified interaction.

