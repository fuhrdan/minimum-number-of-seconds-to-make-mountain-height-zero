//*****************************************************************************
//** 3296. Minimum Number of Seconds to Make Mountain Height Zero   leetcode **
//*****************************************************************************
//** Take to the mountain and reduce it's height
//** Zero is the number to reduce it's might
//** Go through and check if the number is zero
//** And you will find the answer to be a hero
//*****************************************************************************

class Solution {
public:
    long long minNumberOfSeconds(int mountainHeight, vector<int>& workerTimes) {
        using ll = long long;
        ll l = 1, r = 1e16;
        auto check = [&](ll t) -> bool {
            ll h = 0;
            for (int& wt : workerTimes) {
                h += (long long) (sqrt(t * 2.0 / wt + 0.25) - 0.5);
            }
            return h >= mountainHeight;
        };
        while (l < r) {
            ll mid = (l + r) >> 1;
            if (check(mid)) {
                r = mid;
            } else {
                l = mid + 1;
            }
        }
        return l;
    }
};