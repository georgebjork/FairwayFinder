namespace FairwayFinder.Landing;

/// <summary>Values the pages share. Change them here, not in the markup.</summary>
public static class Site
{
    public const string Name = "Parsec Golf";
    public const string Url = "https://parsecgolf.com";
    /// <summary>The domain without its scheme, for text that shows an address.</summary>
    public const string Domain = "parsecgolf.com";
    public const string Description =
        "Log your round hole by hole, see where your strokes go, and settle side games with friends. A golf stat tracker for iPhone.";

    // Same link as Invites:AppInstallUrl in the Api/Admin appsettings. Swap for the App Store
    // listing at launch.
    public const string AppInstallUrl = "https://testflight.apple.com/join/rscJqcFW";
    public const string AppInstallLabel = "Join the beta on TestFlight";

    /// <summary>Credited in the "Built with Parsec Golf" footer of every public profile page.</summary>
    public const string Author = "George Bjork";
}
