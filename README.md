---

# 📘 README.md

````markdown
# Municipal Services App (Gamified Issue Reporting System)

This project is a **.NET 8.0 ASP.NET Core MVC application** that allows citizens to report municipal service issues (e.g., potholes, sanitation, water outages) with **gamification features** such as points, badges, and progress tracking.  
It demonstrates **user engagement strategies** through reporting, media attachment, motivational progress indicators, and toast notifications.

---

## 🚀 Features
- Report service issues with **location, category, description, and file attachment** (images/documents).  
- Earn **points** for each report and unlock **badges** at milestones.  
- View all submitted issues in a **dynamic table** with attachments.  
- **Dashboard** with progress bar, motivational messages, and quick actions.  
- **Toast notifications** for issue submission confirmation and badge achievements.  
- Placeholder pages for **Events** and **Service Request Status** (marked as "Coming Soon").  

---

## 🛠️ Requirements
- [.NET 8.0 SDK](https://dotnet.microsoft.com/download)  
- Visual Studio 2022 or Visual Studio Code  
- A modern web browser (Chrome, Edge, Firefox)  

---

## ⚙️ Compile & Run

1. **Clone or Extract the Project**
   ```bash
   git clone https://github.com/your-repo/MunicipalServicesApp.git
   cd MunicipalServicesApp
````

2. **Restore Dependencies**

   ```bash
   dotnet restore
   ```

3. **Build the Project**

   ```bash
   dotnet build
   ```

4. **Run the Application**

   ```bash
   dotnet run
   ```

5. Open your browser and navigate to:

   ```
   https://localhost:5001
   ```

   or

   ```
   http://localhost:5000
   ```

---

## 📂 Folder Structure

```
MunicipalServicesApp/
 ├─ Controllers/         # Handles routes and logic
 │   ├─ HomeController.cs
 │   ├─ IssuesController.cs
 │   ├─ EventsController.cs (Coming Soon)
 │   └─ StatusController.cs (Coming Soon)
 │
 ├─ Models/              # Core data structures
 │   ├─ Issue.cs
 │   ├─ User.cs
 │   ├─ Badge.cs
 │   ├─ LinkedList classes (Issue, Badge, BadgeKey)
 │
 ├─ Services/            # Business logic services
 │   ├─ GamificationService.cs
 │   └─ UserService.cs
 │
 ├─ Views/               # Razor UI Pages
 │   ├─ Home/Index.cshtml (Dashboard)
 │   ├─ Issues/Create.cshtml (Report Issue)
 │   ├─ Issues/Index.cshtml (View Issues)
 │   ├─ Events/Index.cshtml (Coming Soon)
 │   ├─ Status/Index.cshtml (Coming Soon)
 │   └─ Shared/_Layout.cshtml (Site Layout + Toasts)
 │
 ├─ wwwroot/             # Static files
 │   ├─ css/site.css
 │   └─ uploads/ (User uploaded files)
 │
 ├─ Program.cs           # App startup
 └─ MunicipalServicesApp.csproj
```

---

## 🧑‍💻 Usage

1. Go to **Home Dashboard** (`/`)

   * View your **points**, progress bar, and quick actions.
   * See upcoming features (marked "Coming Soon").

2. Click **Report a New Issue**

   * Fill in details (location, category, description).
   * Optionally **attach an image or document**.
   * Submitted files are saved with your **reporter name included** in the filename.

3. Check **View All Issues**

   * Browse all reports.
   * Open/download attached files.

4. Look out for **toast notifications** confirming issue submission and badge achievements.

---

## 📌 Notes

* Uploaded files are stored in `/wwwroot/uploads` with filenames in the format:

  ```
  ReporterName_GUID_OriginalFileName
  ```

  If no name is provided, the file is saved as:

  ```
  Anonymous_GUID_OriginalFileName
  ```

* Placeholder features (`Events` and `Service Status`) currently display **"Feature Coming Soon"** banners.

---

## 🏆 Gamification (Points & Badges)

* Each reported issue earns **5 points**.
* Badges are awarded at key milestones:

  * **First Report** → after your first submission (5 points).
  * **Contributor** → after earning 10 points.
  * **Community Guardian** → after earning 25 points.

Badges appear as **toast pop-up notifications** when unlocked.

---

## 📷 Example Toast Notifications

* ✅ *Issue submitted. You earned 5 points.*
* 🏅 *New Badge(s): Contributor*

---

## 🔎 Research & Sources

For research, I used **Google Scholar** and **SciSpace** to find peer-reviewed journal articles.
I searched with keywords such as *“gamification in software development,”* *“user engagement strategies IT systems,”* and *“South Africa innovation service delivery.”*
I selected the final sources because they were **recent, peer-reviewed, and directly relevant** to gamification and engagement in IT systems. Other sources were excluded if they were too general, outdated, or not peer-reviewed.

---

## 👨‍💻 Author

Developed as part of a **Software Development Portfolio of Evidence (PoE)** for the **PROG7312 module**.

```
