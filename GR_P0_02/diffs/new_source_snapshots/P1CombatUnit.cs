using UnityEngine;

namespace GreyRidge.P1
{
    /// <summary>
    /// GR-P0-02 P0-D-01: unified contract for every formal combat unit that participates in
    /// elimination checks. Non-combat entities (engineer, supply truck, buildings) do not
    /// implement this interface. New combat unit types join the check by implementing this
    /// interface and calling P1BattleManager.RegisterCombatUnit during setup/init.
    /// </summary>
    public interface IP1CombatUnit
    {
        int CombatTeam { get; }
        bool IsCombatAlive { get; }
    }

    internal static class P1CombatUnitUtil
    {
        /// <summary>
        /// A registered combat unit counts only while it is a live, non-destroyed, active
        /// component with an enabled GameObject and its own alive/HP checks passing.
        /// </summary>
        public static bool IsLiving(IP1CombatUnit unit)
        {
            if (unit == null) return false;
            Object obj = unit as Object;
            if (obj == null) return false; // Unity destroyed object
            if (!obj) return false;
            MonoBehaviour behaviour = unit as MonoBehaviour;
            if (behaviour != null && !behaviour.isActiveAndEnabled) return false;
            GameObject go = obj as GameObject;
            if (go != null && !go.activeInHierarchy) return false;
            return unit.IsCombatAlive;
        }
    }
}