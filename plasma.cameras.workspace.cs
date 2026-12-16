// #pl-version 1

using PlasmaBuild.Core.Configuration;
using PlasmaBuild.Core.Rules;

public class PlasmaCamerasWorkspace : WorkspaceRules
{
    public PlasmaCamerasWorkspace(BuildContext context) : base(context)
    {
        TargetNames.Add("CamerasPlugin");

        // Android builds the runtime plugin only.
        if (context.Platform != TargetPlatform.Android)
        {
            TargetNames.Add("EditorPluginCameras");
            TargetNames.Add("CamerasTest");
        }
    }
}
