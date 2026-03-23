using Madbox.Entities;
using Madbox.Levels.Rules;
using Madbox.Players;

namespace Madbox.Battle
{
    public sealed class PlayerDeathLoseRuleHandler : RuleHandler<PlayerDeathLoseRule>
    {
        public PlayerDeathLoseRuleHandler(PlayerDeathLoseRule rule)
            : base(rule)
        {
        }

        public override bool Evaluate(BattleGame game, out GameEndReason reason)
        {
            Player player = game.SessionPlayer;
            if (player == null)
            {
                reason = GameEndReason.None;
                return false;
            }

            Damageable damageable = player.GetComponent<Damageable>();
            if (damageable == null || damageable.IsAlive)
            {
                reason = GameEndReason.None;
                return false;
            }

            reason = Rule.CompletionReason;
            return true;
        }
    }
}
