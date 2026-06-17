// Author: František Holubec
// Created: 24.02.2026

using System;
using SocialXRClub.Replay.Strategies;

namespace SocialXRClub.Replay
{
    [Serializable]
    public class SimpleReplayHandler : ReplayHandler<PrefabReplayAgentSpawnStrategy>
    {
        public SimpleReplayHandler() { }
        public SimpleReplayHandler(ReplayScope scope) : base(scope) { }
    }
}
