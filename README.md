 
<div align="center">

# 🏡 STAYORA

### Accommodation Discovery & Reservation Platform

**Discover places. Experience stays. Travel smarter.**

A full-stack accommodation platform built with ASP.NET Core MVC and MongoDB, featuring reservation management, AI-powered insights, and an intuitive administrative dashboard.

<br/>

[![.NET](https://img.shields.io/badge/.NET-9.0-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://dotnet.microsoft.com/)
[![ASP.NET Core](https://img.shields.io/badge/ASP.NET_Core-MVC-512BD4?style=for-the-badge&logo=dotnet&logoColor=white)](https://learn.microsoft.com/aspnet/core)
[![C#](https://img.shields.io/badge/C%23-Backend-239120?style=for-the-badge&logo=csharp&logoColor=white)](https://learn.microsoft.com/dotnet/csharp/)
[![MongoDB](https://img.shields.io/badge/MongoDB-Database-47A248?style=for-the-badge&logo=mongodb&logoColor=white)](https://www.mongodb.com/)
[![OpenAI](https://img.shields.io/badge/OpenAI-AI_Integration-412991?style=for-the-badge&logo=openai&logoColor=white)](https://openai.com/)

<br/>

[Features](#-key-features) • [Screenshots](#-screenshots) • [Technology Stack](#-technology-stack) • [Architecture](#-application-workflow) • [Installation](#-getting-started)

</div>

---

## 📌 About Stayora

**Stayora** is a full-stack accommodation discovery and reservation platform developed to provide a seamless experience for both visitors and administrators.

Inspired by modern accommodation platforms, Stayora brings together property discovery, availability-based search, reservation workflows, guest reviews, and administrative operations in one application.

Visitors can explore accommodation options, filter listings according to their preferences, inspect property details, and submit reservation requests without creating a customer account.

On the administrative side, authorized administrators can manage accommodation listings, reservations, users, locations, categories, amenities, and reviews through a centralized dashboard.

The platform also integrates AI-powered capabilities to make travel recommendations more accessible and transform guest feedback into useful insights.

<div align="center">

| 🌍 Visitor Experience | ⚙️ Administration | 🤖 AI Integration |
|:---:|:---:|:---:|
| Discover and explore stays | Manage platform operations | Analyze reviews and recommend places |
| Search by preferences and dates | Control reservation workflows | Generate intelligent insights |

</div>

## ✨ Key Features

<table>
<tr>
<td width="50%" valign="top">

### 🌍 Visitor Experience

- Accommodation discovery and exploration
- Advanced filtering and sorting
- Pagination for property listings
- Date-based availability scenarios
- Detailed accommodation pages
- Property image galleries
- Interactive location maps
- Guest review presentation
- Turkish, English and German localization

</td>
<td width="50%" valign="top">

### 🏢 Administration Panel

- Centralized admin dashboard
- Reservation list and calendar
- Reservation status management
- Accommodation CRUD operations
- Multiple property image management
- Featured accommodation management
- City and district management
- District reporting
- Category and amenity management
- Application user management
- Review moderation

</td>
</tr>
<tr>
<td width="50%" valign="top">

### 🤖 AI-Powered Capabilities

- AI-powered travel assistant
- Weather information integration
- Location-based recommendations
- Automated review sentiment analysis
- Aspect-based review evaluation
- Review summaries
- Review language detection
- Analysis status tracking

</td>
<td width="50%" valign="top">

### 📧 Reservation & Communication

- Email-based visitor reservations
- Reservation approval notifications
- Localized email communication
- Automated review invitations
- Unique invitation tokens
- Seven-day invitation expiration
- Single-use review submission links
- Secure token validation

</td>
</tr>
</table>

---

# 📸 Screenshots

The following screenshots demonstrate the visitor-facing application and the administrative management interface.

> **Note:** Place the screenshots in the root-level `screenshots` folder using the filenames shown below.

## 🌍 Visitor Interface

### Home Page

The landing page introduces Stayora and provides visitors with an entry point to discover accommodation options.

<div align="center">
<img width="1904" height="959" alt="Home-Index-1" src="https://github.com/user-attachments/assets/c0b621f7-790e-496b-a370-895fa5cc71fc" />
<img width="1905" height="959" alt="Home-Index-2" src="https://github.com/user-attachments/assets/97e2996c-a455-4b59-91a4-3e8586bfabb5" />
<img width="1901" height="961" alt="Home-Index-3" src="https://github.com/user-attachments/assets/5d061adf-ecc8-4913-a5cd-8a1454f8b2eb" />
<img width="1906" height="962" alt="Home-Index-4" src="https://github.com/user-attachments/assets/3e52687f-8048-4675-9454-0951e1e695ad" />
<img width="1905" height="959" alt="Home-Index-5" src="https://github.com/user-attachments/assets/6d820df1-16e5-41d9-9a6b-2c8e1414d697" />
<img width="1906" height="961" alt="Home-Index-6" src="https://github.com/user-attachments/assets/a6a3cc01-5136-49d0-9b9e-21598db7f47d" />
<img width="1905" height="962" alt="Home-Index-7" src="https://github.com/user-attachments/assets/40caefcc-f3e6-49c2-9b93-95050f64aa7e" />


  <br/>
  <sub><b>Home – Index</b></sub>
</div>

### Explore Accommodations

Browse available properties with filtering, sorting, pagination, and date-based availability scenarios.

<div align="center">
  <img width="1905" height="959" alt="Explore-Index-1" src="https://github.com/user-attachments/assets/c3b6f902-030d-48c8-9222-bce0466c2e83" />
  <br/>
  <sub><b>Explore – Index</b></sub>
</div>

### Accommodation Details

Explore accommodation information, property images, location details, and guest reviews.

<div align="center">
  <img width="1904" height="959" alt="Explore-Detail-1" src="https://github.com/user-attachments/assets/e818bc4c-62d5-4684-b492-666362ffc915" />
<img width="1906" height="961" alt="Explore-Detail-2" src="https://github.com/user-attachments/assets/14b7132a-35cd-498e-a900-7d07287ab31f" />
<img width="1905" height="961" alt="Explore-Detail-3" src="https://github.com/user-attachments/assets/0c24a6a8-77fc-4387-b90c-b8506f60c79f" />
<img width="1905" height="960" alt="Explore-Detail-4" src="https://github.com/user-attachments/assets/226f5a43-c974-43df-a42c-baa1a8856a54" />

  <br/>
  <sub><b>Explore – Detail</b></sub>
</div>

---

## ⚙️ Administration Interface

A centralized management experience for controlling the main operations of the Stayora platform.

🔐 Authentication & Dashboard

### Admin Login

<p align="center">
<img width="1919" height="961" alt="Admin-AdminAuth-Login-1" src="https://github.com/user-attachments/assets/297b6e4f-567f-4210-b018-221509d578b9" />
</p>

### Admin Dashboard

<p align="center">
<img width="1906" height="960" alt="Admin-Dashboard-1" src="https://github.com/user-attachments/assets/3bc51a07-8f76-45d4-b74c-ae8b0034900a" />
</p>

<br/>
📅 Reservation Management
<br/>

### Reservation Calendar

<p align="center">
<img width="1904" height="961" alt="Admin-Reservation-ReservationCalendar-1" src="https://github.com/user-attachments/assets/fe4489d6-56d9-47ff-be79-cee02dfee5b6" />
</p>

### Reservation List

<p align="center">
<img width="1906" height="961" alt="Admin-Reservation-ReservationList-1" src="https://github.com/user-attachments/assets/2a64ae79-6b88-4989-bacf-2eb81e62683d" />
<img width="1903" height="961" alt="Admin-Reservation-ReservationList-2" src="https://github.com/user-attachments/assets/a759fc73-7851-41e7-bee0-e39044eb41ee" />
</p>

<br/>
⭐ Review Management & AI Analysis
<br/>

### Review List

<p align="center">
<img width="1906" height="956" alt="Admin-Review-ReviewList-1" src="https://github.com/user-attachments/assets/7a61e832-3489-43e6-a931-16bd8eda3c3a" />
<img width="1905" height="962" alt="Admin-Review-ReviewList-2" src="https://github.com/user-attachments/assets/1f052838-0fc9-4f8f-ac80-f2975a7c831b" />
<img width="1903" height="957" alt="Admin-Review-ReviewList-3" src="https://github.com/user-attachments/assets/0f903feb-04f2-414f-be60-cf2aef386f84" />
</p>

<br/>
🏠 Accommodation Management
<br/>

### House List

<p align="center">
<img width="1904" height="960" alt="Admin-House-HouseList-1" src="https://github.com/user-attachments/assets/ca81ba1b-82c2-4d3d-bb55-92061c5dec9f" />
</p>

### Create House

<p align="center">
<img width="1903" height="959" alt="Admin-House-CreateHouse-1" src="https://github.com/user-attachments/assets/e5301e6b-192e-43c8-834e-c739d50d7e87" />
<img width="1903" height="960" alt="Admin-House-CreateHouse-2" src="https://github.com/user-attachments/assets/0a529c99-42ae-442c-9e8b-b8bd7aa63c9c" />
<img width="1905" height="959" alt="Admin-House-CreateHouse-3" src="https://github.com/user-attachments/assets/33219f41-8d7f-4d7d-b91b-270741f28e54" />
<img width="1905" height="960" alt="Admin-House-CreateHouse-4" src="https://github.com/user-attachments/assets/904b0e0c-3f89-4ba0-9a6b-15bc065bbc92" />
</p>

### Featured Houses

<p align="center">
<img width="1906" height="959" alt="Admin-House-FeaturedHouseList-1" src="https://github.com/user-attachments/assets/6f1953cb-9e32-43ff-b480-e3d8de1e193d" />
</p>

<br/>
📍 City & District Management
<br/>

### District List

<p align="center">
<img width="1904" height="960" alt="Admin-District-DiscrictList-1" src="https://github.com/user-attachments/assets/6967190a-0d49-4725-bf1b-2f8a10fe2327" />
<img width="1904" height="960" alt="Admin-District-DiscrictList-2" src="https://github.com/user-attachments/assets/551f679f-27e2-4b67-9ed2-5cbcdcf0052e" />
<img width="1906" height="959" alt="Admin-District-DiscrictList-3" src="https://github.com/user-attachments/assets/16153d9d-43a0-427d-9eb4-3fe356f5ee70" />
</p>

### District Reports

<p align="center">
<img width="1918" height="959" alt="Admin-District-DiscrictRepost-1" src="https://github.com/user-attachments/assets/ac58d9e1-b684-40dc-aad8-c8fd9b348ce5" />
</p>

### Create City

<p align="center">
<img width="1906" height="961" alt="Admin-City-CreateCity-1" src="https://github.com/user-attachments/assets/4f7fb303-9776-49a1-be26-bc808f4ac8b3" />
</p>

<br/>
🗂️ Category & Amenity Management
<br/>

### Category List

<p align="center">
<img width="1919" height="960" alt="Admin-Category-CategoryList-1" src="https://github.com/user-attachments/assets/a1fa10f8-f1f4-4590-bae6-ae0bb66c2981" />
</p>

### Create Category

<p align="center">
<img width="1904" height="962" alt="Admin-Category-CreateCategory-1" src="https://github.com/user-attachments/assets/fa046dad-20d9-4fcf-b8ab-731e5b55de49" />
</p>

### Amenity List

<p align="center">
<img width="1905" height="958" alt="Admin-Amentiy-AmentiyList-1" src="https://github.com/user-attachments/assets/9aebadb5-628c-4971-93fb-9e7db6e8b19b" />
</p>

<br/>
👥 Application User Management
<br/>

### Application User List

<p align="center">
<img width="1904" height="959" alt="Admin-AppUser-AppUserList-1" src="https://github.com/user-attachments/assets/53be05ff-dc9d-41f5-9fc4-dc07ce9eedec" />
<img width="1919" height="957" alt="Admin-AppUser-AppUserList-2" src="https://github.com/user-attachments/assets/fbd7288f-da45-4943-bf94-2c608c9730e5" />
</p>


---

# 🤖 AI-Powered Integrations

Stayora incorporates AI technologies into both the visitor experience and administrative operations.

## 🧭 AI Travel Assistant

The visitor interface includes a travel assistant that combines real-time weather information with AI-generated location recommendations.

**How it works:**

1. The visitor enters a destination city.
2. The application retrieves weather information through the Open-Meteo API.
3. The location information is used to generate contextual recommendations through OpenAI.
4. Suggested places help visitors discover more about their destination.

**Technologies:** OpenAI API · Open-Meteo API

## 📝 AI Review Analysis

Stayora automatically analyzes guest reviews and provides structured insights for administrators.

**Analysis capabilities:**

| Analysis | Description |
|---|---|
| Sentiment Detection | Positive, Negative, Neutral and Mixed |
| Aspect-Based Analysis | Evaluates individual aspects of the accommodation experience |
| Review Summary | Generates concise summaries of customer feedback |
| Language Detection | Identifies the language of the review |
| Analysis Tracking | Stores analysis status and model information |

**Evaluated review aspects include:**

`Cleanliness` · `Location` · `Communication` · `Comfort` · `Amenities` · `Value for Money` · `Check-in / Check-out` · `Listing Accuracy` · `Noise` · `Safety` · `Other`

Analysis results are stored alongside the corresponding review and displayed in the administration panel.

---

# 📧 Reservation & Email Workflow

Stayora includes an email-based reservation and guest review workflow.

```mermaid
flowchart TD
    A["Visitor Creates Reservation"] --> B["Reservation Pending"]
    B --> C["Admin Reviews Reservation"]
    C --> D{"Approval Decision"}
    D -->|Approved| E["Confirmation Email Sent"]
    D -->|Cancelled| F["Reservation Cancelled"]
    E --> G["Stay Completed"]
    G --> H["Unique Review Invitation Generated"]
    H --> I["Review Invitation Email Sent"]
    I --> J["Visitor Opens Secure Review Link"]
    J --> K["Review Submitted"]
    K --> L["AI Review Analysis"]
    L --> M["Review Available in Admin Panel"]
```

### Workflow Highlights

- Visitors can submit reservation requests using their email address.
- Administrators control reservation approval and completion.
- Confirmation emails are sent when reservations are approved.
- Review invitations are generated when approved reservations are marked as completed.
- Invitation links use unique tokens, expire after seven days, and can only be used once.
- Guest reviews are analyzed and made available through the admin interface.

**Email integration:** MailKit · Gmail SMTP

---

# 🧰 Technology Stack

<div align="center">

### Backend & Database

<img src="https://skillicons.dev/icons?i=cs,dotnet,mongodb" alt="Backend Technologies" />

### Frontend

<img src="https://skillicons.dev/icons?i=html,css,js" alt="Frontend Technologies" />

### Development Tools

<img src="https://skillicons.dev/icons?i=visualstudio,git,github" alt="Development Tools" />

</div>

| Layer | Technologies |
|---|---|
| Backend | C#, ASP.NET Core MVC |
| Framework | .NET 9 |
| Database | MongoDB |
| Data Access | MongoDB.Driver |
| Frontend | Razor Views, HTML5, CSS3, JavaScript |
| Authentication | ASP.NET Core Cookie Authentication |
| Object Mapping | AutoMapper |
| AI Services | OpenAI API |
| Weather API | Open-Meteo |
| Maps | Leaflet |
| Email | MailKit, SMTP |
| Localization | ASP.NET Core Localization, Resource Files |
| Development | Visual Studio, Git, GitHub |

---

# 🔄 Application Workflow

Stayora is designed around two primary interfaces.

### Visitor Side

Visitors can explore properties, inspect details, check availability, and submit reservations without requiring a customer login.

Guest information is associated with the email address supplied during the reservation process.

### Administration Side

Administrative access is protected through ASP.NET Core Cookie Authentication.

Administrators manage accommodation information, reservation statuses, user data, locations, categories, amenities, and guest reviews.

### Reservation Lifecycle

```mermaid
stateDiagram-v2
    [*] --> Beklemede
    Beklemede --> Onaylandı
    Beklemede --> İptal
    Onaylandı --> Tamamlandı
    Onaylandı --> İptal
    Tamamlandı --> [*]
    İptal --> [*]
```

The review invitation workflow is triggered when an approved reservation is marked as completed.

---

# 🚀 Getting Started

Follow the steps below to run Stayora in your local development environment.

## Prerequisites

- .NET 9 SDK
- MongoDB
- Visual Studio or a compatible IDE
- OpenAI API key (for AI-powered features)
- Gmail account with an App Password (for email functionality)

## 1. Clone the Repository

```bash
git clone https://github.com/yavuzsevimdev/Stayora-AirbnbProject.git
```

## 2. Navigate to the Project

```bash
cd Stayora-AirbnbProject/MYAcademy_AirbnbProject
```

## 3. Configure MongoDB

Make sure MongoDB is running and configure the connection string in `appsettings.json`.

Review the `MongoDbSettings` section and update the connection string and database name according to your local environment.

## 4. Configure User Secrets

Initialize User Secrets if they have not already been configured:

```bash
dotnet user-secrets init
```

Configure the OpenAI API key:

```bash
dotnet user-secrets set "OpenAI:ApiKey" "YOUR_OPENAI_API_KEY"
```

Configure SMTP credentials:

```bash
dotnet user-secrets set "EmailSettings:SenderEmail" "YOUR_EMAIL_ADDRESS"
dotnet user-secrets set "EmailSettings:Username" "YOUR_EMAIL_ADDRESS"
dotnet user-secrets set "EmailSettings:Password" "YOUR_GMAIL_APP_PASSWORD"
```

If administrator seeding is enabled, configure the administrator password:

```bash
dotnet user-secrets set "SeedAdmin:Password" "YOUR_ADMIN_PASSWORD"
```

> Never commit real API keys, SMTP passwords, or administrator credentials to the repository.

## 5. Restore Dependencies

```bash
dotnet restore
```

## 6. Build the Project

```bash
dotnet build
```

## 7. Run the Application

```bash
dotnet run
```

The application will be available at the local URL displayed in the terminal.

---

# 🔐 Security & Configuration

- Sensitive configuration values are managed outside the source code.
- ASP.NET Core User Secrets is used for local development credentials.
- API keys and SMTP credentials should never be committed.
- Administrative authentication is handled separately from visitor reservation workflows.
- Configure MongoDB according to your development environment.

---

# 🎯 Project Goals & Learning Outcomes

Stayora was developed as a practical full-stack application to bring together different aspects of modern web development.

The project focuses on:

- Building an ASP.NET Core MVC application.
- Working with MongoDB and document-based data structures.
- Implementing reservation and availability workflows.
- Developing administrative management interfaces.
- Integrating external APIs and AI-powered services.
- Implementing localization in a multi-language application.
- Handling email communication and token-based review invitations.
- Transforming unstructured customer feedback into structured insights.

---

# 👨‍💻 Author

<div align="center">

### Yavuz Bahadır Sevim

**Full Stack .NET Developer**

Building web applications with .NET technologies and exploring modern software development practices.

<br/>

[![GitHub](https://img.shields.io/badge/GitHub-yavuzsevimdev-181717?style=for-the-badge&logo=github)](https://github.com/yavuzsevimdev)
[![LinkedIn](https://img.shields.io/badge/LinkedIn-Yavuz_Bahadır_Sevim-0A66C2?style=for-the-badge&logo=linkedin)](https://www.linkedin.com/in/yavuz-bahadir-sevim-dev/)

</div>

---

<div align="center">

## 🏡 STAYORA

**Discover places. Experience stays. Travel smarter.**

<sub>Built with ASP.NET Core MVC, MongoDB, and AI-powered integrations.</sub>

</div>
