# 🏙️ Municipal Services App

### Developed by: **[Mud-dath-thir Daniels]**

*A Gamified Issue Reporting System built with .NET 8.0 ASP.NET Core MVC*

The **Municipal Services App** empowers citizens to report municipal issues such as potholes, sanitation concerns, and power or water outages. It integrates **gamification**, **community updates**, and **recommendations** to encourage consistent participation and civic engagement.

---

## 🚀 Features

* 📝 **Report service issues** with category, description, and optional image/document uploads.
* 🎮 **Gamification system** — earn points and unlock badges at milestones.
* 📊 **Dashboard** with progress tracking, motivational messages, and quick actions.
* 💬 **Separate Service Requests** and **Issue Reports** — users can now log a service request independently.
* 🔔 **Toast notifications** for successful submissions, badge achievements, and service updates.
* 📅 **Local Events & Announcements** — view, filter, and sort upcoming municipal activities.
* 💡 **Recommendation system** suggesting relevant community events.
* 🧩 **Service Status Tracking** — monitor progress of submitted service requests.
* 📢 **Improved UI consistency** across all pages with enhanced layouts and interactivity.

---

## 🧾 Change Log (Part 1 → Part 3)

### 🧩 **Part 1: Foundation (Core Functionalities)**

* Implemented MVC structure with controllers, models, and views.
* Created issue reporting system with data validation and file upload handling.
* Developed gamification system with linked list badge tracking.
* Added user model and badge unlock logic.

### 🎨 **Part 2: UI & Styling Enhancements**

* Implemented modern and consistent UI using Bootstrap 5.
* Added a visually appealing dashboard with emoji-based sections.
* Improved navigation bar, layout responsiveness, and color scheme.
* Introduced toast notifications for better user feedback.

### ⚙️ **Part 3: Functional Extensions & Architecture Improvements**

* Added **Service Request System** — users can log service requests separately from issue reports.
* Implemented **Service Status Tracking** (using Queue structure for status flow).
* Improved **Home Dashboard** quick actions to include Service Status.
* Added **Recommendation Logic** for Events.
* Extended **Event Filtering & Sorting** with enhanced UI (no tag helper errors).
* Included **Nodes and Queues** implementation for managing requests and events.
* Updated documentation, including an **Implementation Report** and **Technology Report**.

---

## 🧠 Implementation Overview (Part 3)

This phase focused on backend logic expansion and refined UI design.

### **Service Requests and Queues**

A new `ServiceRequest` class and `RequestQueue` structure were introduced to manage request progression using a queue system.

> Example: *I used a Queue to manage service requests because each request follows a first-in, first-out (FIFO) order, mirroring real-world municipal workflows.*

### **Gamification Using Linked Lists**

The linked list continues to manage badges and milestones efficiently.

> Example: *I used Linked Lists to handle badge progression because they allow dynamic insertion and easy traversal for user achievements.*

### **Event Recommendations and Filtering**

Recommendation logic dynamically filters upcoming events based on user interests and community categories.

> Example: *I used conditional filtering and LINQ queries for event recommendations to provide personalized experiences without adding heavy computation.*

### **UI & Dashboard Improvements**

All major views were refined to match the app’s visual theme with added accessibility and feedback cues.

> Example: *I redesigned the dashboard using Bootstrap cards and progress bars to provide users with clear progress visualization.*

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
│   ├─ ServiceStatusController.cs → Track service request progress
│   └─ ServiceRequestsController.cs → Log and manage service requests
│
├─ Models/
│   ├─ Issue.cs
│   ├─ User.cs
│   ├─ Badge.cs
│   ├─ Event.cs
│   ├─ ServiceRequest.cs
│   ├─ RequestNode.cs / RequestQueue.cs
│   └─ LinkedList classes (IssueNode, BadgeNode, BadgeKey)
│
├─ Services/
│   ├─ GamificationService.cs    → Handles points, badges, and progress
│   ├─ UserService.cs            → Mock user data and tracking
│   └─ EventService.cs           → Recommendations and event filtering
│
├─ Views/
│   ├─ Home/Index.cshtml         → Dashboard & progress view
│   ├─ Issues/Create.cshtml      → Report new issue
│   ├─ Issues/Index.cshtml       → View all reported issues
│   ├─ Events/Index.cshtml       → Local events & announcements
│   ├─ ServiceRequests/Create.cshtml → Submit service requests
│   ├─ ServiceStatus/Index.cshtml → Track request progress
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

* View points, badges, and progress.
* Access **Quick Actions** for Service Requests, Issue Reporting, and Event Viewing.

### 🧾 Report a New Issue

* Fill in location, category, and description.
* Upload an image or document (e.g., .png, .jpg, .pdf).

### 🧰 Log a Service Request

* Create a new request for municipal services.
* View its queue-based progress from submission → queued → in progress → resolved.

### 🏅 Gamification System

* Earn points and badges for activity.
* Track milestones via a linked list.

### 📅 Local Events & Announcements

* Filter and sort community events.
* Receive recommendations based on engagement patterns.

---


## 👨‍💻 Author

Developed by **[Mud-dath-thir Daniels]**
For the **PROG7312** module
Part of the **Software Development Portfolio of Evidence (PoE)** — 2025.
