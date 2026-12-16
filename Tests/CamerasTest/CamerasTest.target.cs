using PlasmaBuild.Core.Configuration;
using PlasmaBuild.Core.Rules;

/// Headless checks for the camera maths and the director's request rules. A console program without a window:
/// run it with the SDK's Binaries/<platform>_<config> directory on PATH.
public class CamerasTestTarget : TargetRules
{
    public CamerasTestTarget(BuildContext context) : base(context)
    {
        Type = TargetType.Executable;
        OutputName = "CamerasTest";
        OutputDirectory = PlasmaPackageSdk.PackageBinaryDirectory(context);
        UsePCHFiles = false;
        UseUnityBuild = false;
        TargetDependencies.Add("CamerasPlugin");

        // A desktop console program; an Android build of the package is its runtime plugins alone.
        SupportedPlatforms.Remove(TargetPlatform.Android);
        Enabled = context.Platform != TargetPlatform.Android;
        DisabledReason = "The test program runs on the desktop only; build the runtime targets for Android.";

        ExtraModules.Add("CamerasTestModule");
    }
}
