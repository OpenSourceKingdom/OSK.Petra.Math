# OSK.Petra.Math

Reusable formulas for the numbers in a game, such as costs, rewards and experience. Code that uses a formula doesn't need to know which one it is,
so a game can be balanced by changing the formula, in code or in the Godot inspector.

## Packages

| Package | What it contains |
|---|---|
| `OSK.Petra.Math.Formulas` | Common functions as formulas that can be configured and reused |
| `OSK.Extensions.Petra.Math.Provisions` | Combines the formulas with provisions, to scale the costs of an economy |
| `OSK.Petra.Godot.Math.Formulas` | Resources to configure formulas in Godot |

## Formulas

Every formula implements `IFormula`, which has a single method, `Calculate`:

```csharp
// The cost of each unit: 50, plus 10 for every unit already owned
IFormula unitCost = PolynomialFormula.Linear(10, 50);
var cost = unitCost.Calculate(5); // 100
```

| Formula | Result for a value `x` | Useful for |
|---|---|---|
| `PolynomialFormula` | `a + bx + cx² + ...` | Steady or accelerating growth |
| `ExponentialFormula` | `constantˣ` | Growth by a percentage, such as 10% more each time |
| `LogarithmicFormula` | `coefficient * log(x)` | Growth that slows down |
| `StepwiseFormula` | The output of the highest step that `x` has reached | Tiers and brackets |

- `PolynomialFormula` has shortcuts for common cases: `Constant(5)`, `Linear(10, 50)` for `50 + 10x`, and `Create(1, 2, 3)` for `1 + 2x + 3x²`.
  For other powers, pass the terms to its constructor.
- `LogarithmicFormula` uses base 10 unless you pass another one, which must be greater than 1. Only use it for values above 0, as the logarithm
  of 0 is negative infinity.
- `StepwiseFormula` returns `x` itself if it's below the first step, so add a step at the lowest value you expect:

```csharp
// 1 below 10 kills, 2 from 10, and 3 from 25
var rewardTier = new StepwiseFormula(new Step(0, 1), new Step(10, 2), new Step(25, 3));
var tier = rewardTier.Calculate(12); // 2
```

For anything else, implement `IFormula` yourself.

## Scaling provisions

With `OSK.Extensions.Petra.Math.Provisions`, a `ProvisionScaler` applies a formula to [provisions](https://github.com/OpenSourceKingdom/OSK.Petra.Provisions),
such as the cost of a building:

```csharp
// Each building owned makes the next one 10% more expensive
var scaler = new ProvisionScaler(new ExponentialFormula(1.1), ScalingMode.Multiply);
var nextCost = scaler.Scale([new Provision(goldId, 100)], count: 2); // 121 gold
```

The formula is calculated with the count, and the `ScalingMode` decides what happens with the result:

| Mode | New amount |
|---|---|
| `Replace` (default) | The result |
| `Add` | The original amount + the result |
| `Subtract` | The original amount - the result |
| `Multiply` | The original amount * the result |
| `Divide` | The original amount / the result, or the original amount if the result is 0 |

To scale each provision differently, pass a strategy for each one. A strategy without an id is used for all the others:

```csharp
var scaler = new ProvisionScaler(
[
    new ProvisionScalingStrategy(goldId, new ExponentialFormula(1.1), ScalingMode.Multiply),
    new ProvisionScalingStrategy(PolynomialFormula.Linear(5), ScalingMode.Add)
]);
```

Provisions without any strategy keep their original amount.

## Godot

Export a `FormulaResource` to choose and configure any formula in the inspector:

```csharp
public partial class Shop : Node
{
    [Export]
    private FormulaResource _unitCost;

    private IFormula _formula;

    public override void _Ready() => _formula = _unitCost.GetFormula();

    public double GetCost(int unitsOwned) => _formula.Calculate(unitsOwned);
}
```

`GetFormula` creates a new formula on each call, so keep the result if you use it often.

Each formula has its own resource:

- `PolynomialFormulaResource`: Needs a term resource. Use `PolynomialSequentialTermResource` to list the coefficients in order of their power, or
  `PolynomialExplicitTermResource` to set the power of each term.
- `ExponentialFormulaResource`: Set the constant, as it starts at 0.
- `LogarithmicFormulaResource`: Set the coefficient, as it starts at 0. The base starts at 10.
- `StepwiseFormulaResource`: Add a `StepResource` for each step. Steps start at whole numbers.

# Documentation
A [Docs Page](https://opensourcekingdom.github.io/OSK.Petra.Math/index.html) is available to help with code search

# Contributions and Issues
Any and all contributions are appreciated! Please be sure to follow the branch naming convention OSK-{issue number}-{deliminated}-{branch}-{name} as current workflows rely on it for automatic issue closure. Please submit issues for discussion and tracking using the github issue tracker.
