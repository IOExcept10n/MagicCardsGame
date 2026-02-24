using System;
using System.Linq;
using System.Text.RegularExpressions;
using MIDIFrogs.CardGame.Assets.Scripts.Characters.Feedback.Actions;

namespace MIDIFrogs.CardGame.Characters.Feedback.Editor
{
    public static class FeedbackActionTypeCache
    {
        // Finds all occurencies before capital letters
        private static readonly Regex PascalCaseRegex = new("(?<!^)(?=[A-Z])", RegexOptions.Compiled);

        public static readonly Type[] Types;

        static FeedbackActionTypeCache()
        {
            Types = AppDomain.CurrentDomain
                .GetAssemblies()
                .SelectMany(a => a.GetTypes())
                .Where(t =>
                    !t.IsAbstract &&
                    typeof(FeedbackAction).IsAssignableFrom(t))
                .OrderBy(t => t.Name)
                .ToArray();
        }

        public static string GetVisualName(string typeName)
        {
            string modifiedName = typeName.Replace("FeedbackAction", string.Empty);
            string shortName = modifiedName[(modifiedName.LastIndexOf('.') + 1)..];
            return PascalCaseRegex.Replace(shortName, " ");
        }
    }
}
