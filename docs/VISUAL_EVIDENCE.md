# Orbital Command Console visual evidence

## Capture method

Run **Capture console visual evidence** manually from the `visual-portfolio/orbital-console-demo` branch. The Windows runner builds the repository's actual .NET Framework console executable, feeds it a deterministic menu sequence, validates the resulting output, and commits the terminal transcript under `assets/demonstrations/` on this branch only.

## Demonstration sequence

1. Display station status.
2. Dock the resupply pod and replenish oxygen.
3. Start EVA with the seeded active crew member `A-100`.
4. End EVA safely.
5. Exit the application.

## Authenticity boundary

The transcript is captured from the actual executable, not composed as a mock terminal image. It is text execution evidence, not a screen recording or video. It does not establish real spacecraft control, real-time hardware integration, or safety-critical suitability. A true visual terminal recording still requires an interactive desktop capture environment.

## Reproduction

The workflow uses the same MSBuild target and .NET SDK family as the repository CI, then verifies the expected menu and workflow outputs before committing the transcript to the feature branch.
