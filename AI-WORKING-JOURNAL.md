**AI Working Journal – ProtectYou Insurance Claims Workbench**

**Project:** ProtectYou Insurance – Claims Workbench  
**Role:** Full Stack Developer  
**AI Tool Used:** ChatGPT  
**Purpose:** To document how I used AI during the assessment, the technical decisions I made, the issues I faced, and how I evaluated the suggestions provided by AI.

The goal of this project was to build a claims workbench for insurance adjusters. The application should help adjusters manage their claims, review claim information, update claim statuses, upload documents, coordinate with repairers, and maintain communication records.

Since the assessment had a limited implementation time of approximately 3–5 hours, I focused on getting the main workflows working first rather than trying to build every possible feature.

I used ChatGPT throughout the development process to discuss requirements, understand implementation approaches, troubleshoot issues, and review technical decisions. I also made changes to some of its suggestions based on the actual project requirements and the time available.

**2. Understanding the Requirements**

I started by reviewing the assessment scenario and identifying what an adjuster would need to do in their day-to-day work.

I used ChatGPT to help break down the requirements into entities, workflows, and implementation tasks.

**Main entities identified**

- Claim
- Claimant
- Policy
- Event
- Document
- Adjuster
- Repairer
- ClaimActivity
- ClaimCommunication
- ClaimRepairer

**Main workflows identified**

- View and manage the claims assigned to an adjuster.
- Open a claim and review its details.
- Review estimated liability and payment information.
- Update the claim status.
- Upload supporting documents.
- Record communications related to a claim.
- Assign partner repairers to claims.
- Maintain a history of important claim activities.

After reviewing the requirements, I decided to concentrate on these workflows. I did not spend time building separate administrative pages for Claimants, Policies, and Reports because they were not essential to demonstrating the main claims-management process.

**3. Choosing the Technology Stack**

I discussed the technology choices with ChatGPT and considered the advantages and limitations of the suggested options.

The initial plan was to use SQL Server, but I later changed the database choice to SQLite.

**Initial technology choices**

- Backend: ASP.NET Core Web API
- Frontend: React with JavaScript
- Database: SQL Server
- ORM: Entity Framework Core
- UI: Bootstrap 5
- Architecture: Clean Architecture / Modular Monolith

**Why I changed SQL Server to SQLite**

Initially, SQL Server seemed like the natural choice because the application has several related entities and requires relational data storage.

However, considering the limited assessment time, I felt SQLite would make local development and execution easier.

The main reasons were:

1. It does not require a separate database server.
2. It is easy to configure and run locally.
3. It works with Entity Framework Core.
4. It supports relationships, foreign keys, and transactions.
5. It reduces environment setup and configuration effort.

I understood that SQLite has limitations compared with SQL Server, particularly when it comes to concurrent writes and larger production workloads.

For this assessment, I decided that the simpler setup was more useful. For a production application, I would consider SQL Server depending on expected workload and deployment requirements.

**Final database choice: SQLite with Entity Framework Core.**

This was one of the decisions where I did not simply follow the initial AI suggestion. I considered the assessment constraints and selected the option that made more sense for the available time.

**4. Application Architecture**

I decided to use a layered backend structure to keep the application organized and make it easier to maintain.

The backend contains four projects:

- **Claims.Api:** Handles HTTP requests and exposes API endpoints.
- **Claims.Application:** Intended for application-level logic and use cases.
- **Claims.Domain:** Contains the main business entities and domain models.
- **Claims.Infrastructure:** Handles database access and infrastructure-related implementation.

The frontend is developed separately using React.

**Final technology stack**

 Backend - ASP.NET Core Web API 
 Frontend - React + JavaScript 
 UI Framework - Bootstrap 5 
 Database - SQLite 
ORM - Entity Framework Core 
 Architecture - Clean Architecture / Modular Monolith 
 Document Storage - Local filesystem 
 Document Metadata - SQLite 
 Communication - Database-backed communication history 
 API Style - REST 

I chose this approach because it provided a reasonable separation of responsibilities without introducing the complexity of multiple independent services.

**Development and Implementation**

I divided the implementation into smaller parts so that I could complete and test the main workflows within the available time.

**Backend Setup and database**

I started by creating the backend solution and its four projects.

With guidance from ChatGPT, I worked on:

- Creating the domain entities.
- Defining relationships between entities.
- Configuring Entity Framework Core.
- Connecting the application to SQLite.
- Creating migrations.
- Adding initial sample data.
- Configuring Swagger for API testing.

I reviewed the relationships between claims, claimants, policies, adjusters, repairers, and other related entities before moving to API development.

**5.2 Claims APIs and dashboard**

The next step was to implement the main claims APIs.

The following endpoints were implemented:

- `GET /api/Claims`
- `GET /api/Claims/{id}`
- `POST /api/Claims`
- `PUT /api/Claims/{id}/status`
- `GET /api/dashboard/summary`

These APIs support retrieving claims, viewing claim details, creating claims, updating statuses, and displaying dashboard summary information.

I also implemented claim activity recording when a claim status is updated.

I tested the APIs using Swagger before connecting them to the React application.

**5.3 Frontend integration**

After the backend APIs were working, I connected the React frontend using Axios.

The dashboard includes:

- Summary cards.
- Claims table.
- Claim details panel.
- Claim status indicators.
- Financial information such as estimated liability and paid amount.

I used React state to manage the selected claim, dashboard data, uploaded documents, communications, and repairer information.

This allowed the claim details and related information to be displayed without navigating away from the dashboard.

**5.4 Document upload**

One of the required workflows was allowing adjusters to upload supporting documents.

I implemented:

- `POST /api/Documents/upload`
- `GET /api/Documents/claim/{claimId}`

The uploaded files are stored in the local filesystem, while their metadata is stored in SQLite.

**Issue encountered:**

Initially, document upload from the frontend was not working correctly.

After checking the request, I found that the Axios instance had a default `Content-Type: application/json` header. This was interfering with multipart form data.

I removed the default Content-Type header so that the browser could automatically set the correct multipart boundary when sending FormData.

Another issue was that the upload API required an adjuster ID, but the claim detail response did not contain that ID. For the prototype, I used a temporary adjuster ID.

I tested the upload through Swagger and the React application and confirmed that documents could be uploaded and listed against a claim.

**Something to improve later:** The adjuster ID should come from the authenticated user rather than being hardcoded.

**5.5 Claim communication**

I then worked on recording communication related to claims.

The following APIs were implemented:

- POST /api/Communications
- GET /api/Communications/claim/{claimId}

The frontend allows the adjuster to enter a recipient name and message. The communication is saved in the database and displayed in the communication history.

**Issue encountered:**

During testing, the API returned HTTP 400 validation errors:

- The Adjuster field is required.
- The Claim field is required.

I initially investigated this as an API request issue. After reviewing the entity model, I understood that ASP.NET Core was also validating the navigation properties (`Adjuster` and `Claim`), even though the request contained their foreign key IDs.

I changed the navigation properties to nullable while retaining the foreign key properties.

After rebuilding the backend, I tested the workflow again and confirmed that communication records were saved and displayed correctly.

**Limitation:** This feature currently records messages in the database. It does not send actual emails. External email integration can be added later.

**5.6 Repairer assignment**

The next workflow was assigning repairers to claims.

Before implementing it, I reviewed the existing `Repairer` and `ClaimRepairer` entities.

The `ClaimRepairer` entity uses `ClaimId` and `RepairerId` as a composite key and also stores the assignment date.

I implemented:

- `GET /api/Repairers`
- `POST /api/Repairers/assign`

On the frontend, available repairers are displayed in a dropdown. The adjuster can select a repairer and assign them to the currently selected claim.

I also added a check to prevent assigning the same repairer to the same claim more than once.

I tested the workflow and confirmed that repairers could be retrieved and assigned successfully.


**6. UI Improvements and Scope Decisions**

Once the main workflows were working, I spent some time improving the dashboard.

The changes included:

- Displaying claim information in separate cards.
- Improving spacing and styling of the workflow sections.
- Adding different colors for claim statuses.
- Improving the dashboard summary cards.
- Improving the dashboard header.
- Removing sidebar links that did not have implemented pages.
- Making the Claims sidebar item navigate to the claims table.
- Making the View All button navigate to the same claims table.

I also discussed whether separate Claimants, Policies, and Reports pages were necessary.

After comparing the available time with the actual assessment requirements, I decided not to build those additional pages. The relevant claimant and policy information was already available within the claim details.

I wanted to avoid spending time on features that would not add much value to the main adjuster workflow.

**Selected AI Interactions and Important Decisions**

During development, I used ChatGPT mainly to discuss technical approaches, understand implementation options, and troubleshoot issues.

Some of the important discussions are listed below. The prompts are summarized rather than being exact transcripts of every conversation.

**Technical decisions**

**1. Database selection**

I initially considered SQL Server for the application. I asked ChatGPT whether SQLite would be a better option than SQL Server.

After discussing the advantages and limitations of both, I decided to use SQLite because it simplified local setup and saved configuration time during the assessment.

**2. Database schema review**

Before starting API implementation, I wanted to get the database schemas reviewed by my manager. I discussed the schema design and entity relationships with ChatGPT to make sure the structure supported the claims workflow.

**3. Backend architecture**

I discussed how to organize the backend using separate projects for API, Application, Domain, and Infrastructure. I followed this structure to keep the application organized and separate the main responsibilities.

**Important implementation decisions**

**4. Document storage**

I discussed how to store uploaded documents and their metadata. I decided to store the actual files in the local filesystem and maintain their metadata in SQLite.

**5. Communication workflow**

I discussed implementing communication history for each claim. The final implementation records messages in the database and allows adjusters to view previous communications.

Actual email integration was left out to stay within the assessment scope.

**6. Repairer assignment**

I shared the existing Repairer and ClaimRepairer entity definitions before implementing the assignment API. This helped ensure that the implementation followed the existing database relationship.

**7. Feature prioritization**

I reviewed whether additional pages such as Claimants, Policies, and Reports were necessary. Considering the limited assessment time, I decided to focus on the main claims-management workflow instead.

**Debugging and problem-solving**

During implementation, I also used ChatGPT to investigate issues involving multipart document uploads, ASP.NET Core model validation, and frontend navigation.

I checked the suggestions against the actual project code and tested the changes before considering the issues resolved.

One important learning was that AI suggestions sometimes required correction or additional context. I made sure to verify the actual implementation instead of assuming that suggested code was already present or working.

**7. How I Used and Evaluated AI Suggestions**

I used ChatGPT mainly as a development assistant. It helped me understand implementation approaches, write initial code, troubleshoot errors, and think through architecture decisions.

However, I did not treat every suggestion as final.

Some examples from the development process:

**Area**										**Challenge / Observation**																												**What I did**
Database selection			Initially considered SQL Server for relational data storage.												Switched to SQLite because it was easier to configure and saved setup time for the assessment.
Document upload			Document upload from React was not working as expected.												Checked the Axios request and removed the default JSON Content-Type header so multipart form data could be sent correctly.
Communication API			API returned validation errors for the Claim and Adjuster
										navigation properties.																											Reviewed the entity model and made the navigation properties nullable while retaining the foreign key fields.
Repairer assignment		Needed to understand the existing relationship between Claim and Repairer.					Reviewed the existing entities and implemented the assignment API using the ClaimRepairer relationship.
Feature prioritization		Additional pages such as Claimants, Policies, and Reports could be developed.				Decided to focus on the main adjuster workflow because of the limited assessment time.
Navigation						Sidebar and View All navigation were not working as expected initially.							Updated the click handlers and tested navigation in the browser.

One important learning was that AI-generated code and assumptions need to be checked against the actual project.

For example, during communication implementation, an assumption was made that the controller had already been added. I identified that it was missing and completed the controller implementation before continuing with testing.

This reinforced the importance of checking the actual code rather than relying only on previous instructions or assumptions.


**8. Additional Engineering Considerations**

While implementing the application, I also considered some areas that would need more attention in a production version.

**Concurrency Management**

Application-managed concurrency tokens could be used to detect conflicting updates to claims.

**Transaction Management**

Claim status updates and the associated activity history should be saved together within a transaction.

**Document Management**

The current implementation uses local file storage. File type validation, file size limits, and secure access controls should be strengthened.

**Liability Exposure**

Estimated liability, paid amounts, and outstanding exposure should be handled separately to avoid incorrect financial calculations.

**Multi-market Support**

The Market entity provides a starting point for supporting the six markets. Additional market-specific currency and business rules would be needed.

**9. Dependency Security Review**

During development, NuGet reported a high-severity NU1903 vulnerability in the transitive dependency `SQLitePCLRaw.lib.e_sqlite3` version `2.1.11`.

I investigated the warning and reviewed the GitHub security advisory `GHSA-2m69-gcr7-jv3q`.

Based on the investigation, I updated the SQLitePCLRaw bundle to version `2.1.14` through an explicit package reference in the Infrastructure project.

I then checked the resolved dependency versions and confirmed that all four SQLitePCLRaw dependencies were resolving to version `2.1.14`.

The resolved versions were outside the advisory's affected range.

**Remaining checks:**

- Run the final backend build.
- Run a final NuGet vulnerability audit.

I treated the warning as something that needed investigation rather than suppressing it to make the build output cleaner.


**10. Git and Development History**

I used Git to maintain the development history and pushed the implementation to GitHub.

Some of the commits made during development include:

- Implement claims workbench core workflows.
- Ignore SQLite temporary files.
- Add claims sidebar navigation.
- Improve claims table navigation.

I committed changes in stages so that the main implementation and subsequent improvements could be tracked separately.

The Git repository also provides a way to review how the application developed over time.

**11. Current Limitations and Possible Improvements**

Because of the limited assessment time, I concentrated on the main workflows. Some areas can be improved further:

- Replace SQLite with SQL Server if production requirements demand it.
- Integrate an email service for actual claimant and repairer notifications.
- Move documents to cloud object storage.
- Add advanced reports and analytics.
- Implement authentication and role-based authorization.
- Add more market-specific business rules.
- Replace hardcoded adjuster IDs with authenticated user information.
- Add broader automated test coverage.
- Improve file validation and secure document access.
- Add concurrency handling for simultaneous claim updates.

These are considered future improvements and are not being presented as completed functionality.


**12. What I Learned from This Exercise**

Working on this assessment helped me understand how to approach a business application within a limited time.

I learned that it is important to identify the main business workflows first and build around them, instead of trying to implement every possible feature.

Using ChatGPT helped me move faster, especially when setting up the project structure, writing initial API implementations, understanding entity relationships, and resolving errors.

At the same time, I learned that AI suggestions are not always immediately correct. I needed to check the generated code, compare it with the existing project, understand the errors, and make changes when required.

The database change from SQL Server to SQLite was also an example of considering the actual project constraints rather than choosing a technology only because it is commonly used in enterprise applications.

Overall, I used AI to speed up development and get guidance, but I remained responsible for reviewing the implementation, making technical decisions, testing the workflows, and deciding what should be included within the assessment scope.