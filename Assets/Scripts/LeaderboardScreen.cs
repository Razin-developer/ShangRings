using System.Collections.Generic;
using UnityEngine;

public class LeaderboardScreen : ScreenPage
{
    int lbTab; Vector2 lbScroll;

    bool Tab(Rect r, string text, bool active)
    {
        if (active)
        {
            Rect(new Rect(r.x - 3, r.y - 3, r.width + 6, r.height + 6), Gold);
            Rect(r, new Color(0.45f, 0.3f, 0.04f, 1f));
            Text(r, text, label, Color.white, TextAnchor.MiddleCenter, 15);
            return false;
        }
        return Button(r, text, btnSmall);
    }

    protected override void Draw(float W, float H)
    {
        Dim(W, H, 0.7f);
        Rect r = Center(W, H, 660, 660);
        GUI.Box(r, "", box);
        bool online = Net.BoardLoaded || Net.BoardCached;
        Text(new Rect(r.x, r.y + 14, r.width, 40), "LEADERBOARD", title, Gold, TextAnchor.MiddleCenter, 26);
        Text(new Rect(r.x, r.y + 52, r.width, 20), Net.BoardLoading ? "LOADING..." : (Net.BoardLoaded ? "GLOBAL - ALL PLAYERS" : (Net.BoardCached ? "OFFLINE - SHOWING LAST SAVED DATA" : "OFFLINE - LOCAL SCORES ONLY")), small, Net.BoardLoaded ? new Color(0.5f, 1f, 0.5f) : new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter);

        // tabs: the active one is highlighted
        if (Tab(new Rect(r.x + 90, r.y + 80, 230, 38), "HIGH SCORE", lbTab == 0)) { lbTab = 0; lbScroll = Vector2.zero; }
        if (Tab(new Rect(r.x + 340, r.y + 80, 230, 38), "TOTAL SCORE", lbTab == 1)) { lbTab = 1; lbScroll = Vector2.zero; }

        bool total = lbTab == 1;
        Text(new Rect(r.x + 30, r.y + 130, 60, 20), "#", small, Color.gray);
        Text(new Rect(r.x + 90, r.y + 130, 200, 20), "NAME", small, Color.gray);
        Text(new Rect(r.x + 330, r.y + 130, 120, 20), total ? "TOTAL" : "SCORE", small, Color.gray, TextAnchor.MiddleRight);
        Text(new Rect(r.x + 470, r.y + 130, 130, 20), total ? "RUNS" : "TIME", small, Color.gray, TextAnchor.MiddleRight);

        if (Net.State != AccountState.LoggedIn)
        {
            Text(new Rect(r.x, r.y + 230, r.width, 30), "YOU ARE NOT LOGGED IN", label, new Color(1f, 0.7f, 0.3f), TextAnchor.MiddleCenter, 18);
            Text(new Rect(r.x + 40, r.y + 270, r.width - 80, 40), "SIGN IN TO SEE THE GLOBAL LEADERBOARD AND SAVE YOUR SCORES.", small, new Color(1, 1, 1, 0.7f), TextAnchor.MiddleCenter);
            if (Button(new Rect(r.x + r.width / 2 - 100, r.y + 330, 200, 46), "SIGN IN")) { Net.Logout(); GameUI.Go(GameUI.Page.Auth); }
        }
        else if (online)
        {
            var list = total ? Net.Totals : Net.Board;
            Rect area = new Rect(r.x + 10, r.y + 156, r.width - 20, 326);
            Rect fr = new Rect(-10, -158, r.width, 0);
            lbScroll = GUI.BeginScrollView(area, lbScroll, new Rect(0, 0, area.width - 22, Mathf.Max(area.height, list.Count * 34 + 4)), false, false);
            for (int i = 0; i < list.Count && i < 10; i++)
            {
                var e = list[i];
                bool me = string.Equals(e.username, Net.User, System.StringComparison.OrdinalIgnoreCase);
                int sec = Mathf.FloorToInt(e.seconds);
                DrawRow(fr, i, (i + 1).ToString(), e.username, total ? e.total : e.score, total ? e.runs.ToString() : string.Format("{0:00}:{1:00}", sec / 60, sec % 60), me);
            }
            GUI.EndScrollView();
            if (list.Count == 0) Text(new Rect(r.x, r.y + 260, r.width, 30), "NO SCORES YET - PLAY A RUN!", label, new Color(1, 1, 1, 0.6f), TextAnchor.MiddleCenter, 16);
        }
        else
        {
            var top = Leaderboard.Top(100);
            if (total)
            {
                var sum = new Dictionary<string, int[]>();
                foreach (var t in top) { int[] a; if (!sum.TryGetValue(t.name, out a)) sum[t.name] = a = new int[2]; a[0] += t.score; a[1]++; }
                var rows = new List<KeyValuePair<string, int[]>>(sum);
                rows.Sort((x, y) => y.Value[0].CompareTo(x.Value[0]));
                Rect area2 = new Rect(r.x + 10, r.y + 156, r.width - 20, 330); Rect fr2 = new Rect(-10, -158, r.width, 0);
                lbScroll = GUI.BeginScrollView(area2, lbScroll, new Rect(0, 0, area2.width - 22, Mathf.Max(area2.height, rows.Count * 34 + 4)), false, false);
                for (int i = 0; i < rows.Count && i < 50; i++) DrawRow(fr2, i, (i + 1).ToString(), rows[i].Key, rows[i].Value[0], rows[i].Value[1].ToString(), true);
                GUI.EndScrollView();
            }
            else
            {
                Rect area3 = new Rect(r.x + 10, r.y + 156, r.width - 20, 330); Rect fr3 = new Rect(-10, -158, r.width, 0);
                lbScroll = GUI.BeginScrollView(area3, lbScroll, new Rect(0, 0, area3.width - 22, Mathf.Max(area3.height, top.Count * 34 + 4)), false, false);
                for (int i = 0; i < top.Count && i < 50; i++) { int sec = Mathf.FloorToInt(top[i].seconds); DrawRow(fr3, i, (i + 1).ToString(), top[i].name, top[i].score, string.Format("{0:00}:{1:00}", sec / 60, sec % 60), top[i].mine); }
                GUI.EndScrollView();
            }
        }
        if (Net.State == AccountState.LoggedIn)
        {
            float by2 = r.y + 490;
            Rect(new Rect(r.x + 20, by2, r.width - 40, 34), new Color(0.55f, 0.37f, 0.05f, 0.85f));
            Rect(new Rect(r.x + 20, by2, r.width - 40, 2), Gold);
            bool have = Net.Me != null && Net.Me.runs > 0;
            int rank = have ? (total ? Net.Me.rankTotal : Net.Me.rankBest) : 0;
            int val = have ? (total ? Net.Me.total : Net.Me.best) : (total ? Leaderboard.Total : Leaderboard.Best);
            int runsN = have ? Net.Me.runs : Leaderboard.Runs;
            Text(new Rect(r.x + 30, by2 + 3, 60, 28), rank > 0 ? "#" + rank : "-", label, Color.white);
            Text(new Rect(r.x + 90, by2 + 3, 240, 28), "YOU  " + Net.User.ToUpper(), label, Gold);
            Text(new Rect(r.x + 330, by2 + 3, 120, 28), val.ToString(), label, Color.white, TextAnchor.MiddleRight);
            Text(new Rect(r.x + 470, by2 + 3, 130, 28), runsN + (runsN == 1 ? " RUN" : " RUNS"), small, new Color(1, 1, 1, 0.8f), TextAnchor.MiddleRight);
        }
        if (Net.State == AccountState.LoggedIn && Net.SyncMsg.Length > 0) Text(new Rect(r.x + 20, r.y + r.height - 104, r.width - 40, 24), Net.SyncMsg + (Net.PendingCount > 0 ? "  [" + Net.PendingCount + " PENDING]" : ""), small, Net.SyncErr ? new Color(1f, 0.5f, 0.4f) : new Color(0.6f, 1f, 0.6f), TextAnchor.MiddleCenter);
        if (Net.State == AccountState.LoggedIn && Button(new Rect(r.x + 120, r.y + r.height - 66, 200, 46), "REFRESH")) { Net.SyncNow(); Net.FetchBoard(); }
        if (Button(new Rect(r.x + r.width - 320, r.y + r.height - 66, 200, 46), "BACK")) GameUI.Go(GameUI.Page.Main);
    }

    void DrawRow(Rect r, int i, string rank, string name, int score, string right, bool mine)
    {
        float y = r.y + 158 + i * 34;
        if (mine) Rect(new Rect(r.x + 20, y - 2, r.width - 40, 31), new Color(0.6f, 0.4f, 0.05f, 0.45f));
        Color c = i == 0 ? Gold : (mine ? Color.white : new Color(0.85f, 0.85f, 0.9f));
        Text(new Rect(r.x + 30, y, 60, 28), rank, label, c);
        Text(new Rect(r.x + 90, y, 240, 28), name.ToUpper(), label, c);
        Text(new Rect(r.x + 330, y, 120, 28), score.ToString(), label, c, TextAnchor.MiddleRight);
        Text(new Rect(r.x + 470, y, 130, 28), right, label, c, TextAnchor.MiddleRight);
    }
}
