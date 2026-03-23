using Madbox.Levels.Rules;

namespace Madbox.Battle
{
    public sealed class KillAllEnemiesCompleteRuleHandler : RuleHandler<KillAllEnemiesCompleteRule>
    {
        public KillAllEnemiesCompleteRuleHandler(KillAllEnemiesCompleteRule rule)
            : base(rule)
        {
        }

        public override bool Evaluate(BattleGame game, out GameEndReason reason)
        {
            if (game.EnemyService.AliveEnemies == 0)
            {
                reason = Rule.CompletionReason;
                return true;
            }

            reason = GameEndReason.None;
            return false;
        }
    }
}
