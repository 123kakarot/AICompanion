# AICompanion Documentation

Central hub for AICompanion project documentation. Clean architecture patterns, MVVM implementation, and development standards for .NET 8 WPF desktop application with Claude AI integration.

**Last Updated**: 2025-12-18
**Project Status**: Phase 1 Complete
**Total Documentation**: 1,981 lines across 4 comprehensive guides

## Quick Links

### For New Team Members
Start here to understand the project:
1. [Project Overview & PDR](./project-overview-pdr.md) - Project vision, phases, requirements
2. [Codebase Summary](./codebase-summary.md) - Project structure and file purposes
3. [Code Standards](./code-standards.md) - How to write code

### For Developers
Reference these during development:
1. [Code Standards](./code-standards.md) - Naming conventions, patterns, best practices
2. [System Architecture](./system-architecture.md) - Component design and interactions
3. [Codebase Summary](./codebase-summary.md) - File organization and purposes

### For Architects
Design and planning reference:
1. [System Architecture](./system-architecture.md) - Layered architecture, data flow
2. [Project Overview & PDR](./project-overview-pdr.md) - Phase planning, risk assessment
3. [Code Standards](./code-standards.md) - Design pattern requirements

## Documentation Files

### 1. Project Overview & PDR (396 lines)
**File**: [`project-overview-pdr.md`](./project-overview-pdr.md)

Product Development Requirements document with comprehensive project definition.

**Sections**:
- Project vision and target users
- Phase 1 (COMPLETE): Deliverables, acceptance criteria, status
- Phases 2-10: Planned roadmap with objectives and scope
- Non-functional requirements (performance, reliability, security)
- Technical constraints
- Success metrics and timeline
- Risk assessment

**Key Facts**:
- 10 development phases planned (17 weeks total)
- Phase 1 100% complete with all acceptance criteria met
- 80+ dependencies configured
- Clear progression from Claude integration → Database → Webhooks → UI → Testing → Release

**Use When**: Planning features, tracking progress, understanding requirements

---

### 2. Codebase Summary (250 lines)
**File**: [`codebase-summary.md`](./codebase-summary.md)

Project structure overview with file-level breakdown and architecture patterns.

**Sections**:
- Technology stack (all NuGet packages with versions)
- Complete project structure with folder hierarchy
- Key architecture patterns (DI, MVVM, Logging, Webhooks)
- File purposes reference table (9 C# files documented)
- Code standards overview
- Testing strategy
- Configuration files
- Next steps planning

**Key Facts**:
- .NET 8.0 with WPF desktop + ASP.NET Core webhook
- 9 active source files (growing in Phase 2+)
- Serilog logging to daily-rotated files
- Quartz scheduler ready for background jobs
- PostgreSQL configured for Phase 3

**Use When**: Understanding project layout, finding specific files, checking dependencies

---

### 3. Code Standards (849 lines)
**File**: [`code-standards.md`](./code-standards.md)

Comprehensive development guidelines with 40+ code examples.

**Sections**:
- Naming conventions (PascalCase, camelCase, underscore prefix)
- C# language features (nullable types, file-scoped namespaces, var, async/await)
- Code structure (indentation, braces, line length)
- Comments and documentation (XML docs, inline comments)
- Async/await patterns
- MVVM pattern requirements (ViewModels, properties, commands)
- Dependency injection patterns
- Error handling
- Testing standards (xUnit, Moq, FluentAssertions)
- Performance considerations
- Security guidelines
- Code review checklist (12 items)

**Key Facts**:
- 40+ code examples (correct vs incorrect patterns)
- EditorConfig enforces many standards automatically
- Required: File-scoped namespaces, nullable types, async all the way
- Preferred: Primary constructors, var keyword, expression-bodied members
- Naming: PascalCase for public, camelCase for private, underscore prefix for fields

**Use When**: Writing code, reviewing PRs, setting up IDE, onboarding developers

---

### 4. System Architecture (486 lines)
**File**: [`system-architecture.md`](./system-architecture.md)

High-level and detailed architecture documentation with data flow diagrams.

**Sections**:
- Architecture overview with ASCII diagrams
- 5-layer architecture (Presentation → Application → Service → Business → Infrastructure)
- Data flow diagrams (user interaction, message processing, webhooks)
- Component interactions and dependency graph
- Separation of concerns
- Scaling considerations across phases
- Security architecture (current and planned)
- Testing architecture
- Error handling strategy
- Performance optimization
- Deployment architecture
- Extension points for new features
- Architectural decisions with rationale
- Future enhancements (plugins, multi-model, cloud)

**Key Facts**:
- Clean Architecture with clear layer separation
- MVVM for WPF presentation layer
- Dependency injection at application root (App.xaml.cs)
- Serilog logging throughout
- Webhook service as separate deployment unit
- Database persistence planned for Phase 3

**Use When**: Designing features, understanding component interactions, extending architecture

---

## File Purposes Quick Reference

| File | Purpose | Audience |
|------|---------|----------|
| codebase-summary.md | Project structure & files | New developers, architects |
| code-standards.md | Implementation guidelines | All developers |
| system-architecture.md | Design & components | Architects, senior devs |
| project-overview-pdr.md | Requirements & phases | Product managers, architects |

---

## Development Workflow

### Starting a New Task

1. **Understand Scope**: Read [Project Overview](./project-overview-pdr.md) for phase requirements
2. **Know Architecture**: Review [System Architecture](./system-architecture.md) for component structure
3. **Check Standards**: Reference [Code Standards](./code-standards.md) while coding
4. **Find Files**: Use [Codebase Summary](./codebase-summary.md) to locate relevant code

### Creating New Components

**Example: Adding a new ViewModel**

1. Read [Code Standards](./code-standards.md) - ViewModel section
2. Review [Codebase Summary](./codebase-summary.md) - existing ViewModels
3. Check [System Architecture](./system-architecture.md) - MVVM layer responsibilities
4. Follow template from `MainWindowViewModel.cs`
5. Add to `ServiceCollectionExtensions.cs` registration
6. Create unit tests in `AICompanion.Tests/ViewModels/`

### Code Review Checklist

From [Code Standards](./code-standards.md):
- [ ] Naming conventions followed (Pascal/camelCase)
- [ ] File-scoped namespaces used
- [ ] Nullable types handled properly
- [ ] Async/await patterns correct (no `.Result` or `.Wait()`)
- [ ] XML documentation on public members
- [ ] Unit tests with >80% coverage
- [ ] No hardcoded values
- [ ] Error handling present
- [ ] Serilog logging used (never console.WriteLine)
- [ ] No commented-out code
- [ ] Performance considered
- [ ] Security validated

---

## Technology Stack Overview

**Desktop Application** (WPF)
- Framework: .NET 8.0, Windows 10+
- UI: WPF with XAML
- MVVM: CommunityToolkit.Mvvm 8.x
- AI: Anthropic Claude SDK 0.x
- Database: Npgsql + EF Core 9.x (PostgreSQL)
- Scheduling: Quartz 3.x
- Logging: Serilog 4.x

**Webhook Service** (ASP.NET Core)
- Framework: .NET 8.0 Web
- API: Minimal hosting with Serilog

**Testing**
- Framework: xUnit 2.x
- Mocking: Moq 4.x
- Assertions: FluentAssertions 6.x

---

## Key Architectural Decisions

### Why Clean Architecture?
- **Maintainability**: Clear layer responsibilities
- **Testability**: Isolated unit testing
- **Scalability**: Modular component growth

### Why MVVM for WPF?
- **Standard**: WPF best practice
- **Testability**: UI logic separation
- **Bindability**: XAML-to-ViewModel binding

### Why Dependency Injection?
- **Loose Coupling**: Independent components
- **Testability**: Easy mocking
- **Configuration**: Centralized service setup

### Why Serilog?
- **Structured Logging**: Machine-readable logs
- **Performance**: Efficient async logging
- **Extensibility**: Multiple sinks (file, console, future)

---

## Project Phases

| Phase | Name | Status | Est. Duration |
|-------|------|--------|---------------|
| 1 | Project Setup | ✅ Complete | 1 week |
| 2 | Claude Integration | Pending | 2 weeks |
| 3 | Database Setup | Pending | 2 weeks |
| 4 | Background Jobs | Pending | 1 week |
| 5 | Webhook Integration | Pending | 2 weeks |
| 6 | UI Enhancement | Pending | 3 weeks |
| 7 | Tray & Notifications | Pending | 1 week |
| 8 | Advanced Features | Pending | 2 weeks |
| 9 | Testing & QA | Pending | 2 weeks |
| 10 | Deployment & Release | Pending | 1 week |

See [Project Overview](./project-overview-pdr.md) for detailed phase definitions.

---

## Common Questions

### Q: How do I add a new service?
**A**: See [System Architecture](./system-architecture.md) → "Extension Points" section. Register in `ServiceCollectionExtensions.cs`.

### Q: What naming convention should I use?
**A**: See [Code Standards](./code-standards.md) → "Naming Conventions" section.

### Q: How is logging implemented?
**A**: See [Codebase Summary](./codebase-summary.md) → "Logging" section. Files go to `logs/` with daily rotation.

### Q: Where is the dependency injection setup?
**A**: See [System Architecture](./system-architecture.md) → "Service Layer" section. Composition root is in `App.xaml.cs`.

### Q: How should I write tests?
**A**: See [Code Standards](./code-standards.md) → "Testing Standards" section. Pattern is AAA (Arrange-Act-Assert).

### Q: What's the project structure?
**A**: See [Codebase Summary](./codebase-summary.md) → "Project Structure" section.

---

## Documentation Maintenance

### Update Triggers
- Phase completion: Update [Project Overview](./project-overview-pdr.md)
- New feature: Update [Codebase Summary](./codebase-summary.md)
- Architecture change: Update [System Architecture](./system-architecture.md)
- Standard change: Update [Code Standards](./code-standards.md)

### Review Cycle
- Monthly during active development
- Before each phase release
- When onboarding new team members

---

## References

- [CLAUDE.md](../CLAUDE.md) - Claude Code guidance
- [.editorconfig](../.editorconfig) - Automated code style enforcement
- [.gitignore](../.gitignore) - Git ignore patterns
- [AICompanion.sln](../AICompanion.sln) - Visual Studio solution

---

## Document Statistics

| Document | Lines | Sections | Examples | Status |
|----------|-------|----------|----------|--------|
| project-overview-pdr.md | 396 | 15+ | 0 | Complete |
| codebase-summary.md | 250 | 12+ | 5+ | Complete |
| code-standards.md | 849 | 20+ | 40+ | Complete |
| system-architecture.md | 486 | 15+ | 3+ diagrams | Complete |
| **TOTAL** | **1,981** | **62+** | **48+** | **100%** |

---

Last generated: 2025-12-18
Maintained by: docs-manager agent
Next review: When Phase 2 begins
