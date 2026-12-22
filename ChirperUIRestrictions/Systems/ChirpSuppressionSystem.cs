// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

using Game;
using Game.Triggers;
using Unity.Collections;
using Unity.Jobs;

namespace ChirperUIRestrictions.Systems
{
    /// <summary>
    /// "New chirps" not ticked: empties the queue of CreateChirpSystem right before it runs, so no chirp is created at all.
    /// The queue holds the chirp requests of TriggerSystem (Chirper accounts, services, brands) and of LifePathEventSystem
    /// (citizens). Nothing is changed in the city, ticking the box again lets new chirps through at once.
    /// </summary>
    public partial class ChirpSuppressionSystem : GameSystemBase
    {
        private CreateChirpSystem m_CreateChirpSystem;
        private int m_Suppressed;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_CreateChirpSystem = World.GetOrCreateSystemManaged<CreateChirpSystem>();
        }

        protected override void OnUpdate()
        {
            Setting settings = Mod.Settings;
            // CreateChirpSystem runs only in a city (not in the editor); its queue may not be touched otherwise.
            if (settings == null || settings.NewChirps || !m_CreateChirpSystem.Enabled)
            {
                return;
            }

            NativeQueue<ChirpCreationData> queue = m_CreateChirpSystem.GetQueue(out JobHandle writers);
            writers.Complete();
            int count = queue.Count;
            if (count == 0)
            {
                return;
            }

            queue.Clear();
            int before = m_Suppressed;
            m_Suppressed += count;
            // Not every time: a busy city requests a chirp every few seconds.
            if (before == 0 || before / 100 != m_Suppressed / 100)
            {
                Mod.log.Info($"New chirps suppressed: {m_Suppressed} since the game started");
            }
        }
    }
}
