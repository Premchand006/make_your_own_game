namespace WorldBetweenAnswers
{
    /// <summary>
    /// Every revelation in the game. The backbone runs:
    /// Quiet Is Chosen (Act I to II), then The Measure Was Right About Something (II to III),
    /// then The First Thing It Erased (IV), then A World That Can Disagree (V).
    /// Local revelations belong to one domain and can be rediscovered in new circumstances.
    /// </summary>
    public static class RevelationCanon
    {
        // ------------------------------------------------------------------ Backbone

        public static readonly Revelation QuietIsChosen = new Revelation
        {
            Id = "quiet-is-chosen",
            Title = "The Quiet Is Chosen",
            Text = "The symmetry is not decay. Something is deciding which version of events is allowed to survive, and it prunes the rest with great care. The oldest records give it a name: the Measure.",
            Requires = new[] { StoryFact.QuietObserved },
            Grants = new[] { StoryFact.MeasureIdentified },
            IsBackbone = true
        };

        public static readonly Revelation MeasureWasRight = new Revelation
        {
            Id = "measure-was-right",
            Title = "The Measure Was Right About Something",
            Text = "Settlements are still standing because the Measure intervened: floods turned aside, wars that ended before they began. It was built to hold a single account of events so the domains would stop tearing apart, and its first success taught it to mistake uniformity for peace. Destroying it carelessly would bring back the collapse it was built to prevent.",
            Requires = new[] { StoryFact.MeasureIdentified, StoryFact.CounterproofFound },
            Grants = new[] { StoryFact.MeasureOriginKnown },
            IsMajor = true,
            IsBackbone = true
        };

        public static readonly Revelation FirstThingErased = new Revelation
        {
            Id = "first-thing-erased",
            Title = "The First Thing It Erased",
            Text = "The Measure was built by a council that could not agree. Eleven voted for a single account and nine voted against, and the first thing the new Measure erased was the dissent of those nine, including their warning that a world unable to disagree would be unable to correct itself. Uniformity was mistaken for peace from the very first day.",
            Requires = new[] { StoryFact.MeasureOriginKnown, StoryFact.CounterproofFound },
            Grants = new[] { StoryFact.OriginSiteFound },
            IsBackbone = true
        };

        public static readonly Revelation WorldCanDisagree = new Revelation
        {
            Id = "world-can-disagree",
            Title = "A World That Can Disagree",
            Text = "The Measure no longer forces a single account. The domains reconnect, not because they agree, but because each can now hold a truth that another contradicts without either being erased.",
            Requires = new[] { StoryFact.OriginSiteFound },
            Grants = new[] { StoryFact.WorldCanDisagree },
            IsMajor = true,
            IsBackbone = true
        };

        // ------------------------------------------------------------------ Local truths

        public static readonly Revelation OathBrokenForSomeone = new Revelation
        {
            Id = "oath-broken-for-someone",
            Title = "The Oath Was Broken for Someone",
            Text = "The promise everyone calls selfish was broken on the night of the flood, to keep the lower road open for the people trapped outside. The official account kept the betrayal and erased the reason.",
            Requires = new[] { StoryFact.CounterproofFound },
            Grants = new[] { StoryFact.LocalTruthRestored },
            Domain = DomainId.BellForest
        };

        public static readonly Revelation RoomWasGivenAway = new Revelation
        {
            Id = "room-was-given-away",
            Title = "The Room Was Given Away",
            Text = "No one stole the room. A grieving household asked for it to be removed, and the Measure agreed. What it took along with the room was everyone who might have remembered it differently.",
            Requires = new[] { StoryFact.CounterproofFound, StoryFact.EchoReconstructed },
            Grants = new[] { StoryFact.LocalTruthRestored },
            Domain = DomainId.HouseOfSecondDoors
        };

        public static readonly Revelation DoorClosedFromInside = new Revelation
        {
            Id = "door-closed-from-inside",
            Title = "The Door Was Closed From Inside",
            Text = "The door was not sealed by the Quiet. It was closed from the inside, by someone who could not bear to be asked the question behind it. The Quiet only made sure no one would ever knock again.",
            Requires = new[] { StoryFact.CounterproofFound },
            Grants = new[] { StoryFact.LocalTruthRestored },
            Domain = DomainId.HouseOfSecondDoors
        };

        public static readonly Revelation BlameWasAssigned = new Revelation
        {
            Id = "blame-was-assigned",
            Title = "The Blame Was Assigned",
            Text = "The official story says one engineer let the dawn fail. The mechanism failed because the city stopped acknowledging the memories that powered it. Blaming one person was easier than remembering together.",
            Requires = new[] { StoryFact.CounterproofFound },
            Grants = new[] { StoryFact.LocalTruthRestored },
            Domain = DomainId.CityThatBorrowsDawn
        };

        public static readonly Revelation PrunedBranches = new Revelation
        {
            Id = "pruned-branches",
            Title = "The Pruned Branches",
            Text = "The Quiet pruned every branch that led to pain, and with them every branch that led to forgiveness. A future cannot heal from a wound it was never allowed to have.",
            Requires = new[] { StoryFact.CounterproofFound },
            Grants = new[] { StoryFact.LocalTruthRestored },
            Domain = DomainId.OrchardOfAlmosts
        };

        public static readonly Revelation ArchiveKeptALie = new Revelation
        {
            Id = "archive-kept-a-lie",
            Title = "The Archive Kept a Lie",
            Text = "One of the echoes is a deliberate lie, preserved as carefully as the truth. The archive never lied; it simply never chose. Over time the islanders stopped choosing too.",
            Requires = new[] { StoryFact.CounterproofFound, StoryFact.EchoReconstructed },
            Grants = new[] { StoryFact.LocalTruthRestored },
            Domain = DomainId.SaltArchive
        };

        public static readonly Revelation GuideWasForgotten = new Revelation
        {
            Id = "guide-was-forgotten",
            Title = "The Guide Was Forgotten Once",
            Text = "The guide everyone trusts was once forgotten and floated away. They came back wearing the role the settlement needed, and the settlement remembered the role instead of the person.",
            Requires = new[] { StoryFact.CounterproofFound },
            Grants = new[] { StoryFact.LocalTruthRestored },
            Domain = DomainId.StairSea
        };
    }
}
