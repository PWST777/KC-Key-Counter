using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace KC_Setup.Classes
{
    public static class Resources
    {
        public static class Titles {
            static string pathStart = Path.Combine(AppContext.BaseDirectory, "Resources", "UI");
            public readonly static Image Title = Image.FromFile(Path.Combine(pathStart, "TITLE.png"));
            public readonly static Image Rename = Image.FromFile(Path.Combine(pathStart, "RENAME.png"));
            public readonly static Image Color_Select = Image.FromFile(Path.Combine(pathStart, "COLOR_SELECT.png"));
            public readonly static Image Color_Scheme = Image.FromFile(Path.Combine(pathStart, "COLOR_SCHEME.png"));
        }

        public static class Icons {
            static string pathStart = Path.Combine(AppContext.BaseDirectory, "Resources", "UI", "Icons");
            public readonly static Image ConfirmIcon = Image.FromFile(Path.Combine(pathStart, "ConfirmIcon.png"));
            public readonly static Image CancelIcon = Image.FromFile(Path.Combine(pathStart, "CancelIcon.png"));
        }

        public static class Test {
            static string pathStart = Path.Combine(AppContext.BaseDirectory, "Resources", "UI", "test");
            public readonly static Image ConceptMouse = Image.FromFile(Path.Combine(pathStart, "cursorConcept.png"));
        }
    }
}
