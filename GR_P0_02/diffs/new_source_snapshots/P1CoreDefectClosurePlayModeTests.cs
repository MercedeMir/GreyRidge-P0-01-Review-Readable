#if GREYRIDGE_P1_TESTS
// GR-P0-02 regression tests (P0-D-01 / P0-D-02 / P0-D-04).
// These tests drive the real P1BattleManager, P1BaseSystem, P1TankSystem and P1Artillery runtime
// components (no mock data for the defect paths). Where a deterministic isolated state is needed
// (paused manager, injected supply, direct private Tick invocation) the test explicitly says so.
using System.Collections;
using System.Reflection;
using System.Text.RegularExpressions;
using NUnit.Framework;
using UnityEngine;
using UnityEngine.TestTools;
using GreyRidge.P1;

namespace GreyRidge.P1.Tests.PlayMode
{
    public class P1CoreDefectClosurePlayModeTests
    {
        private const BindingFlags Priv = BindingFlags.Instance | BindingFlags.NonPublic;
        private GameObject _go;
        private P1BattleManager _mgr;
        private P1BaseSystem Bs { get { return _mgr.BaseSystem; } }

        [UnitySetUp]
        public IEnumerator SetUp()
        {
            _go = new GameObject("GR_P0_02_CoreDefectClosure_Test");
            _mgr = _go.AddComponent<P1BattleManager>();
            // Pause immediately before the first Update so no background tick pre-assigns missions/queues.
            SetField(_mgr, "paused", true);
            yield return null;
        }

        [UnityTearDown]
        public IEnumerator TearDown()
        {
            if (_go != null) Object.Destroy(_go);
            yield return null;
        }

        // ------------------------------------------------------------------ helpers
        private static void SetField(object target, string name, object value)
        {
            FieldInfo f = target.GetType().GetField(name, Priv);
            Assert.IsNotNull(f, "missing field " + name + " on " + target.GetType().Name);
            f.SetValue(target, value);
        }

        private static object GetField(object target, string name)
        {
            FieldInfo f = target.GetType().GetField(name, Priv);
            Assert.IsNotNull(f, "missing field " + name + " on " + target.GetType().Name);
            return f.GetValue(target);
        }

        private static object Invoke(object target, string name, params object[] args)
        {
            MethodInfo m = target.GetType().GetMethod(name, Priv);
            Assert.IsNotNull(m, "missing method " + name + " on " + target.GetType().Name);
            return m.Invoke(target, args);
        }

        private void EvaluateVictory()
        {
            Invoke(_mgr, "EvaluateVictoryGdd");
        }

        private void TickRedAI()
        {
            Invoke(Bs, "TickRedAI", 1.0f);
        }

        private void TickRedArtilleryTargeting()
        {
            Invoke(_mgr.Tanks, "TickRedArtilleryTargeting");
        }

        private P1Unit FirstUnit(int team)
        {
            for (int i = 0; i < _mgr.Units.Count; i++) if (_mgr.Units[i].team == team) return _mgr.Units[i];
            return null;
        }

        private void KillInfantry(int team)
        {
            for (int i = 0; i < _mgr.Units.Count; i++) if (_mgr.Units[i].team == team) _mgr.Units[i].alive = false;
        }

        private void KillTank(int team)
        {
            for (int i = 0; i < _mgr.Tanks.Tanks.Count; i++) if (_mgr.Tanks.Tanks[i].team == team) _mgr.Tanks.Tanks[i].alive = false;
        }

        private void KillArtillery(int team)
        {
            for (int i = 0; i < _mgr.Tanks.Artillery.Count; i++) if (_mgr.Tanks.Artillery[i].team == team) _mgr.Tanks.Artillery[i].alive = false;
        }

        private void KillAntiArmor(int team)
        {
            for (int i = 0; i < _mgr.Tanks.AntiArmor.Count; i++) if (_mgr.Tanks.AntiArmor[i].team == team) _mgr.Tanks.AntiArmor[i].alive = false;
        }

        private P1Building FindBuilding(int team, int kind)
        {
            for (int i = Bs.Buildings.Count - 1; i >= 0; i--)
            {
                P1Building b = Bs.Buildings[i];
                if (b != null && b.alive && b.team == team && b.kind == kind) return b;
            }
            return null;
        }

        private static readonly int[] RedKinds = { P1BaseRules.KindFob, P1BaseRules.KindBarracks, P1BaseRules.KindArmorFactory, P1BaseRules.KindArtilleryFactory, P1BaseRules.KindResearchCenter };
        private static readonly float[][] RedPositions =
        {
            new[] { P1BaseRules.AiRedFobX, P1BaseRules.AiRedFobZ },
            new[] { P1BaseRules.AiRedBarracksX, P1BaseRules.AiRedBarracksZ },
            new[] { P1BaseRules.AiRedArmorX, P1BaseRules.AiRedArmorZ },
            new[] { P1BaseRules.AiRedArtilleryX, P1BaseRules.AiRedArtilleryZ },
            new[] { P1BaseRules.AiRedResearchX, P1BaseRules.AiRedResearchZ },
        };

        /// <summary>Place and immediately complete the requested red buildings using real AiPlace/AddProgress APIs.</summary>
        private void BuildRed(params int[] kinds)
        {
            Bs.Supply[1] = 1000;
            SetField(Bs, "aiStage", 2); // past the opening base-stage early-return script; production/research logic is what we test
            for (int k = 0; k < kinds.Length; k++)
            {
                int kind = kinds[k];
                int idx = System.Array.IndexOf(RedKinds, kind);
                Assert.GreaterOrEqual(idx, 0, "unknown red test building kind " + kind);
                string why;
                Vector3 pos = new Vector3(RedPositions[idx][0], 0f, RedPositions[idx][1]);
                Assert.IsTrue(Bs.AiPlace(1, kind, pos, 180, out why), "AiPlace " + P1BaseRules.KindKey(kind) + " failed: " + why);
                P1Building b = FindBuilding(1, kind);
                Assert.IsNotNull(b, "placed red building found: " + P1BaseRules.KindKey(kind));
                b.AddProgress(100f);
                Assert.AreEqual(2, b.state, "red building completed: " + P1BaseRules.KindKey(kind));
            }
        }

        // ------------------------------------------------------------------ P0-D-01: elimination includes all combat units
        [UnityTest]
        public IEnumerator P0D01_InfantryDead_TankAlive_NotEliminated_ThenTankDead_Eliminated()
        {
            yield return null;
            Assert.IsTrue(_mgr.HasLivingCombatUnits(0));
            KillInfantry(0); KillArtillery(0); KillAntiArmor(0);
            Assert.IsTrue(_mgr.Tanks.Tanks[0].alive, "blue tank still alive");
            Assert.AreEqual(1, _mgr.LivingCombatUnitCount(0), "only blue tank remains a living combat unit");
            EvaluateVictory();
            Assert.IsFalse((bool)GetField(_mgr, "gameOver"), "blue must not be eliminated while its tank survives");
            KillTank(0);
            EvaluateVictory();
            Assert.IsTrue((bool)GetField(_mgr, "gameOver"), "blue eliminated once all combat units are dead");
            Assert.AreEqual("eliminated", (string)GetField(_mgr, "lastEndReason"));
            StringAssert.Contains("RED", (string)GetField(_mgr, "resultText"));
        }

        [UnityTest]
        public IEnumerator P0D01_InfantryDead_FieldGunAlive_NotEliminated_ThenGunDead_Eliminated()
        {
            yield return null;
            KillInfantry(0); KillTank(0); KillAntiArmor(0);
            Assert.IsTrue(_mgr.Tanks.Artillery[0].alive, "blue field gun still alive");
            Assert.AreEqual(1, _mgr.LivingCombatUnitCount(0));
            EvaluateVictory();
            Assert.IsFalse((bool)GetField(_mgr, "gameOver"), "blue must not be eliminated while its field gun survives");
            KillArtillery(0);
            EvaluateVictory();
            Assert.IsTrue((bool)GetField(_mgr, "gameOver"));
            Assert.AreEqual("eliminated", (string)GetField(_mgr, "lastEndReason"));
        }

        [UnityTest]
        public IEnumerator P0D01_InfantryDead_AntiArmorAlive_NotEliminated_ThenAntiArmorDead_Eliminated()
        {
            yield return null;
            KillInfantry(0); KillTank(0); KillArtillery(0);
            Assert.IsTrue(_mgr.Tanks.AntiArmor[0].alive, "blue anti-armor squad still alive");
            Assert.AreEqual(1, _mgr.LivingCombatUnitCount(0));
            EvaluateVictory();
            Assert.IsFalse((bool)GetField(_mgr, "gameOver"), "blue must not be eliminated while its anti-armor squad survives");
            KillAntiArmor(0);
            EvaluateVictory();
            Assert.IsTrue((bool)GetField(_mgr, "gameOver"));
            Assert.AreEqual("eliminated", (string)GetField(_mgr, "lastEndReason"));
        }

        [UnityTest]
        public IEnumerator P0D01_RedAllCombatDead_RedEliminated_BlueWins()
        {
            yield return null;
            KillInfantry(1); KillTank(1); KillArtillery(1); KillAntiArmor(1);
            Assert.AreEqual(0, _mgr.LivingCombatUnitCount(1));
            EvaluateVictory();
            Assert.IsTrue((bool)GetField(_mgr, "gameOver"));
            Assert.AreEqual("eliminated", (string)GetField(_mgr, "lastEndReason"));
            StringAssert.Contains("BLUE", (string)GetField(_mgr, "resultText"));
        }

        [UnityTest]
        public IEnumerator P0D01_BothTeamsAllCombatDead_IsDrawAllDead_NoDuplicateSettlement()
        {
            yield return null;
            for (int t = 0; t < 2; t++) { KillInfantry(t); KillTank(t); KillArtillery(t); KillAntiArmor(t); }
            Assert.IsFalse(_mgr.HasLivingCombatUnits(0));
            Assert.IsFalse(_mgr.HasLivingCombatUnits(1));
            EvaluateVictory();
            Assert.IsTrue((bool)GetField(_mgr, "gameOver"));
            Assert.AreEqual("draw_all_dead", (string)GetField(_mgr, "lastEndReason"));
            Assert.AreEqual("DRAW", (string)GetField(_mgr, "resultText"));
            EvaluateVictory(); // settled state must not be re-settled/overwritten
            Assert.AreEqual("draw_all_dead", (string)GetField(_mgr, "lastEndReason"));
            Assert.AreEqual("DRAW", (string)GetField(_mgr, "resultText"));
        }

        [UnityTest]
        public IEnumerator P0D01_EngineerAndSupplyTruckAlive_DoNotCountAsCombatUnits()
        {
            yield return null;
            KillInfantry(0); KillTank(0); KillArtillery(0); KillAntiArmor(0);
            P1Engineer eng = Bs.Engineer(0, 0);
            P1SupplyTruck truck = Bs.Truck(0, 0);
            Assert.IsNotNull(eng); Assert.IsNotNull(truck);
            Assert.IsTrue(eng.alive, "engineer alive");
            Assert.IsTrue(truck.alive, "supply truck alive");
            Assert.IsFalse(_mgr.HasLivingCombatUnits(0), "engineer/truck are non-combat and must not prevent elimination");
            EvaluateVictory();
            Assert.IsTrue((bool)GetField(_mgr, "gameOver"));
            Assert.AreEqual("eliminated", (string)GetField(_mgr, "lastEndReason"));
        }

        [UnityTest]
        public IEnumerator P0D01_HqDestroyed_KeepsBaseDestroyedPriority()
        {
            yield return null;
            // Kill all blue combat units first, then destroy blue HQ: base_destroyed must win over eliminated.
            KillInfantry(0); KillTank(0); KillArtillery(0); KillAntiArmor(0);
            P1Building hq = FindBuilding(0, P1BaseRules.KindHq);
            Assert.IsNotNull(hq);
            hq.ApplyDamage(99999f, "p0d01_hq_test", Bs);
            Assert.IsFalse(hq.alive);
            Assert.IsTrue(Bs.BaseEliminated[0], "destroying HQ with no FOB sets BaseEliminated[0]");
            EvaluateVictory();
            Assert.IsTrue((bool)GetField(_mgr, "gameOver"));
            Assert.AreEqual("base_destroyed", (string)GetField(_mgr, "lastEndReason"), "base_destroyed priority must remain first");
        }

        [UnityTest]
        public IEnumerator P0D01_ActualDeath_Destroy_DuplicateRegistration_NoDoubleCount()
        {
            yield return null;
            int before = _mgr.LivingCombatUnitCount(0);
            Assert.Greater(before, 3);
            P1Unit u = FirstUnit(0);
            Assert.IsNotNull(u);
            // Duplicate registrations must be de-duplicated by the HashSet.
            _mgr.RegisterCombatUnit(u);
            _mgr.RegisterCombatUnit(u);
            _mgr.RegisterCombatUnit(u);
            Assert.AreEqual(before, _mgr.LivingCombatUnitCount(0), "duplicate registration must not inflate count");
            // Real death lifecycle: P1Unit.TakeDamage sets alive=false and deactivates the GameObject.
            u.TakeDamage(99999f, _mgr, null);
            Assert.IsFalse(u.alive);
            Assert.IsFalse(u.gameObject.activeInHierarchy);
            Assert.AreEqual(before - 1, _mgr.LivingCombatUnitCount(0), "dead/inactive unit pruned exactly once");
            Assert.AreEqual(before - 1, _mgr.LivingCombatUnitCount(0), "repeated queries must not double-remove");
            // Real Unity destroy lifecycle on a tank.
            P1Tank tank = _mgr.Tanks.Tanks[0];
            int beforeTank = _mgr.LivingCombatUnitCount(0);
            Object.Destroy(tank.gameObject);
            yield return null;
            Assert.AreEqual(beforeTank - 1, _mgr.LivingCombatUnitCount(0), "destroyed tank pruned exactly once");
            Assert.AreEqual(beforeTank - 1, _mgr.LivingCombatUnitCount(0), "stable after destroyed reference cleanup");
        }

        // ------------------------------------------------------------------ P0-D-02: red AI production rejection no longer aborts Tick
        [UnityTest]
        public IEnumerator P0D02_TankRejected_NoFob_ContinuesToResearch_RealRejectionBranch()
        {
            yield return null;
            BuildRed(P1BaseRules.KindFob, P1BaseRules.KindBarracks, P1BaseRules.KindArmorFactory, P1BaseRules.KindArtilleryFactory, P1BaseRules.KindResearchCenter);
            P1Building fob = FindBuilding(1, P1BaseRules.KindFob);
            Assert.IsNotNull(fob);
            // Simulate FOB not yet completed (construction state): fobsAny=1, fobsBuilt=0; real production gate must reject.
            fob.state = 1;
            fob.progress = 0.15f;
            // Also keep barracks under construction so the infantry decision does not mask the FOB production gate.
            P1Building bar = FindBuilding(1, P1BaseRules.KindBarracks);
            Assert.IsNotNull(bar);
            bar.state = 1;
            bar.progress = 0.15f;
            Bs.Supply[1] = 1000;
            Bs.Manpower[1] = 50;
            SetField(Bs, "aiStage", 2);
            LogAssert.Expect(LogType.Log, new Regex("PROD_REJECTED team=1 unit=main_battle_tank reason=requires_fob"));
            TickRedAI();
            Assert.AreEqual(0, Bs.QueueCount(1), "tank rejected, no unit queued");
            Assert.AreEqual(1000 - P1TechRules.Cost(P1TechRules.TechArmor), Bs.Supply[1], "only research cost deducted; no phantom tank/gun/infantry charge");
            Assert.IsTrue(Bs.researchActive[1], "research decision still executes after tank/gun/infantry FOB rejection");
            Assert.AreEqual(P1TechRules.TechArmor, Bs.researchTech[1]);
        }

        [UnityTest]
        public IEnumerator P0D02_TankRejected_InsufficientSupply_ContinuesToResearch_RealRejectionBranch()
        {
            yield return null;
            BuildRed(P1BaseRules.KindFob, P1BaseRules.KindArmorFactory, P1BaseRules.KindResearchCenter);
            Bs.Supply[1] = 140; // < TankSupply 150; < FieldGun 120 is irrelevant (no arty factory); >= Armor tech 90+40 reserve
            Bs.Manpower[1] = 50;
            SetField(Bs, "aiStage", 2);
            LogAssert.Expect(LogType.Log, new Regex("PROD_REJECTED team=1 unit=main_battle_tank reason=insufficient_supply"));
            TickRedAI();
            Assert.AreEqual(0, Bs.QueueCount(1), "tank rejected due to supply shortage");
            Assert.AreEqual(140 - P1TechRules.Cost(P1TechRules.TechArmor), Bs.Supply[1], "research cost deducted exactly once, tank cost not deducted");
            Assert.IsTrue(Bs.researchActive[1], "research starts after tank production rejection");
            Assert.AreEqual(P1TechRules.TechArmor, Bs.researchTech[1]);
        }

        [UnityTest]
        public IEnumerator P0D02_TankRejected_FieldGunStillQueues_RealRejectionBranch()
        {
            yield return null;
            BuildRed(P1BaseRules.KindFob, P1BaseRules.KindArmorFactory, P1BaseRules.KindArtilleryFactory, P1BaseRules.KindResearchCenter);
            Bs.Supply[1] = 130; // Tank(150) rejected, FieldGun(120) affordable; research center already built so no auto-placement charge
            Bs.Manpower[1] = 50;
            SetField(Bs, "aiStage", 2);
            LogAssert.Expect(LogType.Log, new Regex("PROD_REJECTED team=1 unit=main_battle_tank reason=insufficient_supply"));
            TickRedAI();
            Assert.AreEqual(1, Bs.QueueCount(1), "field gun decision continues after tank rejection");
            Assert.AreEqual(P1BaseRules.UnitFieldGun, Bs.QueueHead(1));
            Assert.AreEqual(130 - P1BaseRules.FieldGunSupply, Bs.Supply[1], "only field gun cost deducted once");
        }

        [UnityTest]
        public IEnumerator P0D02_TankRejected_InfantryStillQueues_RealRejectionBranch()
        {
            yield return null;
            BuildRed(P1BaseRules.KindFob, P1BaseRules.KindBarracks, P1BaseRules.KindArmorFactory);
            Bs.Supply[1] = 60; // Tank(150) rejected, infantry(50) affordable
            Bs.Manpower[1] = 50;
            SetField(Bs, "aiStage", 2);
            LogAssert.Expect(LogType.Log, new Regex("PROD_REJECTED team=1 unit=main_battle_tank reason=insufficient_supply"));
            TickRedAI();
            Assert.AreEqual(1, Bs.QueueCount(1), "infantry decision continues after tank rejection");
            Assert.AreEqual(P1BaseRules.UnitInfantry, Bs.QueueHead(1));
            Assert.AreEqual(60 - Bs.InfSupplyCostFor(1), Bs.Supply[1], "only infantry cost deducted once");
        }

        [UnityTest]
        public IEnumerator P0D02_QueueFull_DoesNotStopResearchDecision()
        {
            yield return null;
            BuildRed(P1BaseRules.KindFob, P1BaseRules.KindArmorFactory, P1BaseRules.KindResearchCenter);
            Bs.Supply[1] = 1000;
            Bs.Manpower[1] = 50;
            SetField(Bs, "aiStage", 2);
            string why;
            for (int k = 0; k < P1BaseRules.QueueCap; k++)
                Assert.GreaterOrEqual(Bs.QueueUnit(1, P1BaseRules.UnitTank, out why), 0, "pre-fill queue: " + why);
            Assert.AreEqual(P1BaseRules.QueueCap, Bs.QueueCount(1));
            int supplyBefore = Bs.Supply[1];
            TickRedAI();
            Assert.AreEqual(P1BaseRules.QueueCap, Bs.QueueCount(1), "full queue is not overfilled or duplicated");
            Assert.IsTrue(Bs.researchActive[1], "research still starts while production queue is full");
            Assert.AreEqual(supplyBefore - P1TechRules.Cost(P1TechRules.TechArmor), Bs.Supply[1], "no extra production charge");
        }

        [UnityTest]
        public IEnumerator P0D02_AllProductionUnavailable_NoIllegalQueueOrCharge()
        {
            yield return null;
            SetField(Bs, "aiStage", 2);
            Bs.Supply[1] = 0;
            Bs.Manpower[1] = 0;
            int bldBefore = Bs.Buildings.Count;
            TickRedAI();
            Assert.AreEqual(0, Bs.QueueCount(1), "no production queued");
            Assert.AreEqual(0, Bs.Supply[1], "no illegal supply deduction");
            Assert.IsFalse(Bs.researchActive[1], "no research started without center/supply");
            Assert.AreEqual(bldBefore, Bs.Buildings.Count, "no building placed without supply");
        }

        [UnityTest]
        public IEnumerator P0D02_MultipleTicks_NoDuplicateQueueOrRepeatedCharge()
        {
            yield return null;
            BuildRed(P1BaseRules.KindFob, P1BaseRules.KindArmorFactory, P1BaseRules.KindResearchCenter);
            Bs.Supply[1] = 1000;
            Bs.Manpower[1] = 50;
            SetField(Bs, "aiStage", 2);
            TickRedAI();
            Assert.AreEqual(1, Bs.QueueCount(1), "first tick queues exactly one unit");
            Assert.AreEqual(P1BaseRules.UnitTank, Bs.QueueHead(1));
            Assert.IsTrue(Bs.researchActive[1], "first tick also starts research");
            int supplyAfterFirst = Bs.Supply[1];
            int headAfterFirst = Bs.QueueHead(1);
            for (int k = 0; k < 5; k++) TickRedAI();
            Assert.AreEqual(1, Bs.QueueCount(1), "repeated ticks do not enqueue duplicates while queue non-empty");
            Assert.AreEqual(headAfterFirst, Bs.QueueHead(1), "queue head unchanged");
            Assert.AreEqual(supplyAfterFirst, Bs.Supply[1], "repeated ticks do not deduct resources again");
        }

        // ------------------------------------------------------------------ P0-D-04: player artillery semantics
        [UnityTest]
        public IEnumerator P0D04_PlayerContinuousFire_Cancel_NewMissionOverrides_AmmoExhaustion()
        {
            yield return null;
            P1Artillery a = _mgr.Tanks.Artillery[0];
            Assert.IsNotNull(a);
            Assert.IsTrue(a.alive);
            Vector3 targetA = new Vector3(50f, 0f, 52f); // 24 m from blue gun at (26,52), empty ground
            Assert.IsTrue(a.SetMission(targetA, "player"));
            Assert.IsTrue(a.hasMission);
            Assert.AreEqual("player", a.MissionVia);
            int serial0 = a.MissionSerial;

            // Continuous fire: mission stays active across multiple reload/aim cycles.
            int guard = 0;
            while (a.shotsFired < 3 && guard++ < 600) a.Tick(0.2f);
            Assert.GreaterOrEqual(a.shotsFired, 3, "player fires continuously until canceled/empty");
            Assert.IsTrue(a.hasMission, "mission remains active while ammo remains");
            Assert.AreEqual(serial0, a.MissionSerial, "continuous fire does not reissue mission");
            Assert.AreEqual("player", a.MissionVia);

            // Cancel: no further shots, in-flight shell (if any) still resolves.
            a.ClearMission();
            Assert.IsFalse(a.hasMission);
            Assert.AreEqual("", a.MissionVia);
            int shotsAtCancel = a.shotsFired;
            for (int k = 0; k < 100; k++) a.Tick(0.2f);
            Assert.AreEqual(shotsAtCancel, a.shotsFired, "cancel stops all future shots");
            Assert.IsFalse(a.ShellInFlight, "any already-fired shell finishes and is cleared");

            // New mission overwrites old task, resets aim timer, and fires only the new task.
            Assert.IsTrue(a.SetMission(targetA, "player"));
            int serialA = a.MissionSerial;
            for (int k = 0; k < 12; k++) a.Tick(0.1f); // start aiming, not yet fired
            Vector3 targetB = new Vector3(40f, 0f, 40f); // different point, still in [18,75] from (26,52)
            Assert.IsTrue(a.SetMission(targetB, "player"));
            Assert.Greater(a.MissionSerial, serialA, "new mission increments task serial");
            Assert.AreEqual(0f, a.AimTimer, 1e-5f, "new mission resets aim timer");
            Assert.AreEqual("player", a.MissionVia);
            int shotsBeforeB = a.shotsFired;
            float aimAfterB = 0f;
            bool sawAimProgress = false;
            for (int k = 0; k < 80 && a.shotsFired == shotsBeforeB; k++) { a.Tick(0.1f); if (a.AimTimer > 0.1f) { sawAimProgress = true; aimAfterB = a.AimTimer; } }
            Assert.IsTrue(sawAimProgress, "new mission aims (AimTimer accumulates)");
            Assert.GreaterOrEqual(a.shotsFired, shotsBeforeB + 1, "new mission eventually fires");
            Assert.GreaterOrEqual(a.shotsFired, 4);

            // Fire until magazine empty at a safe empty point; mission ends and no further shots occur.
            Assert.IsTrue(a.SetMission(targetA, "player"));
            guard = 0;
            while (a.shells > 0 && guard++ < 1500) a.Tick(0.2f);
            Assert.AreEqual(0, a.shells, "all shells consumed");
            Assert.IsFalse(a.hasMission, "mission ends when ammunition reaches zero");
            Assert.AreEqual("", a.MissionVia);
            int finalShots = a.shotsFired;
            for (int k = 0; k < 200; k++) a.Tick(0.2f);
            Assert.AreEqual(finalShots, a.shotsFired, "ammo exhausted -> no further shots");
            Assert.AreEqual("弹药耗尽", a.stateLabel);
            Assert.IsFalse(a.ShellInFlight, "last shell resolved once");
        }

        [UnityTest]
        public IEnumerator P0D04_InFlightShell_StillResolvesOnce_AfterCancelAndNewMission()
        {
            yield return null;
            P1Artillery a = _mgr.Tanks.Artillery[0];
            P1Tank redTank = _mgr.Tanks.Tanks[1];
            Assert.IsNotNull(redTank);
            // Put the red tank in range of the blue gun at (26,52): (70,45) is ~44.5 m away.
            redTank.transform.position = new Vector3(70f, 0f, 45f);
            Physics.SyncTransforms();
            float hpBefore = redTank.hp;
            Assert.IsTrue(a.SetMission(redTank.transform.position, "player"));
            int guard = 0;
            while (a.shotsFired < 1 && guard++ < 200) a.Tick(0.1f);
            Assert.AreEqual(1, a.shotsFired, "first shell fired");
            Assert.IsTrue(a.ShellInFlight, "shell is in flight at the moment of cancel");
            // Cancel while the shell is mid-flight: shell must not disappear or duplicate.
            a.ClearMission();
            Assert.IsFalse(a.hasMission);
            Assert.IsTrue(a.ShellInFlight, "ClearMission does not kill an in-flight shell");
            guard = 0;
            while (a.ShellInFlight && guard++ < 100) a.Tick(0.1f);
            Assert.IsFalse(a.ShellInFlight, "in-flight shell resolves after cancel");
            float damageAfterCancel = hpBefore - redTank.hp;
            Assert.Greater(damageAfterCancel, 0f, "canceled mission's already-fired shell still deals damage");
            Assert.LessOrEqual(damageAfterCancel, P1ArtilleryRules.CenterDamage + 0.01f, "shell damage settled exactly once");

            // New mission while another shell is in flight: old shell resolves, new task replaces old task.
            a.shells = 2; // keep test fast; two shells left for overwrite verification
            redTank.hp = redTank.maxHp;
            hpBefore = redTank.hp;
            Assert.IsTrue(a.SetMission(redTank.transform.position, "player"));
            guard = 0;
            while (a.shotsFired < 2 && guard++ < 200) a.Tick(0.1f);
            Assert.IsTrue(a.ShellInFlight, "second shell in flight");
            Vector3 newPoint = new Vector3(50f, 0f, 52f);
            Assert.IsTrue(a.SetMission(newPoint, "player"));
            Assert.IsTrue(a.ShellInFlight, "SetMission preserves already-fired shell");
            Assert.AreEqual(0f, a.AimTimer, 1e-5f, "SetMission resets aim timer for new task");
            int serialNew = a.MissionSerial;
            guard = 0;
            while (a.ShellInFlight && guard++ < 100) a.Tick(0.1f);
            Assert.IsFalse(a.ShellInFlight);
            float dmg2 = hpBefore - redTank.hp;
            Assert.Greater(dmg2, 0f, "old in-flight shell resolves after new mission is assigned");
            Assert.LessOrEqual(dmg2, P1ArtilleryRules.CenterDamage + 0.01f, "old shell resolved exactly once after overwrite");
            Assert.IsTrue(a.hasMission, "new mission still active");
            Assert.AreEqual(serialNew, a.MissionSerial, "resolving old shell does not reset new mission");
        }

        [UnityTest]
        public IEnumerator P0D04_SetDestination_ClearsMission_KeepsInFlightShellAlive()
        {
            yield return null;
            P1Artillery a = _mgr.Tanks.Artillery[0];
            Vector3 missionPoint = new Vector3(50f, 0f, 52f);
            Assert.IsTrue(a.SetMission(missionPoint, "player"));
            Assert.IsTrue(a.hasMission);
            int serialBefore = a.MissionSerial;
            for (int k = 0; k < 20; k++) a.Tick(0.1f); // aligned/aiming
            a.SetDestination(new Vector3(40f, 0f, 52f));
            Assert.IsFalse(a.hasMission, "movement order clears old fire mission");
            Assert.AreEqual("", a.MissionVia);
            Assert.Greater(a.MissionSerial, serialBefore);
            Assert.AreEqual(0f, a.AimTimer, 1e-5f);
            // Ticking while moving/deploying must not throw or fire; mission is gone.
            int shots = a.shotsFired;
            for (int k = 0; k < 40; k++) a.Tick(0.1f);
            Assert.AreEqual(shots, a.shotsFired, "no firing while moving with cleared mission");
        }

        // ------------------------------------------------------------------ P0-D-04: red AI re-evaluation
        [UnityTest]
        public IEnumerator P0D04_RedAi_SelectsTarget_Retargets_OnDeathOrOutOfRange_ClearsAndDoesNotResetAim()
        {
            yield return null;
            P1Artillery redArt = _mgr.Tanks.Artillery[1];
            P1Tank blueTank = _mgr.Tanks.Tanks[0];
            P1AntiArmorSquad blueAt = _mgr.Tanks.AntiArmor[0];
            Assert.IsNotNull(redArt); Assert.IsNotNull(blueTank); Assert.IsNotNull(blueAt);
            // Keep blue infantry out of range so candidate ordering is deterministic and observable.
            for (int i = 0; i < _mgr.Units.Count; i++)
                if (_mgr.Units[i].team == 0) _mgr.Units[i].transform.position = new Vector3(10f, 0.8f, 40f);
            // Put blue tank inside red gun range at (60,52) -> 36 m from red gun at (96,52).
            blueTank.transform.position = new Vector3(60f, 0f, 52f);
            Physics.SyncTransforms();

            TickRedArtilleryTargeting();
            Assert.IsTrue(redArt.hasMission, "red AI assigns a fire mission to a valid in-range target");
            Assert.AreEqual("ai", redArt.MissionVia);
            Assert.AreEqual(blueTank.transform.position.x, redArt.missionPoint.x, 0.2f, "priority target = blue tank x");
            Assert.AreEqual(blueTank.transform.position.z, redArt.missionPoint.z, 0.2f, "priority target = blue tank z");
            int serialTank = redArt.MissionSerial;
            int guard = 0;

            // Repeated evaluation with unchanged target must NOT reissue mission or reset aimTimer.
            guard = 0;
            while (redArt.AimTimer <= 0.1f && redArt.shotsFired == 0 && guard++ < 80) redArt.Tick(0.1f);
            float aimBefore = redArt.AimTimer;
            Assert.Greater(aimBefore, 0.1f, "aim timer progressed with a stable target before firing");
            Assert.AreEqual(0, redArt.shotsFired);
            int shotsBefore = redArt.shotsFired;
            TickRedArtilleryTargeting();
            Assert.AreEqual(serialTank, redArt.MissionSerial, "unchanged target keeps mission serial");
            Assert.AreEqual(aimBefore, redArt.AimTimer, 1e-5f, "AI re-eval does not reset aimTimer");
            // Continue until fire; one shell per aim cycle.
            while (redArt.shotsFired == shotsBefore && guard++ < 100) redArt.Tick(0.1f);
            Assert.AreEqual(shotsBefore + 1, redArt.shotsFired, "red AI fires at the valid target");
            redArt.ClearMission(); // reset this shot cycle before retarget checks

            // Target moves out of range -> AI replaces with next valid candidate (blue AT at ~50 m).
            Assert.IsTrue(redArt.SetMission(new Vector3(60f, 0f, 52f), "ai"));
            int serialMove = redArt.MissionSerial;
            blueTank.transform.position = new Vector3(10f, 0f, 40f); // out of 75 m range
            Physics.SyncTransforms();
            TickRedArtilleryTargeting();
            Assert.IsTrue(redArt.hasMission, "AI replaces out-of-range target with another valid target");
            Assert.AreNotEqual(serialMove, redArt.MissionSerial);
            Assert.AreEqual("ai", redArt.MissionVia);
            Assert.AreEqual(blueAt.transform.position.x, redArt.missionPoint.x, 0.2f, "replacement target = blue anti-armor x");
            Assert.AreEqual(blueAt.transform.position.z, redArt.missionPoint.z, 0.2f, "replacement target = blue anti-armor z");

            // Old target dies and no valid target remains -> AI clears mission; repeated eval is stable (no thrash).
            blueAt.alive = false;
            TickRedArtilleryTargeting();
            Assert.IsFalse(redArt.hasMission, "AI clears mission when no valid target remains");
            int serialCleared = redArt.MissionSerial;
            for (int k = 0; k < 5; k++) TickRedArtilleryTargeting();
            Assert.IsFalse(redArt.hasMission, "stays idle with no valid targets");
            Assert.AreEqual(serialCleared, redArt.MissionSerial, "no high-frequency mission switching with no targets");

            // Target death while mission active -> retargets to next valid target (blue AT restored and in range).
            redArt.shells = P1ArtilleryRules.ShellsMax;
            blueTank.alive = true;
            blueTank.transform.position = new Vector3(60f, 0f, 52f);
            blueAt.alive = true;
            Physics.SyncTransforms();
            TickRedArtilleryTargeting();
            Assert.IsTrue(redArt.hasMission);
            int serialOnTank = redArt.MissionSerial;
            blueTank.alive = false; // old target dies
            TickRedArtilleryTargeting();
            Assert.IsTrue(redArt.hasMission, "AI re-evaluates after target death and keeps firing at remaining target");
            Assert.Greater(redArt.MissionSerial, serialOnTank);
            Assert.AreEqual(blueAt.transform.position.x, redArt.missionPoint.x, 0.2f);

            // HUD-facing state stays consistent with mission state.
            Assert.IsTrue(redArt.hasMission && redArt.MissionVia == "ai");
            redArt.ClearMission();
            redArt.Tick(0.1f);
            Assert.IsFalse(redArt.hasMission);
            Assert.AreEqual("就绪", redArt.stateLabel, "HUD state returns to ready after mission cleared");
        }

        [UnityTest]
        public IEnumerator P0D04_RedAi_NoValidTarget_InitialEvaluationDoesNotAssignMission()
        {
            yield return null;
            P1Artillery redArt = _mgr.Tanks.Artillery[1];
            // Move every blue combat unit out of the red gun's [18,75] range.
            for (int i = 0; i < _mgr.Units.Count; i++) if (_mgr.Units[i].team == 0) _mgr.Units[i].transform.position = new Vector3(5f, 0.8f, 5f);
            for (int i = 0; i < _mgr.Tanks.Tanks.Count; i++) if (_mgr.Tanks.Tanks[i].team == 0) _mgr.Tanks.Tanks[i].transform.position = new Vector3(5f, 0f, 5f);
            for (int i = 0; i < _mgr.Tanks.AntiArmor.Count; i++) if (_mgr.Tanks.AntiArmor[i].team == 0) _mgr.Tanks.AntiArmor[i].transform.position = new Vector3(5f, 0f, 5f);
            Physics.SyncTransforms();
            for (int k = 0; k < 3; k++) TickRedArtilleryTargeting();
            Assert.IsFalse(redArt.hasMission, "no mission assigned with no valid target");
            Assert.AreEqual(0, redArt.MissionSerial, "no mission churn/serial increments with no targets");
        }
    }
}
#endif