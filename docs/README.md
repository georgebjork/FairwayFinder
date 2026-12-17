# Parsec Golf documentation

Parsec Golf is a golf stat tracker. Golfers log rounds hole by hole from an iOS app, which talks to a JWT-secured REST API (`FairwayFinder.Api`). An internal Blazor Server console (`FairwayFinder.Admin`) handles everything a phone shouldn't: user management, course data, round repair, diagnostics, and import tools. Both hosts share one domain layer (`FairwayFinder.Features`) over PostgreSQL.

Start with [Getting started](getting-started.md), then [Architecture overview](architecture/overview.md).

## The FairwayFinder name

The product was called FairwayFinder until December 2026. Anything a user can see says **Parsec Golf** and uses `parsecgolf.com`. The code keeps the old name on purpose, so don't rename these:

| Kept | Why |
|---|---|
| Projects, namespaces, class names | Internal only |
| iOS bundle ID `BjorkTech.FairwayFinder-iOS` | A new one is a different app, and breaks push and app links |
| `SetApplicationName("FairwayFinder")` | Changing it invalidates reset links and admin cookies |
| JWT issuer and audience | Changing them invalidates access tokens |
| Databases, connection strings, metric and trace names | Data access, dashboards and log filters depend on them |
| Docker images, Aspire resources, App Platform app name | Deployment identifiers |

`fairwayfinder.pro` and `api.fairwayfinder.pro` must stay live for older app builds and links already shared.

## Architecture

| Doc | Covers |
|---|---|
| [Overview](architecture/overview.md) | System context, the two hosts, projects, dependency flow, layering rules |
| [Hosting and configuration](architecture/hosting-and-configuration.md) | Both `Program.cs` pipelines, Aspire AppHost, ServiceDefaults, DI registration, every config key |
| [Deployment](architecture/deployment.md) | CI/CD workflows, containers, environments, the static landing site |

## Data

| Doc | Covers |
|---|---|
| [Database](data/database.md) | The two databases, conventions, audit stamping, date rules, migrations |
| [Schema](data/schema.md) | Every entity, relationship, and index, with ER diagrams |

## API

| Doc | Covers |
|---|---|
| [API overview](api/overview.md) | Request pipeline, JWT auth and refresh tokens, errors, validation, public web surface, adding an endpoint |
| [Endpoint reference](api/endpoints.md) | Every endpoint: route, auth, request, response, service called |

## Features

| Doc | Covers |
|---|---|
| [Rounds](features/rounds.md) | Hole-by-hole entry, round lifecycle, scoring rules, shots and hole stats |
| [Stats and strokes gained](features/stats-and-strokes-gained.md) | Stats computation, strokes gained per shot, golfer-level baselines |
| [Games](features/games.md) | Side games with friends: match play, skins, scoring engines, live scoreboards |
| [Courses](features/courses.md) | Courses, teeboxes, holes, search |
| [Users and social](features/users-and-social.md) | Identity, invitations, profiles, friends, password reset |
| [Public profile](features/public-profile.md) | Opt-in public stats page at `parsecgolf.com/golf/{slug}`, badge, nightly rebuild |
| [Notifications and email](features/notifications-and-email.md) | APNs push, device registration, email providers |
| [Course imports](features/course-imports.md) | GolfCourseAPI import pipeline and the TGTR transfer tool |

## Admin console

| Doc | Covers |
|---|---|
| [Admin console](admin/console.md) | Every admin page, auth, shared components, adding a page |

## Operations

| Doc | Covers |
|---|---|
| [Logging and observability](operations/logging-and-observability.md) | Serilog, `app_log`, request logs, OpenTelemetry, health checks |
| [Testing](testing.md) | Test projects, Testcontainers fixtures, fakes, conventions tests |

## Design records

Written before or during implementation. Kept for the reasoning; where they disagree with the code, the code is right.

- [Strokes gained spec](strokes-gained-spec.md)
- [Games implementation plan](games-implementation-plan.md)
- [API implementation plan](api-implementation-plan.md) (historical; references the deleted `FairwayFinder.Web` project)

`CLAUDE.md` at the repo root is the condensed version of these rules for AI coding agents. Keep it in sync when a convention changes.
