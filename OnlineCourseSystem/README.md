# IT Online Course Selling Management System — Team Handoff Guide

This document explains what the project does, how it's built, and how each of you can pull it down and run it on your own computer to test it yourselves.

---

## 1. What the project is

A C# Windows Forms desktop app for an admin to manage an online IT course business: courses, categories, students, instructors, enrollments, and payments — all stored in a SQL Server database.

**Two roles sign in: Admin and Student.** The login screen checks the account's role and opens either the Admin dashboard or the Student portal. Instructors exist as data records the Admin manages; they do not sign in. Payment in the student portal is simulated (no real payment gateway).

---

## 2. What's done vs. what's left

| Feature | Status |
|---|---|
| Database (7 tables, sample data, SQL Server) | ✅ Done |
| Login (Admin) | ✅ Done |
| Dashboard (menu to every form) | ✅ Done |
| Course management (insert, update, delete, search) | ✅ Done |
| Category management (insert, update, delete, search) | ✅ Done |
| Enrollment + Payment management (insert, update, delete, search) | ✅ Done |
| Student / Instructor management (Admin side) | ✅ Done |
| Student portal (browse/search, purchase, my courses, lessons) | ✅ Done |
| UML class diagram | 🟡 Mostly done, small cleanup left |
| **Book (Word/PDF)** | 🔲 **Assigned to teammates** |
| **Slides (PowerPoint/PDF)** | 🔲 **Assigned to teammates** |
| project.zip packaging | 🔲 Last step, once everything above is done |

---

## 3. Where the OOP concepts are (for the book and slides)

- **Abstraction:** `User` is an abstract class with an abstract `GetRole()` method.
- **Inheritance:** `Student`, `Instructor`, and `Admin` all extend `User`.
- **Polymorphism:** each subclass overrides `GetRole()` differently, and the login screen uses it to decide which screen to open (Admin dashboard or Student portal).
- **Encapsulation:** `Course.Price` is a private field behind a property that rejects negative values.
- **Interfaces:** `IRepository<T>` is implemented by `CourseRepository` and `CategoryRepository`, showing the same contract reused across different entities.
- **Composition/Association:** `Enrollment` and `Payment` are a 1-to-1 pair (an enrollment isn't valid without its payment); `Course` has many `Lesson`s.

The UML diagram (in the project files) shows all of this visually — that diagram plus this list is most of what the book's "OOP section" needs.

---

## 4. Project structure

```
OnlineCourseSystem/
├── Models/       → Plain classes matching the UML (User, Student, Course, Enrollment...)
├── Data/         → Everything that talks to SQL Server (one *Repository.cs per entity)
├── Forms/        → Every screen (frmLogin, frmMain, frmCourse, frmCategory, frmEnrollment, frmPerson, frmStudentPortal)
├── Program.cs    → App entry point, starts at the Login screen
```

Each entity (Course, Category, Enrollment) follows the exact same pattern: a Model class, a Repository class with GetAll/Search/Add/Update/Delete, and a Form with the same layout (navy header, form on the left, search + grid on the right). If you're adding the Student/Instructor form, copying `frmCategory` is the fastest starting point.

---

## 5. How to get the project running on your own computer

### Step 1 — Install what you need
- **Visual Studio** with the ".NET desktop development" workload
- **SQL Server Express** (free) — any recent version
- **SQL Server Management Studio (SSMS)**

### Step 2 — Get the code
Ask [whoever is holding the repo] for one of these:
- A GitHub link to clone, **or**
- A zipped copy of the whole `OnlineCourseSystem` folder

### Step 3 — Set up the database
1. Open SSMS, connect to your local SQL Server (server name is usually `.` or `.\SQLEXPRESS`).
2. Open `OnlineCourseDB.sql` (included in the project) and press **F5** to run it.
3. Confirm it finishes with a row-count check showing `10, 6, 10, 17, 12, 12, 6`.

### Step 4 — Point the app at YOUR SQL Server
Open `Data/DbHelper.cs` and change the server name to match your own machine:
```csharp
private const string ConnectionString =
    "Server=YOUR_SERVER_NAME;Database=OnlineCourseDB;Trusted_Connection=True;";
```
Find your server name from the SSMS connection window you used in Step 3 — it's whatever you typed into "Server name" there.

### Step 5 — Run it
Open the `.sln` file in Visual Studio, press **F5**.

**Test logins:**
- Admin: `admin01` / `admin123`
- Student: `student01` / `student123` (also student02 ... student06, same password pattern)

### Step 6 — Try everything
- Add / edit / delete / search a course
- Add / edit / delete / search a category
- Add an enrollment (pick a student + course, confirm the price auto-fills), then edit its status, then delete it
- Click **Back** on each form to confirm it returns to the dashboard
- Click **Logout** (it returns to the login screen)
- Sign in as a student: browse and search courses, purchase one, open **My Courses**, click the course to see its lessons. Try purchasing the same course twice — it should be rejected.

If something doesn't connect, it's almost always the server name in `DbHelper.cs` — double check it matches your own SSMS connection.

---

## 6. Sharing the project — recommended method

**Best option: Git + GitHub.** One person (whoever has the current working copy) does this once:
1. In Visual Studio: **Git Changes** → **Create Git Repository** → choose GitHub, sign in, create a repo (can be private).
2. Commit everything, push.
3. Share the repo link with the other 3.

Everyone else then:
1. Installs **Git** if they don't have it.
2. In Visual Studio: **File → Clone Repository**, paste the link.
3. Follows Steps 3–6 above (each person still needs their own local SQL Server, since the database isn't hosted anywhere shared).

**Simpler fallback: zip file.** Right-click the project folder → Send to → Compressed folder, send via Telegram/Google Drive. Downside: no shared history, and merging changes back together is manual (copy-paste), so this only works well if only one person edits code at a time.

Given the timeline, **Git is worth the 10 minutes of setup** — it avoids the exact kind of "I lost my code" and "which version is newest" problems that came up earlier in this project.

---

## 7. Questions your teammates will likely ask

**"Why can't instructors log in?"**
Scope decision to fit the deadline. Instructors exist as real classes and database records the Admin manages; only their own portal was skipped. Payment is also simulated. Mention both in the book's conclusion as deliberate choices and future extensions, not gaps.

**"Why do some IDs have gaps (like Course 11 missing)?"**
Normal — IDs are never reused once referenced by another table (Enrollments, Payments), since reusing them risks pointing old records at the wrong thing. This is standard practice in real databases.

**"What do I do for the demo if I forget how a form works?"**
Every form works the same way: fill in the fields on the left, click Add/Update/Delete, use the search box + grid on the right, click Back to return to the dashboard.