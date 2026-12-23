using Foundation;

namespace TestAjourEditor
{
	[Register("SceneDelegate")]
	public class SceneDelegate : MauiUISceneDelegate
	{
	}


	[Register("AppDelegate")]
    public class AppDelegate : MauiUIApplicationDelegate
    {
        protected override MauiApp CreateMauiApp() => MauiProgram.CreateMauiApp();
    }
}
