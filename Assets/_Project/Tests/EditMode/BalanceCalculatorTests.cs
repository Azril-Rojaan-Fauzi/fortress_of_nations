using System;
using NUnit.Framework;
using UnityEngine;
using FortressOfNations.Data;

namespace FortressOfNations.Tests.EditMode
{
    public class BalanceCalculatorTests
    {
        [Test]
        public void Scout_ThreatAndReward_MatchBalancingSheet()
        {
            float threat = BalanceCalculator.CalculateThreatFromStats(
                hp: 60f,
                damage: 6f,
                cooldown: 1.0f,
                armor: 0.05f,
                rangeMult: 1.0f,
                speed: 3.0f);

            int roundedThreat = Mathf.RoundToInt(threat);
            int reward = BalanceCalculator.CalculateReward(14f);

            Assert.AreEqual(417, roundedThreat);
            Assert.AreEqual(6, reward);
        }

        [Test]
        public void Carrier_ThreatAndReward_MatchBalancingSheet()
        {
            float threat = BalanceCalculator.CalculateThreatFromStats(
                hp: 240f,
                damage: 18f,
                cooldown: 2.0f,
                armor: 0.40f,
                rangeMult: 1.1f,
                speed: 1.0f);

            int roundedThreat = Mathf.RoundToInt(threat);
            int reward = BalanceCalculator.CalculateReward(115f);

            Assert.AreEqual(3564, roundedThreat);
            Assert.AreEqual(46, reward);
        }

        [Test]
        public void Drone_ThreatAndReward_MatchBalancingSheet()
        {
            float threat = BalanceCalculator.CalculateThreatFromStats(
                hp: 80f,
                damage: 10f,
                cooldown: 1.5f,
                armor: 0.10f,
                rangeMult: 1.3f,
                speed: 2.5f);

            int roundedThreat = Mathf.RoundToInt(threat);
            int reward = BalanceCalculator.CalculateReward(28f);

            Assert.AreEqual(809, roundedThreat);
            Assert.AreEqual(11, reward);
        }

        [Test]
        public void ThreatPerCost_AllThreeEnemiesAreBalancedWithin15Percent()
        {
            float scoutTpc = BalanceCalculator.CalculateThreatPerCost(
                BalanceCalculator.CalculateThreatFromStats(60f, 6f, 1.0f, 0.05f, 1.0f, 3.0f), 14f);
            float carrierTpc = BalanceCalculator.CalculateThreatPerCost(
                BalanceCalculator.CalculateThreatFromStats(240f, 18f, 2.0f, 0.40f, 1.1f, 1.0f), 115f);
            float droneTpc = BalanceCalculator.CalculateThreatPerCost(
                BalanceCalculator.CalculateThreatFromStats(80f, 10f, 1.5f, 0.10f, 1.3f, 2.5f), 28f);

            float average = (scoutTpc + carrierTpc + droneTpc) / 3f;

            Assert.AreEqual(29.9f, average, 0.1f);
            Assert.IsTrue(BalanceCalculator.IsThreatBalanced(scoutTpc, average));
            Assert.IsTrue(BalanceCalculator.IsThreatBalanced(carrierTpc, average));
            Assert.IsTrue(BalanceCalculator.IsThreatBalanced(droneTpc, average));
        }

        [Test]
        public void EffectiveDamage_ClampsArmorBetweenZeroAndNinetyPercent()
        {
            Assert.AreEqual(12f, BalanceCalculator.CalculateEffectiveDamage(20f, 0.40f), 0.001f);
            Assert.AreEqual(2f, BalanceCalculator.CalculateEffectiveDamage(20f, 0.99f), 0.001f);
            Assert.AreEqual(20f, BalanceCalculator.CalculateEffectiveDamage(20f, -0.5f), 0.001f);
        }

        [Test]
        public void RewardRounding_UsesMidpointAwayFromZero()
        {
            // 1.25 * 0.4 = 0.5 -> AwayFromZero rounds to 1
            Assert.AreEqual(1, BalanceCalculator.CalculateReward(1.25f));
            // 6.25 * 0.4 = 2.5 -> AwayFromZero rounds to 3
            Assert.AreEqual(3, BalanceCalculator.CalculateReward(6.25f));
        }

        [Test]
        public void TTE_And_LevelScaling_MatchBalancingSheet()
        {
            float towerLv2Tte = BalanceCalculator.CalculateTTE(160f, 84.4f);
            Assert.AreEqual(1.90f, towerLv2Tte, 0.01f);

            float scoutHpLv2 = BalanceCalculator.ScaleStatForLevel(60f, 0.06f, 2);
            float scoutHpLv5 = BalanceCalculator.ScaleStatForLevel(60f, 0.06f, 5);
            Assert.AreEqual(63.6f, scoutHpLv2, 0.05f);
            Assert.AreEqual(75.74f, scoutHpLv5, 0.05f);
        }
    }
}
