# ProtectYou-Claims-WorkBench
Full Stack Insurance Claims Application

# ProtectYou – Insurance Claims Workbench

A full-stack insurance claims management application designed to help insurance adjusters manage motor and property claims, track claim progress, coordinate with repairers, and maintain claim-related documents and communications.

## 1. Project Overview

ProtectYou Claims Workbench provides a centralized interface for adjusters to review claims and manage key activities throughout the claims process.

The application supports claim tracking, status updates, document uploads, communication history, and repairer assignments.

## 2. Key Features

- **Dashboard:** View claim summary information and key claim statistics.
- **Claims Management:** View claims, inspect individual claim details, and create claims.
- **Claim Status Management:** Update claim statuses throughout the workflow.
- **Document Management:** Upload documents against claims and view uploaded documents.
- **Communication History:** Record and view claim-related communications.
- **Repairer Management:** View available repairers and assign them to claims.

## 3. Technology Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core Web API |
| Framework | .NET 10 |
| Frontend | React, JavaScript |
| Build Tool | Vite |
| Database | SQLite |
| ORM | Entity Framework Core |
| UI Framework | Bootstrap 5 |
| API Testing | Swagger |
| HTTP Client | Axios |

## 4. Application Architecture

The backend follows a layered architecture to separate business logic, domain models, API endpoints, and data access.

| Project | Responsibility |
|---|---|
| Claims.Api | API controllers and application configuration |
| Claims.Application | Application-level operations and business logic |
| Claims.Domain | Domain entities and enums |
| Claims.Infrastructure | Database context, Entity Framework Core, and data access |

The frontend is a separate React application that communicates with the backend through REST APIs.

## 5. Main Functional Modules

### Claims
- Retrieve all claims.
- Retrieve individual claim details.
- Create new claims.
- Update claim status.

### Documents
- Upload claim-related documents.
- Retrieve documents associated with a claim.

### Communications
- Record communications against a claim.
- Retrieve communication history.

### Repairers
- Retrieve available repairers.
- Assign repairers to claims.

### Dashboard
- Retrieve claim summary statistics.

## 6. API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/Claims` | Retrieve all claims |
| GET | `/api/Claims/{id}` | Retrieve claim details |
| POST | `/api/Claims` | Create a claim |
| PUT | `/api/Claims/{id}/status` | Update claim status |
| GET | `/api/dashboard/summary` | Retrieve dashboard summary |
| POST | `/api/Documents/upload` | Upload a claim document |
| GET | `/api/Documents/claim/{claimId}` | Retrieve claim documents |
| POST | `/api/Communications` | Record a communication |
| GET | `/api/Communications/claim/{claimId}` | Retrieve claim communications |
| GET | `/api/Repairers` | Retrieve repairers |
| POST | `/api/Repairers/assign` | Assign a repairer to a claim |

## 7. Prerequisites

Make sure the following are installed:

- .NET 10 SDK
- Node.js and npm
- Visual Studio or Visual Studio Code
- Git

## 8. How to Run the Application

### Backend

1. Clone the repository:

   ```bash
   git clone https://github.com/SoumyaChinsab/ProtectYou-Claims-WorkBench.git
   ```

2. Navigate to the repository:

   ```bash
   cd ProtectYou-Claims-WorkBench
   ```

3. Start the backend:

   ```bash
```dotnet run --project backend/Claims.Api   ```

4. Open Swagger:

   `http://localhost:5041/swagger`

### Frontend

1. Open a separate terminal.
2. Navigate to the frontend directory:

   ```bash
   cd frontend
   ```

3. Install dependencies:

   ```bash
   npm install
   ```

4. Start the development server:

   ```bash
   npm run dev
   ```

5. Open the application:

   `http://localhost:5173`

## 9. Database

The application uses SQLite with Entity Framework Core.

The database stores claims, claimants, policies, adjusters, repairers, documents, communications, and related claim activities.

Document files are stored locally in the backend's Uploads directory, while their metadata is maintained in the database.

## 10. Current Limitations

- Communication records are stored in the database; actual email delivery is not implemented.
- Documents are stored locally rather than in cloud storage.
- Authentication and role-based authorization are not implemented.
- The document upload flow currently uses a hardcoded adjuster ID, which should be replaced with the authenticated adjuster's identity.

## 11. Potential Future Improvements

- Implement authentication and role-based access control.
- Integrate an email service for actual communication delivery.
- Move document storage to cloud storage.
- Add automated unit and integration tests.
- Introduce more advanced claim filtering and reporting.
- Improve validation and error handling across the application.

---

**Project:** ProtectYou – Insurance Claims Workbench  
**Repository:** https://github.com/SoumyaChinsab/ProtectYou-Claims-WorkBench