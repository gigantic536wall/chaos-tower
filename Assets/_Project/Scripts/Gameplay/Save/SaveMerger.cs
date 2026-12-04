using System.Collections.Generic;

namespace ChaosTower.Gameplay.Save
{
    // Two copies of the progress (local and cloud, or guest and account) are merged, not chosen (Docs/ARCHITECTURE.md →
    // «Сохранения»): the base is the copy with more totalCoinsEarned (then the larger saveCounter), and what only
    // grows is combined into it — best height = max, owned skins = union, ad views per skin = max, tutorial = or.
    public static class SaveMerger
    {
        public static GameProgress Merge(GameProgress a, GameProgress b)
        {
            if (a == null || b == null)
                return a ?? b;

            GameProgress target = IsBase(a, b) ? a : b;
            GameProgress other = target == a ? b : a;

            if (other.bestHeightCm > target.bestHeightCm)
                target.bestHeightCm = other.bestHeightCm;
            if (other.bestHeightCmSubmitted > target.bestHeightCmSubmitted)
                target.bestHeightCmSubmitted = other.bestHeightCmSubmitted;
            if (other.saveCounter > target.saveCounter)
                target.saveCounter = other.saveCounter;
            target.tutorialDone |= other.tutorialDone;

            target.ownedSkins ??= new List<string>();
            if (other.ownedSkins != null)
                foreach (string skin in other.ownedSkins)
                    if (!string.IsNullOrEmpty(skin) && !target.ownedSkins.Contains(skin))
                        target.ownedSkins.Add(skin);

            target.skinAdViews ??= new List<SkinAdProgress>();
            if (other.skinAdViews != null)
                foreach (SkinAdProgress views in other.skinAdViews)
                    MergeViews(target.skinAdViews, views);
            return target;
        }

        private static bool IsBase(GameProgress a, GameProgress b)
        {
            if (a.totalCoinsEarned != b.totalCoinsEarned)
                return a.totalCoinsEarned > b.totalCoinsEarned;
            return a.saveCounter >= b.saveCounter;
        }

        private static void MergeViews(List<SkinAdProgress> target, SkinAdProgress views)
        {
            if (views == null || string.IsNullOrEmpty(views.skinId))
                return;
            foreach (SkinAdProgress existing in target)
            {
                if (existing.skinId != views.skinId)
                    continue;
                if (views.views > existing.views)
                    existing.views = views.views;
                return;
            }
            target.Add(new SkinAdProgress { skinId = views.skinId, views = views.views });
        }
    }
}
