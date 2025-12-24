# 2D Platformer – Unity Assignment

## 🎮 Controls

### PC (Keyboard / Controller)
- Move: A / D or Arrow Keys
- Jump: Space
- Attack: Left Mouse / Controller Button

### Mobile
- Left Button: Move Left
- Right Button: Move Right
- Jump Button: Jump
- Attack Button: Attack

Mobile controls are automatically enabled on Android/iOS builds.

## Cross-Platform Input Handling
The project uses Unity’s **New Input System** with a centralized input handler.
PC input (keyboard/controller) is handled through Input Actions, while mobile input is handled via on-screen UI buttons.
Both input sources update the same internal input state, ensuring consistent gameplay behavior across platforms.
Platform differences are managed using compile-time platform checks.

## Multiplayer Scalability
The codebase is structured to be **multiplayer-ready**.
All input handling is gated behind an input-authority check, ensuring only the owning player instance can generate input.
Gameplay systems such as movement, combat, and animation are decoupled from direct input sources, allowing easy integration with networking solutions without refactoring.

## Performance Considerations
Performance is optimized by using compile-time platform checks instead of runtime polling and event-driven input handling for mobile UI.
Physics, animation, and visual logic are separated to reduce unnecessary processing.
No dynamic object creation occurs during gameplay, ensuring stable performance on both PC and mobile devices.


## 👤 Author
Name: Kunal Kapadane
Role: Unity Developer
