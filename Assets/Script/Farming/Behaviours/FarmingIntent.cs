using UnityEngine;

namespace FarmingGoap.Behaviours
{
    /// <summary>
    /// Stores the farming target selected by utility for this specific agent.
    /// This is local intent only, with no cross-agent arbitration.
    /// </summary>
    public class FarmingIntent : MonoBehaviour
    {
        [SerializeField] private CropBehaviour targetCrop;
        [SerializeField] private string targetGoal;
        [SerializeField] private float targetUtility;

        public CropBehaviour TargetCrop => this.targetCrop;
        public string TargetGoal => this.targetGoal;
        public float TargetUtility => this.targetUtility;

        public bool TryGetTargetCrop(out CropBehaviour crop)
        {
            crop = this.targetCrop;
            return crop != null;
        }

        public void SetIntent(CropBehaviour crop, string goal, float utility)
        {
            this.targetCrop = crop;
            this.targetGoal = goal ?? string.Empty;
            this.targetUtility = utility;
        }

        public void ClearIntent()
        {
            this.targetCrop = null;
            this.targetGoal = string.Empty;
            this.targetUtility = 0f;
        }
    }
}
