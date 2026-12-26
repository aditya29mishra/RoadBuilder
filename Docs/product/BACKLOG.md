# Backlog
At most 10 open items, best value for the effort first. Remove an item when it is done.

| # | Problem and evidence | Smallest fix | Owner | It worked when |
|---|---|---|---|---|
| 1 | Nothing has run on a phone | Install tomorrow's APK, play 10 minutes, note fps, heat, touch, sound, shimmer | owner | Scorecard phone lines filled |
| 2 | Small text over the world (power-up line, toasts) is weak on snow and clouds. Seen in 480 px pictures, so check on the phone first | Put the power-up line on the cream plate the ink bar uses | unity-implementer | Readable at arm's length in winter and cloud worlds |
| 3 | INTERNET permission in an offline children's game; source not found | Find what adds it, remove it if nothing needs it | android-release | `aapt2` shows no INTERNET |
| 4 | Unity's own splash is on, before our painted one | Switch it off if the licence allows | owner | Launch starts with our logo |
| 5 | Boss card covers part of the alien on the moon; Home's unfinished road ends in a square step | Move the hover point left of the card; ragged end for the road picture | unity-implementer | Alien fully visible; no straight edge on Home |
| 6 | Phone shows "Road Builder", the logo says "Road Builder Racer" | Set productName; copy the Editor save to the new folder first | owner decides | Full name under the icon |

## Done 2026-12-26
- Frozen warning tint (and an invisible Pause popup): one cause, DOTween recycled finished tweens. Recycling is off. Two moon runs clean.
- Green ball over event texts: banner icon cleared.
- App icon: painted, adaptive, in the APK.
- Combo line only from 10 in a row or with x2.
- First run: a brush shows the drawing move at the end of the road until 8 m are drawn.
- Candy road no longer throws the car up on the start line.
