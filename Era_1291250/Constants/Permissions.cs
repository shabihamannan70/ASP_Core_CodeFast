namespace Era_1291250.Constants
{
    public static class Permissions
    {
        public static List<string> GeneratePermissionsForModule(string module)
        {
            return new List<string>()
            {
                $"Permissions.{module}.View",
                $"Permissions.{module}.Create",
                $"Permissions.{module}.Edit",
                $"Permissions.{module}.Delete",
            };
        }

        public static class Trainees
        {
            public const string View = "Permissions.Trainees.View";
            public const string Create = "Permissions.Trainees.Create";
            public const string Edit = "Permissions.Trainees.Edit";
            public const string Delete = "Permissions.Trainees.Delete";
        }

        public static class Courses
        {
            public const string View = "Permissions.Courses.View";
            public const string Create = "Permissions.Courses.Create";
            public const string Edit = "Permissions.Courses.Edit";
            public const string Delete = "Permissions.Courses.Delete";
        }

        public static class Instructors
        {
            public const string View = "Permissions.Instructors.View";
            public const string Create = "Permissions.Instructors.Create";
            public const string Edit = "Permissions.Instructors.Edit";
            public const string Delete = "Permissions.Instructors.Delete";
        }

        public static class Branches
        {
            public const string View = "Permissions.Branches.View";
            public const string Create = "Permissions.Branches.Create";
            public const string Edit = "Permissions.Branches.Edit";
            public const string Delete = "Permissions.Branches.Delete";
        }

        public static class Roles
        {
            public const string View = "Permissions.Roles.View";
            public const string Create = "Permissions.Roles.Create";
            public const string Edit = "Permissions.Roles.Edit";
            public const string Delete = "Permissions.Roles.Delete";
        }
    }
}
