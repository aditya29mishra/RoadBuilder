using System;
using System.Collections.Generic;
using UnityEngine;

namespace RoadBuilderGame
{
    /// <summary>
    /// What waits for the player outside a run: the rewards that are handed over with one tap, the gift calendar and the gem shop. Plain logic over
    /// <see cref="PlayerProfile"/>; no scene objects. The manager owns the wallet: it copies its coin balance into the profile before calling and back afterwards.
    /// </summary>
    public sealed class ProgressionController
    {
        public PlayerProfile P;
        public ProgressionTuningSO T;
        public EventCompatibilityMatrix Matrix;
        public string SelectedVehicle = "";
        public Func<DateTime> Utc = () => DateTime.UtcNow;
        /// <summary>The player's own date: the calendar turns at local midnight.</summary>
        public Func<DateTime> Local = () => DateTime.Now;

        public ProgressionController(PlayerProfile p) { P = p; T = ProgressionTuningSO.Load(); }

        // ------------------------------------------------------------------ rewards that wait
        /// <summary>Everything a run has finished: level gifts, milestones, weekly goals and the daily challenge. Pays it out when <paramref name="take"/> is set.</summary>
        public RewardBundle Rewards(bool take)
        {
            var b = new RewardBundle(); var now = Utc();
            int levels = PlayerLevel.Waiting(P, T), gift = PlayerLevel.NextGift(P);
            for (int i = 0; i < levels; i++, gift++)
            {
                int c = PlayerLevel.GiftCoins(T, gift), g = PlayerLevel.GiftGems(T, gift);
                b.Add(c, g);
                if (take) { P.coins += c; P.gems += g; PlayerLevel.MarkPaid(P); }
            }
            foreach (var s in T.firstHour)
            {
                if ((s.coins <= 0 && s.gems <= 0) || P.firstHourClaimed.Contains(s.id) || !FirstHourTracker.IsDone(P, s.id)) continue;
                b.Add(s.coins, s.gems); if (take) FirstHour.Claim(P, T, s.id);
            }
            if (T.achievements != null)
                foreach (var a in T.achievements)
                {
                    if (AchievementService.Claimed(P, a) || !AchievementService.Done(P, T, a)) continue;
                    b.Add(0, a.gems); if (take) AchievementService.Claim(P, T, a.id);
                }
            if (DailyChallenge.CanClaim(P, now))
            {
                b.Add(DailyChallenge.Build(now, T).rewardCoins, 0); if (take) DailyChallenge.Claim(P, now, T, out _);
            }
            WeeklyService.Roll(P, now);
            int stamps = P.weeklyTokens;
            foreach (var d in WeeklyService.Challenges(T, now))
            {
                if (P.HasClaim(WeeklyService.ClaimId(now, d.id)) || WeeklyService.Progress(P, now, d) < d.target) continue;
                b.Add(d.coins, 0); stamps++; if (take) WeeklyService.Claim(P, T, now, d.id);
            }
            if (take ? WeeklyService.ClaimTokens(P, T, now) : WeeklyService.CanClaimTokens(P, T, now) || (stamps >= T.weeklyTokensNeeded && !P.HasClaim("weeklytokens:" + WeeklyService.Key(now)))) b.Add(T.weeklyCoins, T.weeklyGems);
            return b;
        }

        // ------------------------------------------------------------------ calendar
        /// <summary>The 30 days. A future day says nothing about its gift.</summary>
        public void Calendar(List<CalendarDay> into)
        {
            into.Clear(); if (T.album == null) return;
            var now = Local(); AlbumService.Renew(P, T, now);
            int today = AlbumService.DayReached(P, now, T.album.Length);
            for (int i = 0; i < T.album.Length; i++)
            {
                var a = T.album[i]; var d = new CalendarDay { day = a.day, today = a.day == today, cosmeticId = "" };
                d.state = AlbumService.Claimed(P, a.day) ? CalendarDayState.Taken : a.day <= today ? CalendarDayState.Ready : CalendarDayState.Future;
                if (d.state != CalendarDayState.Future)
                {
                    d.coins = a.coins; d.gems = a.gems;
                    if (!string.IsNullOrEmpty(a.cosmeticId)) { var info = Cosmetics.Resolve(T, a.cosmeticId); d.cosmeticId = a.cosmeticId; d.cosmeticKind = info.kind; d.cosmeticColor = info.color; }
                }
                into.Add(d);
            }
        }

        public bool OpenDay(int day) { return AlbumService.Claim(P, T, Local(), day); }

        public bool CalendarWaiting() { AlbumService.Renew(P, T, Local()); return AlbumService.ClaimableCount(P, T, Local()) > 0; }

        // ------------------------------------------------------------------ gem shop
        public void Shop(List<ShopItem> into)
        {
            into.Clear(); if (!T.shopEnabled) return;
            foreach (var c in T.cosmetics)
            {
                bool owned = Cosmetics.Owned(P, c.id);
                if (c.gems <= 0 && !owned) continue;
                into.Add(new ShopItem { id = c.id, kind = c.kind, color = c.color, gems = c.gems, owned = owned, equipped = Cosmetics.IsEquipped(P, SelectedVehicle, c.id), affordable = P.gems >= c.gems });
            }
        }

        /// <summary>Buys an item (and puts it on) or, when it is owned, puts it on or takes it off. False = nothing happened.</summary>
        public bool UseShopItem(string id)
        {
            if (Cosmetics.Owned(P, id)) return Cosmetics.Equip(P, T, SelectedVehicle, id);
            foreach (var d in T.cosmetics)
            {
                if (d.id != id || d.gems <= 0 || P.gems < d.gems) continue;
                P.gems -= d.gems; Cosmetics.Grant(P, T, id, SelectedVehicle);
                return true;
            }
            return false;
        }
    }
}
