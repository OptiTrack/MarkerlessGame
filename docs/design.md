# Markerless Game —  Design Document

### Overview

The Markerless Game is motion-controlled boxing game designed to provide an interactive gameplay experience using full-body motion tracking. The player controls their character through physical movements captured by motion capture cameras. The game uses tracked body positions to detect player actions, determine collisions, and trigger corresponding enemy reactions and animations.

The system is designed to run on a PC connected to a TV display. Motion capture data is processed through Motive, which provides tracked skeleton data to the Unity game application. Unity handles gameplay logic, collision detection, enemy behavior, animation, and rendering.

The primary goal is to develop a playable end-to-end experience that demonstrates the integration of motion capture, real-time game logic, and 3D animation.

### System Context

The system interacts with the following external actors and systems:

- **Player:** Interacts with the game through physical body movements.
- **Motion Capture Cameras:** Capture the player's movements and provide camera data to Motive.
- **Motive:** Motion tracking software that processes camera input and provides tracked skeleton data.
- **TV Display:** Displays the rendered gameplay output from the PC.

The game application is responsible for interpreting motion tracking data and translating it into gameplay actions. The player receives visual feedback through the TV display.

### Key Diagrams

#### C4 Level 1 — System Context Diagram
![System Context Diagram](./diagrams/c4_level1.png)

#### C4 Level 2 — Container Diagram
![Container Diagram](./diagrams/c4_level2.png)

### Internal Architecture

The Unity Game Application is composed of several systems responsible for coordinating gameplay, managing game state, and handling communication between components.

The game uses an event-driven communication system to allow scripts to communicate without requiring direct references to one another. The `GameEventBus` provides a shared mechanism for scripts to subscribe to and raise events in response to gameplay actions.

The primary systems and their responsibilities are outlined below.

| System | Responsibility |
|---|---|
| Game Event System | Facilitates communication between scripts through events |
| Game Manager | Manages persistent objects across scene transitions |
| Scene Loader | Handles transitions between game scenes |
| Round Manager | Tracks round progression, game statistics, and the round timer |
| Health System | Manages player and enemy health, damage, and defeat conditions |
| Score System | Tracks points earned through gameplay and applies win bonuses |
| Leaderboard System | Manages leaderboard entries and persistent score storage |
| Enemy Behavior System | Manages enemy behavior during a fight |

The leaderboard is stored locally in a JSON file, with entries organized by player name and score. The implementation of other gameplay systems may evolve as development continues.

### Interfaces and Contracts

The system relies on the following interfaces between its major components.

| Interface | Producer | Consumer | Responsibility |
|---|---|---|---|
| Camera Data Interface | Motion Capture Cameras | Motive | Provides camera input for motion tracking |
| Motion Tracking Interface | Motive | Unity Game Application | Provides tracked skeleton data |
| Gameplay Logic Interface | Unity Scripts | Unity Physics Engine | Provides collision and physics calculations |
| Collision Feedback Interface | Unity Physics Engine | Unity Scripts | Reports detected collisions |
| Animation Interface | Unity Scripts | Unity Animation System | Triggers player and enemy animations |
| Rendering Interface | Unity Game Application | TV Display | Outputs rendered gameplay |

Data contracts are a deferred decision as we are still in the phase of planning game mechanics and visual concepts.

### Data Model

The game uses runtime data representing the player, motion tracking information, enemies, collisions, and gameplay progression.

The runtime data model is expected to be implemented using Unity objects, scripts, and data structures, though the exact data model is currently a deferred decision.

Leaderboard data is persisted locally in a JSON file. Other persistence needs, such as session records or additional player data, will be decided at a later date.

### Deployment 

Production Target: The deployment target for the game has not yet been finalized and will be discussed with the project partner in future meetings. OptiTrack owns the infrastructure and Motive software license, so deployment configuration and access will need to be coordinated with OptiTrack. The team currently has limited access to the TV and live camera setup, primarily during scheduled project partner sessions. By the end of Fall term, the team aims to ship a walking skeleton that can process recorded video input captured using OptiTrack-owned cameras through Motive to generate skeletal tracking data, simulating the data flow of a live camera stream. This will allow the team to demonstrate an end-to-end gameplay pipeline before live camera integration becomes available after Winter term. The final deployment environment and its requirements will be agreed upon with the project partner. Deployment evidence will consist of a recorded gameplay demonstration showing the existing functionality of our walking skeleton by end of the fall term.

### Decisions Deferred on Purpose

The following decisions are intentionally deferred until the team has sufficient implementation experience or requirements.

| Decision | Reason for Deferral |
|---|---|
| Animation implementation details | Requires detailed list of enemy behaviors and a second motion capture recording session |
| Packaging and installation process | Depends on the final deployment environment |implementation |
| Live motion tracking integration | Deferred until access to the live camera setup is available |

### Open Technical Questions

The following questions remain open and may affect implementation or deployment.

- How will tracking loss or invalid skeleton data be handled? - Owner: Michael, to be answered when recorded data becomes available
- What performance requirements should the game meet on the final deployment? Owner: Tiffany, to be answered Week 3-4 winter term
- How will player positioning and tracking boundaries be communicated during gameplay? Owner: Skylar, to be answered Week 5 winter term
