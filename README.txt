Claims Management and Coordination System (CMCS)

 Project Overview
The Claims Management and Coordination System (CMCS) is a web-based ASP.NET Core MVC application designed to manage users, lecturers, and claims. The system allows coordinators to manage lecturer information and their claims in an organized manner.

This project is front-end focused and built with Models, Views, and Controllers (MVC) using in-memory data for demonstration.



Features
- Manage Users (Create, Read, Update, Delete).
- Manage Lecturers (linked to Users).
- Manage Claims submitted by lecturers.
- Navigation between Users, Lecturers, and Claims.
- Beautiful, responsive UI styled with CSS.
- Functional filtering (e.g., view claims by `userId`).



Technologies Used
- ASP.NET Core MVC
- C#
- Razor Views
- CSS3 (custom design)
- In-memory storage (no db yet)

How to Run
1. Clone the repository or download the project files.
2. Open the solution in Visual Studio.
3. Run the project (`Ctrl + F5`).
4. Navigate to the following routes:
   - /User > Manage Users
   - /Lecturer > Manage Lecturers
   - /Claim > Manage Claims



 Example Usage
- Create a User and assign them as a Lecturer.
- Add a Claim linked to that Lecturer.
- Use filtering to view claims for a specific lecturer (/Claim?userId=1).



Author(tirisano)
Developed as part of an academic assignment on ASP.NET Core MVC, UML, and Project Planning.
