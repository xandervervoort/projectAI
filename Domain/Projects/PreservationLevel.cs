using System.ComponentModel;

namespace IP.BL.Domain.Projects;

public enum PreservationLevel
{
    [Description("Stay as close to the original idea as possible. Only remove or replace what is strictly necessary to make the prompt work.")]
    Strict,
    [Description("Balanced between preserving and the original idea and improving the writing. Moderate rewritting is allowed")]
    Balanced,
    [Description("Feel free to replace and restructure freely, as long as the core message is kept intact.")]
    Free
}