# C# OOP: Animals and UFO Craft

This project is a small C# console application that demonstrates core
object-oriented programming concepts: inheritance, method overriding, and
interfaces.

The code defines an `Animal` base class with common behaviors and three
derived classes (`Dog`, `Cat`, `Bird`), plus an `IUFO` interface implemented by
three different UFO ship types.

---

## Project Structure

- `Animal` base class
  - Methods: `move()`, `sleep()`, `eat()`
- `Dog`, `Cat`, `Bird` classes
  - Inherit from `Animal`
  - Add methods like `sing()`, `wash()`, `turnAround()`

- `IUFO` interface
  - Methods: `fly()`, `goToHyperspace()`, `land()`
- `SmallCraft`, `LargeCraft`, `BossCraft` classes
  - Implement all `IUFO` methods with different console output

- `Program.cs`
  - Instantiates `Dog`, `Cat`, `Bird` and calls all their methods.
  - Instantiates `SmallCraft`, `LargeCraft`, `BossCraft` and calls the `IUFO`
    interface methods on each.

---

## Concepts Demonstrated

- **Inheritance:** `Dog`, `Cat`, and `Bird` share core behavior via `Animal`.
- **Polymorphism:** Common interfaces for different UFO types via `IUFO`.
- **Encapsulation & Method Design:** Each method prints a clear, descriptive
  message to the console.

This kind of structure is a typical first step toward more complex domain
models and game logic with polymorphic behavior.
