# 📐 Automated Quadratic Equation Regex Solver

A WPF-based desktop application designed to parse and solve quadratic equations directly from raw string inputs, featuring complex root evaluation and fault-tolerant coefficient extraction.

## ⚡ Key Features

* **Natural String Parsing:** Users can input full equations (e.g., `2x^2 + 4x - 5`) instead of splitting values into isolated input fields.
* **Complex Numbers Support:** Full evaluation of negative discriminants ($D < 0$), outputting precise complex conjugate roots in $a \pm bi$ format.
* **Edge-Case Tolerance:** Automatically handles implicit coefficients (e.g., translating a standalone `-x^2` or `+x` into `-1` and `1` respectively).

## 🛠 Engineering & Algorithmic Highlights

### 1. Regex Tokenization
The core engine utilizes a robust Regular Expression pattern with **named capturing groups** (`(?<a>...)`, `(?<b>...)`, `(?<c>...)`) to isolate mathematical elements safely, ignoring whitespace variance:
```csharp
@"(?<a>-?\d*\.?\d*)x\^2(?:\s*\+\s*(?<b>-?\d*\.?\d*)x)?(?:\s*\+\s*(?<c>-?\d*\.?\d*))?"
```

### 2. Floating-Point Precision Protection

To counteract IEEE 754 floating-point inaccuracies, the solver implements epsilon-based validation rather than direct zero-equality checks when evaluating the quadratic nature of the function:

```csharp
if (Math.Abs(a) < 1e-9) // Safeguard against illegal linear mutations
```

### 3. Defensive Parsing Pipeline

The ParseCoefficient routine intercepts string formatting anomalies, filtering structural prefix signs (+ / -) and utilizing explicit format-catching blocks to guarantee execution fallback without throwing unhandled application crashes.

Developed as a showcase of string tokenization, regular expressions, and defensive state validation within the .NET ecosystem.