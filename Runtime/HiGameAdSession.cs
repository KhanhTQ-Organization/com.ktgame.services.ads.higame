using com.ktgame.services.ads.publisher;

namespace com.ktgame.services.ads.higame
{
	public static class HiGameAdSession
	{
		public const string InterKey = HiGameAdPublisherExtension.InterKey;
		public const string OpenKey = HiGameAdPublisherExtension.OpenKey;
		public static AdCappingSession Current => AdCappingSession.Current;
	}
}
