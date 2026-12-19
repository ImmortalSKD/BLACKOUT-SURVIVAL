using UnityEngine;
using Blackout.Inventory;

namespace Blackout.Core
{
    [CreateAssetMenu(menuName = "Blackout/District tuning")]
    public sealed class SurvivalTuning : ScriptableObject
    {
        [Range(480,720)] public int daySeconds = 600;
        [Min(0)] public int dailyFoodConsumption = 2, dailyFuelConsumption = 1, dailyWaterConsumption = 2;
        [Min(1)] public int packSlots = 12;
        public ItemDefinition[] items;
    }
}
