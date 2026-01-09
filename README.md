# Event Management API

This Event Management API is a **.NET Web API** designed to manage events and subscribers within a real-world organisational context.
It was originally created for a charity foundation use case, but is structured in a domain-neutral way to demonstrate scalable backend architecture and business logic.

This backend handles:

* Event management (including soft deletion)
* Subscriber management
* Email notifications
* Notification logging

The project uses **ASP.NET Core**, **Entity Framework Core**, and **SQL Server**.

---

## 🔧 Tech Stack

* ASP.NET Core Web API
* Entity Framework Core
* SQL Server
* SMTP (Gmail or compatible providers)

---

## 📁 Project Structure

```
BlazeTopix_API/
│── Controllers/
│── Data/
│   └── BlazeTopixDbContext.cs
│── Models/
│── Migrations/        (local only – not required for cloning)
│── Program.cs
│── appsettings.json
│── appsettings.Development.json
│── BlazeTopix API.csproj
│── BlazeTopix API.http
```

---

## 🔐 Configuration (IMPORTANT)

### 1️⃣ Update the Database Connection String

Open **`appsettings.json`** and replace the connection string with your own SQL Server details:

```json
"ConnectionStrings": {
  "DefaultConnection": "Server=YOUR_SERVER;Database=BlazeTopixDb;Trusted_Connection=True;TrustServerCertificate=True"
}
```

✔ You may use:

* LocalDB
* SQL Server Express
* Full SQL Server

---

### 2️⃣ Configure Email (SMTP) Settings

In **`appsettings.json`**, update the `EmailSettings` section:

```json
"EmailSettings": {
  "SmtpServer": "smtp.gmail.com",
  "SmtpPort": 587,
  "SenderEmail": "your-email@example.com",
  "SenderName": "BlazeTopix Foundation",
  "SmtpUsername": "your-email@example.com",
  "SmtpPassword": "your-app-password"
}
```

⚠️ **Important for Gmail users**:

* Enable **2-Step Verification** on your Google account
* Generate an **App Password**
* Use the App Password (not your Gmail password)

---

## 🗄️ Database Setup & Migrations

### 1️⃣ Install EF Core Tools (if not installed)

```powershell
dotnet tool install --global dotnet-ef
```

---

### 2️⃣ Add a Migration

From the project root:

```powershell
dotnet ef migrations add InitialCreate
```

---

### 3️⃣ Apply the Migration

```powershell
dotnet ef database update
```

✔ This will:

* Create the database
* Apply tables for Events, Subscribers, and NotificationLogs
* Seed initial event data

---

## ▶️ Running the API

Run the project using:

```powershell
dotnet run
```

Or via **Visual Studio**:

* Select the BlazeTopix API project
* Press **Run (▶)**

The API will be available at:

```
http://localhost:5223
```

(Specific port may vary depending on your launch settings)

---

## 📬 Testing Endpoints

You can test endpoints using:

* Swagger (if enabled)
* Postman
* The included **`BlazeTopix API.http`** file

Example:

```http
GET http://localhost:5223/api/events
```

---

## 🧹 Notes on Security

* **No secrets are committed** to this repository
* Replace all placeholder values before running

---

## 📜 License

This project is provided **for viewing and learning purposes only**.
Unauthorized commercial use, redistribution, or modification is not permitted.

---

## ✨ Author

Backend developed by myself (ZoDesign) using ASP.NET Core API

---

