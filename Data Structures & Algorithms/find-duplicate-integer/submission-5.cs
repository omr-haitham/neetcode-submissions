public class Solution {
    public int FindDuplicate(int[] nums) {
            if (nums.Length == 2)
    {
        return nums[0];
    }

    int i = 0 , y = 0 ;
    
    while(true)
    {
        i = nums[i];

        y = nums[y];
                i = nums[i];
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
