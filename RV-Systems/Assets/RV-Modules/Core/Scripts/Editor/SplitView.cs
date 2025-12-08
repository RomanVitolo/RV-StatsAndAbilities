using UnityEngine.UIElements;

namespace RV_Modules.Core.Scripts.Editor
{
    public class SplitView : TwoPaneSplitView
    {
        public new class UxmlFactory :  UxmlFactory<SplitView, UxmlTraits>{}
    }
}