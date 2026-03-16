using System.Collections.Generic;
using VirtoCommerce.Platform.Core.Settings;

namespace AndrewEhloOrg.TestR.Core;

public static class ModuleConstants
{
    public static class Security
    {
        public static class Permissions
        {
            public const string Access = "test-r:access";
            public const string Create = "test-r:create";
            public const string Read = "test-r:read";
            public const string Update = "test-r:update";
            public const string Delete = "test-r:delete";

            public static string[] AllPermissions { get; } =
            [
                Access,
                Create,
                Read,
                Update,
                Delete,
            ];
        }
    }

    public static class Settings
    {
        public static class General
        {
            public static SettingDescriptor TestREnabled { get; } = new()
            {
                Name = "TestR.Enabled",
                GroupName = "TestR|General",
                ValueType = SettingValueType.Boolean,
                DefaultValue = false,
            };

            public static IEnumerable<SettingDescriptor> AllGeneralSettings
            {
                get
                {
                    yield return TestREnabled;
                }
            }
        }

        public static IEnumerable<SettingDescriptor> AllSettings
        {
            get
            {
                return General.AllGeneralSettings;
            }
        }
    }
}
