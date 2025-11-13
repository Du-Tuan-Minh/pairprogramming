using System.ComponentModel;

namespace RealTimeCollaborativeApp.Models.Enums;

public enum TestEnum
{
    [Description("Active User")]
    Active = 1,

    [Description("Inactive User")]
    Inactive = 2,

    [Description("Suspended User")]
    Suspended = 3
}
