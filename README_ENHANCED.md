# Shree Saraswati Secondary School Management System – OJT Enhanced Edition

## Added in this edition
- Complete student profile fields: personal, family, guardian, address, citizenship, blood group, emergency contact, transport, scholarship and remarks.
- Demo data for Classes 1–12 with sections A/B.
- Demo teachers, subjects, students, attendance, examinations, results and fee records.
- Student **Marksheet Preview / Print** with total, percentage, grade and pass/fail result.
- **Fee Bill / Payment Receipt Preview / Print** with total, paid and balance.
- **Student Profile Print** with complete person details.
- New **Reports & Printing** menu.
- Existing CRUD, search, login and dashboard modules retained.
- Database migration automatically adds new student columns to an older `school.db`.

## Login
- Username: `admin`
- Password: `admin123`
- Username: `principal`
- Password: `principal123`

## How to run
1. Open `ShreeSaraswatiSSMS.sln` in Visual Studio 2022/2026.
2. Restore NuGet packages.
3. Build the solution.
4. Run the project.
5. The SQLite database `school.db` is created automatically beside the application.
6. Open **Reports & Printing** to preview and print marksheets, fee bills and student profiles.

## Important
The supplied environment did not include the .NET SDK, so a local compile could not be performed here. Please build once in Visual Studio to restore the `Microsoft.Data.Sqlite` package and verify the Windows printer configuration.

## Dashboard Design Update

The main dashboard has been redesigned to follow the supplied Smart School reference layout:

- Blue school branding/sidebar with school logo area
- Dashboard, Profile Manage, Student Information, Attendance, Examination, Calendar, Routine, Library, Reception and reporting navigation
- Top account-training/contact strip
- Current Academic Year 2083 display
- Student, Staff, Support Log and Fee Due summary cards
- Today's Attendance panel
- Logged In Users panel
- Daily Log billing/receipt panel
- Day Book visual chart
- Red active navigation state similar to the reference
- Larger responsive desktop dashboard layout

The project also seeds a larger Nepali-school-style demo dataset (235 students and 29 staff) on a fresh database so the dashboard is populated for demonstration/OJT presentation.


## Latest UI Fix
The main WinForms layout Z-order has been corrected. The left navigation sidebar
no longer overlays the Reports & Printing or other page content. The header,
sidebar and content area now dock correctly without hiding controls.
