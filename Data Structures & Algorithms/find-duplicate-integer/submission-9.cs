public class Solution {
    public int FindDuplicate(int[] nums) {
    int i = 0 , y = 0 ;
    
    do
    {
        i = nums[nums[i]];

        y = nums[y];

       

    }while (i != y);
    i = 0;
    while (i != y)
    {
        i = nums[i];
        y= nums[y];
    }
    return i;
    }
}
