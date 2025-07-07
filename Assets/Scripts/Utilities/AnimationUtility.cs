namespace App.Runtime.Utilities
{
    public static class AnimatorString
    {
        public static class Agent
        {
            public static readonly string WalkTrigger = "Walk";
            public static readonly string RunTrigger = "Run";
            public static readonly string AttackTrigger = "Attack";
            public static readonly string JumpTrigger = "Jump";
            public static readonly string GotHitTrigger = "GotHit";
            public static readonly string DeadTrigger = "Dead";
            public static readonly string GroundedTrigger = "Grounded";

            public static readonly string IsAttackSingle = "IsAttacking";
            public static readonly string IsWalking = "IsWalking";
            public static readonly string IsRunning = "IsRunning";
            public static readonly string IsFalling = "IsFalling";
            public static readonly string IsBlocking = "IsBlocking";
            public static readonly string IsAttackCombo = "IsAttackingCombo";
            public static readonly string CanMove = "CanMove";
        }
        public static class NPC
        {
            public static readonly string Attack01Trigger = "Attack01";
            public static readonly string Attack02Trigger = "Attack02";
            public static readonly string Attack03Trigger = "Attack03";
        }
    }
}