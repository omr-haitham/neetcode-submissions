public class Solution {
    public int FindDuplicate(int[] nums) {
    int i = 0 , y = 0 ;
    
    while(true)
    {
        i = nums[nums[i]];

        y = nums[y];
        if (i == y)
        {
            break;
        }
       

    }
    i = 0;
    while (i != y)
    {
        i = nums[i];
        y= nums[y];
    }
    return i;
    }
}
