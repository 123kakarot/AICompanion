# AICompanion MVP Implementation Plan

**Created:** 2025-12-18 | **Status:** ✅ Complete | **Priority:** High

## Project Overview

AICompanion is a C# WPF desktop app acting as a "living entity" managing work tasks across locations. Core capabilities: two-way Zalo OA messaging, Claude AI integration, proactive notifications, and schedule-aware behavior.

## Technical Stack

| Component | Technology |
|-----------|------------|
| Platform | WPF Desktop (.NET 8, C# 12) |
| AI | Claude API (official C# SDK) |
| Database | PostgreSQL + EF Core + Npgsql |
| Messaging | Zalo OA REST API |
| Architecture | MVVM + DI |
| Scheduling | Quartz.NET |
| System Tray | H.NotifyIcon |
| Notifications | Microsoft.Toolkit.Uwp.Notifications |
| Webhook | ASP.NET Core Minimal API |

## Phase Overview

| Phase | Name | Priority | Status | Dependencies |
|-------|------|----------|--------|--------------|
| 1 | [Project Setup](./phase-01-project-setup.md) | P0 | ✅ Done | None |
| 2 | [Database Models](./phase-02-database-models.md) | P0 | ✅ Done | Phase 1 |
| 3 | [Core Services](./phase-03-core-services.md) | P0 | ✅ Done | Phase 2 |
| 4 | [Schedule Engine](./phase-04-schedule-engine.md) | P1 | ✅ Done | Phase 3 |
| 5 | [Task Management](./phase-05-task-management.md) | P1 | ✅ Done | Phase 3 |
| 6 | [AI Companion Brain](./phase-06-ai-companion-brain.md) | P1 | ✅ Done | Phase 3,4,5 |
| 7 | [WPF UI](./phase-07-wpf-ui.md) | P1 | ✅ Done | Phase 3,5 |
| 8 | [Zalo Webhook](./phase-08-zalo-webhook.md) | P0 | ✅ Done | Phase 3 |

## MVP Scope

**In Scope:**
- Zalo OA two-way messaging
- Wake/rest schedules with quiet hours
- Task CRUD with location context
- Daily AI check-ins and smart reminders
- System tray operation with toast notifications

**Out of Scope (Post-MVP):**
- Multi-user support
- Advanced AI memory/learning
- Voice interactions
- Mobile app companion

## Key Architecture Decisions

1. **Separate Webhook Process** - ASP.NET Core minimal API runs alongside WPF for Zalo webhooks
2. **RAMJobStore for Quartz** - No persistent job store for MVP simplicity
3. **REST API for Zalo** - No official C# SDK; use HttpClient directly
4. **Official Claude SDK** - Use `Anthropic` NuGet package (beta but stable)
5. **Single-user design** - One companion per installation

## Research References

- [Zalo OA & Claude API Research](./research/researcher-01-zalo-claude-apis.md)
- [WPF/PostgreSQL/Quartz Patterns](./research/researcher-02-wpf-postgres-patterns.md)

## Unresolved Questions

1. Zalo webhook signature verification algorithm - need official docs
2. Token refresh strategy - auto vs manual intervention
3. Claude API tier selection - Tier 1 sufficient for MVP?
4. PostgreSQL hosting - local vs cloud for dev/prod
