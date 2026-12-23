RFC: Enemy Reaction Animation System

Tiffany Chang

Status: Accepted

Decision: Keyframe animations

# PROBLEM AND CONTEXT

We are developing a 3D boxing game inspired by Punch-Out! that uses OptiTracks’s motion-capture technology to translate a player's physical movements into in-game actions. The cameras will stream tracked skeletal data into Motive, OptiTrack’s motion tracking software, which is connected to Unity via a Unity plugin. The game will demonstrate this technology to a broad audience, including at an expo or trade show.

We need to decide whether enemy reactions should use predefined keyframe animations or physics-driven movement, where the enemy responds dynamically to the direction and force of a punch. This decision affects our development timeline, character animation work, gameplay logic, and testing strategy. Making the decision now allows us to allocate time for recording reference movements, creating animations, and implementing the reaction system. If we defer the decision, we risk developing competing approaches or requiring significant rework later.

# OPTIONS

Our first option is to use predefined animations for different types of successful hits, such as punches to the head or body. Animations will be implemented by recording base movements with motion capture technology then translating the recorded skeleton data into polished animations with the enemy models in Blender. Potential costs of this option include the time to record or create animations and implement transitions between them, potentially repetitive reactions unless additional animations are developed, and less physical realism because reactions are authored rather than dynamically simulated.

An alternative option is for us to use Unity's physics system to determine how the enemy moves in response to a punch. The implementation would involve applying forces to a rigged character to produce dynamic reactions. Potential costs of this option include the additional engineering time to configure the character's physics rig and tune applied forces, a more complex debugging and testing to prevent unexpected poses or unstable movement, and additional work to ensure the enemy can recover to a valid gameplay state.

Our last option would be to delay committing to either approach until more of the game is implemented or real motion-capture input becomes available. The downsides to this option are that it would cause delays in our decisions about animation and gameplay integration, potentially require rework if other systems are developed around incompatible assumptions,  and cause us to have less time for integration, testing, and polishing before the final demonstration. Although waiting for real input could provide useful information, we can begin prototyping both approaches with simulated inputs. Deferring the decision is therefore not necessary to make initial progress.

# ANALYSIS

Keyframe animation gives us greater control over how the enemy responds to successful hits. We can define a small set of recognizable reactions and connect them to gameplay events, making the system relatively straightforward to implement and maintain. This approach also supports our development timeline because we can create and test enemy reactions using simulated input before integrating the motion-capture hardware. We can adjust individual animations without needing to retune an entire physics system.

A key consideration is gameplay consistency. Our game is intended for a broad audience, and players may vary in movement speed, range, and the force of their punches. Predefined reactions allow us to standardize the enemy's response rather than making it entirely dependent on the physical characteristics of each input. However, predefined enemy reactions does not automatically make the game more accessible, since players must still be able to trigger attacks reliably. However, separating reaction selection from raw punch force gives us greater control over the gameplay experience. The main drawback is that repeated animations may feel predictable or less physically convincing. We can mitigate this risk to the game experience by creating distinct reactions for different hit categories and expanding the animation set if time permits.

Another advantage of keyframe animation is that it fits into our existing asset development workflow. Our team can record base enemy reactions using Optitrack’s preexisting motion-capture technology, then refine the recorded movements in Blender before importing them into Unity. This allows us to reuse recorded movements while still having control over the final appearance and timing of each reaction. We can also organize reactions around gameplay categories, such as head and body hits, allowing the hit-detection system to determine which animation should play. This separation makes it easier to modify individual reactions without changing the underlying hit-detection or gameplay logic.

Physics-driven animation could make the enemy feel more dynamic by allowing its movement to reflect the direction and magnitude of a punch. This may create more varied and physically convincing reactions than a predefined animation system. However, achieving reliable results requires additional configuration, runtime resources, and tuning.

Unity's physics system uses simulated forces and torques to determine movement [1], while ragdolls combine rigid bodies, colliders, and joints to simulate articulated characters [2]. Configuring these components introduces additional engineering work because the team would need to set up the character's physics rig, adjust joint constraints, and tune how forces affect different parts of the enemy's body. Changes to the character's rig or proportions could also require revisiting these configurations.

There are also runtime performance considerations. Unity's physics system operates on a fixed timestep, independently of the rendering frame rate. Its default fixed timestep is 0.02 seconds, equivalent to 50 physics updates per second. When a frame takes longer than expected, Unity may need to perform multiple physics updates in the following frame to catch up. This additional simulation work increases CPU usage and can contribute to frame delays or stuttering if the system cannot keep up [3]. A ragdoll character introduces multiple rigid bodies and joints that must be processed during these updates. Although the performance impact of a single enemy would need to be measured in our actual implementation, this introduces additional runtime overhead that we would otherwise avoid with predefined reactions.

Another consideration is synchronizing physics-driven movement with the game's animation and rendering updates. If the physics simulation falls behind, the enemy's movement may appear inconsistent or delayed relative to gameplay events [3]. This is particularly relevant to our project because Unity must already process incoming motion-capture data, hit detection, and other gameplay logic. We want enemy reactions to provide immediate and visually understandable feedback when a punch lands.

Finally, physics-driven reactions introduce additional gameplay state management. Unlike a predefined animation, where the enemy has an authored starting and ending pose, a physics-driven reaction can leave the character in different positions depending on the simulated forces. We would need to implement recovery behavior to return the enemy to a valid stance and account for cases such as repeated hits, unexpected rotations, or movement outside the intended gameplay boundaries.

For our project, unpredictable motion-capture inputs could make these behaviors more difficult to tune consistently. For example, an unusually strong or poorly directed input might cause an unexpected rotation or pose that interferes with subsequent gameplay. These are potential risks rather than observed problems, since we have not yet tested the system with real input.

Physics-driven reactions could be appropriate if physical realism were a central requirement. However, our primary goal is to demonstrate motion-capture technology through a reliable, approachable game. The additional implementation complexity, runtime considerations, and testing requirements may not provide enough benefit to justify the cost within our timeline.

Deferring the decision preserves flexibility while we wait for real motion-capture input. Testing with actual users could reveal movement patterns that are difficult to anticipate through simulation alone. However, we can already identify our primary requirements: reactions should be recognizable, gameplay should remain predictable, and development should proceed without depending on hardware availability. Simulated input allows us to test the initial implementation before hardware integration. Delaying the decision could also leave related systems without a clear design direction and reduce the time available for refinement. We should therefore make a preliminary decision now and revisit it only if implementation or user testing reveals significant problems.

# RECOMMENDATION AND VERIFICATION PLAN

After assessing our options, we recommend pursuing keyframe-based enemy reactions. Our priority is to create an engaging and reliable boxing experience that demonstrates motion-capture technology to a broad audience. We do not need fully physics-driven enemy movement to achieve this goal.

Keyframe animation gives us greater control over enemy reactions, allows us to standardize gameplay outcomes, and supports development with simulated input before hardware integration. Although physics-driven reactions could provide greater physical realism, their additional implementation and tuning requirements are not justified by our current project goals. We can still use Unity's physics system for collision detection and other appropriate gameplay mechanics without making the enemy's overall reaction dependent on simulated forces.

We will validate the decision in three stages. Stage 1 focuses on simulated input. First, we implement a small set of enemy reactions and trigger them using simulated punch events. We then verify that each supported hit category triggers the intended animation, that the enemy returns to its normal state, and that repeated hits do not cause animation conflicts or invalid gameplay states.

Stage 2 then addresses the hardware integration. Once motion-capture hardware is available, we will test a range of punch directions, movement speeds, and hit locations. Then, we can identify cases where punches are not recognized or trigger unintended reactions and adjust hit detection and reaction selection as needed.

By stage 3, we can move to user testing. During winter term, we will evaluate whether players can reliably trigger and recognize enemy reactions. We’ll observe whether the reactions communicate successful hits and whether differences in movement speed or range prevent players from interacting with the game effectively.

In addition to checking whether reactions function correctly, we will evaluate how responsive and consistent they are. We can measure the time between a successful hit being detected and the corresponding animation beginning to ensure that reactions provide timely feedback. We will also monitor frame rate during gameplay to identify performance issues during motion-capture processing and enemy animation. During hardware integration, we can record successful and unsuccessful hit detections across different movement speeds and directions to identify inconsistencies. These measurements will help us determine whether the chosen approach meets the responsiveness and reliability requirements of the demonstration.

Our implementation will be considered successful when we meet the following acceptance criteria. Every supported hit category triggers its intended reaction during simulated-input testing. The enemy consistently returns to a valid gameplay state after each reaction. Repeated hits do not cause persistent animation conflicts or invalid poses during defined test sequences.

We will revisit the decision if testing shows that keyframe animations cannot provide sufficiently responsive feedback or that dynamic physical reactions are necessary to meet the project's goals.

# CONSTRAINTS

Our first constraint is the motion-capture hardware itself. Real motion-capture input will not be available for user testing during early development. We must initially rely on simulated input and ensure that the reaction system can be developed independently of the hardware.

Another constraint is our development timeline. The decision affects how we allocate time for recording reference movements, creating animations, implementing gameplay, and testing the integrated system. Committing to an approach early will help us reserve sufficient time for integration and refinement before the final demonstration.

# DELEGATION AND VALIDATION

I used an AI model to identify relevant technical sources and considerations for comparing keyframe animation with physics-driven reactions and to summarize Unity specific considerations based on their documentation. I manually reviewed the sources to assess their relevance to our project and strengthen the analysis and recommendation.

The recommendation is based on our project goals, development timeline, and anticipated variability in motion-capture input. Unity's documentation supports the technical discussion of physics-driven character movement and the feasibility for us to implement it within our project, but it does not establish that keyframe animation is universally better.

AI was used to support research rather than make the final architectural decision. The team remains responsible for evaluating the evidence, reviewing the implementation, and determining whether the final system meets the project's requirements. AI was also used to write up this document after being given an outline of content written myself. I validated the result through proof-reading this document and editing down any irrelevant information regarding the project context.

References:

[1] Unity Technologies, “Introduction to Rigid Body Physics,” Unity Editor Unity Docs, May 02, 2024. https://docs.unity.com/en-us/engine/6000.5/manual/physics-section/physics-overview/rigidbody/rigidbodies-overview (accessed Oct. 25, 2026).

[2] Unity Technologies, “Ragdoll Physics,” Unity Editor Unity Docs. https://docs.unity.com/en-us/engine/6000.0/manual/physics-section/physics-overview/ragdoll (accessed Oct. 25, 2026).

[3] Unity Technologies, “Optimize the physics system for CPU usage,” Unity Editor Unity Docs. 

[https://docs.unity.com/en-us/engine/6000.5/manual/physics-section/physics-overview/physics-optimization/cpu](https://docs.unity.com/en-us/engine/6000.5/manual/physics-section/physics-overview/physics-optimization/cpu) (accessed Nov. 20, 2026).

Revision Log

| Reviewer         | Feedback                                                                                | Decision | Where and Why                                                                                                                                                                                                                                                                                                                                                                                            |
| ---------------- | --------------------------------------------------------------------------------------- | -------- | -------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------------- |
| Reviewer 1       | Clarify on how you are translating the player's movement.                               | Changed  | In the problem and context section, added “The cameras will stream tracked skeletal data into Motive, OptiTrack’s motion tracking software, which is connected to Unity via a Unity plugin.”                                                                                                                                                                                                             |
| Reviewer 1 and 2 | Consider combination of keyframe and physic-based as a credible option                  | Declined | When considering the categories of movement the enemy will exhibit in our game, the enemy will always remain stationary and only exert an attack or a reaction to an attack. A hybrid approach would require us to handle both implementations while also risking attacks and reactions being visually distinct, which would be detrimental to the short gameplay required by the nature of our project. |
| Reviewer 1       | Expand on the technical aspects of how physics can drive up costs of runtime            | Changed  | In the analysis section, I expanded on the CPU overhead that physics-based animation would entail and the possible negative effects that could have on gameplay. I also expanded on what implementation details would consume more time rather than leaving it at a general statement that configuring physics based reactions would be time-consuming.                                                  |
| Instructor       | Separate references section                                                             | Changed  | Added references section                                                                                                                                                                                                                                                                                                                                                                                 |
| Instructor       | Use paragraphs and complete sentence                                                    | Changed  | Removed bullet points and topic headers in favor of full paragraphs throughout the whole document, most evident in the Options section                                                                                                                                                                                                                                                                   |
| Instructor       | Avoid using the word ‘this’ without a noun attached as it can read as vague<br><br><br> | Changed  | Went through the whole document adding nouns after “this” and rewording vague references.                                                                                                                                                                                                                                                                                                                |
