# FitModule

FitModule is a .NET application designed to exemplify a **Modular Monolith Architecture**. It provides a working example of how to build an application with highly cohesive, loosely coupled functional modules perfectly suited for high-growth or complex domains. 

The primary goal of this repository is to demonstrate how to enforce strict architectural boundaries while still running everything within a single API process.

## Architectural Principles

1. **High Cohesion**: Business concepts that belong together stay together within their respective module, encapsulating their internal data access, models, and business logic.
2. **Strict Boundaries via Contracts**: To prevent accidental coupling, functional modules NEVER reference each other's implementation projects. Instead, any public functionality, DTOs, or domain events are exposed through designated `.Contracts` projects. 
3. **Synchronous Communication**: Synchronous reads across boundaries (e.g., getting a user's membership status) are strictly done via interfaces in the `.Contracts` packages.
4. **Asynchronous Communication**: For side-effects and cross-module transactions, the application relies on domain events distributed through an in-memory event bus (simulated using MediatR).

## Solution Structure

The solution contains a single Web API entry point, a Shared module, and four main functional modules (each with its own `Contracts` and Implementation packages):

- **FitModule.API**: The single web entry point. It references all module implementation projects exclusively to register them with the Dependency Injection container.
- **FitModule.Shared**: Contains core abstractions that apply across the entire domain, such as base interfaces.

### Modules Breakdown

#### 1. Members
- **Domain Focus**: User identity, membership profiles, and status (e.g., active, suspended).
- **Contracts (`FitModule.Members.Contracts`)**: Exposes `IMemberService`, `MemberProfile`, and `MemberStatus`.
- **Interactions**: Subscribes to Billing events to suspend members upon payment failures.

#### 2. Scheduling
- **Domain Focus**: Managing gym class sessions, tracking capacity, and facilitating member bookings.
- **Contracts (`FitModule.Scheduling.Contracts`)**: Exposes `ISchedulingService`, `ClassSession`, and `Booking` DTOs.
- **Interactions**: Depends on `FitModule.Members.Contracts` to synchronously verify if a member is active before allowing them to reserve a spot in a class.

#### 3. Billing
- **Domain Focus**: Processing payments and managing user account balances.
- **Contracts (`FitModule.Billing.Contracts`)**: Exposes `IBillingService` and `PaymentFailedEvent`.
- **Interactions**: Emits `PaymentFailedEvent` asynchronously when a payment fails. It doesn't know who listens to this event.

#### 4. Communication
- **Domain Focus**: Messaging and notifications to users (such as Emails).
- **Contracts (`FitModule.Communication.Contracts`)**: Exposes `ICommunicationService`.
- **Interactions**: Subscribes to various system events to notify members of updates (e.g., failed payments, successful reservations).

## Development and Setup

### Prerequisites
- .NET 10.0 SDK

### Building the Solution
You can build the solution from the root directory using the .NET CLI:
```bash
dotnet build
```

This will run a build across all implementation and contract projects, validating that all strict project referencing limits hold true. If any module implementation attempts to reference another implementation directly, compilation will gracefully notify you.

### Running the API
The `FitModule.API` orchestrates all modules into a single WebApplication host map. Start it via:
```bash
dotnet run --project FitModule.API/FitModule.API.csproj
```
Since the `API` project handles wiring up Dependency Injection for all modules, this runs the complete monolithic application locally.
