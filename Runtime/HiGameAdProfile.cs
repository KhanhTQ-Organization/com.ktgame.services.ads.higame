using com.ktgame.services.ads.publisher;

namespace com.ktgame.services.ads.higame
{
	public sealed class HiGameAdProfile : AdCappingProfile
	{
		private void Reset()
		{
			InterCapping = HiGameAdPublisherExtension.DefaultInter;
			OpenCapping = HiGameAdPublisherExtension.DefaultOpen;
		}
	}
}
