using System.Collections.Generic;
using System.Linq;

namespace WorldBetweenAnswers
{
    public sealed class ValidationResult
    {
        public readonly List<string> Issues = new List<string>();
        public readonly List<string> Passed = new List<string>();
        public bool Ok => Issues.Count == 0;
    }

    /// <summary>
    /// Automated level validator. A generated route is accepted only if it is physically reachable
    /// by this protagonist, respects every module's camera grammar, contains the mission, and
    /// cannot deliver its revelation before the facts it depends on.
    /// </summary>
    public static class RouteValidator
    {
        public static ValidationResult Validate(GeneratedWorld world, MissionPlan plan, StoryState story, PlayerCapabilities capabilities)
        {
            var result = new ValidationResult();

            // 1. Reachability: every hop is a legal jump or has a solution this protagonist owns.
            int abilityCrossings = 0;
            foreach (var hop in world.Hops)
            {
                if (hop.Solutions == null || hop.Solutions.Length == 0)
                {
                    if (!capabilities.CanJump(hop.From, hop.To, out string reason))
                        result.Issues.Add($"Module {hop.ModuleIndex:00}, {hop.Label}: {reason}.");
                }
                else if (!hop.Solutions.Contains(capabilities.Ability))
                {
                    result.Issues.Add($"Module {hop.ModuleIndex:00}, {hop.Label}: needs {string.Join(" or ", hop.Solutions)}, but {plan.Protagonist.Name} has {capabilities.Ability}.");
                }
                else abilityCrossings++;
            }
            result.Passed.Add($"{world.Hops.Count} crossings reachable ({abilityCrossings} through {plan.Protagonist.Ability}); jump reach {capabilities.MaxGap:0.00} m, rise {capabilities.MaxRise:0.00} m.");

            // 2. Camera grammar.
            foreach (var module in world.Modules)
            {
                var moduleDomain = DomainLibrary.Get(module.Domain);
                foreach (var mode in module.SupportedModes)
                    if (!moduleDomain.SupportsCamera(mode))
                        result.Issues.Add($"Module {module.Index:00} ({module.Kind}) declares {mode.Label()}, which {moduleDomain.Name} does not support.");
                if (!module.Supports(module.PreferredMode))
                    result.Issues.Add($"Module {module.Index:00} ({module.Kind}) prefers {module.PreferredMode.Label()} but does not support it.");
            }
            foreach (var zone in world.Zones)
                if (zone.Module == null || !zone.Module.Supports(zone.Mode))
                    result.Issues.Add($"A camera zone forces {zone.Mode.Label()} into a module that does not support it.");
            foreach (var mode in plan.Template.RequiredCameraModes)
            {
                bool present = mode == CameraMode.ThirdPerson
                    ? world.Modules.Any(m => m.PreferredMode == CameraMode.ThirdPerson)
                    : world.Zones.Any(z => z.Mode == mode);
                if (!present) result.Issues.Add($"The mission needs a {mode.Label()} section, but the route has none.");
            }
            result.Passed.Add($"Camera grammar holds for {world.Modules.Count} modules and {world.Zones.Count} camera zones.");

            // 3. Mission contents.
            if (world.CluesPlaced < plan.CluesRequired)
                result.Issues.Add($"Only {world.CluesPlaced} of {plan.CluesRequired} pieces of evidence could be placed.");
            if (plan.Template.IsFinale)
            {
                if (world.Arena == null || world.Modules.Last().Kind != ModuleKind.FinalArena)
                    result.Issues.Add("The finale must end in the Measure's arena.");
                else if (world.Arena.SocketCount < 3)
                    result.Issues.Add("The reckoning needs at least three Counterproof sockets.");
                result.Passed.Add("The route ends before the Measure.");
            }
            else
            {
                if (world.Altar == null || world.Modules.Last().Kind != ModuleKind.Altar)
                    result.Issues.Add("The route must end at the Counterproof.");
                result.Passed.Add($"{world.CluesPlaced} pieces of evidence placed; the route ends at the Counterproof.");
            }
            int timed = world.Hops.Count(h => h.Label != null && h.Label.Contains("timed"));
            if (timed > 0) result.Passed.Add($"{timed} timed crossings onto drifting islands, checked at their rest positions.");

            // 4. Narrative order.
            var learnable = new HashSet<StoryFact>(story.Facts);
            learnable.UnionWith(plan.Template.GuaranteedFacts);
            if (world.Has(ModuleKind.QuietField)) learnable.Add(StoryFact.QuietObserved);
            foreach (var fact in plan.Revelation.Requires)
                if (!learnable.Contains(fact))
                    result.Issues.Add($"\"{plan.Revelation.Title}\" would arrive before the player can learn {fact}.");
            result.Passed.Add($"\"{plan.Revelation.Title}\" cannot arrive before its prerequisites.");

            return result;
        }
    }
}
