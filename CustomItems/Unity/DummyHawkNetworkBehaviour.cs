using HawkNetworking;

namespace CustomItems.Unity
{
    public class DummyHawkNetworkBehaviour : HawkNetworkBehaviour
    {
        public string m_assetId = "";

        public override void Awake()
        {
            if(!string.IsNullOrEmpty(m_assetId))
            {
                assetID = m_assetId;
            }
        }
    }
}
