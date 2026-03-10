using System.ComponentModel;

namespace ADATAuditProcessApp.ADATEnum
{
    public enum ADATEntities : byte
    {
        [Description("UserOnBoarding")]
        UserOnBoarding = 0,
        [Description("ClientOnBoarding")]
        ClientOnBoarding = 1,

    }
}
