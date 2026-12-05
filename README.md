# OSOMS — Orbital Station Operations Management System

A C# console-based orbital-station operations simulation focused on crew lifecycle management, EVA safety, life-support monitoring, emergency power management and supply-pod replenishment.

## Core capabilities
- Crew management: add and remove astronauts while preserving roster consistency.
- EVA lifecycle: assign a two-person team, maintain reciprocal buddy references, prevent reuse of an astronaut already outside, and return both crew members to duty together.
- Life support: monitor station oxygen reserves and enforce bounded, finite numeric values.
- Background monitoring: run a dedicated monitoring thread with controlled start/stop behavior.
- Emergency power management: shed non-essential loads at critical oxygen levels and restore them after replenishment.
- Supply operations: dock a supply pod once and apply its oxygen cargo before committing the docked state.
- Operational logging for system lifecycle and critical operations.

## Repository layout
- PRG271_Project/CompleteFinalSpaceStation/: legacy .NET Framework console application and domain classes.
- tests/: .NET 10 domain regression checks.
- .github/workflows/: automated build and regression workflow.

## Requirements
- Windows with the .NET Framework 4.7.2 Developer Pack for the legacy console application.
- .NET 10 SDK for the cross-platform domain regression checks, as configured in CI.

## Build and run
Open PRG271_Project/CompleteFinalSpaceStation/CompleteFinalSpaceStation.csproj in Visual Studio and build in Release configuration. Run the generated console executable.

## Run regression checks
From the repository root:
dotnet run --project tests/DomainChecks.csproj

The checks cover null/blank identity validation, NaN/infinity rejection, oxygen bounds, reciprocal EVA transitions, monitoring lifecycle, event-subscriber isolation, emergency power shedding/restoration and supply-pod docking.

## Safety and correctness notes
- Domain constructors reject missing identity fields rather than silently creating placeholder IDs.
- Oxygen and power inputs reject NaN, infinity and invalid negative values.
- EVA state changes are coordinated for both crew members under a shared synchronization lock.
- Monitoring prevents a second worker from starting while a previous worker is still alive.
- Alert subscribers are isolated so one failing handler does not prevent later handlers from receiving the alert.
- Power managers validate and snapshot their consumer collection instead of retaining a caller-mutable list.

## Project identity
Product name: OSOMS
Full name: Orbital Station Operations Management System
Repository: https://github.com/omendi-atlan/OrbitalStationOperationsManagementSystem
