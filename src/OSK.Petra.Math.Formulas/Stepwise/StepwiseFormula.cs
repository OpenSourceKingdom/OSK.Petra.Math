using System.Collections.Generic;
using System.Linq;

namespace OSK.Petra.Math.Formulas.Stepwise;

/// <summary>
/// Provides a step wise formula
/// </summary>
public class StepwiseFormula : IFormula
{
    #region Variables

    private readonly Step[] _steps;

    #endregion

    #region Constructors

    /// <summary>
    /// Creates a stepwise formula that uses a collection of <see cref="Step"/>
    /// </summary>
    /// <param name="steps">The collection of steps</param>
    public StepwiseFormula(IEnumerable<Step> steps)
    {
        _steps = steps?.OrderBy(step => step.Value).ToArray() ?? [];
    }

    /// <summary>
    /// Creates a stepwise formula that uses a parameter list of <see cref="Step"/>
    /// </summary>
    /// <param name="steps">The collection of steps</param>
    public StepwiseFormula(params Step[] steps)
    {
        _steps = steps?.OrderBy(step => step.Value).ToArray() ?? [];
    }

    #endregion

    #region IFormula

    /// <inheritdoc/>
    public double Calculate(double value)
    {
        for (var index = _steps.Length - 1; index >= 0; index--)
        {
            if (_steps[index].Value <= value)
            {
                return _steps[index].Output;
            }
        }

        return value;
    }

    #endregion
}
