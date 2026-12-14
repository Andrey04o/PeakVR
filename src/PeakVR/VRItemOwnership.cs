using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using Photon.Pun;
using UnityEngine;

namespace PeakVR;

internal static class VRItemOwnership
{
    private const float MinFreeTime = 0.25f;
    private const float SettleTimeout = 1.5f;
    private const float SettledSpeed = 0.1f;
    private const int AnnounceFrames = 3;
    private const float WatchTime = 3f;
    private const float WatchDistance = 0.75f;

    private static readonly FieldInfo LastReceivedField = AccessTools.Field(typeof(ItemPhysicsSyncer), "lastRecievedPosition");

    private sealed class Entry
    {
        public Item item;
        public bool isStuck;
        public float freeSince = -1f;
        public float handoverAt = -1f;
        public Vector3 restPos;
    }

    private sealed class Watch
    {
        public Item item;
        public Vector3 pos;
        public float until;
    }

    private static readonly List<Entry> Entries = new List<Entry>();
    private static readonly List<Watch> Watches = new List<Watch>();

    public static void Track(Item item, bool isStuck, string why)
    {
        if (item == null || item.photonView == null)
            return;

        StopWatching(item);
        foreach (Entry entry in Entries)
        {
            if (entry.item != item)
                continue;

            entry.isStuck |= isStuck;
            entry.freeSince = -1f;
            entry.handoverAt = -1f;
            Log($"{why}: {Describe(item)} tracked again{(entry.isStuck ? ", Held for vanilla players" : "")}");
            return;
        }

        Entries.Add(new Entry { item = item, isStuck = isStuck });
        Log($"{why}: {Describe(item)} tracked{(isStuck ? ", Held for vanilla players" : "")}");
    }

    public static void Forget(Item item)
    {
        StopWatching(item);
        for (int i = Entries.Count - 1; i >= 0; i--)
        {
            if (Entries[i].item == item)
                Entries.RemoveAt(i);
        }
    }

    public static void BeforePickup(Item item)
    {
        if (item == null || item.photonView == null)
            return;

        Forget(item);
        if (!PhotonNetwork.InRoom || PhotonNetwork.IsMasterClient || PhotonNetwork.MasterClient == null
            || item.itemState == ItemState.InBackpack)
            return;

        if (!item.photonView.IsMine)
        {
            Log($"vanilla pickup of {Describe(item)}");
            return;
        }

        GiveToMaster(item, "picked up through the master");
    }

    public static void Step(Character character)
    {
        if (Watches.Count > 0)
            StepWatches();

        if (Entries.Count == 0)
            return;

        float now = Time.time;
        for (int i = Entries.Count - 1; i >= 0; i--)
        {
            Entry entry = Entries[i];
            Item item = entry.item;
            if (item == null || item.photonView == null || !PhotonNetwork.InRoom || !item.photonView.IsMine
                || item.itemState == ItemState.InBackpack)
            {
                Entries.RemoveAt(i);
                continue;
            }

            if (!item.gameObject.activeInHierarchy)
                continue;

            if (item.itemState == ItemState.Held && character != null && character.data != null
                && character.data.currentItem == item)
            {
                Entries.RemoveAt(i);
                continue;
            }

            if (VRHandItems.IsHandHeld(item) || item.itemState != ItemState.Ground)
            {
                entry.freeSince = -1f;
                entry.handoverAt = -1f;
                continue;
            }

            if (entry.freeSince < 0f)
                entry.freeSince = now;

            Rigidbody rig = item.rig;
            bool isSettled = rig == null || rig.isKinematic || rig.IsSleeping()
                || rig.linearVelocity.sqrMagnitude < SettledSpeed * SettledSpeed;
            float free = now - entry.freeSince;
            if (entry.handoverAt < 0f && (free < MinFreeTime || (!isSettled && free < SettleTimeout)))
                continue;

            if (entry.isStuck)
            {
                Entries.RemoveAt(i);
                Item spawned = VRHandItems.RespawnForOthers(character, item);
                if (spawned != null && !PhotonNetwork.IsMasterClient)
                    Track(spawned, false, "respawned for the other players");
                continue;
            }

            if (PhotonNetwork.IsMasterClient || PhotonNetwork.MasterClient == null)
            {
                Entries.RemoveAt(i);
                continue;
            }

            ItemPhysicsSyncer syncer = item.GetComponent<ItemPhysicsSyncer>();
            if (entry.handoverAt < 0f)
            {
                entry.restPos = item.transform.position;
                entry.handoverAt = now + AnnounceTime();
                syncer?.ForceSyncForFrames(AnnounceFrames);
                Log($"settled out of the hands: {Describe(item)} at {Pos(entry.restPos)}, sending where it lies before the handover");
                continue;
            }

            if (now < entry.handoverAt)
                continue;

            Entries.RemoveAt(i);
            string stale = "";
            if (syncer != null)
            {
                Vector3? last = LastReceived(syncer);
                if (last.HasValue && (last.Value - item.transform.position).sqrMagnitude > WatchDistance * WatchDistance)
                    stale = $", cleared the old received position {Pos(last.Value)}"
                        + $" ({Vector3.Distance(last.Value, item.transform.position):F1} m away)";
                syncer.ResetRecievedData();
            }

            GiveToMaster(item, $"settled out of the hands{stale}");
            Watches.Add(new Watch { item = item, pos = item.transform.position, until = now + WatchTime });
        }
    }

    private static void StepWatches()
    {
        float now = Time.time;
        for (int i = Watches.Count - 1; i >= 0; i--)
        {
            Watch watch = Watches[i];
            Item item = watch.item;
            if (item == null || item.photonView == null || !item.gameObject.activeInHierarchy
                || item.itemState != ItemState.Ground)
            {
                Watches.RemoveAt(i);
                continue;
            }

            float moved = Vector3.Distance(item.transform.position, watch.pos);
            if (moved > WatchDistance)
            {
                Watches.RemoveAt(i);
                Log($"after the handover {Describe(item)} moved {moved:F1} m: {Pos(watch.pos)} -> {Pos(item.transform.position)}");
                continue;
            }

            if (now >= watch.until)
            {
                Watches.RemoveAt(i);
                Log($"after the handover {Describe(item)} stayed where it landed");
            }
        }
    }

    private static void StopWatching(Item item)
    {
        for (int i = Watches.Count - 1; i >= 0; i--)
        {
            if (Watches[i].item == item)
                Watches.RemoveAt(i);
        }
    }

    private static float AnnounceTime()
    {
        int rate = PhotonNetwork.SerializationRate;
        return rate > 0 ? Mathf.Clamp((AnnounceFrames + 1f) / rate, 0.2f, 1f) : 0.4f;
    }

    private static Vector3? LastReceived(ItemPhysicsSyncer syncer)
    {
        try
        {
            return LastReceivedField?.GetValue(syncer) as Vector3?;
        }
        catch (System.Exception)
        {
            return null;
        }
    }

    public static string Pos(Vector3 position)
    {
        return $"({position.x:F1}, {position.y:F1}, {position.z:F1})";
    }

    public static string Describe(Item item)
    {
        if (item == null)
            return "<none>";

        PhotonView view = item.photonView;
        return view == null
            ? $"'{item.name}' id {item.itemID} no view"
            : $"'{item.name}' id {item.itemID} view {view.ViewID} owner {view.OwnerActorNr} creator {view.CreatorActorNr}"
              + $" mine {view.IsMine} state {item.itemState}";
    }

    public static void Log(string message)
    {
        Plugin.Log.LogInfo($"[PeakVR][Dup] {message} (master {PhotonNetwork.IsMasterClient})");
    }

    private static void GiveToMaster(Item item, string why)
    {
        item.photonView.TransferOwnership(PhotonNetwork.MasterClient);
        Log($"{why}: {Describe(item)} handed to the master {PhotonNetwork.MasterClient.ActorNumber}");
    }
}
