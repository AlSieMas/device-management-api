# Device Management API

A containerized ASP.NET Core REST API for managing technical devices and terminals.

## Planned technology stack

- C#
- ASP.NET Core Web API
- Entity Framework Core
- SQL Server
- Docker and Docker Compose
- OpenAPI
- xUnit

## Project status

The project is currently under development. See "PROJECT_ROADMAP.txt" for the planned milestones.

## Domain model

The initial domain model represents technical devices or terminals.

A device contains:

- an internal numeric ID,
- a unique serial number,
- a human-readable name,
- an optional location,
- an operational status,
- an optional firmware version,
- and the UTC timestamp of its latest communication.

The device status is represented by the following values:

- "Unknown"
- "Offline"
- "Online"
- "Maintenance"
- "Faulted"

"LastSeenUtc" is nullable because a registered device may not have communicated
with the API yet.

String-length limits are defined in the domain model and will be enforced later
through API validation and Entity Framework Core configuration.

## Persistence

The application uses Entity Framework Core with Microsoft SQL Server.

The initial database schema contains a `Devices` table with:

- an identity primary key,
- a unique serial-number index,
- required name and serial-number columns,
- optional location and firmware-version columns,
- a string-based device status,
- and an optional UTC last-seen timestamp.

Database schema changes are managed through EF Core migrations.

For local command-line development, the database connection string is stored
using .NET User Secrets. Docker Compose supplies a separate container-internal
connection string through an environment variable.