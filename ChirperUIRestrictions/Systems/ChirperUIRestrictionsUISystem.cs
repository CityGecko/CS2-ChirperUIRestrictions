// Chirper & UI Restrictions for Cities: Skylines II
// Copyright (C) 2026 CityGecko
// Licensed under the GNU General Public License v3 or later. See LICENSE.

using Colossal.UI.Binding;
using Game;
using Game.Common;
using Game.Events;
using Game.Tools;
using Game.Triggers;
using Game.UI;
using Unity.Collections;
using Unity.Entities;

namespace ChirperUIRestrictions.Systems
{
    /// <summary>
    /// Tells the UI module what to hide (group "chirperUIRestrictions": showChirper, showJournal, showLifePath, showAdvisor, showRadio) and deletes the chirps
    /// when the button on the options page asks for it.
    /// </summary>
    public partial class ChirperUIRestrictionsUISystem : UISystemBase
    {
        public const string kGroup = "chirperUIRestrictions";

        /// <summary>Set by the options button, done in the next update (main thread, also while paused).</summary>
        public static bool DeleteRequested;

        /// <summary>Set by the options button "Clear event journal", done in the next update.</summary>
        public static bool ClearJournalRequested;

        private ValueBinding<bool> m_ShowChirper;
        private ValueBinding<bool> m_ShowJournal;
        private ValueBinding<bool> m_ShowLifePath;
        private ValueBinding<bool> m_ShowAdvisor;
        private ValueBinding<bool> m_ShowRadio;
        private EntityQuery m_ChirpQuery;
        private EntityQuery m_LifePathQuery;
        private EntityQuery m_CompletedJournalQuery;
        private EndFrameBarrier m_EndFrameBarrier;
        private EventJournalSystem m_EventJournalSystem;

        protected override void OnCreate()
        {
            base.OnCreate();
            m_EndFrameBarrier = World.GetOrCreateSystemManaged<EndFrameBarrier>();
            m_ChirpQuery = GetEntityQuery(ComponentType.ReadOnly<Chirp>(), ComponentType.Exclude<Deleted>(), ComponentType.Exclude<Temp>());
            m_LifePathQuery = GetEntityQuery(ComponentType.ReadWrite<LifePathEntry>());
            m_CompletedJournalQuery = GetEntityQuery(ComponentType.ReadOnly<EventJournalEntry>(), ComponentType.ReadOnly<EventJournalCompleted>(), ComponentType.Exclude<Deleted>());
            m_EventJournalSystem = World.GetOrCreateSystemManaged<EventJournalSystem>();
            AddBinding(m_ShowChirper = new ValueBinding<bool>(kGroup, "showChirper", true));
            AddBinding(m_ShowJournal = new ValueBinding<bool>(kGroup, "showJournal", true));
            AddBinding(m_ShowLifePath = new ValueBinding<bool>(kGroup, "showLifePath", true));
            AddBinding(m_ShowAdvisor = new ValueBinding<bool>(kGroup, "showAdvisor", true));
            AddBinding(m_ShowRadio = new ValueBinding<bool>(kGroup, "showRadio", true));
        }

        protected override void OnUpdate()
        {
            Setting settings = Mod.Settings;
            if (settings == null)
            {
                return;
            }

            // ValueBinding.Update sends only when the value changed.
            m_ShowChirper.Update(settings.ShowChirper);
            m_ShowJournal.Update(settings.ShowEventJournal);
            m_ShowLifePath.Update(settings.ShowFollowedCitizens);
            m_ShowAdvisor.Update(settings.ShowAdvisor);
            m_ShowRadio.Update(settings.ShowRadio);

            if (DeleteRequested)
            {
                DeleteRequested = false;
                DeleteAllChirps();
            }

            if (ClearJournalRequested)
            {
                ClearJournalRequested = false;
                ClearCompletedJournalEntries();
            }
        }

        /// <summary>
        /// Deletes the completed entries of the event journal (EventJournalCompleted), the running ones stay. Like chirps:
        /// Deleted at the end of the frame, the game's clean-up destroys them. Three things point at an entry:
        /// - EventJournalSystem.eventJournal, the list the journal panel shows: the entries are taken out, then
        ///   eventEntryAdded refreshes the panel (EventJournalUISystem updates its "events" binding).
        /// - JournalEvent.m_JournalEntity of the event: usually the event is gone already (m_Event is Null once it is deleted),
        ///   but a fire is completed as soon as it is out, while its event may still exist. That reference is set to Null,
        ///   the game's journal jobs check it with HasComponent/HasBuffer and skip it.
        /// - Nothing else: the entry has only EventJournalEntry, PrefabRef and its data/effect buffers.
        /// </summary>
        private void ClearCompletedJournalEntries()
        {
            NativeArray<Entity> entries = m_CompletedJournalQuery.ToEntityArray(Allocator.Temp);
            if (entries.Length == 0)
            {
                Mod.log.Info("Clear event journal: there are no completed entries");
                entries.Dispose();
                return;
            }

            var set = new NativeParallelHashSet<Entity>(entries.Length, Allocator.Temp);
            int eventLinks = 0;
            foreach (Entity entry in entries)
            {
                set.Add(entry);
                Entity journalEvent = EntityManager.GetComponentData<EventJournalEntry>(entry).m_Event;
                if (journalEvent != Entity.Null && EntityManager.HasComponent<JournalEvent>(journalEvent)
                    && EntityManager.GetComponentData<JournalEvent>(journalEvent).m_JournalEntity == entry)
                {
                    EntityManager.SetComponentData(journalEvent, new JournalEvent { m_JournalEntity = Entity.Null });
                    eventLinks++;
                }
            }

            NativeList<Entity> journal = m_EventJournalSystem.eventJournal;
            int listed = 0;
            for (int i = journal.Length - 1; i >= 0; i--)
            {
                if (set.Contains(journal[i]))
                {
                    journal.RemoveAt(i);
                    listed++;
                }
            }

            EntityCommandBuffer buffer = m_EndFrameBarrier.CreateCommandBuffer();
            foreach (Entity entry in entries)
            {
                buffer.AddComponent<Deleted>(entry);
            }

            m_EventJournalSystem.eventEntryAdded?.Invoke();
            Mod.log.Info($"Clear event journal: {entries.Length} completed entries deleted ({listed} listed in the journal, "
                + $"{eventLinks} still linked to their event), {journal.Length} running entries stay");
            set.Dispose();
            entries.Dispose();
        }

        /// <summary>
        /// Deletes every chirp, like the game deletes old ones (Deleted at the end of the frame). Chirps of followed citizens
        /// are also listed in their life path: those entries go too, the other life path events stay.
        /// </summary>
        private void DeleteAllChirps()
        {
            NativeArray<Entity> chirps = m_ChirpQuery.ToEntityArray(Allocator.Temp);
            if (chirps.Length == 0)
            {
                Mod.log.Info("Delete all chirps: there are none");
                return;
            }

            var set = new NativeParallelHashSet<Entity>(chirps.Length, Allocator.Temp);
            foreach (Entity chirp in chirps)
            {
                set.Add(chirp);
            }

            int lifePathEntries = 0;
            NativeArray<Entity> owners = m_LifePathQuery.ToEntityArray(Allocator.Temp);
            foreach (Entity owner in owners)
            {
                DynamicBuffer<LifePathEntry> entries = EntityManager.GetBuffer<LifePathEntry>(owner);
                for (int i = entries.Length - 1; i >= 0; i--)
                {
                    if (set.Contains(entries[i].m_Entity))
                    {
                        entries.RemoveAt(i);
                        lifePathEntries++;
                    }
                }
            }

            EntityCommandBuffer buffer = m_EndFrameBarrier.CreateCommandBuffer();
            foreach (Entity chirp in chirps)
            {
                buffer.AddComponent<Deleted>(chirp);
            }

            Mod.log.Info($"Delete all chirps: {chirps.Length} deleted, {lifePathEntries} of them also from the life paths of followed citizens");
            owners.Dispose();
            set.Dispose();
            chirps.Dispose();
        }
    }
}
