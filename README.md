TourEase - Client Spot Management System (Master-Detail CRUD)
TourEase is a robust web application built with ASP.NET MVC 5 that demonstrates a comprehensive Master-Detail Relationship. This project allows users to manage clients and their preferred travel destinations (spots) seamlessly within a single interface, following the Entity Framework Code-First approach.

🚀 Key Features
Master-Detail CRUD: Create, Read, Update, and Delete client records (Master) along with multiple travel spots (Details) in a single transaction.

Dynamic Spot Selection: Users can dynamically add or remove as many spots as needed using an interactive UI.

Advanced Image Processing: Integrated profile picture upload and display functionality for each client.

AJAX Integration: Provides a smooth user experience by handling data submissions and rendering Partial Views without full page refreshes.

Robust Data Annotations: Implements server-side and client-side validation using Data Annotations to ensure data integrity.

🛠 Technology Stack
Backend: ASP.NET MVC 5 (C#)

ORM: Entity Framework 6 (Code-First)

Database: Microsoft SQL Server

Frontend: HTML5, CSS3, Bootstrap 4/5, jQuery & AJAX

Architecture: ViewModel Pattern & Partial Views for modular UI.

📸 Workflow & Functionality
Spot Management: Pre-define travel destinations or spots in the system.

Client Enrollment: Input client details including Name, Age, Marital Status, and Profile Picture.

Dynamic Assignment: Select multiple spots from the available list for each client.

Real-time Updates: Add/Remove rows on the fly and view saved data instantly via AJAX-powered partial views.

📂 Data Types Implemented
The system efficiently handles various data formats:

Text: String data for Client Names and Spot Descriptions.

Number: Numeric validation for Age.

Boolean: Logic handling for Marital Status (Yes/No).

Date: Optimized storage for Registration/Travel dates.

Image: Binary/Path storage for Profile Pictures.

Relational Data: Complex One-to-Many relationships between Clients and Spots.

⚙️ Setup & Installation
Follow these steps to get the project running locally:

Clone the Repository:

Bash
git clone https://github.com/Rion-bhuiyan/Client-Spot-Management-System.git
Open in Visual Studio: Locate the .sln file and open it.

Configure Database: Update the connectionString in the Web.config file to point to your local SQL Server instance.

Run Migrations:

Open the Package Manager Console.

Run the following command to create the database:

PowerShell
Update-Database
Launch Project: Press F5 or click the Start button in Visual Studio.
