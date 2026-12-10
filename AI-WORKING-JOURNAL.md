# AI Working Journal  ProtectYou Insurance Claims Workbench

## 1. Assessment Overview

**Project:** ProtectYou Insurance - Claims Workbench

**Role:** Full Stack Developer

**AI Tool:** ChatGPT

**Objective:** Document significant AI-assisted development interactions, technical decisions, critical evaluations and implementation reasoning throughout the assessment.

---

## 2. Requirement Analysis

**Objective:** Understand the business requirements and identify the main entities and workflows for an insurance claims management application.

**AI Interaction:**

Used ChatGPT to break down the assessment scenario into functional requirements, core entities, user workflows and business rules.

**Key findings:**

Identified the following core entities:

- Claim
- Claimant
- Policy
- Event
- Document
- Adjuster
- Repairer
- ClaimActivity

Identified the primary workflows:

- View and manage claims caseload.
- Review claim details.
- Update claim status.
- Upload supporting documents.
- Communicate with partner repairers.
- Monitor outstanding liability exposure.

**Human Evaluation:**

Reviewed the proposed entities and workflows against the assessment scenario. Additional entities such as Adjuster, Repairer and ClaimActivity were considered necessary to support workload management, repairer communication and audit history.

---

## 3. Architecture and Technology Decisions

**Objective:** Select a technology stack and architecture that balance maintainability, implementation speed and local execution requirements.

### Initial technology decisions

The following technologies were initially considered:

- Backend: ASP.NET Core Web API (.NET 8)
- Frontend: React with JavaScript
- Database: SQL Server
- ORM: Entity Framework Core
- UI Framework: Bootstrap 5
- Architecture: Clean Architecture / Modular Monolith

### AI suggestions and evaluation

ChatGPT recommended SQL Server because of its relational capabilities, transaction support and integration with Entity Framework Core.

Clean Architecture with a Modular Monolith was recommended to maintain separation of concerns without introducing unnecessary distributed-system complexity.

React with JavaScript and Bootstrap was selected for frontend development.

### Database decision change: SQL Server to SQLite

**Initial decision:** SQL Server.

**Reconsideration:**

After evaluating the assessment's time constraints and local execution requirements, SQLite was reconsidered as an alternative.

**Reasons for changing the decision:**

1. SQLite does not require a separately running database server.
2. It simplifies local application setup.
3. It is supported by Entity Framework Core.
4. It supports relational entities, foreign keys and transactions.
5. It reduces environment configuration and troubleshooting time during the assessment.

**Final decision:** SQLite with Entity Framework Core.

**Trade-offs acknowledged:**

- SQLite has more limited concurrent write capabilities than SQL Server.
- Certain database-specific features require alternative implementations.
- SQL Server is a more suitable option for a production environment with higher concurrent workloads and enterprise database requirements.

**Additional engineering consideration:**

Application-managed concurrency tokens will be considered instead of relying on SQL Server-specific rowversion functionality.

The persistence implementation will be isolated to make future database-provider changes easier.

**Human Evaluation:**

The initial SQL Server recommendation was reconsidered rather than accepted without evaluation. SQLite was selected because it better supports the assessment's local execution and time constraints while meeting the application's current data requirements.

---

## 4. Final Architecture Decisions

| Area | Selected Technology / Approach |
|---|---|
| Backend | ASP.NET Core Web API (.NET 8) |
| Frontend | React + JavaScript |
| UI Framework | Bootstrap 5 |
| Database | SQLite |
| ORM | Entity Framework Core |
| Architecture | Clean Architecture / Modular Monolith |
| Document Storage | Local filesystem |
| Document Metadata | SQLite |
| Communication | Internal claim communication history |
| API Style | REST |

### Backend project structure

- Claims.Api
- Claims.Application
- Claims.Domain
- Claims.Infrastructure

The architecture will maintain separation between API endpoints, application use cases, domain business rules and infrastructure implementations.

---

## 5. Additional Engineering Considerations

The following considerations were identified during architecture discussions:

**Concurrency Management**

Consider application-managed concurrency tokens to detect conflicting claim updates.

**Transaction Management**

Claim status updates and associated activity history should be saved within the same database transaction.

**Document Management**

Store uploaded files in local storage and maintain document metadata in SQLite. Validate file type, size and access permissions.

**Liability Exposure**

Define estimated liability, paid amounts and outstanding exposure separately to avoid incorrect financial calculations.

**Multi-market Support**

Introduce a Market entity to support the six-market business scenario, including market-specific currency information.

---

## 6. Critical Evaluation of AI Recommendations

The architecture discussion involved evaluating and refining AI suggestions.

| Area | AI Recommendation | Final Decision |
|---|---|---|
| Database | SQL Server | Changed to SQLite |
| Backend architecture | Clean Architecture | Accepted |
| Deployment model | Modular Monolith | Accepted |
| Frontend | React | Accepted |
| Styling | Bootstrap | Accepted |
| Document storage | Local filesystem | Accepted |
| Communication | Internal messaging | Accepted |

The database selection demonstrates that AI recommendations were treated as proposals rather than unquestioned decisions.

---

## 7. Known Gaps and Future Improvements

Potential future enhancements include:

- Migrating SQLite to SQL Server for production workloads.
- Integrating external email notifications for repairer communication.
- Moving document storage to cloud object storage.
- Implementing advanced reporting and analytics.
- Introducing comprehensive authentication and role-based authorization.
- Supporting more advanced multi-market business rules.

---

## 8. Final Reflection

AI was used as a technical collaborator for requirement analysis, architecture exploration and technology evaluation.

The recommendations were reviewed against the actual assessment requirements, implementation constraints and expected application behaviour.

The final decisions were made after considering the advantages, limitations and trade-offs of the proposed approaches.

The objective was to use AI to accelerate development while retaining ownership of architectural decisions, code quality and implementation correctness.

### Dependency Security Review

**Issue identified:** NuGet reported a high-severity NU1903 vulnerability in the transitive dependency SQLitePCLRaw.lib.e_sqlite3 version 2.1.11.

**Investigation:** Reviewed the GitHub security advisory GHSA-2m69-gcr7-jv3q and identified the affected SQLite dependency.

**AI-assisted recommendation:** Update the vulnerable transitive dependency to a newer SQLitePCLRaw release.

**Decision:** Explicitly reference SQLitePCLRaw.lib.e_sqlite3 version 2.1.14 in the Infrastructure project and verify the resolved dependency graph.

**Validation:** Run NuGet restore, inspect transitive package versions and rebuild the solution.

**Engineering consideration:** Security warnings should be investigated and resolved rather than suppressed.
- Identified vulnerable transitive SQLite dependencies.
- Updated the SQLitePCLRaw bundle to 2.1.14.
- Verified all four SQLitePCLRaw dependencies resolve to 2.1.14.
- Confirmed the resolved versions are outside the advisory's affected range.
- Pending final build and vulnerability audit verification.